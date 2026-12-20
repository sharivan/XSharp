using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

/// <summary>X1 projectile $1B and small effect $34 have separate slots and dispatch order.</summary>
public sealed class KuwangerShot : Enemy
{
    private EntityReference<Kuwanger>? owner;
    private KuwangerChildren clock = new();

    public Kuwanger? Owner => owner?.Target;
    public bool Horn { get; private set; }
    public bool Trail => !Horn;
    public override OriginalGame SoundGame => OriginalGame.X1;
    public override bool OwnsWeaponCollisionPass => true;
    // $80:D21A. The projectile sweep precedes the regular enemy sweep.
    // The trailing image runs in the later small-effect pass, even at birth.
    public override int ControllerPriority => Horn ? -1 : 1;
    public override bool InitializeInCurrentUpdate => Trail;

    [Precache]
    internal static void Precache() { } // Uses Kuwanger's precached atlas.

    private static SnesObjectPoolController HornPool =>
        SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8);

    internal static bool HornSlotFree => Engine.Entities.Count < Consts.MAX_ENTITIES && HornPool.Pool.HasFree;

    internal static void Handle(Kuwanger boss, KuwangerEvent events)
    {
        if ((events & KuwangerEvent.SpawnHorn) != 0 && !Launch(boss, true))
            boss.Control.CancelHornLaunch();
        if ((events & KuwangerEvent.RequestTrail) != 0)
            Launch(boss, false);
    }

    private static bool Launch(Kuwanger boss, bool horn)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return false;
        var pool = horn ? HornPool : SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<KuwangerShot>(out var reference)) return false;
        var actor = reference.Target;
        actor.owner = Engine.Entities.GetReferenceTo(boss);
        actor.Horn = horn;
        if (!pool.TryReserveUntilDeath(actor, out var slot))
            throw new InvalidOperationException("Kuwanger child slot disappeared during allocation.");

        var body = boss.Control;
        if (horn)
        {
            body.RetainHornFractions(slot.FractionX, slot.FractionY);
            actor.Origin = Kuwanger.FromQ8(body.HornX, body.HornY);
        }
        else
            actor.Origin = slot.ApplyFractions(boss.Origin);
        actor.Spawn();
        return true;
    }

    internal static void Clear(Kuwanger boss)
    {
        foreach (var actor in Engine.Entities.OfType<KuwangerShot>().ToArray())
            if (actor.Owner == boss && !actor.MarkedToRemove)
                actor.Kill();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = KuwangerAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override int GetSpawnPriority(IReadOnlyList<Sprite> sprites)
    {
        if (Trail && Owner is { } body)
            for (int i = 0; i < sprites.Count; i++)
                if (sprites[i] == body) return i;
        return base.GetSpawnPriority(sprites);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        Visible = Animating = false;
        ContactDamage = Horn ? 2 : 0;
        InitializeHealth(2);
        if (Trail && Owner is { } boss)
        {
            Direction = boss.Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
            PaletteName = KuwangerAtlas.TrailPalette;
            AdvanceTrail(boss);
        }
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => Horn ? KuwangerContact.HornHitbox : Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner is not { Alive: true, MarkedToRemove: false } boss || Engine.Player is not { } player)
        {
            Kill();
            return;
        }
        if (Trail)
        {
            AdvanceTrail(boss);
            return;
        }

        var body = boss.Control;
        bool flying = clock.AdvanceHorn(body, player.Origin.X.Floor(), player.Origin.Y.Floor());
        if (clock.Sound) boss.PlayCue(0x51);
        PlaceWithoutCollision(Kuwanger.FromQ8(body.HornX, body.HornY));
        Velocity = Kuwanger.FromQ8(body.HornHorizontal, -body.HornUpward);
        Visible = flying;
        if (!flying)
        {
            Kill();
            return;
        }

        SetCurrentAnimationByName("Body", KuwangerAnimation.Pose(0x16, clock.Age));
        Animating = false;
        var victim = player.MountedVehicle ?? player;
        if (player.Alive && !player.Dying && !player.NoClip && X2BusterControl.Intersects(Hitbox, victim.Hitbox))
            Hurt(victim, ContactDamage);
    }

    private void AdvanceTrail(Kuwanger boss)
    {
        var body = boss.Control;
        if (!clock.AdvanceTrail(Direction == Direction.RIGHT, body.Phase == KuwangerPhase.Dash))
        {
            Visible = false;
            Kill();
            return;
        }
        if (!clock.Visible) return;
        PlaceWithoutCollision(Origin + new Vector(body.X + clock.OffsetX - Origin.X.Floor(), 0));
        SetCurrentAnimationByName("Body", KuwangerAnimation.Pose(body.Animation, body.AnimationAge));
        Visible = true;
        Animating = false;
    }
}
