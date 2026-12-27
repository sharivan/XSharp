using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Standalone flight and terrain-impact controller for Beetron.
/// The original stage encounter's linked actors and scripted phase changes are separate.</summary>
public sealed partial class Beetron : ContentEnemy
{
    private enum FlightPhase
    {
        Align, Windup, Charge, Recover, Rebound
    }

    private const int WindupUpdates = 12;
    private const int ChargeUpdates = 120;
    private const int TimeoutRecoveryUpdates = 32;
    private static readonly FixedSingle ChargeAcceleration = FixedSingle.FromSubpixels(0x18);
    private static readonly FixedSingle MaximumChargeSpeed = 4;
    private static readonly FixedSingle AlignmentAcceleration = FixedSingle.FromSubpixels(8);

    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(Beetron),
        new(EnemyMotion.Fly, EnemyAttack.None, EnemyDefense.Normal,
            Health: 12, Damage: 3, Speed: 1.25, Range: 192, Period: 90, Active: 40, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => controllerAge;

    private FlightPhase flightPhase;
    private int phaseUpdatesRemaining;
    private int controllerAge;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        controllerAge = 0;
        flightPhase = FlightPhase.Align;
        phaseUpdatesRemaining = 0;
        if (WaitingForContact)
        {
            BeginContactWait();
            return;
        }
        CheckCollisionWithWorld = true;
        // Terrain triggers the crash. Player/other actors use the ordinary contact damage path.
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
        switch (flightPhase)
        {
            case FlightPhase.Align:
                AlignWithPlayer();
                break;
            case FlightPhase.Windup:
                if (--phaseUpdatesRemaining == 0)
                {
                    flightPhase = FlightPhase.Charge;
                    phaseUpdatesRemaining = ChargeUpdates;
                }
                break;
            case FlightPhase.Charge:
                if (--phaseUpdatesRemaining == 0)
                {
                    flightPhase = FlightPhase.Recover;
                    phaseUpdatesRemaining = TimeoutRecoveryUpdates;
                    Velocity = Vector.NULL_VECTOR;
                }
                else
                    Velocity = (Velocity.X + ChargeAcceleration, 0);
                break;
            case FlightPhase.Recover:
                if (--phaseUpdatesRemaining == 0)
                    flightPhase = FlightPhase.Align;
                Velocity = Vector.NULL_VECTOR;
                break;
            case FlightPhase.Rebound:
                // $07:D426 checks the sign before adding acceleration and moving.
                if (Velocity.X < 0)
                    Velocity = (Velocity.X + ChargeAcceleration, 0);
                else
                {
                    flightPhase = FlightPhase.Align;
                    Velocity = Vector.NULL_VECTOR;
                }
                break;
        }

        string animation = flightPhase is FlightPhase.Windup or FlightPhase.Charge ? "Attack"
            : Velocity == Vector.NULL_VECTOR ? "Idle" : "Move";
        if (CurrentAnimationName != animation)
            CurrentAnimationName = animation;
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
        if (offset.X.Abs > SimulationProfile.Range || offset.Y.Abs > SimulationProfile.Range)
        {
            Velocity = Vector.NULL_VECTOR;
            return;
        }

        if (offset.X < 0 || offset.Y.Abs >= 8)
        {
            FixedSingle acceleration = offset.Y < 0 ? -AlignmentAcceleration : AlignmentAcceleration;
            Velocity = (0, Velocity.Y + acceleration);
            return;
        }

        Velocity = Vector.NULL_VECTOR;
        flightPhase = FlightPhase.Windup;
        phaseUpdatesRemaining = WindupUpdates;
    }

    protected override void DoPhysics()
    {
        if (WaitingForContact) return;
        FixedSingle sweepSpeed = Velocity.X;
        base.DoPhysics();
        if (MarkedToRemove)
            return;

        if (flightPhase == FlightPhase.Align)
        {
            // $07:D62B limits vertical speed after motion and stops on vertical contact.
            if (Velocity.Y < 0 && BlockedUp || Velocity.Y > 0 && Landed)
                Velocity = Vector.NULL_VECTOR;
            else if (Velocity.Y.Abs > 3)
                Velocity = (0, Velocity.Y < 0 ? -3 : 3);
            return;
        }

        if (flightPhase != FlightPhase.Charge || sweepSpeed <= 0)
            return;

        // $07:D382 moves first. Only a clear sweep caps the stored speed;
        // $07:D3BA negates the full incoming velocity on an ordinary wall.
        if (BlockedRight)
        {
            flightPhase = FlightPhase.Rebound;
            Velocity = (-sweepSpeed, 0);
            PlayNativeSound(0x22, "Beetron terrain impact");
        }
        else if (sweepSpeed > MaximumChargeSpeed)
            Velocity = (MaximumChargeSpeed, 0);
    }
}
