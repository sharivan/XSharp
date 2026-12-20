using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Bosses.X1.StingChameleonControl;

namespace XSharp.Bosses.X1;

public sealed class ChameleonShot : Enemy
{
    private EntityReference<Chameleon> owner;
    private byte fractionX, fractionY;
    private int angle;
    internal Shot Motion { get; private set; }
    public override int ControllerPriority => -1;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X1;

    [Precache]
    internal static void Precache() { }

    private static SnesObjectPoolController Pool() => SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8);
    internal static int Available() => Pool().Pool.FreeCount;

    internal static void Emit(Chameleon boss, ShotBatch batch)
    {
        for (int i = 0; i < batch.Count; i++)
        {
            var pool = Pool();
            if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<ChameleonShot>(out var reference)) break;
            var actor = reference.Target;
            if (!pool.TryReserveUntilDeath(actor, out var slot))
                throw new InvalidOperationException("Lost Chameleon projectile slot.");
            actor.owner = Engine.Entities.GetReferenceTo(boss);
            actor.fractionX = slot.FractionX;
            actor.fractionY = slot.FractionY;
            actor.angle = batch.FallingSpike ? 0 : batch.FirstAngle - 2 * i;
            actor.Origin = slot.ApplyFractions((batch.X, batch.Y));
            actor.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = ChameleonAtlas.Sheet;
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
        ContactDamage = Shot.Damage;
        InitializeHealth(2);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => angle == 0
        ? new(Vector.NULL_VECTOR, (-3, -5), (3, 5)) : new(Vector.NULL_VECTOR, (-1, -1), (1, 1));
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        base.OnThink();
        var parent = owner?.Target;
        if (parent is not { Alive: true, MarkedToRemove: false, Exploding: false } || parent.Control.Health == 0)
        {
            Kill();
            return;
        }

        var camera = Engine.Camera;
        if (Motion == null)
        {
            // $87:833F draws the spike's location and cue only on its first dispatch.
            var batch = new ShotBatch(1, angle == 0, Origin.X.Floor(), Origin.Y.Floor(), angle);
            Motion = batch.Spawn(0, true, camera.LeftTop.X.Floor(), camera.LeftTop.Y.Floor(),
                () => (byte)Engine.RNG.NextAccumulatorValue(), fractionX, fractionY);
            if (Motion.FallingSpike) parent.SpikeCue(Motion.Cue);
            Direction = angle is > 0 and < 16 ? Direction.RIGHT : Direction.LEFT;
            var animation = new NativeSpriteAnimation();
            animation.Set(ChameleonAtlas.Scripts, Motion.Script, ChameleonAtlas.Read);
            SetCurrentAnimationByName("Body", animation.Frame);
            Visible = true;
            Animating = false;
            SyncMotion();
            return;
        }
        var next = Chameleon.Position(Motion.NextRawX, Motion.NextRawY);
        bool contact = Motion.Step(true, camera.BoundingBox.Contains(next));
        SyncMotion();
        var player = Engine.Player;
        if (contact && player is { Alive: true, NoClip: false })
        {
            var target = player.MountedVehicle ?? player;
            if (X2BusterControl.Intersects(Hitbox, target.Hitbox)) Hurt(target, ContactDamage);
        }
        if (Motion.Removed) Kill();
    }

    private void SyncMotion()
    {
        PlaceWithoutCollision(Chameleon.Position(Motion.RawX, Motion.RawY));
        Velocity = Chameleon.Position(Motion.Horizontal, -Motion.Upward);
    }
}
