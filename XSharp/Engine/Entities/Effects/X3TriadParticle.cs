using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

public sealed class X3TriadParticle : X3WeaponParticle
{
    [Graphics.Precache] internal new static void Precache() { }
    public Vector LaunchVelocity { get; set; }
    protected override string SheetName => BaseEngine.TriadThunderSheet;
    protected override byte AssemblyIndex => 11;
    protected override Vector InitialVelocity => LaunchVelocity;
}
