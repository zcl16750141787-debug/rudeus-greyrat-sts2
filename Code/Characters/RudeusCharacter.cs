using BaseLib.Abstracts;
using BaseLib.Utils.Attributes;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.PotionPools;
using RudeusGreyrat.Cards;
using RudeusGreyrat.Relics;

namespace RudeusGreyrat.Characters;

[CustomID("RUDEUSGREYRAT-RUDEUS")]
public sealed class RudeusCharacter : PlaceholderCharacterModel
{
    private const string Portrait = "res://RudeusGreyrat/art/rudeus-portrait.ctex";

    public override int StartingHp => 72;
    public override Color NameColor => new("66D5CD");
    public override CharacterGender Gender => CharacterGender.Masculine;
    public override CardPoolModel CardPool => ModelDb.CardPool<RudeusCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<RudeusRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<IroncladPotionPool>();
    public override string CustomVisualPath => "res://RudeusGreyrat/scenes/rudeus-battle.tscn";
    public override string CustomCharacterSelectBg => "res://RudeusGreyrat/scenes/rudeus-select.tscn";
    public override string CustomCharacterSelectIconPath => Portrait;
    public override string CustomCharacterSelectLockedIconPath => Portrait;
    public override string CustomIconTexturePath => Portrait;
    public override string CustomIconOutlineTexturePath => Portrait;
    public override string CustomIconPath => "res://RudeusGreyrat/scenes/rudeus-icon.tscn";
    public override string CustomMapMarkerPath => Portrait;
    public override string CustomRestSiteAnimPath => "res://RudeusGreyrat/scenes/rudeus-rest.tscn";
    public override string CustomMerchantAnimPath => "res://RudeusGreyrat/scenes/rudeus-shop.tscn";
    public override float DeathAnimTime => 0.42f;

    public override IEnumerable<CardModel> StartingDeck => [
        ..Enumerable.Repeat(ModelDb.Card<WaterBall>(), 4),
        ..Enumerable.Repeat(ModelDb.Card<EarthWall>(), 3),
        ModelDb.Card<GravelBurst>(),
        ModelDb.Card<StoneCannon>(),
        ModelDb.Card<ManaCirculation>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics => [ModelDb.Relic<LaplaceFactor>()];
}
