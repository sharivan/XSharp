using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;

// X1 $81:B49C (lightning) and $83:A8BD (slime). The bolt extends its
// contact box through animation flags. The slime has independent motion.
internal sealed class SlimerProjectile : Enemy, ICaptureActionPolicy, IX1EncounterCapture
{
    private enum State { Bolt, Rising, Falling, Bounce, Settle, Pool, Grabbing, Holding, Burst, Turn }
    private State state;
    private EntityReference<ThunderSlimer> owner;
    internal ThunderSlimer Shooter => owner?.Target;
    internal bool Goo => state != State.Bolt;
    bool ICaptureActionPolicy.AllowsPlayerActions => Goo;
    private bool OnFloor => state == State.Holding && (contact & 4) != 0;
    bool IX1EncounterCapture.OnFloor => OnFloor;
    Entity IX1EncounterCapture.SealingRoom => Goo && Shooter?.Control.Phase == SlimerPhase.SealRoom ? Shooter : null;
    bool IX1EncounterCapture.ForcesFall => state is State.Grabbing or State.Holding;
    [NamedSnapshotOnly] private bool entering;
    [NamedSnapshotOnly] private bool flat;
    [NamedSnapshotOnly] private byte airborne;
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
            shot.airborne = 1;
            shot.dx = (short)((index < 2 ? index - 2 : index - 1) * 256);
            shot.up = 0x2F5;
        }
        shot.SpriteSheetName = shot.Goo ? BaseEngine.SlimerGooSheet : BaseEngine.SlimerSheet;
        shot.SetAnimationNames("Original");
        shot.InitialAnimationName = "Original";
        shot.Spawn();
        return true;
    }

    public override byte? OriginalObjectPriority => 3;
    public override byte? OriginalObjectPalette => 5;

    protected override void OnCreate()
    {
        base.OnCreate();
        Layer = 1;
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
        if (Goo) return flat ? new(-9, 0, 18, 10) : new(-7, -7, 14, 14);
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
            // $81:B508 checks the previous visibility flag and includes the descriptor edges.
            bool wasVisible = Visible;
            mask = flags;
            Display();
            if (!dissipating && wasVisible && Engine.Player is { Alive: true } target && IntersectsInclusiveHitboxes(target))
                Hurt(target, 4);
            return;
        }

        if (Shooter is not { Alive: true, MarkedToRemove: false } || OutsideCamera())
        {
            Kill();
            return;
        }

        var previous = Origin;
        var player = Engine.Player;
        if ((state is State.Grabbing or State.Holding) &&
            (player is not { Alive: true, Dying: false, NoClip: false, GodMode: false } ||
             player.CaptureOwner != this || (player.Health.Floor() & 0x7F) == 0))
        {
            Burst();
            Display();
            return;
        }

        // $83:A934 runs a single action, then the body contact pass.
        // $83:86F1 clears the entry latch without running the new action.
        AdvanceGoo(player);
        if (MarkedToRemove) return;
        Velocity = new(FixedSingle.FromSubpixels(dx), FixedSingle.FromSubpixels(-up));
        if (state is not (State.Grabbing or State.Holding or State.Burst) &&
            player is { Alive: true } && IntersectsHitboxes(player) && player.TryCapture(this))
            Request(airborne != 0 ? State.Grabbing : State.Holding);
        Display();
        // $83:A971 rebuilds contacts after player placement. +$2F is
        // also used by the attachment choice on the following visit.
        var result = X1EnemyTerrain.Resolve(Origin, (ushort)previous.X.Floor(), (ushort)previous.Y.Floor(),
            up, 64, airborne, dx > 0, new(0, 0, 7, 7, 3), ThunderSlimer.Material);
        contact = result.Contact;
        airborne = result.Airborne;
        PlaceWithoutCollision(result.Origin);
    }

    private void Request(State next)
    {
        state = next;
        entering = true;
    }

    private void AdvanceGoo(Player player)
    {
        bool entry = entering;
        entering = false;
        switch (state)
        {
            case State.Rising:
                if (entry) { airborne++; Select(1); }
                if (up < 0) { Request(State.Falling); return; }
                Move();
                break;
            case State.Falling:
                if (entry) { airborne++; up = 0; }
                if ((contact & 4) != 0)
                {
                    airborne = 0;
                    Request(State.Bounce);
                    return;
                }
                Move();
                break;
            case State.Turn:
                if (entry) Select(3);
                if (LastCell) { Request(up < 0 ? State.Falling : State.Rising); return; }
                break;
            case State.Bounce:
                if (entry) { bounces++; Select(4); }
                if (LastCell)
                {
                    if (bounces < 2)
                    {
                        up = (short)(unchecked((ushort)-up) >> 1);
                        Request(State.Rising);
                    }
                    else Request(State.Settle);
                    return;
                }
                break;
            case State.Settle:
                if (entry) Select(5);
                if (LastCell) { Request(State.Pool); return; }
                break;
            case State.Pool:
                if (entry) { Select(6); timer = 90; flat = true; }
                if (--timer == 0) { Kill(); return; }
                break;
            case State.Grabbing:
                if (entry)
                {
                    // $83:AAB5 changes only the integer position words.
                    dx = up = 0;
                    PlaceWithoutCollision(ReplacePixels(Origin, player.Origin + (0, 8)));
                    Select(8);
                }
                else if ((contact & 4) != 0)
                {
                    airborne = 0;
                    Request(State.Holding);
                    return;
                }
                else Move();
                PlacePlayer(player);
                return;
            case State.Holding:
                if (entry)
                {
                    flat = true;
                    PlaceWithoutCollision(ReplacePixels(Origin, (player.Origin.X, Origin.Y)));
                    timer = 120;
                    Select(7);
                }
                // $83:AA94 branches on DEC reaching zero. The optional
                // subtraction tests the sign bit only, even on exact zero.
                timer = unchecked((byte)(timer - 1));
                if (timer == 0) { Burst(); return; }
                if ((player.Keys & ~player.LastKeys) != Keys.NONE)
                {
                    timer = unchecked((byte)(timer - 5));
                    if ((timer & 128) != 0) { Burst(); return; }
                }
                PlacePlayer(player);
                break;
            case State.Burst:
                if (LastCell) { Kill(); return; }
                break;
        }

        animation.Advance(0xAF0000, Engine.ReadSlimerAnimation);
        if ((state is State.Rising or State.Falling) && (contact & 3) != 0)
        {
            dx = (short)-dx;
            Request(State.Turn);
        }
    }

    private bool LastCell => (animation.Flags & 128) != 0;
    private static Vector ReplacePixels(Vector original, Vector source) =>
        source.RoundToFloor() + (original - original.RoundToFloor());

    private void PlacePlayer(Player player)
    {
        // $83:AB38 leaves the player's own subpixels intact.
        // $84:96CA then realigns X to the same floor. The goo's
        // bottom is +7 and X's is +16, one pixel below the raw anchor.
        if (!player.SetCapturedPose(this, ReplacePixels(player.Origin, Origin - (0, OnFloor ? 9 : 8)),
            hidden: false, allowWeapons: true))
            Burst();
    }

    private bool OutsideCamera()
    {
        var camera = Engine.Camera;
        return Origin.X < camera.Left - 64 || Origin.X >= camera.Right + 64 ||
            Origin.Y < camera.Top - 64 || Origin.Y >= camera.Bottom + 64;
    }

    private void Move()
    {
        up -= 64;
        PlaceWithoutCollision(Origin + new Vector(FixedSingle.FromSubpixels(dx), FixedSingle.FromSubpixels(-up)));
        // $83:AB4A caps the stored fall speed after this displacement.
        if (up < -768) up = -768;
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
