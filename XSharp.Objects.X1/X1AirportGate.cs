using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Sequence = XSharp.Engine.X1AirportPrograms.Sequence;

namespace XSharp.Objects.X1;

/// <summary>The left-facing, single-panel gate at $81:EC40. It gives
/// control back inside the hull. A different actor starts boarding.</summary>
public sealed class X1AirportGate : Sprite, IX1StageObject, IMovieActorState
{
    public override byte? OriginalObjectPriority => 3;
    private int elapsed, command;
    private Vector savedVelocity;
    public int Phase { get; private set; }
    object IMovieActorState.DescribeMovieActor() => new { Phase, elapsed, command, savedVelocity };

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheX1Airport(0x1B);
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        Layer = 1; // The moving panel sits above both high-priority doorway columns.
        MirrorAnimationFromDirection = false;
        SpriteSheetName = X1AirportPrograms.GateSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = false;
        Phase = elapsed = command = 0;
    }

    protected override Box GetHitbox() => new(-13, -12, 26, 24);
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.Player is not { } player) return;
        if (Phase <= 2 && !AirportMargins.Contains(Engine, Origin))
        {
            RetireForProximity();
            return;
        }
        switch (Phase)
        {
            case 0:
                Phase = 2;
                return;
            case 2:
                const BoxSide sides = BoxSide.INNER | BoxSide.BORDERS;
                if (Engine.Entities.OfType<IX1AirportBoarding>().Any(b => b.BoardingStarted))
                {
                    Respawnable = false;
                    Kill();
                    return;
                }
                if (!player.Alive || player.Dying || player.NoClip || player.InputLocked || player.TakingDamage ||
                    player.IsCaptured || player.MountedVehicle != null || player.CrossingBossDoor ||
                    player.Origin.X.Floor() < Origin.X.Floor() ||
                    !Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor(), sides, sides))
                    return;
                savedVelocity = player.Velocity;
                player.BeginEncounterHold(this);
                if (!player.IsEncounterHeldBy(this)) return;
                // $84:A1A6 explicitly preserves regular $48.
                foreach (var actor in Engine.Entities)
                    if (actor.Alive && actor is not IX1AirportBoarding && actor is (Enemy or Weapon or X1FallingPlatform))
                        actor.Kill();
                Phase = 4;
                Engine.AirportPrograms.SetGate(Engine, PixelOrigin, true);
                Visible = true;
                StepPanel(Sequence.Open);
                return;
            case 4:
                if (!StepPanel(Sequence.Open)) return;
                Engine.AirportPrograms.SetGate(Engine, PixelOrigin, true);
                Visible = false;
                Phase = 6;
                return;
            case 6:
                player.Direction = Direction.LEFT;
                player.Origin -= (FixedSingle.FromSubpixels(116), 0);
                if (Origin.X.Floor() - player.Origin.X.Floor() < 16) return;
                Phase = 8;
                Visible = true;
                command = elapsed = 0;
                StepPanel(Sequence.Close);
                Sound();
                return;
            case 8:
                if (!StepPanel(Sequence.Close)) return;
                Close(player);
                Respawnable = false;
                Kill();
                break;
        }
    }

    private bool StepPanel(Sequence sequence)
    {
        var frame = Engine.AirportPrograms.Frame(sequence, elapsed++);
        if ((frame.Command & 1) != 0 && frame.Command != command)
            Sound();
        command = frame.Command;
        SetCurrentAnimationByName("Original", frame.Pose);
        Animating = false;
        return (command & 128) != 0;
    }

    private void Sound() => Engine.PlayNativeSound(OriginalGame.X1, 0x40, "Airport gate", GetType().FullName);

    private void Close(Player player)
    {
        Engine.AirportPrograms.SetGate(Engine, PixelOrigin, false);
        player?.EndEncounterHold(this);
        if (player != null)
            player.Velocity = savedVelocity;
        Phase = 10;
    }

    protected override void OnDeath()
    {
        if (Phase is 4 or 6 or 8)
            Close(Engine.Player);
        base.OnDeath();
    }
}
