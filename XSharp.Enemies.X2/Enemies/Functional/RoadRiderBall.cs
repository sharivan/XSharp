using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>$04:D63E, projectile $1E. Two rebounds precede a 60-visit ground wait.</summary>
internal sealed class RoadRiderBall : Enemy, INativeProjectileContact
{
    private SnesObjectSlot slot;
    private int horizontal, upward, bounces, wait, animationTick;
    private bool floor, initialized, expire, requested = true;
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x1E;
    public override byte? OriginalObjectPalette => 6;
    public override int ControllerPriority => slot.Address == 0 ? 0 : -100 + (slot.Address - 0x1318) / 64;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => new(-4, -4, 8, 8);
    protected override void DoPhysics() { }
    protected override void DropItems() { }

    internal static void TryLaunch(RoadRiderPilot pilot, bool behind)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        IX2ProjectileSlotSource pool = X2EnemyFactories.EnsureDispatcher(Engine);
        if (!pool.HasFreeProjectileSlot || !Engine.Entities.TryCreate<RoadRiderBall>(out var reference)) return;
        var shot = reference.Target;
        if (!pool.ReserveProjectile(shot, out shot.slot))
            throw new InvalidOperationException("The checked Road Rider projectile slot became unavailable.");
        shot.Origin = shot.slot.ApplyFractions(pilot.Origin);
        shot.horizontal = (behind ? -256 : 1536) * pilot.Direction.GetHorizontalSignal();
        shot.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = MirrorAnimationFromDirection = false;
        if (Engine.GetSpriteSheetByName(RoadRiderPilot.Sheet)?.GetFrameSequence("Original") == null) return;
        SpriteSheetName = RoadRiderPilot.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Animating = Visible = KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Health = 4;
        ContactDamage = 3;
    }

    protected override void OnContactDamage(Player player)
    {
        var hp = player.Health;
        base.OnContactDamage(player);
        if (player.Health < hp) Break();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites) return;
        if (expire)
        {
            Break();
            return;
        }
        if (!requested)
        {
            Kill();
            return;
        }
        if (!initialized)
        {
            initialized = true;
            upward = 1536;
            bounces = 3;
        }

        var before = Origin.RoundToFloor();
        if (wait > 0)
        {
            if (--wait == 0 || !floor) expire = true;
        }
        else if (floor && --bounces == 0)
        {
            wait = 60;
        }
        else
        {
            if (floor) upward = unchecked((ushort)-upward) >> 1;
            upward -= 64;
            Velocity = (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
            Origin += Velocity;
        }

        ResolveTerrain(before);
        animationTick = (animationTick + 1) % 22;
        if (CurrentAnimation != null)
        {
            SetCurrentAnimationByName("Original", animationTick < 11 ? 13 : 14);
            Animating = false;
        }
        requested = X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        Visible = requested && CurrentAnimation != null;
    }

    private void ResolveTerrain(Vector before)
    {
        // The $06:E127 probes use four-pixel radii with a three-pixel
        // side inset. CD5E corrects integers and retains subpixel speed.
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        var fraction = Origin - Origin.RoundToFloor();
        if (x != before.X.Floor())
        {
            int edge = x > before.X.Floor() ? 4 : -4;
            int px = x + edge;
            if (Material(px, y) >= 51 || Material(px, y + 1) >= 51 || Material(px, y - 1) >= 51)
                x += edge < 0 ? 16 - (px & 15) : -(px & 15) - 1;
        }

        floor = false;
        if (y < before.Y.Floor() || y == before.Y.Floor() && upward > 0)
        {
            int py = y - 4;
            if (Material(x, py) >= 51 || Material(x - 4, py) >= 51 || Material(x + 4, py) >= 51)
                y += 16 - (py & 15);
        }
        else
        {
            int py = y + 4;
            ReadOnlySpan<int> offsets = [0, -4, 4];
            foreach (int dx in offsets)
            {
                int value = Material(x + dx, py);
                int height = 0;
                if (value is >= 1 and <= 12)
                {
                    if (dx != 0 || !SnesSlopeSurface.TryGetHeight((CollisionData)value, x & 15, out height) ||
                        (py & 15) < height) continue;
                }
                else if (value != (int)CollisionData.TOP_LADDER && value < 51) continue;
                y = (py & ~15) + height - 5;
                floor = true;
                break;
            }
        }
        Origin = new Vector(x, y) + fraction;
    }

    private static int Material(int x, int y) =>
        (int)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0) & 63;
}
