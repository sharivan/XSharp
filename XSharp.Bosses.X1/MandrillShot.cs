using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Contact = XSharp.Bosses.X1.MandrillContact;
using Phase = XSharp.Bosses.X1.SparkMandrillSparkState;

namespace XSharp.Bosses.X1;

// Enemy shot $28 and small effect $06 share assembly $91, but have different pools and dispatch passes.
public sealed class MandrillShot : Enemy
{
    private EntityReference<Mandrill> owner;
    private NativeSpriteAnimation animation = new();
    internal SparkMandrillSparkControl Spark { get; private set; } = new();
    internal bool Ice { get; private set; }
    private int fragment;
    // $28 sets +$11 to $2D but leaves the queue at +$12 intact.
    // Within one queue the lower projectile slot wins opaque overlaps.
    [XSharp.Serialization.NamedSnapshotOnly] private byte sparkQueue;
    [XSharp.Serialization.NamedSnapshotOnly] private ushort sparkSlot;
    protected override byte? OriginalObjectQueue => Ice ? base.OriginalObjectQueue : sparkQueue;
    protected override int? ObjectSubmissionIndex => !Ice && sparkSlot != 0 ? sparkSlot : base.ObjectSubmissionIndex;
    public override int ControllerPriority => Ice ? 1 : -1;
    public override bool InitializeInCurrentUpdate => Ice;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X1;

    [Precache]
    internal static void Precache() { }

    private static SnesObjectPoolController Pool(bool ice) => ice
        ? SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31)
        : SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8);

    internal static byte Available(bool ice) => (byte)System.Math.Min(ice ? 16 : 2, Pool(ice).Pool.FreeCount);

    private static MandrillShot Allocate(Mandrill boss, bool ice, Vector position)
    {
        var pool = Pool(ice);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<MandrillShot>(out var reference)) return null;
        var actor = reference.Target;
        actor.owner = Engine.Entities.GetReferenceTo(boss);
        actor.Ice = ice;
        if (!pool.TryReserveUntilDeath(actor, out var slot))
            throw new InvalidOperationException("Mandrill shot lost its slot.");
        if (!ice)
        {
            actor.sparkSlot = slot.Address;
            actor.sparkQueue = pool.Pool.UsesNativeSlots ? pool.Pool.ReadRetainedByte(actor.Index, 0x12) : (byte)0;
        }
        actor.Origin = slot.ApplyFractions(position);
        return actor;
    }

    internal static void Discharge(Mandrill boss, SparkMandrillStep step)
    {
        for (int i = 0; i < step.SparkCount; i++)
        {
            var shot = Allocate(boss, false, (step.SparkOriginX, step.SparkOriginY));
            if (shot == null) break;
            shot.Spark = new(shot.Origin.X.RawValue >> 8, shot.Origin.Y.RawValue >> 8, i == 1);
            shot.Spawn();
            if (i == 0) boss.PlayCue(0x44);
        }
    }

    internal static void Shatter(Mandrill boss, int count)
    {
        for (int i = 15; i >= 16 - count; i--)
        {
            var shot = Allocate(boss, true, boss.Origin.RoundToFloor());
            if (shot == null) break;
            shot.fragment = i;
            shot.Direction = boss.Direction;
            shot.Spawn();
        }
    }

    internal static void Clear(Mandrill boss)
    {
        foreach (var shot in Engine.Entities.OfType<MandrillShot>().ToArray())
            if (shot.owner?.Target == boss && !shot.MarkedToRemove) shot.Kill();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = MandrillAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        Animating = Visible = false;
        ContactDamage = Ice ? 0 : SparkMandrillSparkControl.ContactDamage;
        InitializeHealth(4);
        PaletteName = Ice ? MandrillAtlas.IcePalette : MandrillAtlas.SparkPalette;
        if (Ice)
        {
            var data = Fragment(fragment, Engine.RNG.NextAccumulatorValue(), Engine.RNG.NextAccumulatorValue());
            Origin += data.Offset;
            Velocity = data.Speed;
            animation.Set(MandrillAtlas.Scripts, data.Selector, MandrillAtlas.Read);
            AdvanceIce();
        }
    }

    // $88:E939, $86:DBDC..DC4B. ASL twice tests bit 6, clear for all 16 thaw fragments.
    internal static (Vector Offset, Vector Speed, int Selector) Fragment(int id, int first, int second)
    {
        ReadOnlySpan<int> dx = [-21, -10, -9, -7];
        ReadOnlySpan<int> dy = [-27, -27, -11, 16];
        int index = id >> 2;
        int vx = ((first & 60) + 2) * 32;
        int vy = System.Math.Min(((second & 60) + 2) * 64, 0x7EF);
        return (new Vector(-dx[index], dy[index]), Contact.Position((id & 8) == 0 ? -vx : vx, -vy), 13 + id % 3);
    }

    private void AdvanceIce()
    {
        Velocity += Contact.Position(0, 0x30);
        PlaceWithoutCollision(Origin + Velocity);
        Visible = ((Engine.FrameCounter ^ fragment) & 1) != 0;
        SetCurrentAnimationByName("Body", animation.Frame);
        if (Visible && !Engine.Camera.BoundingBox.Contains(Origin)) Kill();
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => Ice ? Box.EMPTY_BOX : Contact.Rectangle(0, 0, 5, 5);
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        base.OnThink();
        if (Ice)
        {
            AdvanceIce();
            return;
        }
        if (owner?.Target is not { Alive: true, MarkedToRemove: false, Health: var hp } || hp <= 0)
        {
            Kill();
            return;
        }

        if (Spark.State == Phase.Created)
        {
            Spark.Advance(true);
            animation.Set(MandrillAtlas.Scripts, SparkMandrillSparkControl.Animation, MandrillAtlas.Read);
        }
        else
        {
            if (!MoveSpark(Spark, Mandrill.MaterialAt))
            {
                Kill();
                return;
            }
            animation.Advance(0xAF0000, MandrillAtlas.Read);
            PlaceWithoutCollision(Contact.Position(Spark.X, Spark.Y));
            var target = Engine.Player.MountedVehicle ?? Engine.Player;
            if (!Engine.Player.NoClip && X2BusterControl.Intersects(Hitbox, target.Hitbox)) Hurt(target, ContactDamage);
        }
        Velocity = Contact.Position(Spark.VelocityX, -Spark.VelocityY);
        Visible = true;
        SetCurrentAnimationByName("Body", animation.Frame);
        Animating = false;
    }

    internal static bool MoveSpark(SparkMandrillSparkControl shot, Func<int, int, XSharp.Engine.Collision.CollisionData> sample)
    {
        bool horizontal = shot.State == Phase.Horizontal;
        int x = shot.X + (horizontal ? shot.VelocityX : 0), y = shot.Y - (horizontal ? 0 : shot.VelocityY);
        var contact = Contact.Resolve(x, y, shot.X, shot.Y, (short)shot.VelocityY, true, false, Contact.Spark, sample, out _);
        x = contact.CorrectedX.Value >> 8;
        y = contact.CorrectedY.Value >> 8;
        return shot.Advance(true, contact, (byte)sample(x, y + 8), (byte)sample(x + 8, y));
    }
}
