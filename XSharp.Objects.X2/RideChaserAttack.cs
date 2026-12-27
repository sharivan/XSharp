using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X2;

/// <summary>Weapon $24 follows integer vehicle displacement during launch.
/// The invisible $25 follows the released vehicle until the body retires.</summary>
public sealed class RideChaserAttack : Weapon, INativeWeaponAttack, IMovieActorState
{
    private EntityReference<RideChaser> owner;
    private SnesObjectSlot slot;
    private bool released, retire;
    private int age;
    public OriginalGame WeaponGame => OriginalGame.X2;
    public byte NativeWeaponIndex => released ? (byte) 0x25 : (byte) 0x24;
    public override WeaponAttackIdentity AttackIdentity => new("ride_chaser", released ? "hull" : "shot");
    public override bool InitializeInCurrentUpdate => true;
    public override byte? OriginalObjectPalette => 7;
    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "weapon", dispatch = NativeWeaponIndex, facingRight = Direction == Direction.RIGHT,
        ownedSlots = slot.Address == 0 ? null : new[] { slot.Address },
        controller = new { owner = 0x0CC8, age, released, retire, independent = !released && age > 9 }
    };
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override FixedSingle GetBaseDamage() => released ? 127 : 7;
    protected override Box GetHitbox() => released ? new(-19, -14, 38, 28) : new(-6, -6, 12, 12);
    protected override void DoPhysics() { }

    [Precache]
    internal static void Precache() => RideChaserVisuals.Precache(Engine);

    internal static void Launch(RideChaser body, Player player, bool release, int pitch)
    {
        var pool = SnesObjectPoolController.X2PlayerWeapons(Engine);
        if (pool?.Pool.HasFree == false || !Engine.Entities.TryCreate<RideChaserAttack>(out var reference)) return;
        var weapon = reference.Target;
        if (pool != null && !pool.TryReserveUntilDeath(weapon, out weapon.slot))
            throw new InvalidOperationException("The checked Cheval weapon slot became unavailable.");
        weapon.owner = Engine.Entities.GetReferenceTo(body);
        weapon.Shooter = player;
        weapon.released = release;
        var origin = body.PixelOrigin;
        if (!release)
        {
            // $06:B32C is indexed by the assembly flags, before movement.
            var (x, y) = pitch switch { 0 => (31, -3), 1 => (28, -17), _ => (26, -24) };
            origin += (x * body.Direction.GetHorizontalSignal(), y);
            body.Cue(0x7A);
        }
        weapon.Origin = weapon.slot.ApplyFractions(origin);
        weapon.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.RIGHT;
        if (Engine.GetSpriteSheetByName(RideChaserVisuals.Sheet)?.GetFrameSequence("Shot") == null) return;
        SpriteSheetName = PaletteName = RideChaserVisuals.Sheet;
        SetAnimationNames("Shot");
        InitialAnimationName = "Shot";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = owner.Target.Direction;
        Velocity = (released ? 0 : Direction.GetHorizontalSignal() * 8, 0);
        Animating = Visible = KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        retire = false;
        age = 0;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FreezingSprites) return;
        var body = owner?.Target;
        if (retire || released && body is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }
        if (released)
        {
            Origin = slot.ApplyFractions(body.PixelOrigin);
            return;
        }

        // $01:A986 observes the marker from the preceding animation
        // update. The transition itself still executes $01:A994.
        if (age is > 0 and <= 9 && body != null) Origin += body.IntegerDisplacement;
        else if (age > 9) Origin += Velocity;
        int pose = age switch { < 3 => 0, < 6 => 1, < 8 => 2, 8 => 3, _ => 4 + (age - 9) / 2 % 5 };
        age++;
        if (CurrentAnimation != null) SetCurrentAnimationByName("Shot", pose);
        retire = !RideChaser.InsideDrawWindow(this);
        Visible = !retire && CurrentAnimation != null;
    }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        // $08:DB28 lets a lethal contact continue. A surviving receiver
        // inhibits further scans. $25 retains the slot in both cases.
        if (damage >= enemy.Health) return;
        base.OnHit(enemy, damage);
        Inhibit();
    }

    public override void Reflect()
    {
        PlayReflectionSound();
        Inhibit();
    }

    private void Inhibit()
    {
        Damage = 0;
        retire = !released;
    }
}
