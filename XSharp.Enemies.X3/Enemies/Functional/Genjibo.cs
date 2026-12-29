using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Stage 01, $05:B9CA and $3C:BECE share the same player wait and door bit.</summary>
public abstract class ProjectionActor : Enemy, IX3RoomDoorLock, IPlayerControlSource
{
    private EntityReference<Player> waitingPlayer;
    private X3PlayerWaitControl wait;
    private bool ownsRoom;

    bool IX3RoomDoorLock.BlocksRoomDoor => ownsRoom;
    public bool ControlsPlayer(Player player) => wait?.Active == true && waitingPlayer?.Target == player &&
        player is { Alive: true, Dying: false, IsCaptured: false, CrossingBossDoor: false };
    public PlayerControlFrame AdvancePlayerControl(Player player) => wait.AdvancePlayer(player);

    protected void BeginProjection()
    {
        ownsRoom = true;
        if (Engine.Player is { } player && player.TryLockSceneInput(this))
        {
            waitingPlayer = Engine.Entities.GetReferenceTo(player);
            wait = new();
        }
    }

    protected void ContinueProjection(Genjibo projector)
    {
        ownsRoom = projector.ownsRoom;
        projector.ownsRoom = false;
        if (projector.waitingPlayer?.Target is { } player)
        {
            player.ReleaseSceneInput(projector);
            if (player.TryLockSceneInput(this))
            {
                waitingPlayer = projector.waitingPlayer;
                wait = projector.wait;
            }
        }
        projector.waitingPlayer = null;
        projector.wait = null;
    }

    protected void ReleasePlayer()
    {
        waitingPlayer?.Target?.ReleaseSceneInput(this);
        wait?.RequestRelease();
    }

    protected void ReleaseRoom()
    {
        ownsRoom = false;
        waitingPlayer?.Target?.ReleaseSceneInput(this);
        wait?.Cancel();
        waitingPlayer = null;
        wait = null;
    }

    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        HitResponse = HitResponse.IGNORE;
        Velocity = Vector.NULL_VECTOR;
    }

    protected override void OnDeath()
    {
        ReleaseRoom();
        base.OnDeath();
    }

    protected override void OnExplode() { }
    protected override void DropItems() { }
}

/// <summary>Event $2C. Only the projector has a map placement.</summary>
public sealed class Genjibo : ProjectionActor
{
    private enum Step { Door, Delay, Descend, Brake, Align, Project, Accelerate, Ascend, Retire }
    private Step step;
    private int timer, poseTick, top;
    internal int Pose { get; private set; }

    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 6;
    protected override byte? OriginalObjectQueue => 4;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = nameof(Genjibo);
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheObjectGroup(typeof(Genjibo).Assembly, nameof(Genjibo), "Objects/X3/Genjibo.bin", maxHeight: 72);
        Engine.PrecacheEntityAssets<Shurikein>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        step = Step.Door;
        Pose = poseTick = 0;
        ContactDamage = 0;
        Invincible = true;
    }

    protected override void OnThink()
    {
        base.OnThink();
        // $05:B9D5..BAE5. The new script is advanced on the same
        // update except for the initial setup, which exits directly.
        switch (step)
        {
            case Step.Door:
                if (Engine.ObjectTile != 4 || Engine.Player is { CrossingBossDoor: true }) return;
                BeginProjection();
                Respawnable = false;
                var camera = Engine.Camera.LeftTop.RoundToFloor();
                top = camera.Y.Floor();
                Origin = camera + (160, -32);
                Velocity = (0, 2);
                timer = 60;
                step = Step.Delay;
                return;
            case Step.Delay:
                if (--timer == 0) step = Step.Descend;
                break;
            case Step.Descend:
                Origin += Velocity;
                if (Origin.Y.Floor() > top + 108) Change(Step.Brake);
                break;
            case Step.Brake:
                Origin += Velocity;
                Velocity -= (0, FixedSingle.FromSubpixels(32));
                if (Velocity.Y == 0)
                {
                    timer = 60;
                    Change(Step.Align);
                }
                break;
            case Step.Align:
                if (timer > 0) timer--;
                else if (Pose == 8)
                {
                    timer = 120;
                    Change(Step.Project);
                }
                break;
            case Step.Project:
                if (timer == 0) Change(Step.Accelerate);
                else if (--timer == 90 && CameraEventSpawner.TryCreateX3Enemy<Shurikein>(Origin + (0, 32), out var child))
                {
                    child.Projector = Engine.Entities.GetReferenceTo(this);
                    child.Spawn();
                }
                break;
            case Step.Accelerate:
                Origin += Velocity;
                Velocity -= (0, FixedSingle.FromSubpixels(32));
                if (Velocity.Y == -2) Change(Step.Ascend);
                break;
            case Step.Ascend:
                Origin += Velocity;
                if (!Visible) step = Step.Retire;
                break;
            case Step.Retire:
                Kill();
                return;
        }

        // $3F:9FDC. The last image of the aligning script carries marker $80.
        poseTick = (poseTick + 1) & 3;
        Pose = step switch
        {
            Step.Brake => poseTick & 2,
            Step.Align or Step.Accelerate => 5 + poseTick,
            Step.Project => poseTick switch { 1 => 9, 3 => 10, _ => 5 + poseTick },
            Step.Ascend or Step.Retire when poseTick == 3 => 4,
            _ => poseTick
        };
        SetCurrentAnimationByName("Original", Pose);
        Animating = false;
        Visible = Origin.Y.Floor() >= top - 32;
    }

    private void Change(Step next)
    {
        step = next;
        poseTick = 0;
    }
}
