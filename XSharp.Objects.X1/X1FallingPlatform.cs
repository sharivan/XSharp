using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Sequence = XSharp.Engine.X1AirportPrograms.Sequence;

namespace XSharp.Objects.X1;

/// <summary>Stage-object $10. A contact sets the rider latch after the current
/// state, so even the first landing can only arm the following visit.</summary>
public sealed class X1FallingPlatform : Sprite, IX1StageObject, IPlayerSolidContactSource, IMovieActorState
{
    private Direction contact;
    private bool crossed;
    private int elapsed;
    private int previousPlayerX;
    public int Phase { get; private set; }
    public int Delay { get; private set; }
    public PlayerSolidContact GetPlayerSolidContact(Player player) => player == Engine.Player ? new(contact) : default;
    object IMovieActorState.DescribeMovieActor() => new { Phase, Delay, contact, crossed, elapsed, previousPlayerX };

    [Precache]
    internal static void Precache() => Engine.PrecacheX1Airport(0x5C);

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        SpriteSheetName = X1AirportPrograms.LiftSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = crossed = false;
        Phase = Delay = elapsed = 0;
        contact = Direction.NONE;
        Velocity = Vector.NULL_VECTOR;
        previousPlayerX = Engine.Player?.Origin.X.Floor() ?? 0;
    }

    protected override Box GetHitbox() => new(-24, -10, 48, 10);
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.Player is not { } player) return;
        var prior = PixelOrigin;
        int playerX = player.Origin.X.Floor();
        switch (Phase)
        {
            case 0:
                if (playerX >= Origin.X.Floor())
                {
                    RetireForProximity();
                    return;
                }
                Phase = 2;
                break;
            case 2:
                if (contact == Direction.DOWN || crossed)
                {
                    Phase = 4;
                    Delay = 16;
                    elapsed = 0;
                }
                break;
            case 4:
                if (Delay != 0)
                    Delay--;
                else
                {
                    Velocity += (0, FixedSingle.FromSubpixels(64));
                    Origin += Velocity;
                }
                break;
        }

        if (contact == Direction.DOWN && player.Velocity.Y >= 0 && !player.NoClip)
            player.Origin += PixelOrigin - prior;
        contact = Resolve(player);
        if (!AirportMargins.Contains(Engine, Origin))
        {
            RetireForProximity();
            return;
        }
        // The small-object pass at $83:FCD3 follows this support pass.
        // Its crossing is observable here only on the next visit.
        if (previousPlayerX <= 0x1650 && playerX > 0x1650)
            crossed = true;
        previousPlayerX = playerX;
        var sequence = Phase == 2 ? Sequence.Ascend : Sequence.Descend;
        SetCurrentAnimationByName("Original", Engine.AirportPrograms.Frame(sequence, elapsed++).Pose);
        Visible = true;
        Animating = false;
    }

    // $84:AB77 compares integer penetrations, chooses vertical on a tie
    // and caps corrections to eight pixels. Only the top sets +$2C.
    private Direction Resolve(Player player)
    {
        if (!player.Alive || player.Dying || player.NoClip || player.IsCaptured) return Direction.NONE;
        var solid = Hitbox.RoundOriginToFloor();
        var box = player.Hitbox.RoundOriginToFloor();
        bool left = box.Center.X < solid.Center.X, above = box.Center.Y < solid.Center.Y;
        int dx = (left ? box.Right - solid.Left : solid.Right - box.Left).Floor();
        int dy = (above ? box.Bottom - solid.Top : solid.Bottom - box.Top).Floor();
        if (dx < 0 || dy < 0) return Direction.NONE;
        if (dx < dy)
        {
            player.Origin += ((left ? -1 : 1) * System.Math.Min(8, dx), 0);
            return left ? Direction.RIGHT : Direction.LEFT;
        }
        if (!above) return Direction.UP;
        player.Origin -= (0, System.Math.Min(8, dy));
        return Direction.DOWN;
    }
}
