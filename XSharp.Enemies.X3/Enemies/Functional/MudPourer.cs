using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $07:F989. The ceiling mass drops as a body and spreads across the floor.</summary>
public sealed class MudPourer : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MudPourer),
        new(EnemyMotion.Drop, EnemyAttack.None, Health: 16, Damage: 0), nativeAnimation: true)
    {
        // $06:C6E3 selects the lifetime of the small warning effects only.
        PlacementParameters = (placement, origin) => new
        {
            Origin = origin,
            DripLifetime = placement switch { 3 => 28, 4 => 56, 5 => 48, 6 => 44, _ => 36 }
        }
    };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    protected override bool AutomaticallyRetireOffscreen => false;
    public int DripLifetime { get; set; } = 36;

    private enum Phase { Arm, Drip, Grow, Fall, Spread, Recover, Restart, Retire }
    // $07:F9A1 starts in queue 4. $07:FA58 moves the body to queue 2 until reinitialization.
    protected override byte? OriginalObjectQueue => phase is Phase.Arm or Phase.Drip or Phase.Grow ? (byte)4 : (byte)2;
    public override byte? OriginalObjectPriority => 2;

    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<MudPourerEffect> puddle;
    private Phase phase;
    private int age, remaining, delay, animationTicks;
    private Vector source;
    internal bool HasSpread => phase == Phase.Spread;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<MudPourerEffect>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        SpawnFacedToPlayer = false;
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Visible = true;
        HitResponse = HitResponse.IGNORE;
        age = 0;
        source = Origin;
        ResetPour();
    }

    private void ResetPour()
    {
        phase = Phase.Arm;
        puddle = null;
        Velocity = Vector.NULL_VECTOR;
        Direction = Direction.LEFT;
        Pose(0);
    }

    private void Pose(int image)
    {
        SetCurrentAnimationByName("Original", image);
        Animating = false;
    }

    protected override void UpdateController()
    {
        age++;
        // $02:D636 sets the draw flag. The next dispatcher pass retires a culled body.
        if (phase == Phase.Retire)
        {
            RetireForProximity();
            return;
        }
        if (phase == Phase.Restart)
        {
            ResetPour();
            return;
        }
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (!Visible && KillOnOffscreen)
        {
            phase = Phase.Retire;
            return;
        }

        switch (phase)
        {
            case Phase.Arm:
                phase = Phase.Drip;
                remaining = 6;
                delay = 0;
                break;

            case Phase.Drip:
                // Both native decrements branch on negative, including the final empty interval.
                if (--delay >= 0) break;
                if (--remaining < 0)
                {
                    phase = Phase.Grow;
                    animationTicks = 0;
                    Pose(0);
                    break;
                }
                delay = 10;
                bool left = (remaining & 1) != 0;
                int offset = left ? -8 : 8;
                MudPourerEffect.Emit(this, Origin + (offset, offset - 32),
                    left ? MudPourerEffect.Kind.LeftDrip : MudPourerEffect.Kind.RightDrip);
                break;

            case Phase.Grow:
                // $3F:A59B has two updates per assembly. Entry into the flagged last
                // assembly immediately switches to the two-image falling loop.
                if (++animationTicks == 26)
                {
                    phase = Phase.Fall;
                    animationTicks = 0;
                    Pose(12);
                }
                else
                    Pose(animationTicks / 2);
                break;

            case Phase.Fall:
                Pose(12 + ((++animationTicks / 2) & 1));
                Descend();
                break;

            case Phase.Spread:
                if (++animationTicks == 42)
                {
                    phase = Phase.Recover;
                    delay = 96;
                    // $07:FAB3 and $07:FAB7 restore only the integer words.
                    Origin += source.RoundToFloor() - Origin.RoundToFloor();
                    Pose(0);
                }
                else
                    Pose(14 + animationTicks / 2);
                // $07:FABB still runs the floor-contact and fragment helpers on the reset tick.
                if (TouchesPlayer())
                {
                    var player = Engine.Player;
                    player.Origin += (0, Origin.Y.Floor() + 20 - player.Origin.Y.Floor());
                }
                if (--remaining < 0)
                {
                    remaining = 16;
                    MudPourerEffect.Emit(this, Origin + (0, 32), MudPourerEffect.Kind.LeftSplash);
                    MudPourerEffect.Emit(this, Origin + (0, 32), MudPourerEffect.Kind.RightSplash);
                }
                break;

            case Phase.Recover:
                if (--delay == 0)
                    phase = Phase.Restart;
                break;
        }
    }

    private bool TouchesPlayer() =>
        Visible && Engine.Player is { Alive: true, Dying: false, MarkedToRemove: false, IsDamageImmune: false,
            MountedVehicle: null } player && X3BusterControl.Intersects(Hitbox, player.Hitbox);

    private void Descend()
    {
        var previousY = Origin.Y.Floor();
        Velocity = (0, 4);
        // $04:C17B uses the second contact record, including its +1 X center
        // and +34 bottom. A floor may already be in range before physical overlap.
        var box = GetCollisionBox();
        var center = Origin + box.Center;
        var hit = X3ProjectileTerrain.Probe(Engine.World.ForegroundLayout, center, center + Velocity, box - box.Center, 0);
        if (hit.NeedsCollider)
        {
            CheckCollisionWithWorld = true;
            base.DoPhysics();
        }
        else
            Origin = hit.Position - box.Center;
        bool landed = hit.NeedsCollider ? Landed : (hit.Flags & 4) != 0;
        CheckCollisionWithWorld = false;
        if (landed)
        {
            puddle = MudPourerEffect.Emit(this, Origin, MudPourerEffect.Kind.Puddle);
            phase = Phase.Spread;
            animationTicks = 0;
            remaining = 6;
            Pose(14);
            Velocity = Vector.NULL_VECTOR;
        }
        // $07:FB6E uses the resolved Y delta and, on impact, the new short contact box.
        if (TouchesPlayer())
        {
            var player = Engine.Player;
            // $09:DD and $09:E0 are integer writes. Keep both player subpixels.
            player.Origin += (Origin.X.Floor() - player.Origin.X.Floor(), Origin.Y.Floor() - previousY);
        }
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        // Queue 0 wins OBJ selection before BG1 hides the opaque 32x16
        // puddle. It covers the bottom of the spreading body from +32 on.
        if (HasSpread && puddle?.Target is { Alive: true, MarkedToRemove: false, Visible: true,
            InvisibleOnNextFrame: false } cover && cover.PixelOrigin == PixelOrigin)
        {
            var frame = animation.CurrentFrameBoundingBox;
            var exposed = 32 - frame.Mins.Y;
            if (exposed <= 0) return;
            if (exposed < frame.Height)
            {
                animation.RenderRegion(target, new Box(0, 0, frame.Width, exposed));
                return;
            }
        }
        base.RenderAnimation(target, animation);
    }

    protected override Box GetHitbox() => phase is Phase.Spread or Phase.Recover or Phase.Restart
        ? new Box(-18, 16, 36, 20)
        : new Box(-12, -34, 26, 68);

    protected override Box GetCollisionBox() => new(-12, -34, 26, 68);
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
}
