using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

// X3 $01:C763. The drill remains anchored to the occupied chassis and
// resumes the current extension phase after a hit.
public sealed class X3KangarooDrill : Weapon, INativeWeaponAttack
{
    private const string Sheet = nameof(X3KangarooDrill);
    private EntityReference<X3KangarooDrillShaft> shaft;
    private ushort boxPointer = 0xBB0A;
    private int tick;
    private long launched;

    public OriginalGame WeaponGame => OriginalGame.X3;
    public byte NativeWeaponIndex => 0x22;
    public override WeaponAttackIdentity AttackIdentity => new("ride_armor", "drill");
    public override bool BlocksWeaponSwitch => false;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal new static void Precache()
    {
        if (Engine.GetSpriteSheetByName(Sheet) == null)
            Engine.PrecacheRideArmorArt();
    }

    // Seven extension steps, one setup update, 28 dwell updates, seven
    // retraction steps. The last step still publishes extension zero.
    internal static int Extension(int age) => age switch
    {
        >= 1 and <= 7 => age,
        >= 8 and <= 36 => 7,
        >= 37 and <= 43 => 43 - age,
        _ => -1
    };

    internal static void TryLaunch(ChimeraRideArmor armor)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var slots = Engine.X3WeaponPool();
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<X3KangarooDrill>(out var drill)) return;
        drill.Target.Launch(armor, slots);
    }

    private void Launch(ChimeraRideArmor armor, SnesObjectPoolController slots)
    {
        Shooter = armor;
        Origin = armor.PixelOrigin;
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(this, out var slot))
                throw new System.InvalidOperationException("Drill slot changed during allocation.");
            Origin = slot.ApplyFractions(armor.Origin);
            // $03:A5E3 forces the first variant to zero. A partner whose
            // increment wrapped also enters $01:C788 as a primary.
            slots.Pool.WriteRetainedWord(Index, 0x0A, NativeWeaponIndex);
            slots.Pool.WriteRetainedByte(Index, 0x30, 0);
            boxPointer = slots.Pool.ReadRetainedWord(Index, 0x20);
        }
        Layer = armor.Layer;
        Spawn();

        // $01:C792 scans independently. $01:C7A0 increments the retained
        // variant before dispatch. A wrap creates another independent head
        // in the same sweep, bounded by the nine physical weapon records.
        byte variant = 1;
        if (slots != null)
        {
            int next = 0;
            while (next < slots.Capacity && !slots.Pool.IsVacant(next)) next++;
            if (next == slots.Capacity) return;
            variant = unchecked((byte)(slots.Pool.VacantRecord(next)[0x0B] + 1));
            if (variant == 0)
            {
                TryLaunch(armor);
                return;
            }
        }
        if (!Engine.Entities.TryCreate(out shaft)) return;
        var companion = shaft.Target;
        companion.Origin = armor.PixelOrigin;
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(companion, out var slot))
                throw new System.InvalidOperationException("Shaft slot changed during allocation.");
            companion.Origin = slot.ApplyFractions(armor.Origin);
            slots.Pool.WriteRetainedWord(companion.Index, 0x0A, (ushort)(NativeWeaponIndex | variant << 8));
            byte guard = slots.Pool.ReadRetainedByte(companion.Index, 0x30);
            slots.Pool.WriteRetainedByte(companion.Index, 0x30, unchecked((byte)(guard + 1)));
        }
        companion.Spawn();
    }

    protected override void OnDeath()
    {
        shaft?.Target?.Kill();
        shaft = null;
        base.OnDeath();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = Sheet;
        SetAnimationNames("Head");
    }

    protected override FixedSingle GetBaseDamage() => X3BusterDamageData.Common(NativeWeaponIndex);

    // $01:C772 leaves +20 untouched. $04:CC5C rejects an empty pointer.
    protected override Box GetHitbox() => boxPointer switch
    {
        0xBB0A or 0xBB0E or 0xBB12 or 0xBB16 =>
            ChimeraRideArmor.PunchBox((boxPointer - 0xBB0A) / 4, Vector.NULL_VECTOR, Direction.LEFT),
        0xBBEA or 0xBBF2 => new(Vector.NULL_VECTOR, (-9, -5), (9, 5)),
        _ => X3WeaponHitboxes.At(boxPointer, right: false)
    };

    public override bool CanHit(Enemy enemy) => GetHitbox().Width > 0 && base.CanHit(enemy);
    protected override void DoPhysics() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        launched = Engine.FrameCounter;
        tick = 0;
        Advance();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != launched) Advance();
    }

    private void Advance()
    {
        int length = Extension(++tick);
        if (length < 0 || Shooter is not ChimeraRideArmor { Alive: true, MarkedToRemove: false,
            Model: RideArmorModels.Kangaroo, Rider: not null, StationHeld: false } armor)
        {
            Kill();
            return;
        }
        Direction = armor.Direction;
        int facing = Direction.GetHorizontalSignal();
        PlaceWithoutCollision(armor.PixelOrigin + (facing * (44 + length * 8), 5) + (Origin - PixelOrigin));
        if (shaft?.Target is { } companion)
        {
            if (ShaftFrame(tick) < 0)
            {
                companion.Kill();
                shaft = null;
            }
            else
                companion.Origin = armor.PixelOrigin + (108 * facing, 6) + (companion.Origin - companion.Origin.RoundToFloor());
        }
        // $01:C7E5 advances the one-tick head script before drawing.
        SetCurrentAnimationByName("Head", tick & 3);
        Animating = false;
    }

    // $01:C818 starts at image 9 and increments before the first draw.
    // Six increments, setup, 30 ticks at full length, then five decrements.
    internal static int ShaftFrame(int age) => age switch
    {
        >= 1 and <= 6 => age - 1,
        >= 7 and <= 37 => 5,
        >= 38 and <= 42 => 42 - age,
        _ => -1
    };

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        int index = ShaftFrame(tick);
        if (index >= 0 && shaft?.Target is { MarkedToRemove: false } companion)
            animation.Render(target, animation.SpriteSheet.GetFrameSequence("Shaft")[index], companion.Origin.RoundToFloor());
        base.RenderAnimation(target, animation);
    }

    protected override void OnPostThink()
    {
        base.OnPostThink();
        if (MarkedToRemove || Engine.Paused) return;
        foreach (var entity in Engine.Entities)
        {
            if (entity is not Enemy { Alive: true, MarkedToRemove: false } enemy || enemy.Health <= 0 || !CanHit(enemy))
                continue;
            var hp = enemy.Health;
            Hit(enemy);
            if (enemy.Health < hp || enemy.ReflectShots || MarkedToRemove) break;
        }
    }

    public override void Reflect() => PlayReflectionSound();
}

// The head draws both pieces in order. The shaft has its own lifetime
// and retained fractions, but $01:C7A7 disables its collision pass.
public sealed class X3KangarooDrillShaft : Entity
{
    public override bool InitializeInCurrentUpdate => true;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
