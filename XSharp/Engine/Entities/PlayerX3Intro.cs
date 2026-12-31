using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // $03:AC74 switches the active player record. X's permanent armor,
    // inventory, hearts and saber are not consulted for Zero's weapon stock.
    [field: NamedSnapshotOnly] public bool PlayingX3Zero { get; private set; }
    [NamedSnapshotOnly] private FixedSingle x3IntroPreviousCapacity;
    [NamedSnapshotOnly] private FixedSingle x3IntroPreviousHealth;
    [NamedSnapshotOnly] private string x3IntroPreviousWeapon;
    public const string X3ZeroBodySheet = "X3.Intro.Zero.Body";
    public const string X3ZeroBladeSheet = "X3.Intro.Zero.Blade";
    public byte? X3ZeroSaberImage => PlayingX3Zero && saberMotionPrepared ? saberImage : null;
    // Ground and recoil reuse X's accepted image numbers. For the air
    // and dash actions, group $4A inserts extra cells before its own loop.
    // A caller should advance just that script on the actor pass.
    public (byte Image, byte? Selector) X3ZeroPose
    {
        get
        {
            if (!PlayingX3Zero) return default;
            if (X3ZeroSaberImage is byte saber) return ((byte)(112 + saber), null);
            if (TryGetNativeArmorPose(out var armor) && armor.Game == OriginalGame.X3)
                return (armor.Image, null);
            if (NativeRecoilPresentation is { } recoil) return (recoil.Image, null);
            if (OnLadder)
            {
                // $04:9E9D..9F6A. Requests keep the departing row until
                // the new controller actually initializes its script.
                if (ladderMountPhase == LadderMountPhase.INITIALIZE ||
                    topLadderClimbPhase == TopLadderClimbPhase.INITIALIZE ||
                    topLadderDescentPhase == TopLadderDescentPhase.INITIALIZE)
                    return default;
                if (PreLadderClimbing || ladderMountPhase == LadderMountPhase.INITIALIZE_LADDER)
                    return (67, 0x76);
                if (TopLadderClimbing) return (72, 0x77);
                if (TopLadderDescending) return (73, 0x78);
                if (Shooting) return (74, 0x29);
                return (71, 0x79);
            }
            if (HorizontalDashPresentation is { } dash)
            {
                // $04:8B75 supplies $5A to $A617 on the post-dash row.
                // Firing expiry rebinds that row without consuming a tick.
                if (dash.Sequence == "PostDashing" && x2PostDashAge is byte age &&
                    age < dashFrameCounter - (PostDashing ? 0 : 1))
                    return (28, 0x5A);
                if (dash.Sequence is "PostDashing" or "ShootPostDashing") return (dash.Image, null);
                return (dash.Image, (byte)(Shooting ? 0x16 : 0x66));
            }
            if (X3LandingPresentation is { } landing) return (landing.Image, null);
            if (MovementRequestPresentation is { } request) return (request.Image, null);
            if (WallSlidePresentation is { } wall) return (wall.Image, null);
            if (X3StandingShotPresentation is { } shot) return (shot.Image, null);
            if (AirPresentation is { } air)
            {
                if (WallJumping)
                {
                    // $04:8926 returns at the third rising cell.
                    if (GoingUp && wallJumpFrameCounter == Physics.WallJumpDuration + 1)
                        return (air.Image, (byte)(Shooting ? 0x03 : 0x53));
                    return (air.Image, null);
                }
                return (air.Image, (byte)((Shooting ? 0 : 0x50) + (Falling ? 5 : 1)));
            }
            if (WalkingPresentationTicks.HasValue) return ((byte)((Shooting ? 13 : 3) + x1WalkGunFrame), null);
            if (X3PreWalkTicks.HasValue) return (81, null);
            if (Standing && CurrentAnimation != null && IdleRequestCell(false) is { } idle) return (idle.Image, null);
            if (Falling) return (25, 0x55);
            // Selector zero binds $4A's firing script. An unbound pose
            // must keep its selector null, including transient requests.
            return default;
        }
    }

    // $06:B40E/B413 and $06:B422/B427. Both terrain records end at
    // Y + 24. Only the overlap rectangle changes during the dash.
    internal static readonly Box X3ZeroWorldBox = ((0, 3), (-6, -21), (6, 21));
    internal static readonly Box X3ZeroStandingBox = ((0, 3), (-6, -18), (6, 18));
    internal static readonly Box X3ZeroDashBox = ((0, 10), (-6, -11), (6, 11));

    // Mac belongs to the opening stage. The selected pilot can carry
    // another game's equipment and movement rules into the sandbox.
    public bool CanPlayX3Intro => Engine.CurrentGame == OriginalGame.X3 && Engine.CurrentStage == 0;

    private void SetOpeningPilot(bool zero)
    {
        PlayingX3Zero = zero;
        var profile = Engine.PlayerPhysics;
        if (zero)
        {
            // $04:9E9D..A008. Only replace the temporary controller.
            // The incoming pilot keeps its own ladder timing and inputs.
            if (profile is not MegaManX3PhysicsProfile)
                profile = Players.PlayerProfile.X3.Physics;
            profile = profile with
            {
                UseOriginalLadderTiming = true,
                LadderMountDuration = 7,
                LadderMovementInputLatency = 0,
                LadderDescentInputLatency = 0,
                TopLadderDescendOffset = 24,
                DeferTopLadderContact = true,
                // $04:C185 extends the probe six pixels. The managed
                // collider includes its standing contact pixel already.
                WallSlideFloorSnapDistance = 5
            };
        }
        if (Physics != profile) CapturePhysics(profile);
    }

    // $04:9FE8..9FF5 tests the point at Y+16, even though the
    // pilot's normal feet are eight pixels lower. $04:A6EA requests
    // idle and the floor correction preserves the fractional byte.
    private bool FinishX3ZeroLadder()
    {
        if (!PlayingX3Zero || !OnLadderOnly || PressedJump || !CheckCollisionWithWorld)
            return false;
        int y = Origin.Y.Floor();
        int row = (y + 16) >> 4;
        var map = Engine.World.ForegroundLayout.GetMapAtCell(row, Origin.X.Floor() >> 4);
        if (map?.CollisionData != CollisionData.SOLID)
            return false;
        Origin += (0, (row << 4) - X3ZeroWorldBox.Bottom.Floor() - 1 - y);
        SetStandState();
        skipIdleTransitionMotion = true;
        return true;
    }

    private bool OwnsX3Intro(Entity owner) =>
        Engine.Player == this && CanPlayX3Intro && owner is { Alive: true, MarkedToRemove: false } &&
        sceneInputOwner?.Target == owner && Alive && !Dying && MountedVehicle == null;

    public bool TryEnterX3IntroZero(Entity owner, Vector entry)
    {
        if (!OwnsX3Intro(owner) || PlayingX3Zero || x3IntroPreviousCapacity > 0) return false;
        string weapon = Engine.SelectedSpecialWeapon?.Id;
        if (weapon != null && !Engine.TrySelectWeapon(null)) return false;
        x3IntroPreviousWeapon = weapon;
        x3IntroPreviousCapacity = Engine.HealthCapacity;
        x3IntroPreviousHealth = Health;
        CancelSaberAction();
        CancelBusterCharge();
        SetOpeningPilot(true);
        PaletteName = Engine.NormalPlayerPalette;
        Engine.HealthCapacity = 28;
        Health = 28;
        Origin = entry.RoundToFloor() + (Origin - Origin.RoundToFloor());
        WasLanded = false;
        return true;
    }

    // $08:D50E calls $04:D062 directly. This contact already passed
    // $04:CC5C and bypasses the ordinary player protection counter.
    public void ApplyX3IntroDirectStrike(Enemies.Enemy shot)
    {
        if (!PlayingX3Zero || !CanPlayX3Intro || !Alive || Dying || IgnoreDamage ||
            shot is not INativeProjectileContact { ProjectileGame: OriginalGame.X3, NativeProjectileId: 0x1C } ||
            !shot.Alive || shot.MarkedToRemove || shot.ContactDamage <= 0)
            return;
        if (Health > shot.ContactDamage)
            pendingX3ProjectileRecoil = GetHorizontalDirection(shot);
        shot.HurtAfterAcceptedContact(this, shot.ContactDamage);
    }

    // $03:ADD3 swaps only the high two bytes of each Q8 coordinate.
    // The outgoing character keeps its own fractions at the new position.
    public bool TryRestoreX3IntroPilot(Entity owner, ref Vector captive)
    {
        if (!OwnsX3Intro(owner) || !PlayingX3Zero) return false;
        CancelSaberAction();
        CancelBusterCharge();
        var pilot = Origin;
        Origin = captive.RoundToFloor() + (pilot - pilot.RoundToFloor());
        captive = pilot.RoundToFloor() + (captive - captive.RoundToFloor());
        SetOpeningPilot(false);
        PaletteName = Engine.NormalPlayerPalette;
        Direction = Direction.LEFT;
        return true;
    }

    // X stays at the temporary capacity until the departing actor leaves
    // the view. $03:AEC2 then calls $04:DBA6 before refilling current HP.
    public bool TryFinishX3Intro(Entity owner)
    {
        if (!OwnsX3Intro(owner) || PlayingX3Zero || x3IntroPreviousCapacity <= 0) return false;
        EndX3Intro(refill: true, retiring: false);
        return true;
    }

    public void CancelX3Intro(Entity owner)
    {
        if (owner != null && sceneInputOwner?.Target == owner)
            EndX3Intro(refill: false, retiring: false);
    }

    private void EndX3Intro(bool refill, bool retiring)
    {
        if (x3IntroPreviousCapacity <= 0) return;
        SetOpeningPilot(false);
        var context = Engine.GameManager?.Context;
        Engine.HealthCapacity = !refill || context == null ? x3IntroPreviousCapacity :
            context.PlayerMaxHealthOverride > 0 ? context.PlayerMaxHealthOverride :
                Consts.X_INITIAL_HEALT_CAPACITY + 2 * context.HeartTanks.Count;
        if (!retiring)
        {
            CancelSaberAction();
            CancelBusterCharge();
            PaletteName = Engine.NormalPlayerPalette;
            Health = refill ? Engine.HealthCapacity : x3IntroPreviousHealth;
        }
        if (x3IntroPreviousWeapon != null) Engine.TrySelectWeapon(x3IntroPreviousWeapon);
        x3IntroPreviousWeapon = null;
        x3IntroPreviousHealth = x3IntroPreviousCapacity = 0;
    }
}
