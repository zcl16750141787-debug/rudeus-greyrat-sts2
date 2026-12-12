using BaseLib.Abstracts;
using Godot;

namespace RudeusGreyrat.Characters;

public sealed class RudeusCardPool : CustomCardPoolModel
{
    public override string Title => "rudeus";
    public override bool IsColorless => false;
    public override Color ShaderColor => new("319F9C");
    public override Color DeckEntryCardColor => new("297D7C");
    public override string EnergyColorName => "ironclad";
}

public sealed class RudeusRelicPool : CustomRelicPoolModel
{
    public override string EnergyColorName => "ironclad";
    public override Color LabOutlineColor => new("319F9C");
}
