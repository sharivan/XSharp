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
        armorAirDashControl?.Cancel(); nativeArmFiring?.Cancel();
        // The slash replaces ground locomotion. Retaining dash velocity while
        // returning to STAND leaves no dash controller to expire that speed.
        baseHSpeed = Physics.WalkingSpeed;
        SpriteEffect spark = dashSparkEffect;
        spark?.KillOnNextFrame(); dashSparkEffect = null;
        if (Landed)
        {
            Velocity = Vector.NULL_VECTOR;
            SetState(PlayerState.STAND, Direction, -1);
        }
        saberAction = new(); saberAction.Begin(!fromSupport && !Landed);
        if (fromSupport) SetState(PlayerState.STAND, Direction, -1);
        AdvanceSaber();
    }
    private bool UpdateSaberAction()
    {
        if (!SaberSlashing) return false;
        if (Engine.Paused) return false;
        if (InputLocked || NoClip || TakingDamage || Dying || spawning || teleporting || CrossingBossDoor || MountedVehicle != null || IsCaptured)
        { saberAction = null; return false; }
        if (PressedStart) Engine.PauseGame();
        AdvanceSaber(); return true;
    }
    private void AdvanceSaber()
    {
        var step = saberAction.Step(PressedJump, Landed, Engine.CanAllocateX3ArmPart(this));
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
            var vertical = XSharp.Physics.VerticalPhysics.Step(Velocity.Y, Underwater ? Physics.WaterGravity : Physics.Gravity,
                Underwater ? Physics.WaterMaximumFallSpeed : Physics.MaximumFallSpeed, false, BlockedUp, false);
            Velocity = (vx, vertical.Velocity); saberMotion = Velocity; SetState(PlayerState.FALL, Direction, -1);
        }
    }
}
