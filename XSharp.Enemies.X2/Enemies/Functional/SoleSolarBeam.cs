using XSharp.Enemies.Common;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;

namespace XSharp.Enemies.X2;

/// <summary>Projectile $07 shares the enemy shot bank with the $08 seekers.</summary>
internal sealed class SoleSolarBeam : EnemyShot, INativeProjectileContact
{
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x07;
    // $04:CE41 clears +$28 independently of the beam's damage to X.
    public byte? ShieldResponse => 0;
    internal ushort SlotAddress;
    public override int ControllerPriority => -100 + (SlotAddress - 0x1318) / 64;
}
