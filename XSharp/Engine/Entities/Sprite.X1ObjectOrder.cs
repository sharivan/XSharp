using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.AxeMax;
using XSharp.Engine.Entities.Enemies.BombBeen;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Engine.Entities.Enemies.RayBit;
using XSharp.Engine.Entities.Enemies.SnowShooter;
using XSharp.Engine.Entities.Enemies.Snowball;
using XSharp.Engine.Entities.Enemies.Tombot;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;

namespace XSharp.Engine.Entities;

public abstract partial class Sprite
{
    // Normal pass at $80:D23D..D29D. Each sweep is ascending.
    // Stage records and enemies are scanned after the two projectile pools.
    private (int Pool, int Address) X1Submission => this switch
    {
        BusterWeapon shot => (0, shot.X1ShotAddress),
        AxeMaxTrunk or AxeMaxTrunkBase or SnowShooterShot or BombBeenBomb or IX1HostileProjectile => (2, CameraEventSlotAddress),
        Item or PenguinLever => (3, CameraEventSlotAddress),
        IX1StageObject when CameraEventSlotAddress is >= 0x1628 and < 0x1928 => (3, CameraEventSlotAddress),
        IX1SmallPoolEffect effect => (5, effect.NativeSlot),
        _ => (4, CameraEventSlotAddress)
    };

    // Controllers that share a hardware dispatch order can identify their
    // position within a queue. Leave unreviewed pairs on the usual fallback.
    protected virtual int? ObjectSubmissionIndex => null;

    protected void RefreshObjectOrder() => Engine.RefreshObjectOrder(this);

    private bool SubmittedAfter(Sprite other)
    {
        if (ObjectSubmissionIndex is int slot && other.ObjectSubmissionIndex is int previous)
            return slot >= previous;

        // X2 $00:CFA1..D20C scans each pool in ascending address order.
        // A newly allocated low slot can be submitted before an older high
        // one. Across pools the order can change (notably for Strike Chain).
        if (Engine?.CurrentGame == Content.OriginalGame.X2 &&
            CameraEventSlotAddress >= 0x0D18 && other.CameraEventSlotAddress >= 0x0D18)
        {
            foreach (var pool in Parity.X2SceneMemory.Pools)
            {
                if (CameraEventSlotAddress < pool.Start || CameraEventSlotAddress >= pool.End) continue;
                if (other.CameraEventSlotAddress >= pool.Start && other.CameraEventSlotAddress < pool.End &&
                    (CameraEventSlotAddress - pool.Start) % pool.Stride == 0 &&
                    (other.CameraEventSlotAddress - pool.Start) % pool.Stride == 0)
                    return CameraEventSlotAddress >= other.CameraEventSlotAddress;
                break;
            }
        }

        // The X3 enemy dispatch walks $0D18..$1098 in address order.
        // Reusing a low slot can insert a new actor ahead of a surviving one.
        if (Engine?.CurrentGame == Content.OriginalGame.X3 &&
            CameraEventSlotAddress is >= 0x0D18 and < 0x10D8 &&
            other.CameraEventSlotAddress is >= 0x0D18 and < 0x10D8)
            return CameraEventSlotAddress >= other.CameraEventSlotAddress;

        if (Engine?.CurrentGame == Content.OriginalGame.X1)
        {
            var a = X1Submission;
            var b = other.X1Submission;
            if (a.Pool != b.Pool) return a.Pool > b.Pool;
            if (a.Pool == 5 || a.Address != 0 && b.Address != 0)
                return a.Address >= b.Address;
        }
        return ControllerPriority >= other.ControllerPriority;
    }

    // X1 $82:80DF reads the slot's +$12. Only classify reviewed
    // controllers. A value of zero explicitly selects the second list.
    private byte? X1ObjectQueue => this switch
    {
        X1BossSmoke or X1LemonImpact => 0xFF,
        BusterLemon or BusterSemiCharged or X1FullCharge or BombBeenBomb => 0,
        SmallAmmoRecover or BigAmmoRecover or SmallHealthRecover or BigHealthRecover or HeartTank => 0,
        X1DashDust or X1SmallExplosionEffect or X1CapsuleCrystalEffect or SnowballDustEffect or SnowballDebrisEffect => 0,
        PenguinSnow { Slotted: true } puff => puff.RetainedQueue,
        PenguinSculpture { Slotted: true } statue => statue.RetainedQueue,
        PenguinIce { Slotted: true } => 2,
        PenguinIceExplosionEffect { NativeSlot: >= 0 } => 0,
        PenguinFrozenBlock { NativeSlot: >= 0 } => 2,
        X1MovementFlash spark => spark.WallKick ? (byte)2 : spark.RetainedQueue,
        X1HurtPulse pulse => pulse.RetainedQueue,
        ArmorCapsule or X1ArmorCapsuleOverlayEffect or X1ArmorCapsuleParticleEffect => 2,
        BombBeen or Flammingle => 2,
        AxeMax or AxeMaxTrunkBase or ChillPenguin or HoverPlatform or Jamminger or RayBit or
            SnowShooter or Spiky or X1ArmorCapsuleHologramEffect => 4,
        AxeMaxTrunk trunk => trunk.DisplayQueue,
        Snowball ball => ball.RetainedQueue,
        Tombot flyer => flyer.OriginalControl.Phase >= 6 ? (byte)0 : (byte)6,
        SnowShooterShot => 6,
        Igloo => 8,
        _ => null
    };
}
