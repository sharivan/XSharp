using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>X2 $07:D0B6. Beetron carries X, charges and reacts to the struck terrain.</summary>
public sealed partial class Beetron : ContentEnemy
{
    private enum FlightPhase
    {
        Align, Windup, Charge, Recover, Rebound,
        Lift, Adjust, WallImpact, FallStart, Falling, Retire
    }

    private const int ChargeUpdates = 120;
    private const int FallUpdates = 180;
    private static readonly FixedSingle ChargeAcceleration = FixedSingle.FromSubpixels(0x18);
    private static readonly FixedSingle MaximumChargeSpeed = 4;
    private static readonly FixedSingle AlignmentAcceleration = FixedSingle.FromSubpixels(8);
    private static readonly FixedSingle FallAcceleration = FixedSingle.FromSubpixels(0x20);

    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(Beetron),
        new(EnemyMotion.Fly, EnemyAttack.None, EnemyDefense.Normal,
            Health: 48, Damage: 4, Speed: 1.25, Range: 192, Period: 90, Active: 40, JumpSpeed: 4, ShotSpeed: 3),
        nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => controllerAge;

    private FlightPhase flightPhase;
    private int phaseUpdatesRemaining;
    private int controllerAge;
    [NamedSnapshotOnly] private Vector spawnPoint;
    [NamedSnapshotOnly] private FixedSingle fallSpeed;
    [NamedSnapshotOnly] private BeetronBodyAnimation pose = new();
    internal byte BodyProgram => pose.Id;
    internal byte BodyCell => pose.Frame;
    internal bool DrillSpinning => pose.Id is 3 or 4 or 5 or 6;

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<X2BeetronCompanion>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        controllerAge = 0;
        submitted = !SpawnOnNear;
        spun = false;
        receiver = Receiver.None;
        pose.Set(0);
        Direction = Direction.RIGHT;
        flightPhase = FlightPhase.Align;
        phaseUpdatesRemaining = 0;
        spawnPoint = PixelOrigin;
        fallSpeed = 0;
        ClearDeckContact();
        if (SpawnOnNear && SpawnOnCameraColumn && Engine.CurrentGame == OriginalGame.X2)
            WaitingForContact = true;
        if (WaitingForContact)
        {
            BeginContactWait();
            return;
        }
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
    }

    protected override void UpdateController()
    {
        if (WaitingForContact)
        {
            AdvanceContactWait();
            return;
        }
        controllerAge++;
        Direction = Direction.RIGHT;
        ClearDeckContact();
        if (flightPhase == FlightPhase.Retire)
        {
            Kill();
            return;
        }
        if (flightPhase is not (FlightPhase.FallStart or FlightPhase.Falling))
        {
            // $07:D1B8..D20D checks the camera window for flight and the
            // original spawn window for the aftermath before contact.
            if (SpawnOnNear && Engine.CurrentGame == OriginalGame.X2 && OutsideEncounter())
            {
                Velocity = Vector.NULL_VECTOR;
                flightPhase = FlightPhase.Retire;
                return;
            }
            ResolveDeckContact();
        }
        switch (flightPhase)
        {
            case FlightPhase.Align:
                if (deckContact == Direction.DOWN)
                {
                    // $07:D21E. The first contact cancels vertical motion.
                    jetDirection = 0xFF;
                    flightPhase = FlightPhase.Lift;
                    Velocity = Vector.NULL_VECTOR;
                }
                else
                    AlignWithPlayer();
                break;
            case FlightPhase.Lift:
            case FlightPhase.Adjust:
                AdvanceLift();
                break;
            case FlightPhase.Windup:
                if (pose.Id != 3)
                {
                    pose.Set(3);
                    // $07:D32F selects the two independent spin-up scripts.
                    firstCompanion?.Target?.Request(0x09);
                    secondCompanion?.Target?.Request(0x0F);
                }
                else if (pose.EndMarker)
                {
                    // $D344 sees the marker set by the preceding animation
                    // tail. There is still no movement on this visit.
                    pose.Set(5);
                    secondCompanion?.Target?.Request(0x0E);
                    flightPhase = FlightPhase.Charge;
                    phaseUpdatesRemaining = ChargeUpdates;
                }
                break;
            case FlightPhase.Charge:
                if (--phaseUpdatesRemaining == 0)
                {
                    // $07:D375 skips this sweep. Keep VX for $07:D558.
                    StartFall(jetDirection == 1);
                }
                else
                    Velocity = (Velocity.X + ChargeAcceleration, 0);
                break;
            case FlightPhase.Recover:
                // Older named saves used a counter in this phase.
                if (pose.Id == 4 ? pose.EndMarker : --phaseUpdatesRemaining <= 0)
                {
                    pose.Set(0);
                    flightPhase = FlightPhase.Align;
                }
                Velocity = Vector.NULL_VECTOR;
                break;
            case FlightPhase.Rebound:
                // $07:D426 checks the sign before adding acceleration and moving.
                if (Velocity.X < 0)
                    Velocity = (Velocity.X + ChargeAcceleration, 0);
                else if (pose.EndMarker)
                {
                    pose.Set(4);
                    secondCompanion?.Target?.Request(0x10);
                    firstCompanion?.Target?.Request(0x0B);
                    jetDirection = 0xFF;
                    flightPhase = FlightPhase.Recover;
                    Velocity = Vector.NULL_VECTOR;
                }
                else
                    Velocity = Vector.NULL_VECTOR;
                break;
            case FlightPhase.WallImpact:
                pose.Set(7);
                OpenWall();
                flightPhase = FlightPhase.Retire;
                break;
            case FlightPhase.FallStart:
                // $07:D532 releases just the second link. The first gravity
                // and timer step is on the next visit.
                ReleaseSecondLink();
                phaseUpdatesRemaining = FallUpdates;
                flightPhase = FlightPhase.Falling;
                return;
            case FlightPhase.Falling:
                Velocity = (fallSpeed, (phaseUpdatesRemaining == FallUpdates ? initialFallY : Velocity.Y)
                    + FallAcceleration);
                break;
        }

        if (Engine.CurrentGame == OriginalGame.X2) return;
        string animation = flightPhase is FlightPhase.Windup or FlightPhase.Charge ? "Attack"
            : Velocity == Vector.NULL_VECTOR ? "Idle" : "Move";
        if (CurrentAnimationName != animation)
            CurrentAnimationName = animation;
    }

    private bool OutsideEncounter()
    {
        if (flightPhase == FlightPhase.WallImpact)
        {
            Vector fromSpawn = PixelOrigin - spawnPoint;
            return fromSpawn.X.Abs >= 768 || fromSpawn.Y.Abs >= 768;
        }
        Vector relative = PixelOrigin - Engine.Camera.EventScroll.RoundToFloor();
        return relative.X < -64 || relative.X >= Engine.Camera.Width + 64 ||
               relative.Y < -512 || relative.Y >= 768;
    }

    private void AlignWithPlayer()
    {
        if (Engine.Player is not { Alive: true, Dying: false } player)
        {
            Velocity = Vector.NULL_VECTOR;
            return;
        }

        // $07:D239 compares the integer parts of the two positions separately.
        Vector offset = player.PixelOrigin - PixelOrigin;
        if (!SpawnOnNear && (offset.X.Abs > SimulationProfile.Range || offset.Y.Abs > SimulationProfile.Range))
        {
            Velocity = Vector.NULL_VECTOR;
            return;
        }

        if (offset.X < 0 || offset.Y.Abs >= 8)
        {
            SelectJet(offset.Y < 0);
            FixedSingle acceleration = offset.Y < 0 ? -AlignmentAcceleration : AlignmentAcceleration;
            Velocity = (0, Velocity.Y + acceleration);
            return;
        }

        Velocity = Vector.NULL_VECTOR;
        flightPhase = FlightPhase.Windup;
    }

    protected override void DoPhysics()
    {
        if (WaitingForContact || MarkedToRemove) return;
        MoveBody();
        if (MarkedToRemove) return;
        if (Engine.CurrentGame == OriginalGame.X2) ResolveCombat();
        if (MarkedToRemove) return;
        if (flightPhase is not (FlightPhase.FallStart or FlightPhase.Falling)) pose.Advance();
        if (Engine.CurrentGame != OriginalGame.X2) return;
        SetCurrentAnimationByName("Original", pose.Frame);
        Animating = false;
    }

    private void MoveBody()
    {
        if (flightPhase is FlightPhase.Retire or FlightPhase.FallStart) return;
        if (flightPhase == FlightPhase.Falling && phaseUpdatesRemaining == FallUpdates && Velocity == Vector.NULL_VECTOR)
            return;
        Vector before = PixelOrigin;
        FixedSingle sweepSpeed = Velocity.X;
        byte contacts;
        CollisionData sideMaterial = CollisionData.NONE;
        if (Engine.CurrentGame == OriginalGame.X2)
            contacts = Sweep(out sideMaterial);
        else
        {
            base.DoPhysics();
            contacts = (byte)((BlockedRight ? 1 : 0) | (BlockedLeft ? 2 : 0) |
                (Landed ? 4 : 0) | (BlockedUp ? 8 : 0));
        }
        if (MarkedToRemove)
            return;
        CarryRider(PixelOrigin - before);

        if (flightPhase == FlightPhase.Falling)
        {
            // $07:D567 applies the cap after integration, then clears the
            // components blocked by the contact bits and ticks the timer.
            if ((contacts & 3) != 0) fallSpeed = 0;
            Velocity = (fallSpeed, (contacts & 12) != 0 ? 0 : Velocity.Y > 6 ? 6 : Velocity.Y);
            if (Engine.CurrentGame == OriginalGame.X2) FallingEffects();
            if (--phaseUpdatesRemaining == 0)
            {
                // $07:D5C5..D5D5. Release the last partner before the
                // independent row-zero pickup roll, including misses.
                ReleaseLinks();
                if (finalBurst && Engine.CurrentGame == OriginalGame.X2) BodyPieces();
                int kind = X2RowZeroDrop.Select((byte)Engine.RNG.NextValue());
                if (kind == 1)
                    Item.DropX2Health(Engine, PixelOrigin, large: false);
                else
                    X2RowZeroDrop.SpawnItem(Engine, PixelOrigin, kind);
                Kill();
            }
            return;
        }

        if (flightPhase is FlightPhase.Lift or FlightPhase.Adjust)
        {
            if ((contacts & 12) != 0)
            {
                Velocity = Vector.NULL_VECTOR;
                liftSpeed = 0;
            }
            else if (flightPhase == FlightPhase.Lift && Velocity.Y < -1.5)
                Velocity = (0, -1.5);
            if (deckContact != Direction.DOWN) flightPhase = FlightPhase.Align;
            return;
        }

        if (flightPhase == FlightPhase.Align)
        {
            // $07:D62B limits vertical speed after motion and stops on vertical contact.
            if ((contacts & 12) != 0)
                Velocity = Vector.NULL_VECTOR;
            else if (Velocity.Y.Abs > 3)
                Velocity = (0, Velocity.Y < 0 ? -3 : 3);
            return;
        }

        if (flightPhase != FlightPhase.Charge || sweepSpeed <= 0)
            return;

        // $07:D382 moves first. Only a clear sweep caps the stored speed;
        // $07:D3BA negates the full incoming velocity on an ordinary wall.
        if ((contacts & 1) != 0)
        {
            pose.Set(6);
            PlayNativeSound(0x22, "Beetron terrain impact");
            if (sideMaterial == CollisionData.LAVA)
            {
                ReleaseLinks();
                flightPhase = FlightPhase.WallImpact;
                return;
            }
            if (Engine.CurrentGame == OriginalGame.X2)
                for (int i = 0; i < 3; i++) EmitPiece(0xCC, PixelOrigin + (52, 0));
            flightPhase = FlightPhase.Rebound;
            Velocity = (-sweepSpeed, 0);
        }
        else if (sweepSpeed > MaximumChargeSpeed)
            Velocity = (MaximumChargeSpeed, 0);
    }
}
