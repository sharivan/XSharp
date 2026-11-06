namespace XSharp.Engine;

/// <summary>
/// X3 profile, kept separate from X2. Currently inherits shared defaults;
/// original-runtime X3 calibration remains pending.
/// </summary>
public sealed record MegaManX3PhysicsProfile : PlayerPhysicsProfile
{
    public MegaManX3PhysicsProfile() => Name = "x3";
}
