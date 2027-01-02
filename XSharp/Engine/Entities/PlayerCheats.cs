using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // Optional engine envelope preserves the legacy binary Player field order.
    [XSharp.Serialization.NotSerializable] private bool godRecoveryInitialized;
    [XSharp.Serialization.NotSerializable] private Vector godRecoveryOrigin, godRecoveryCameraOrigin;
    internal readonly record struct GodRecoveryState(bool Initialized, int X, int Y, int CameraX, int CameraY);
    internal GodRecoveryState GodRecoverySnapshot => new(godRecoveryInitialized, godRecoveryOrigin.X.RawValue,
        godRecoveryOrigin.Y.RawValue, godRecoveryCameraOrigin.X.RawValue, godRecoveryCameraOrigin.Y.RawValue);
    internal void RestoreGodRecovery(GodRecoveryState state)
    {
        if (!state.Initialized) { ResetGodRecovery(); return; }
        godRecoveryInitialized = true;
        godRecoveryOrigin = new(FixedSingle.FromRawValue(state.X), FixedSingle.FromRawValue(state.Y));
        godRecoveryCameraOrigin = new(FixedSingle.FromRawValue(state.CameraX), FixedSingle.FromRawValue(state.CameraY));
    }

    // The weapon owns the serialized timers. Reconnect this cache when restoring the entity pool.
    [XSharp.Serialization.NotSerializable] internal Weapons.X1ChameleonStingWeapon StingCloak;
    public bool Camouflaged => StingCloak is { Alive: true, MarkedToRemove: false, ProtectionRemaining: > 0 };

    public bool GodMode { get => Engine.PlayerGodMode; set => Engine.PlayerGodMode = value; }
    /// <summary>Effective damage immunity. Invincible alone is the temporary
    /// gameplay state and must remain safe for scene controllers to save/restore.</summary>
    public bool IsDamageImmune => GodMode || Invincible || NoClip || Camouflaged || protectedDuringActorPass;

    [XSharp.Serialization.NotSerializable] private bool protectedDuringActorPass;
    [XSharp.Serialization.NotSerializable] private bool startedRecoilProtection;

    [XSharp.Serialization.NamedSnapshotOnly] private bool x1RecoilBlink;
    // X2 shares this timer rule. Keep the existing snapshot field name.
    [XSharp.Serialization.NamedSnapshotOnly] private bool x3RecoilBlink;

    // $81:826C writes the current +$0E before $81:97F9 samples it. The
    // renderer latches this blink only after this update's weapon pass.
    private bool HiddenByX1Recoil => x1RecoilBlink && (X1LogicCounter & 1) == 0;
    private bool X1ChargeVisible => Visible && !HiddenByX1Recoil;

    protected override void OnBlink(int frameCounter)
    {
        if (frameCounter == 0)
        {
            x1RecoilBlink = startedRecoilProtection && UsesX1ActionHolds && Engine.UpdatePlayerPhysicsBeforeActors;
            x3RecoilBlink = startedRecoilProtection && UsesX23RecoilClock;
        }
        if (x3RecoilBlink)
        {
            // X2 $08:95E7 and X3 $04:81EC sample the incoming timer.
            // Recovery installs 60 after that test, leaving X visible.
            // Later visits have already decremented it by OnBlink.
            InvisibleOnNextFrame = (RemainingInvincibilityFrames & 1) != 0;
            return;
        }
        if (!x1RecoilBlink)
        {
            base.OnBlink(frameCounter);
            return;
        }
        // USA $81:826C samples +$6B before dispatch. The exit from
        // recoil installs protection later, leaving that visit visible.
        // Every subsequent blink reads $0B9C bit 0, including wraparound.
        InvisibleOnNextFrame = frameCounter != 0 && HiddenByX1Recoil;
    }

    protected override void OnEndBlinking()
    {
        x1RecoilBlink = false;
        x3RecoilBlink = false;
        base.OnEndBlinking();
    }

    [XSharp.Serialization.NotSerializable] private bool x2ScannerHeldAtEntry;
    [XSharp.Serialization.NotSerializable] private bool x2ScannerHeldLastVisit;

    protected override void AdvanceInvincibility()
    {
        // The scanner's action $18 holds +$6B until the saved action resumes.
        if (x2ScannerHeldLastVisit)
            return;
        // Strict X1 $0C13 is sampled before decrement. TAScar 636 is
        // protected through actor contact, and recovery at 668 stores 60.
        // X3 $04:8696 also installs the full 60 on the exit dispatch.
        if (startedRecoilProtection && Engine.UpdatePlayerPhysicsBeforeActors)
            return;
        // X2 $08:95F7 and X3 $04:81FC clear +$30 on the final visit.
        // X3 $04:CB43 still sees the protected copy at $0A62 for this
        // actor pass. Continuous overlap can hurt again one visit later.
        if (Engine.UpdatePlayerPhysicsBeforeActors && (Physics is StrictMegaManXPhysicsProfile ||
            Physics is (MegaManX2PhysicsProfile or MegaManX3PhysicsProfile) && UsesX23RecoilClock))
            protectedDuringActorPass = RemainingInvincibilityFrames == 1;
        base.AdvanceInvincibility();
    }
    protected override bool IgnoreDamage => GodMode || NoClip || Camouflaged;

    internal void ReleaseCaptureForCheat()
    {
        if (captureOwner is not null) ReleaseCaptureCore(true);
    }

    private void ResetGodRecovery()
    {
        godRecoveryOrigin = Origin;
        godRecoveryCameraOrigin = Engine.Camera?.Origin ?? Origin;
        godRecoveryInitialized = true;
    }

    private void RememberGodRecoveryGround()
    {
        if (!Alive || Dying || NoClip || spawning || teleporting || IsCaptured || MountedVehicle != null ||
            CrossingBossDoor || Engine.Paused || !CheckCollisionWithWorld || Velocity.Y < 0 ||
            Origin.Y >= Engine.Camera.Top + Consts.SCENE_SIZE)
            return;

        // Solid sprites may move away or be destroyed. Only map support is a
        // recovery anchor, and spike support is unsafe even with immunity on.
        var floor = WorldCollider;
        if (!floor.Landed || floor.DownMaskFlags.IsSpike())
            return;

        ResetGodRecovery();
    }

    private bool TryRecoverGodFromAbyss()
    {
        if (!GodMode)
            return false;

        // Normal spawned players always have the checkpoint fallback. A custom
        // player created without Spawn still remains alive if it has no anchor.
        var origin = godRecoveryInitialized ? godRecoveryOrigin :
            new Vector(Origin.X, Engine.Camera.Top + Consts.SCENE_SIZE / 2);
        if (godRecoveryInitialized)
            Engine.Camera.SetOrigin(godRecoveryCameraOrigin, false);
        PlaceWithoutCollision(origin);
        spawning = false;
        spawnCollisionUpdatesRemaining = 0;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = true;
        DeadByAbiss = false;
        WallJumping = jumping = false;
        armorAirDashControl?.Cancel();
        ResetExternalVelocity();
        baseHSpeed = Physics.WalkingSpeed;
        solidContactSides = solidWallJumpSide = originalWallContact = Direction.NONE;
        ResetKeys();
        SetStandState();
        LastVelocity = Vector.NULL_VECTOR;
        return true;
    }
}
