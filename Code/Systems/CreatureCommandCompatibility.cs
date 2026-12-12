using System.Reflection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace RudeusGreyrat.Systems;

internal static class CreatureCommandCompatibility
{
    private static readonly Lazy<BoundCommand> DamageCommand = new(() => Bind(
        nameof(CreatureCmd.Damage),
        [typeof(PlayerChoiceContext), typeof(IEnumerable<Creature>), typeof(decimal), typeof(ValueProp),
            typeof(Creature), typeof(CardModel), typeof(CardPlay)]));

    private static readonly Lazy<(BoundCommand Command, object? Source)> LoseMaxHpCommand = new(() =>
    {
        var modern = Find(nameof(CreatureCmd.LoseMaxHp),
            [typeof(PlayerChoiceContext), typeof(Creature), typeof(decimal), typeof(CardModel)]);
        if (modern is not null) return (modern, null);

        var legacy = Bind(nameof(CreatureCmd.LoseMaxHp),
            [typeof(PlayerChoiceContext), typeof(Creature), typeof(decimal), typeof(bool)]);
        return (legacy, false);
    });

    internal static Task Damage(PlayerChoiceContext context, IEnumerable<Creature> targets, decimal amount,
        ValueProp properties, Creature? dealer, CardModel? source, CardPlay? play)
        => DamageCommand.Value.Run([context, targets, amount, properties, dealer, source, play]);

    internal static Task LoseMaxHp(PlayerChoiceContext context, Creature creature, decimal amount)
    {
        var (command, source) = LoseMaxHpCommand.Value;
        return command.Run([context, creature, amount, source]);
    }

    private static BoundCommand Bind(string name, Type[] types) =>
        Find(name, types) ?? throw new MissingMethodException(typeof(CreatureCmd).FullName, name);

    private static BoundCommand? Find(string name, Type[] types)
    {
        // The beta appends an optional damage hook parameter to the stable command.
        foreach (var method in typeof(CreatureCmd).GetMethods(BindingFlags.Public | BindingFlags.Static)
                     .Where(method => method.Name == name && typeof(Task).IsAssignableFrom(method.ReturnType))
                     .OrderBy(method => method.GetParameters().Length))
        {
            var parameters = method.GetParameters();
            if (!parameters.Take(types.Length).Select(parameter => parameter.ParameterType).SequenceEqual(types)) continue;
            var optional = parameters.Skip(types.Length).ToArray();
            if (optional.Any(parameter => !parameter.HasDefaultValue)) continue;
            return new BoundCommand(method, optional.Select(parameter => parameter.DefaultValue).ToArray());
        }
        return null;
    }

    private sealed record BoundCommand(MethodInfo Method, object?[] OptionalArguments)
    {
        internal Task Run(object?[] arguments) => (Task)Method.Invoke(
            null, BindingFlags.DoNotWrapExceptions, null,
            OptionalArguments.Length == 0 ? arguments : [.. arguments, .. OptionalArguments], null)!;
    }
}
