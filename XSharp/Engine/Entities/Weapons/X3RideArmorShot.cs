using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Enemies that publish X3's active action and last display submission
/// for the weapon pass. This state is independent of the renderer.</summary>
public interface IX3WeaponTarget
{
    bool ActiveForTargeting { get; }
}

public sealed class X3RideArmorShot : Weapon, INativeWeaponAttack
{
    private const string Sheet = nameof(X3RideArmorShot);
    private X3RideArmorShotControl flight = new();
    private long launched;
    private int launchIndex, facing, age;
    private bool outside;
    private byte initialAim;
    private enum Response { Flying, Contact, Explosion }
    private Response response;
    private Vector contact;
    private long responseFrame;

    private EntityReference<ChimeraRideArmor> launcher;
    public ChimeraRideArmor Launcher => launcher;
    public RideArmorModels Model { get; private set; }
    public OriginalGame WeaponGame => OriginalGame.X3;
    public byte NativeWeaponIndex => (byte)(Model == RideArmorModels.Hawk ? 0x23 : 0x24);
    public override WeaponAttackIdentity AttackIdentity => new("ride_armor", Model == RideArmorModels.Hawk ? "hawk" : "frog");
    public override bool BlocksWeaponSwitch => false;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal new static void Precache()
    {
        if (Engine.GetSpriteSheetByName(Sheet) == null)
            Engine.PrecacheRideArmorArt();
        Engine.PrecacheEntityAssets<X3WeaponImpact>();
        Engine.PrecacheEntityAssets<X3HawkVapor>();
        Engine.PrecacheEntityAssets<X3SmallExplosionEffect>();
    }

    internal void Launch(ChimeraRideArmor armor, int index, SnesObjectPoolController slots)
    {
        // $00:D9A1 dispatches these in the player pool before the enemy pass.
        // Preserve the pilot across dismounts and the chassis for the volley limit.
        launcher = Engine.Entities.GetReferenceTo(armor);
        Shooter = armor.Rider;
        Model = armor.Model;
        facing = armor.Direction.GetHorizontalSignal();
        launchIndex = index;
        Origin = armor.Origin.RoundToFloor();
        initialAim = 0;
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(this, out var slot))
                throw new System.InvalidOperationException("Ride Armor slot changed during allocation.");
            Origin = slot.ApplyFractions(armor.Origin);
            slots.Pool.WriteRetainedWord(Index, 0x20, (ushort)(Model == RideArmorModels.Hawk ? 0xBBEA : 0xBBF2));
            // Neither launch nor $02:D933 clears the last acquired sector.
            initialAim = slots.Pool.ReadRetainedByte(Index, 0x3A);
        }
        Layer = armor.Layer;
        Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = Sheet;
        DefaultDirection = Direction.LEFT;
        SetAnimationNames("Hawk", "Frog");
    }

    protected override FixedSingle GetBaseDamage() => X3BusterDamageData.Common(NativeWeaponIndex);
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-9, -5), (9, 5));
    protected override void DoPhysics() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        ReflectionSoundGame = OriginalGame.X3;
        launched = Engine.FrameCounter;
        Origin += flight.Launch(Model, launchIndex, facing, initialAim);
        age = 0;
        response = Response.Flying;
        MirrorAnimationFromDirection = flight.Hawk;
        Direction = facing > 0 ? Direction.RIGHT : Direction.LEFT;
        Velocity = flight.Velocity;
        Engine.PlayNativeSound(OriginalGame.X3, flight.Hawk ? (byte)0x51 : (byte)0x50, Model.ToString(), Sheet);
        if (flight.Hawk)
        {
            var vapor = Engine.CreateX3SmallEffect<X3HawkVapor>(Origin.RoundToFloor() - (8 * facing, 0));
            if (vapor != null)
            {
                vapor.Direction = Direction;
                vapor.Layer = Layer;
                vapor.Spawn();
            }
        }
        Publish();
    }

    private void Publish()
    {
        // $01:C8BE initializes selector 3 without advancing. Frog clears
        // horizontal flip at $01:C9EB because its 16 images encode the heading.
        if (flight.Hawk) SetCurrentAnimationByName("Hawk", age / 2 % 3);
        else SetCurrentAnimationByName("Frog", flight.Sector);
        Animating = false;
        outside = !InView(Origin);
    }

    private bool InView(Vector origin)
    {
        var camera = Engine.Camera;
        return camera == null || X3RideArmorShotControl.InView(origin, camera.LeftTop,
            camera.Width.Floor(), camera.Height.Floor());
    }

    internal Vector? FindTarget()
    {
        int best = int.MaxValue;
        Vector? target = null;
        foreach (var entity in Engine.Entities)
        {
            if (entity is not Enemy { Alive: true, Spawning: false, MarkedToRemove: false } enemy ||
                enemy.Health <= 0 || enemy is IEnemyProjectile)
                continue;
            // $01:CAE0 reads the actor's submission byte before its next dispatch.
            // Recomputing it here would use the camera after scrolling.
            if (enemy is IX3WeaponTarget native)
            {
                if (!native.ActiveForTargeting) continue;
            }
            else if (!enemy.Visible || !InView(enemy.Origin) || enemy.CameraEventSlotAddress == 0 &&
                (!enemy.AcceptShots || enemy.Hitbox.Width <= 0 || enemy.Hitbox.Height <= 0))
                continue;
            int order = X3RideArmorShotControl.SlotOrder(enemy.CameraEventSlotAddress, enemy.Index);
            if (order >= best || enemy.ResolvePersistentWeaponDamage(this, Damage) == 0) continue;
            best = order;
            target = enemy.Origin;
        }
        return target;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter == launched || MarkedToRemove) return;
        // $01:C969/$01:CAA7 handle the receiver's action on the next weapon update.
        if (response != Response.Flying)
        {
            if (Engine.FrameCounter == responseFrame) return;
            if (response == Response.Contact) Engine.EmitX3WeaponImpact(contact, Layer);
            else Engine.EmitX3SmallExplosion(Origin.RoundToFloor(), Sheet);
            Kill();
            return;
        }
        if (outside)
        {
            Kill();
            return;
        }
        if (!flight.Hawk)
        {
            int? surface = X3Water.Surface(Engine.CurrentStage, Engine.Camera?.Left.Floor() ?? 0,
                Engine.CurrentGame == OriginalGame.X3);
            bool wet = InDynamicWater(Origin) || surface.HasValue && Origin.Y >= surface.Value;
            var target = wet && flight.NeedsTarget ? FindTarget() : null;
            flight.Step(wet, Origin, target);
            if (target.HasValue && Engine.X3WeaponPool()?.Pool is { } pool && pool.TryGetOwnedSlot(Index, out _))
                pool.WriteRetainedByte(Index, 0x3A, flight.TargetSector);
            Velocity = flight.Velocity;
        }
        age++;
        Origin += Velocity;
        Publish();
    }

    public override bool CanHit(Enemy enemy) => !outside && !MarkedToRemove && base.CanHit(enemy);

    protected override void OnStartTouch(Entity entity)
    {
        if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy);
    }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        if (response != Response.Flying) return;
        var shot = Hitbox.RoundOriginToFloor();
        contact = Origin.RoundToFloor();
        for (int i = 0; i < enemy.HitboxPartCount; i++)
        {
            var part = enemy.GetHitboxPart(i).RoundOriginToFloor();
            if (!part.IsOverlaping(shot)) continue;
            contact = ContactPoint(shot, part);
            break;
        }
        Queue(Response.Contact);
        base.OnHit(enemy, damage);
    }

    public override void Reflect()
    {
        if (response != Response.Flying) return;
        Queue(Response.Explosion);
        PlayReflectionSound();
    }

    private void Queue(Response next)
    {
        response = next;
        responseFrame = Engine.FrameCounter;
        Damage = 0;
    }

    // $04:CC5C and $04:D781 use inclusive integer penetration. A deeper
    // overlap than the projectile radius selects its own origin on that axis.
    internal static Vector ContactPoint(Box shot, Box target)
    {
        static int Axis(int origin, int radius, int center, int extent)
        {
            int distance = center - origin;
            int overlap = radius + extent - System.Math.Abs(distance) + 1;
            if (overlap > radius) return origin;
            int offset = extent - overlap / 2;
            return distance < 0 ? center + offset : center - offset;
        }
        return new Vector(
            Axis(shot.Origin.X.Floor(), shot.Width.Floor() / 2, target.Center.X.Floor(), target.Width.Floor() / 2),
            Axis(shot.Origin.Y.Floor(), shot.Height.Floor() / 2, target.Center.Y.Floor(), target.Height.Floor() / 2));
    }
}
