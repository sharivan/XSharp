using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable] private X3SaberActionControl saberAction;
    [XSharp.Serialization.NotSerializable] private byte saberImage;
    [XSharp.Serialization.NotSerializable] private Vector saberMotion;
    [XSharp.Serialization.NotSerializable] private bool saberMotionPrepared;
    [XSharp.Serialization.NotSerializable] private bool weaponSwitchConsumed;
    public bool SaberSlashing => saberAction?.Active == true;
    internal bool SaberPresentationAir => saberAction?.PresentationAir == true;
    private void BeginSaber()
    {
        Engine.StopNativeChargeSound(OriginalGame.X3);
        ChargingEffect?.KillOnNextFrame(); chargingEffect = null;
        PaletteName = Engine.NormalPlayerPalette; charging = false;
        // Request20 is not an in-place slash. A363/A43B defer B8=8,
        // whose A60E entry requests ground action5C through A881. Losing
        // support then resumes the corresponding phase of the air script.
        bool fromSupport = OnLadderOnly || WallSliding;
        // ADEB classifies horizontal54/56 and upward68/6A as ground5C,
        // despite neither having floor contact. Snapshot before cancelling it.
        bool groundRequest = fromSupport || Landed || Standing || Walking || Dashing || AirDashing || RecoveringAirDash ||
            armorAirDashMotionPrepared;
        // A saber request replaces this update's dash/recovery motion. Native
        // B900 retains incoming VX, even if recovery would otherwise clear it.
        if (armorAirDashMotionPrepared) Velocity = armorAirDashEntryVelocity;
        bool upwardNeon=NativeFiringFromUpwardDash;
        armorAirDashControl?.Cancel(); nativeArmFiring?.Cancel();
        armorAirDashMotionPrepared = false;
        // The slash replaces ground locomotion. Retaining dash velocity while
        // returning to STAND leaves no dash controller to expire that speed.
        SpriteEffect spark = dashSparkEffect;
        spark?.KillOnNextFrame(); dashSparkEffect = null;
        if (Landed)
        {
            baseHSpeed = Physics.WalkingSpeed;
            Velocity = Vector.NULL_VECTOR;
            SetState(PlayerState.STAND, Direction, -1);
        }
        saberAction = new(); saberAction.Begin(!groundRequest, upwardNeon, PlayingX3Zero);
        if (fromSupport) SetState(PlayerState.STAND, Direction, -1);
        AdvanceSaber();
    }
    private bool UpdateSaberAction()
    {
        if (!SaberSlashing) return false;
        if (Engine.Paused) return false;
        ReadWeaponSwitchInput();
        if (!SaberSlashing) return false;
        if (InputLocked || NoClip || TakingDamage || Dying || spawning || teleporting || CrossingBossDoor || MountedVehicle != null || IsCaptured)
        { saberAction = null; return false; }
        if (PressedStart) Engine.PauseGame();
        AdvanceSaber(); return true;
    }

    private void ReadWeaponSwitchInput(bool mounted = false)
    {
        if (weaponSwitchConsumed) return;
        weaponSwitchConsumed = true;
        // X1 and X2 armor lock on-foot actions, but the shoulder edges still belong to X.
        Keys pressed = Keys & ~LastKeys & (Keys.LWS | Keys.RWS);
        if (!TakingDamage && (!InputLocked || mounted) && pressed != Keys.NONE)
        {
            // Include an already-held shoulder: the second press completes the
            // chord just as simultaneous L/R edges do. Holding it must not cycle.
            if ((Keys & (Keys.LWS | Keys.RWS)) == (Keys.LWS | Keys.RWS))
                Engine.TrySelectWeaponFromShoulder(null);
            else
            {
                string previous = Engine.SelectedSpecialWeapon?.Id;
                Engine.CycleSpecialWeapon(pressed.HasFlag(Keys.LWS) ? -1 : 1);
                PlayShoulderSound(previous);
            }
        }
    }

    internal void CancelSaberAction()
    {
        if (!SaberSlashing) return;
        saberAction = null;
        saberMotionPrepared = false;
        Shooting = false;
        SetState(Landed ? PlayerState.STAND : PlayerState.FALL, Direction, 0);
    }
    private void AdvanceSaber()
    {
        var step = saberAction.Step(PressedJump, Landed, Engine.CanAllocateX3ArmPart(this),
            allowUnsupportedJump:Engine.IsNeonJumpEnabled(OriginalGame.X3,saberAction.UpwardDash,saber:true));
        saberImage = saberAction.Image; saberMotionPrepared = true; saberMotion = default;
        if (step.JumpImpulse)
        {
            Velocity = (Velocity.X, FixedSingle.FromSubpixels(-0x553)); baseHSpeed = FixedSingle.FromSubpixels(0x178);
            jumping = WallJumping = false; Engine.TryPlayPlayerJumpSound(false);
        }
        else if (step.ClearVertical) { Velocity = Velocity.XVector; baseHSpeed = FixedSingle.FromSubpixels(0x178); }
        if (step.Emit) Engine.SpawnSaberWeapon(this, false, Origin, Direction);
        if (step.Complete)
        {
            saberAction = null; Shooting = false;
            if (Landed) Velocity = Vector.NULL_VECTOR;
            SetState(Landed ? PlayerState.STAND : PlayerState.FALL, Direction, 0); return;
        }
        if (step.DeferredMotion) return;
        Shooting = true;
        if (saberAction.Air)
        {
            NativeArmFallRemainder = true;
            if (!PressingJump && Velocity.Y < 0) Velocity = Velocity.XVector;
            FixedSingle vx = 0;
            if (PressingLeft) { vx = -baseHSpeed; Direction = Direction.LEFT; }
            else if (PressingRight) { vx = baseHSpeed; Direction = Direction.RIGHT; }
            var vertical = XSharp.Physics.VerticalPhysics.Step(Velocity.Y, MovementGravity(),
                Underwater ? Physics.WaterMaximumFallSpeed : Physics.MaximumFallSpeed, false, BlockedUp, false);
            Velocity = (vx, vertical.Velocity); saberMotion = Velocity; SetState(PlayerState.FALL, Direction, -1);
        }
    }
}
