using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Projectile $08, $02:D81B. Heading is measured clockwise from up, in 32 steps.</summary>
internal sealed class SoleSolarSeeker : Enemy, INativeProjectileContact
{
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x08;
    // $02:D8E7 temporarily selects row three during this shot's own
    // contact check. $02:D909 clears it before the next weapon pass.
    public byte? ShieldResponse => 0;
    public bool ExcludeFromShieldScan => SlotAddress == 0;
    [XSharp.Serialization.NamedSnapshotOnly]
    internal ushort SlotAddress;
    [XSharp.Serialization.NamedSnapshotOnly]
    internal ushort ParentAddress;
    public override int ControllerPriority => SlotAddress == 0 ? 0 : -100 + (SlotAddress - 0x1318) / 64;
    internal EntityReference<SoleSolar> Source { get; set; } = null!;
    internal bool LaunchRight { get; set; }
    public override OriginalGame SoundGame => OriginalGame.X2;
    private int heading, lifetime;
    [XSharp.Serialization.NamedSnapshotOnly]
    private bool retiring;
    public bool DefersPlayerRecoil => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X2CommonDamage.ClassThreeDamage(attacker, damage) ?? base.GetWeaponDamage(attacker, damage);

    [Precache]
    internal static void Precache()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = SoleSolar.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = ContactDamage = 2;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = Visible = retiring = false;
        lifetime = 200;
        heading = (LaunchRight ? 8 : 24) << 8;
        Velocity = (LaunchRight ? 4 : -4, 0);
        Display();
    }

    protected override Box GetHitbox() => retiring ? Box.EMPTY_BOX : new(-6, -6, 12, 12);

    protected override void DoPhysics()
    {
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (retiring)
        {
            Kill(); // $02:D915 debits the parent and frees the record.
            return;
        }
        if (SlotAddress != 0 && FrameCounter == 0) return; // Setup only.

        if ((ILogicClockSource.GetTick(this) & 3) == 0 && Engine.Player is { } player)
        {
            int target = Aim(player.Origin.X.Floor() - Origin.X.Floor(), player.Origin.Y.Floor() - Origin.Y.Floor());
            // The original turns even when the two integer headings agree.
            int turn = ((target - (heading >> 8)) & 16) == 0 ? 192 : -192;
            heading = (heading + turn) & 0x1FFF;
            Display();
        }

        int angle = heading >> 8;
        Velocity = (FixedSingle.FromSubpixels((short) Sine(angle)), FixedSingle.FromSubpixels((short) -Sine(angle + 8)));
        var map = Engine.World.ForegroundLayout.GetMapFrom(PixelOrigin + Consts.WORLD_OFFSET);
        if ((byte) (map?.CollisionData ?? 0) >= 0x33)
        {
            Retire(true);
            return;
        }
        Origin += Velocity;

        // $08:D79A and $08:D752 test the previous submission bit,
        // using the moved hitbox. A lethal weapon hit skips the player.
        if (Visible)
        {
            CheckOriginalWeapons(stopAfterContact: true);
            if (retiring) return;
            if (Engine.Player is { Alive: true, Dying: false, CheckTouchingEntities: true,
                    NoClip: false, MountedVehicle: null } target &&
                Hitbox.RoundOriginToFloor().IsOverlaping(target.Hitbox.RoundOriginToFloor(), BoxSide.BORDERS, BoxSide.BORDERS))
                Hurt(target, ContactDamage);
            if (retiring) return;
        }

        var scroll = Engine.Camera.EventScroll;
        int left = scroll.X.Floor(), top = scroll.Y.Floor();
        int x = PixelOrigin.X.Floor(), y = PixelOrigin.Y.Floor();
        // $00:D813 checks the larger window after motion. Only this
        // exit bypasses the explosion and does not spend a timer tick.
        if (X2ActorCulling.IsOutsideCamera(x, y, left, top))
        {
            Retire(false);
            return;
        }
        Visible = X2ActorCulling.IsInsideDrawWindow(x, y, left, top);
        if (--lifetime == 0) Retire(true);
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (victim is Player) Retire(true);
    }

    protected override bool OnBreak()
    {
        if (Health > 0) return base.OnBreak();
        Retire(true);
        return false;
    }

    private void Retire(bool explode)
    {
        if (retiring) return;
        retiring = true;
        Visible = false;
        if (explode) X2EnemyFactories.EnsureDispatcher(Engine).SpawnExplosion(Origin);
    }

    // $08:DD6A compares eight times the shorter axis against odd multiples
    // of the longer axis. $06:B04F mirrors the resulting octant.
    internal static int Aim(int dx, int dy)
    {
        int x = System.Math.Abs(dx), y = System.Math.Abs(dy);
        int major = System.Math.Max(x, y), minor = System.Math.Min(x, y);
        int angle = 0;
        while (angle < 4 && (2 * angle + 1) * major < 8 * minor)
            angle++;
        if (x > y)
            angle = 8 - angle;
        if (dy > 0)
            angle = 16 - angle;
        return (dx < 0 ? -angle : angle) & 31;
    }

    // Quarter of the signed 8.8 velocity table at $06:F224.
    private static readonly int[] Quarter = [0, 93, 171, 230, 271, 307, 343, 372, 384];
    private static int Sine(int angle)
    {
        int index = angle & 15;
        int value = Quarter[index > 8 ? 16 - index : index];
        return (angle & 16) == 0 ? value : -value;
    }

    // Assembly $15, selectors $0B through $1A. The frame already encodes the facing.
    private static readonly int[] Frames = [23, 34, 54, 33, 32, 31, 53, 30, 29, 28, 52, 27, 26, 25, 51, 24];
    private void Display()
    {
        SetCurrentAnimationByName("Original", Frames[heading >> 9]);
        Animating = false;
    }
}
