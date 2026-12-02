using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Standalone flight and terrain-impact controller for Beetron.
/// The original stage encounter's linked actors and scripted phase changes are separate.</summary>
public sealed class Beetron : ContentEnemy
{
    private enum FlightPhase
    {
        Align, Windup, Charge, Recover
    }

    private const int WindupUpdates = 12;
    private const int ChargeUpdates = 120;
    private const int RecoveryUpdates = 32;
    private static readonly FixedSingle ChargeAcceleration = FixedSingle.FromSubpixels(0x18);
    private static readonly FixedSingle MaximumChargeSpeed = 4;
    private static readonly FixedSingle AlignmentSpeed = 1.5;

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
        CheckCollisionWithWorld = true;
        // Terrain triggers the crash. Player/other actors use the ordinary contact damage path.
        CheckCollisionWithSolidSprites = false;
    }

    protected override void UpdateController()
    {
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
                    BeginRecovery(impact: false);
                else
                    Velocity = (FixedSingle.Min(Velocity.X + ChargeAcceleration, MaximumChargeSpeed), 0);
                break;
            case FlightPhase.Recover:
                if (--phaseUpdatesRemaining == 0)
                {
                    flightPhase = FlightPhase.Align;
                    Velocity = Vector.NULL_VECTOR;
                }
                else
                    Velocity = (FixedSingle.Min(Velocity.X + ChargeAcceleration, 0), 0);
                break;
        }

        string animation = flightPhase is FlightPhase.Windup or FlightPhase.Charge ? "Attack"
            : Velocity == Vector.NULL_VECTOR ? "Idle" : "Move";
        if (CurrentAnimationName != animation)
            CurrentAnimationName = animation;
    }

    private void AlignWithPlayer()
    {
        Velocity = Vector.NULL_VECTOR;
        if (Engine.Player is not { Alive: true, Dying: false } player)
            return;
        Vector offset = player.Origin - Origin;
        if (offset.X < 0 || offset.X > SimulationProfile.Range || offset.Y.Abs > SimulationProfile.Range)
            return;

        if (offset.Y.Abs >= 8)
        {
            Velocity = (0, offset.Y > 0 ? AlignmentSpeed : -AlignmentSpeed);
            return;
        }

        flightPhase = FlightPhase.Windup;
        phaseUpdatesRemaining = WindupUpdates;
    }

    protected override void DoPhysics()
    {
        bool charging = flightPhase == FlightPhase.Charge && Velocity.X > 0;
        base.DoPhysics();
        if (charging && !MarkedToRemove && BlockedRight)
            BeginRecovery(impact: true);
    }

    private void BeginRecovery(bool impact)
    {
        flightPhase = FlightPhase.Recover;
        phaseUpdatesRemaining = RecoveryUpdates;
        Velocity = impact ? (-(FixedSingle) 2, 0) : Vector.NULL_VECTOR;
        // $07:D3A4 is reached on the charge collision branch, after the terrain sweep.
        if (impact)
            PlayNativeSound(0x22, "Beetron terrain impact");
    }
}
