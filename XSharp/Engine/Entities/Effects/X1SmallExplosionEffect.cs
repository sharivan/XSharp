namespace XSharp.Engine.Entities.Effects;

/// <summary>The common X1 helper84:A4AB reserves small effect02 before debris.
/// Keep this additional state on a new type so legacy ExplosionEffect snapshots
/// retain their field layout. Art, precache and callbacks are inherited.</summary>
internal sealed class X1SmallExplosionEffect : ExplosionEffect, IX1SmallPoolEffect
{
    public int NativeSlot { get; set; } = -1;
    public override bool InitializeInCurrentUpdate => Engine.UpdatePlayerPhysicsBeforeActors;
}
