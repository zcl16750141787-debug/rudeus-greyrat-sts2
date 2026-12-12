using BaseLib.Abstracts;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Rooms;
using RudeusGreyrat.Characters;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Relics;

[Pool(typeof(RudeusRelicPool))]
[CustomID("RUDEUSGREYRAT-LAPLACE_FACTOR")]
public sealed class LaplaceFactor : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    public override string PackedIconPath => "res://RudeusGreyrat/ui/relics/laplace.tres";
    protected override string PackedIconOutlinePath => PackedIconPath;
    protected override string BigIconPath => PackedIconPath;

    public override Task AfterCombatVictory(CombatRoom room)
    {
        if (Owner.Character is RudeusCharacter && ManaProgress.RewardVictory(Owner)) Flash();
        return Task.CompletedTask;
    }
}
