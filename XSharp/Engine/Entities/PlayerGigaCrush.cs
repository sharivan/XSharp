using XSharp.Engine.Content;
using XSharp.Gameplay.X2;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable] private X2GigaCrushControl gigaCrush;
    [XSharp.Serialization.NotSerializable] private bool gigaMotionPrepared;
    private X2GigaCrushControl GigaCrush => gigaCrush ??= new();
    public bool GigaCrushing => gigaCrush?.Active == true;
    private bool GigaCrushInvulnerable => GigaCrushing && gigaCrush.Phase != 0;
    internal X2GigaCrushControl.State GigaCrushState => gigaCrush?.Snapshot ?? default;
    [field: XSharp.Serialization.NotSerializable]
    internal bool GigaOwnsFreeze
    {
        get; private set;
    }
    [field: XSharp.Serialization.NotSerializable]
    internal X2GigaWindowControl GigaWindow { get; private set;
    }
    internal void RestoreGigaWindow(X2GigaWindowControl value)
    {
        GigaWindow = value;
    }

    internal void RestoreGigaCrush(X2GigaCrushControl.State state, bool ownsFreeze)
    {
        GigaCrush.Restore(state);
        GigaOwnsFreeze = ownsFreeze;
        gigaMotionPrepared = false;
    }
    internal void CancelGigaCrush()
    {
        if (GigaOwnsFreeze)
            Engine.UnfreezeSprites();
        GigaOwnsFreeze = false;
        gigaMotionPrepared = false;
        gigaCrush?.Cancel();
        GigaWindow = null;
    }
    internal bool TryBeginGigaCrush()
    {
        if (!Engine.CanUseNativeGigaCrush || GigaCrushing || Engine.Paused || Engine.FreezingSprites || Engine.Freezing || !Engine.CanAllocateGigaWeapon ||
            spawning || teleporting || TakingDamage || Dying || NoClip || CrossingBossDoor || ScriptedWalking || InputLocked ||
            MountedVehicle != null || IsCaptured || OnLadder || PreLadderClimbing || TopLadderClimbing || TopLadderDescending || ForcedState != PlayerState.NONE)
            return false;
        GigaCrush.Begin(Origin, Direction == Direction.RIGHT);
        return true;
    }
    // Native cameras keep X inside the viewport. In a wider or scripted view
    // a center at 0 or 255 would keep even a radius of 255 from passing both edges.
    internal static ushort GigaWindowCenter(int offset) => (ushort) System.Math.Clamp(offset, 1, 254);

    private bool UpdateGigaCrush()
    {
        gigaMotionPrepared = false;
        if (!GigaCrushing)
            return false;
        if (Engine.Paused)
            return true;
        if (Dying || Health <= 0 || spawning || teleporting || IsCaptured || MountedVehicle != null)
        {
            CancelGigaCrush();
            return false;
        }
        // $08:9602 runs $BBD1 before every $08:9E21 visit. The active
        // weapon locks switching (+$35) independently of the charge gates
        // (+$6E and +$7D), even while the rest of the world is frozen.
        if (Engine.SelectedSpecialWeapon is { Id: BaseEngine.GigaCrushWeaponId } selected &&
            Engine.CarriesX2ArmCharge(selected))
        {
            AdvanceSpecialChargeClock(repeat: false, frozen: InputLocked || shootingCharged, canFire: false);
            UpdateBusterChargeEffects();
        }

        bool entering = GigaCrush.Phase == 0;
        // The input update queued state58 before completing ordinary motion.
        // Its entry consumes that completed position/facing on the next update.
        if (entering)
        {
            GigaCrush.Cancel();
            GigaCrush.Begin(Origin, Direction == Direction.RIGHT);
            GigaWindow = new();
            byte[] shadow = new byte[13];
            shadow[0] = 0x13;
            GigaWindow.Initialize(shadow, 0, 0, new byte[65536], new byte[20], new byte[14]);
        }
        // Consume the PRE-update native state. HDMA changes are simulation
        // state, never advanced by Render; this also keeps saves deterministic.
        var native = GigaCrush.Snapshot;
        int cameraX = Engine.Camera.Left.Floor() + (Engine.Camera.Width.Floor() - 256) / 2;
        int cameraY = Engine.Camera.Top.Floor() + (Engine.Camera.Height.Floor() - 224) / 2;
        if (native.Phase == 14 || native.Phase == 16 && !native.CenterX.HasValue)
        {
            int px = GigaCrush.Origin.X.Floor();
            cameraX = px - GigaWindowCenter(px - cameraX);
        }
        GigaWindow?.Step(native.Phase, GigaCrush.Origin, cameraX, cameraY,
            native.Radius, native.Inner, native.Timer, Engine.UseExtendedGigaWindows(native.Phase, native.Radius));
        GigaCrush.Step(cameraX);
        gigaMotionPrepared = true;
        if (entering)
        {
            jumping = WallJumping = false;
            armorAirDashControl?.Cancel();
            nativeArmFiring?.Cancel();
            SetState(PlayerState.FALL, Direction, 0);
            Shooting = false;
            Engine.EmitGigaAmbient(this, initial: true);
        }
        Velocity = GigaCrush.Velocity;
        if (GigaCrush.SoundRequested is { } sound)
            Engine.PlayNativeSound(OriginalGame.X2, sound, "Giga Crush", "Player");
        if (GigaCrush.BlastRequested)
        {
            var blast = Engine.SpawnGigaBlast(this);
            Engine.FreezeGigaWorld(this, blast);
            GigaOwnsFreeze = true;
        }
        if (GigaCrush.AmbientPairRequested)
            Engine.EmitGigaAmbient(this, initial: false);
        if (GigaOwnsFreeze && !GigaCrush.WorldFrozen)
        {
            Engine.UnfreezeSprites();
            GigaOwnsFreeze = false;
        }
        if (!GigaCrush.Active)
        {
            SetState(PlayerState.FALL, Direction, 0);
            initializeFallAfterTransition = true;
        }
        return true;
    }
}
