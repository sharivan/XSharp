using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

public sealed class X3GravityParticle : X3WeaponParticle
{
    [Graphics.Precache] internal new static void Precache() { }
    protected override string SheetName => BaseEngine.GravityWellSheet;
    protected override byte AssemblyIndex => 15;
    protected override Vector InitialVelocity => (0, -16);
}
