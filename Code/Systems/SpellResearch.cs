using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using RudeusGreyrat.Cards;
using RudeusGreyrat.Characters;

namespace RudeusGreyrat.Systems;

public sealed class SpellResearch() : CustomSingletonModel(HookType.Run)
{
    private sealed record ResearchRecipe(SavedSpireField<Player, int> Selection, Func<Player, RefinedAttack[]> CreateVariants);

    // Branch numbers in existing saves follow this order, starting at 1.
    private static readonly ResearchRecipe StoneCannonRecipe = new(new(() => 0, "RudeusGreyratStoneCannonBranch"),
        player => [player.RunState.CreateCard<PiercingStoneCannon>(player),
            player.RunState.CreateCard<ExplosiveStoneCannon>(player), player.RunState.CreateCard<HighSpeedStoneCannon>(player)]);

    private static readonly ResearchRecipe WaterBallRecipe = new(new(() => 0, "RudeusGreyratWaterBallBranch"),
        player => [player.RunState.CreateCard<VolleyWaterBall>(player),
            player.RunState.CreateCard<VeilWaterBall>(player), player.RunState.CreateCard<EfficientWaterBall>(player)]);

    private static readonly ResearchRecipe FireballRecipe = new(new(() => 0, "RudeusGreyratFireballBranch"),
        player => [player.RunState.CreateCard<WhiteFlameFireball>(player),
            player.RunState.CreateCard<EmberFireball>(player), player.RunState.CreateCard<QuickcastFireball>(player)]);

    internal static void Initialize()
    {
        _ = StoneCannonRecipe.Selection.Name;
        _ = WaterBallRecipe.Selection.Name;
        _ = FireballRecipe.Selection.Name;
    }

    internal static int CompletedCount(Player player)
        => (StoneCannonRecipe.Selection.Get(player) > 0 ? 1 : 0)
            + (WaterBallRecipe.Selection.Get(player) > 0 ? 1 : 0)
            + (FireballRecipe.Selection.Get(player) > 0 ? 1 : 0);

    public override bool TryModifyRestSiteOptions(Player player, ICollection<RestSiteOption> options)
    {
        if (player.Character is not RudeusCharacter) return false;
        var option = new ResearchSpellOption(player);
        if (!option.IsEnabled) return false;
        options.Add(option);
        return true;
    }

    internal static bool IsRefined(CardModel card) => card is StoneCannonVariant or WaterBallVariant or FireballVariant;

    private static ResearchRecipe? GetRecipe(CardModel card) => card switch
    {
        StoneCannon => StoneCannonRecipe,
        WaterBall => WaterBallRecipe,
        Fireball => FireballRecipe,
        _ => null
    };

    private sealed class ResearchSpellOption(Player owner) : CustomRestSiteOption(owner)
    {
        public override string OptionId => "RUDEUSGREYRAT_SPELL_RESEARCH";
        public override string CustomIconPath => "res://RudeusGreyrat/ui/refinement.tres";
        public override bool IsEnabled => Owner.Deck.Cards.Any(IsResearchable);

        private bool IsResearchable(CardModel card) => card.IsTransformable
            && GetRecipe(card) is { } recipe && recipe.Selection.Get(Owner) == 0;

        public override async Task<bool> OnSelect()
        {
            if (!IsEnabled) return false;
            var prefs = new CardSelectorPrefs(new LocString("card_selection", "RUDEUSGREYRAT_RESEARCH_SPELL"), 1)
            {
                Cancelable = true
            };
            var original = (await CardSelectCmd.FromDeckGeneric(Owner, prefs, IsResearchable)).SingleOrDefault();
            if (original is null || GetRecipe(original) is not { } recipe) return false;

            var run = Owner.RunState;
            var variants = recipe.CreateVariants(Owner);
            try
            {
                var choices = new List<CardModel>(variants.Length);
                foreach (var variant in variants)
                {
                    if (original.IsUpgraded) CardCmd.Upgrade(variant, CardPreviewStyle.None);
                    if (original.Enchantment is { } enchantment)
                    {
                        var copy = EnchantmentModel.FromSerializable(enchantment.ToSerializable());
                        if (!copy.CanEnchant(variant)) continue;
                        CardCmd.Enchant(copy, variant, enchantment.Amount);
                    }
                    choices.Add(variant);
                }
                if (choices.Count == 0) return false;

                var branchPrefs = new CardSelectorPrefs(new LocString("card_selection", "RUDEUSGREYRAT_RESEARCH_BRANCH"), 0, 1);
                var selected = (await CardSelectCmd.FromSimpleGrid(new BlockingPlayerChoiceContext(), choices,
                    Owner, branchPrefs)).SingleOrDefault() as RefinedAttack;
                if (selected is null || recipe.Selection.Get(Owner) != 0 || original.Pile?.Type != PileType.Deck)
                    return false;

                var result = await CardCmd.Transform(original, selected);
                if (result is not { success: true }) return false;
                recipe.Selection.Set(Owner, Array.IndexOf(variants, selected) + 1);
                return true;
            }
            finally
            {
                foreach (var variant in variants.Where(card => card.Pile is null)) run.RemoveCard(variant);
            }
        }
    }
}
