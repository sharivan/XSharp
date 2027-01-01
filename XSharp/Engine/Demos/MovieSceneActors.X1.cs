using XSharp.Enemies.Common.Native;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.AxeMax;
using XSharp.Engine.Entities.Enemies.BombBeen;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Engine.Entities.Enemies.GunVolt;
using XSharp.Engine.Entities.Enemies.RayBit;
using XSharp.Engine.Entities.Enemies.Snowball;
using XSharp.Engine.Entities.Enemies.SnowShooter;
using XSharp.Engine.Entities.Enemies.Tombot;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Demos;

internal static partial class MovieSceneActors
{
    // The native clock belongs to the controller. CurrentAnimation.CurrentFrame
    // indexes expanded host frames and does not in general identify a WRAM pose.
    private static object X1Script(NativeSpriteAnimation animation) => new
    {
        image = animation.Frame, animation.Remaining, cursor = animation.ScriptAddress, animation.Flags
    };

    // $84:9ED3/9ED9 persist only the integer contact words for the next dispatch.
    private static int[] X1ImpactPoint(XSharp.Math.Fixed.Geometry.Vector? point) =>
        point is { } p ? new[] { p.X.Floor(), p.Y.Floor() } : null;

    private static object X1ShotRecord(BusterWeapon shot)
    {
        if (shot.X1ShotPool is not { StartAddress: 0x1228, SlotSize: 64, Capacity: 8 } owner ||
            !owner.BelongsToGame(XSharp.Engine.Content.OriginalGame.X1) ||
            InitializedPool(owner) is not { UsesNativeSlots: true } pool || !pool.TryGetOwnedSlot(shot.Index, out _))
            return null;

        int Word(int offset) => unchecked((short)pool.ReadRetainedWord(shot.Index, offset));
        // $80:D439 snapshots +5/+8 before dispatch. The first visit still
        // sees the previous occupant's pixel words, before muzzle setup.
        var previous = shot.LastOrigin;
        return new
        {
            status = pool.ReadRetainedByte(shot.Index, 0),
            scanExclusion = pool.ReadRetainedByte(shot.Index, 0x30),
            previousPixels = shot.FrameCounter == 1
                ? new[] { Word(5), Word(8) }
                : new[] { previous.X.Floor(), previous.Y.Floor() },
            contactWords = new[] { Word(0x33), Word(0x35) }
        };
    }

    // $80:D344 copies the position before dispatch. Pending records and
    // frozen door visits retain the last pair, even after the panel shifts.
    private static object X1StageRecord(Entity actor, ContentObjectSlotPool[] pools, ushort eventLink,
        byte parameter = 0, X1VerticalDoor.DoorPhase phase = X1VerticalDoor.DoorPhase.Pending)
    {
        if (pools == null || actor.CameraEventSlotAddress == 0)
            return null;
        foreach (var pool in pools)
        {
            if (!pool.TryGetOwnedSlot(actor.Index, out var slot) || slot.Address != actor.CameraEventSlotAddress)
                continue;
            return new
            {
                eventLink,
                parameter,
                phase = (byte)phase,
                status = phase >= X1VerticalDoor.DoorPhase.Opening ? 0xFF : 1,
                previous = new[] { pool.ReadRetainedWord(actor.Index, 0x22), pool.ReadRetainedWord(actor.Index, 0x24) },
                anchor = pool.ReadRetainedWord(actor.Index, 0x1A),
                entrySpeed = pool.ReadRetainedWord(actor.Index, 0x1C)
            };
        }
        return null;
    }

    private static object X1PenguinIce(Sprite actor, int slotIndex, int? freezeTicks, byte? gravity)
    {
        var pool = actor.OwnedX1ObjectPool(0x1928, 32, 31);
        int id = actor.Index;
        if (pool == null || !pool.TryGetOwnedSlot(id, out var slot) || slot.Address != 0x1928 + 32 * slotIndex)
            return null;
        return new
        {
            phase = actor.Spawning ? 0 : freezeTicks.HasValue ? 2 : 4,
            parameter = pool.ReadRetainedByte(id, 11), bossLink = pool.ReadRetainedWord(id, 12),
            attributes = pool.ReadRetainedByte(id, 17), queue = pool.ReadRetainedByte(id, 18),
            remaining = pool.ReadRetainedByte(id, 19), cursor = pool.ReadRetainedWord(id, 20),
            sheet = pool.ReadRetainedByte(id, 22), image = pool.ReadRetainedByte(id, 23) & 127,
            tile = pool.ReadRetainedByte(id, 24), flags = pool.ReadRetainedByte(id, 23) & 128,
            freezeTicks, gravity
        };
    }

    private static int[] AxeMaxPosition(AxeMax pile, AxeMaxLumberjack worker)
    {
        int x = worker.Origin.X.RawValue, y = worker.Origin.Y.RawValue;
        if (worker.OriginalControl.Phase == 6)
        {
            // $81:D04E restores the anchor's integers after the explosion.
            // The fractional bytes are still those of the worker.
            x = (pile.Origin.X.Floor() << 16) | (x & 0xFFFF);
            y = (pile.Origin.Y.Floor() << 16) | (y & 0xFFFF);
        }
        return [x, y];
    }

    private static object X1(Entity actor, ContentObjectSlotPool[] pools) => actor switch
    {
        X1StageSlotMarker marker => X1StageRecord(marker, pools, marker.EventLink),
        X1VerticalDoor door => X1StageRecord(door, pools, door.EventLink, door.Parameter, door.Phase),
        // The portrait and the world hologram share the $5C dispatcher but
        // have different position and blink fields. Keep the control record.
        X1ArmorCapsuleHologramEffect hologram => hologram.ControlState,
        X1CapsulePortraitHUD portrait => portrait.ControlState,
        X1CapsuleDialogueHUD { WindowState: { } panel } => new
        {
            window = panel.Phase.ToString(), panel.HalfWidth, panel.HalfHeight
        },
        X1ArmorCapsuleOverlayEffect overlay => overlay.ControlState,
        X1ArmorCapsuleParticleEffect particle => particle.ControlState,
        X1CapsuleCrystalEffect crystal => crystal.ControlState,
        ArmorCapsule { X1ControlState: { } capsule } => new
        {
            capsule.Phase, capsule.Animation, capsule.Entry, capsule.AnimationRemaining
        },
        // See X1IntroCameraLocks. An active camera lock no longer stores its
        // placement coordinates, but its region index remains in the record.
        CameraLockTrigger region when region.X1RegionIndex.HasValue => new { region = region.X1RegionIndex },
        ChangeDynamicPropertyTrigger line when
            line.Orientation is SplitterTriggerOrientation.HORIZONTAL or SplitterTriggerOrientation.VERTICAL &&
            line.Property is DynamicProperty.OBJECT_TILE or DynamicProperty.BACKGROUND_TILE or DynamicProperty.PALETTE =>
            DynamicPropertyState(line),
        CheckpointTriggerOnce marker when marker.Activation != CheckpointActivation.Touch => new
        {
            activation = marker.Activation.ToString(), target = marker.Checkpoint?.Point
        },
        HighwayLight { Control: var light } => new
        {
            light.Phase, light.Level, light.Left, light.Gap, light.Wait, light.Parameter
        },
        ChargingEffect charge => new
        {
            charger = charge.Charger?.Index, stage = charge.NativeParticleStage, image = charge.NativeParticleImage
        },
        BusterLemon lemon => new
        {
            lemon.DashLemon, shooter = ((Weapon) lemon).Shooter?.Index, gunPose = lemon.InitialX1GunPose,
            pendingImpact = X1ImpactPoint(lemon.PendingX1Impact), shotRecord = X1ShotRecord(lemon)
        },
        BusterSemiCharged semi => new
        {
            shooter = ((Weapon) semi).Shooter?.Index, gunPose = semi.InitialX1GunPose,
            pendingImpact = X1ImpactPoint(semi.PendingX1Impact), impactTicks = semi.X1ImpactTicks,
            contactAge = semi.X1ContactAge, pierced = semi.X1Pierced, shotRecord = X1ShotRecord(semi)
        },
        BigAmmoRecover big => new { big.Collected },
        SmallAmmoRecover small => new { small.Collected },
        HeartTank heart => new { heart.Collected },
        SmallHealthRecover small => new { small.Collected },
        BigHealthRecover big => new { big.Collected },
        X1LemonImpact impact => new { impact.SourceShot },
        X1MovementFlash flash => new { flash.WallKick, flash.Image, flash.Remaining, flash.Cursor, flash.Flags },
        X1ExpandingSmoke smoke => new { smoke.Image, smoke.Remaining, smoke.Cursor, smoke.Flags },
        X1HurtPulse pulse => new { pulse.Image, pulse.Remaining, pulse.Cursor, pulse.Flags },

        // X1 enemies have distinct phase and timer layouts. Export their
        // values directly, including controllers whose sprite is hidden.
        Jamminger { OriginalControl: var body } jamminger => new
        {
            body.Phase, body.Subphase, body.Counter, body.HomeX, body.Quadrant,
            body.SlowdownHorizontal, body.SlowdownUpward, jamminger.PendingContact,
            script = X1Script(body.Animation)
        },
        Spiky { OriginalControl: var wheel } spiky => new
        {
            wheel.Phase, wheel.Subphase, wheel.SlopePhase, wheel.Grade, wheel.Contact, wheel.Below,
            wheel.Side, wheel.Airborne, wheel.Gravity, wheel.DeathCounter, wheel.Destruction,
            wheel.SuppressDrop, spiky.HitMarker, script = X1Script(wheel.Animation)
        },
        GunVolt { OriginalControl: var cannon } => new
        {
            cannon.Phase, cannon.Image, cannon.Remaining, cannon.IdleTicks, cannon.History,
            cannon.RemainingMissiles, cannon.Pattern
        },
        // The root stays at the log pile after dispatch. The enemy slot
        // now contains the lumberjack's position, HP and action clock.
        // $81:D046 keeps the last body fields in phase 6 even after
        // the worker dies. A new worker has not initialized those fields.
        AxeMax { Alive: true, Spawning: false, Lumberjack: { Spawning: false } worker } axe
            when worker is { Alive: true, MarkedToRemove: false } or { OriginalControl.Phase: 6 } => new
        {
            bodyPosition = AxeMaxPosition(axe, worker),
            bodyHealth = worker.Health.RawValue, worker.OriginalControl.Phase, worker.OriginalControl.Subphase,
            actionTimer = worker.OriginalControl.Timer, regenerationTimer = axe.TrunkBase?.NativeRegeneration.Timer
        },
        BombBeenBomb { Alive: true, Spawning: false, CurrentStateID: >= 0 } bomb => new
        {
            phase = bomb.OriginalPhase, image = bomb.OriginalImage,
            fuseStage = bomb.OriginalFuseStage, fuseRemaining = bomb.OriginalFuseRemaining
        },
        BombBeen bee => new
        {
            phase = bee.OriginalPhase, image = bee.OriginalImage, counter = bee.OriginalRemaining,
            history = bee.OriginalHistory, salvo = bee.OriginalSalvo, aimLeft = bee.OriginalAimLeft
        },
        Flammingle { OriginalControl: var bird } => new
        {
            bird.Routine, bird.Phase, bird.Subphase, bird.PendingFeedback, script = X1Script(bird.Animation)
        },
        RayBit { OriginalControl: var rabbit } => new { rabbit.Phase, script = X1Script(rabbit.Animation) },
        Tombot { OriginalControl: var flyer } => new { flyer.Phase, script = X1Script(flyer.Animation) },
        TombotLoad { OriginalControl: var debris } load => new
        {
            parameter = load.FragmentParameter,
            tick = debris.Remaining, queue = load.FragmentQueue,
            gravity = ((IX1GravityPoolEffect)load).StoredGravity, script = X1Script(debris.Animation)
        },
        TombotTakeoffDust dust => new
        {
            gravity = ((IX1GravityPoolEffect)dust).StoredGravity, script = X1Script(dust.OriginalControl.Animation)
        },
        SnowShooter { OriginalControl: var shooter } => new
        {
            shooter.Phase, shooter.Counter, script = X1Script(shooter.Animation)
        },
        // $81:BF18/BF52 reserve the owner link before first dispatch.
        // Export the live controller clocks. The probe reads the displayed
        // image from the real animation, independently of these counters.
        PenguinSnow { Slotted: true } puff => new
        {
            phase = puff.Spawning ? 0 : 2, bossLink = puff.Shooter?.CameraEventSlotAddress,
            queue = puff.ReleasedQueue, lifetime = puff.Remaining
        },
        PenguinSculpture { Slotted: true } sculpture => new
        {
            phase = sculpture.Spawning ? 0 : sculpture.Phase, bossLink = sculpture.Shooter?.CameraEventSlotAddress,
            queue = sculpture.ReleasedQueue, remaining = sculpture.GrowthTimer
        },
        PenguinIce { Slotted: true } projectile => new
        {
            phase = projectile.Spawning ? 0 : projectile.Phase, bossLink = projectile.Shooter?.CameraEventSlotAddress,
            queue = projectile.ReleasedQueue
        },
        PenguinFrozenBlock { NativeSlot: >= 0 } ice =>
            X1PenguinIce(ice, ice.NativeSlot, ice.Remaining, null),
        PenguinIceExplosionEffect { NativeSlot: >= 0 } shard =>
            X1PenguinIce(shard, shard.NativeSlot, null, shard.StoredGravity),
        SnowballDebrisEffect { OriginalControl: var fragment } piece => new
        {
            fragment.Parity, fragment.Tick, fragment.Image, fragment.Remaining,
            cursor = fragment.Script, fragment.Flags, fragment.Sheet, gravity = piece.StoredGravity
        },
        Snowball { OriginalControl.Snapshot: var ball } => new
        {
            ball.Phase, ball.Image, ball.Remaining, ball.Gravity, ball.Contact, ball.GroundTick, ball.GrowthStep
        },
        Igloo { OriginalSpawner: var spawner } => new { spawner.Phase, spawner.Remaining, spawner.SpawnCounter },
        FlammingleShot flame => new { script = X1Script(flame.OriginalControl.Animation) },
        RayBitShot blast => new { script = X1Script(blast.OriginalControl.Animation) },
        SnowShooterShot snow => new { script = X1Script(snow.OriginalControl.Animation) },
        _ => X1Registration(actor)
    };
}
