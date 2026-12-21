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

    internal void Launch(ChimeraRideArmor armor)
    {
        Shooter = armor;
        Origin = armor.Origin;
        Layer = armor.Layer;
        Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = Sheet;
        SetAnimationNames("Head");
    }

    protected override FixedSingle GetBaseDamage() => X3BusterDamageData.Common(NativeWeaponIndex);

    // The leading slot reuses the last $19 punch box ($06:BB0A).
    protected override Box GetHitbox() => ChimeraRideArmor.PunchBox(0, Vector.NULL_VECTOR, Direction.LEFT);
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
        PlaceWithoutCollision(armor.Origin.RoundToFloor() + (Direction.GetHorizontalSignal() * (44 + length * 8), 5));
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
        if (index >= 0 && Shooter is ChimeraRideArmor armor)
        {
            var origin = armor.PixelOrigin + (108 * Direction.GetHorizontalSignal(), 6);
            animation.Render(target, animation.SpriteSheet.GetFrameSequence("Shaft")[index], origin);
        }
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
