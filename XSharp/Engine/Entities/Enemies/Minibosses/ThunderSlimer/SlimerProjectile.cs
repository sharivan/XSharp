using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;

// X1 $81:B49C (lightning) and $83:A8BD (slime). The bolt extends its
// contact box through animation flags. The slime has independent motion.
internal sealed class SlimerProjectile : Enemy
{
    private enum State { Bolt, Rising, Falling, Bounce, Settle, Pool, Grabbing, Holding, Burst }
    private State state;
    private EntityReference<ThunderSlimer> owner;
    internal ThunderSlimer Shooter => owner?.Target;
    internal bool Goo => state != State.Bolt;
    private bool outage, dissipating;
    private int timer, bounces, mask;
    private short dx, up;
    private byte contact;
    private NativeSpriteAnimation animation = new();
    protected override bool UseX1StandardBusterDamage => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool InitializeInCurrentUpdate => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X1;

    [Precache]
    new internal static void Precache() => Engine.PrecacheSlimer();

    internal static bool Emit(ThunderSlimer parent, int index, bool outage)
    {
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8) : null;
        if (pool is { Pool.HasFree: false } || !Engine.Entities.TryCreate<SlimerProjectile>(out var reference))
            return false;
        var shot = reference.Target;
        shot.owner = parent;
        shot.outage = outage;
        int offset = index switch { 0 => -20, 1 => -29, 2 => 29, 3 => 20, _ => 0 };
        shot.Origin = parent.Origin.RoundToFloor() + (offset, index < 0 ? 35 : index is 1 or 2 ? -23 : -20);
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(shot, out var slot))
                throw new System.InvalidOperationException("Lost Thunder Slimer shot slot.");
            shot.Origin = slot.ApplyFractions(shot.Origin);
        }
        if (index >= 0)
        {
            shot.state = State.Rising;
            shot.dx = (short)((index < 2 ? index - 2 : index - 1) * 256);
            shot.up = 0x2F5;
        }
        shot.SpriteSheetName = shot.Goo ? BaseEngine.SlimerGooSheet : BaseEngine.SlimerSheet;
        shot.SetAnimationNames("Original");
        shot.InitialAnimationName = "Original";
        shot.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = MirrorAnimationFromDirection = false;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        Health = 4;
        ContactDamage = 0;
        HitResponse = Goo ? HitResponse.ACCEPT : HitResponse.IGNORE;
        Select(Goo ? 1 : outage ? 5 : 2);
        if (!Goo) ThunderSlimer.Sound(0x44);
        Display();
    }

    private void Select(int selector) => animation.Set(Goo ? BaseEngine.GooAnimations : BaseEngine.SlimerAnimations,
        selector, Engine.ReadSlimerAnimation);

    protected override Box GetHitbox()
    {
        if (Goo) return new(-7, -7, 14, 14);
        return BoltBox(mask);
    }

    internal static Box BoltBox(int flags)
    {
        System.ReadOnlySpan<byte> y = [11,22,31,39,54,60,70,82,86];
        System.ReadOnlySpan<byte> h = [13,23,31,39,43,38,28,16,11];
        int row = (flags & 63) / 4;
        return new(-4, y[row] - h[row], 8, h[row] * 2);
    }

    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (state == State.Bolt)
        {
            animation.Advance(0xAF0000, Engine.ReadSlimerAnimation);
            int flags = animation.Flags;
            if ((flags & 128) != 0) { Kill(); return; }
            if ((flags & 64) != 0)
            {
                dissipating = true;
                if (outage) PlaceWithoutCollision(Origin - (0, 68));
            }
            mask = flags;
            Display();
            if (!dissipating && Engine.Player is { Alive: true } target && IntersectsHitboxes(target))
                Hurt(target, 4);
            return;
        }

        if (Shooter is not { Alive: true, MarkedToRemove: false } || OutsideCamera())
        {
            Kill();
            return;
        }
        var player = Engine.Player;
        bool last = (animation.Flags & 128) != 0;
        switch (state)
        {
            case State.Rising:
            case State.Falling:
            case State.Grabbing:
                if (state == State.Rising && up < 0) { state = State.Falling; up = 0; }
                if (state != State.Rising && (contact & 4) != 0)
                {
                    if (state == State.Grabbing) { Hold(); break; }
                    Select(4);
                    state = State.Bounce;
                    bounces++;
                }
                else
                {
                    Move();
                    if ((contact & 3) != 0) { dx = (short)-dx; Select(3); }
                }
                break;
            case State.Bounce:
                if (last)
                {
                    if (bounces < 2) { up = (short)(-up / 2); state = State.Rising; Select(1); }
                    else { state = State.Settle; Select(5); }
                }
                break;
            case State.Settle:
                if (last) { state = State.Pool; Select(6); timer = 90; }
                break;
            case State.Pool:
                if (--timer == 0) { Kill(); return; }
                break;
            case State.Holding:
                timer -= player != null && (player.Keys & ~player.LastKeys) != 0 ? 6 : 1;
                if (timer <= 0) Burst();
                break;
            case State.Burst:
                if (last) { Kill(); return; }
                break;
        }
        if (state is State.Grabbing or State.Holding)
        {
            if (player == null || player.GodMode || player.NoClip ||
                !player.SetCapturedPose(this, Origin - (0, 8), false, true)) Burst();
        }
        else if (state != State.Burst && player is { Alive: true } && IntersectsHitboxes(player) && player.TryCapture(this))
        {
            if (state is State.Rising or State.Falling)
            {
                state = State.Grabbing;
                PlaceWithoutCollision(player.Origin + (0, 8));
                dx = up = 0;
                Select(8);
            }
            else Hold();
        }
        animation.Advance(0xAF0000, Engine.ReadSlimerAnimation);
        Display();
    }

    private bool OutsideCamera()
    {
        var camera = Engine.Camera;
        return Origin.X < camera.Left - 64 || Origin.X >= camera.Right + 64 ||
            Origin.Y < camera.Top - 64 || Origin.Y >= camera.Bottom + 64;
    }

    private void Move()
    {
        up = (short)System.Math.Max(-768, up - 64);
        Velocity = new(FixedSingle.FromRawValue(dx << 8), FixedSingle.FromRawValue(-up << 8));
        var result = X1EnemyTerrain.Resolve(Origin + Velocity, (ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
            up, 64, 0, dx > 0, new(0, 0, 7, 7, 3), ThunderSlimer.Material);
        contact = result.Contact;
        PlaceWithoutCollision(result.Origin);
    }

    private void Hold()
    {
        state = State.Holding;
        timer = 120;
        Select(7);
        PlaceWithoutCollision((Engine.Player.Origin.X, Origin.Y));
    }

    private void Burst()
    {
        Engine.Player?.ReleaseCapture(this, Vector.NULL_VECTOR);
        state = State.Burst;
        HitResponse = HitResponse.IGNORE;
        Select(9);
    }

    private void Display()
    {
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
        UpdatePartition();
    }

    protected override void OnDeath()
    {
        Engine.Player?.ReleaseCapture(this, Vector.NULL_VECTOR);
        base.OnDeath();
    }

    protected override void DropItems() { }
}
