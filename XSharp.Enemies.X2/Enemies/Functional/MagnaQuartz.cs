using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum QuartzPhase { Load, Approach, Camera, Opening, Active, Reaction, Defeat, Clear }

/// <summary>X2 $2A:CD84. The foreground crystal, its vulnerable core
/// and the mobile $4C actors have separate lifetimes.</summary>
internal sealed partial class MagnaQuartz : X2RoomEnemy
{
    internal const string SheetName = "X2.MagnaQuartz";
    internal const string Chips = "X2.MagnaQuartz.Chips";
    protected override string Sheet => SheetName;
    private QuartzAnimation pose = new();
    private int timer, hitTicks;
    private bool cracked, finished;
    private List<EntityReference<QuartzSatellite>> children = [];
    internal QuartzPhase Phase { get; private set; }
    public override bool OwnsWeaponCollisionPass => true;
    public override bool UsesInclusiveWeaponContact => true;

    // The first wide overlap selects a row for the duration of the
    // synchronous damage callback. Direct hits select from their own ID.
    [XSharp.Serialization.NotSerializable] private bool? selectedOuterArea;
    internal int HitTicks => hitTicks;
    internal int NextAttack => timer;

    [Precache]
    internal static void Precache()
    {
        const string path = "Objects/X2/MagnaQuartz.bin";
        if (Engine.AssetExistsForPrecache(path))
            Engine.PrecacheObjectBank(path, [SheetName, Chips], 66, 25, 0, 0, 64, 2);
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
        Engine.PrecacheEntityAssets<QuartzSatellite>();
        Engine.PrecacheEntityAssets<QuartzShot>();
        Engine.PrecacheEntityAssets<QuartzTrail>();
    }

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        if (subtype != 0) return null!;
        X2EnemyFactories.EnsureDispatcher(engine);
        var body = engine.Entities.Create<MagnaQuartz>(new { Origin = origin }).Target;
        body.Place();
        return body;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Phase = QuartzPhase.Load;
        pose.Set(0);
        children.Clear();
        timer = hitTicks = 0;
        cracked = finished = false;
        if (Engine.GetPaletteByName(SheetName) != null) PaletteName = SheetName;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Player is not { Alive: true, Dying: false } player)
        {
            Kill();
            return;
        }
        if (Phase is QuartzPhase.Defeat or QuartzPhase.Clear)
        {
            Defeat();
            return;
        }
        switch (Phase)
        {
            case QuartzPhase.Load:
                if (Engine.X2ObjectGraphicsBusy) return;
                Health = 20;
                timer = 1280;
                Phase = QuartzPhase.Approach;
                goto case QuartzPhase.Approach;
            case QuartzPhase.Approach:
                if (player.Origin.X.Floor() <= 0xB30)
                {
                    LockRoom();
                    Phase = QuartzPhase.Camera;
                }
                break;
            case QuartzPhase.Camera:
                if (Engine.Camera.Left.Floor() == 0xB00) Phase = QuartzPhase.Opening;
                break;
            default:
                Fight();
                break;
        }
        ShowPose(pose.Frame);
    }

    private void Fight()
    {
        // $2A:CE18 tests the word before decrement. Both attempts are
        // independent, and a full bank never postpones either request.
        if (timer == 1) RequestSatellite();
        if (timer > 0) timer--;
        if (Phase == QuartzPhase.Opening)
        {
            RequestSatellite();
            Phase = QuartzPhase.Active;
            HitResponse = HitResponse.ACCEPT;
            CheckTouchingEntities = true;
            ContactDamage = 3;
        }
        if (Phase == QuartzPhase.Reaction && pose.EndMarker)
        {
            pose.Set(0);
            Phase = QuartzPhase.Active;
        }
        pose.Advance();
        var before = Health;
        if (Visible) ScanWeapons();
        // $2A:D07C consumes the first tick on a successful hit. OnDamaged
        // has already stored the resulting 29 or 59. The last protected
        // visit must still read row 5 before the old counter reaches zero.
        if (hitTicks > 0 && Health == before)
        {
            hitTicks--;
            if (hitTicks != 0 && (Dispatcher.CurrentLogicCounter & 2) != 0 &&
                Engine.GetPaletteByName("flashingPalette") != null)
                PaletteName = "flashingPalette";
            else if (Engine.GetPaletteByName(SheetName) != null) PaletteName = SheetName;
        }
    }

    private bool TouchesCore(Sprite shot)
    {
        var inset = PixelOrigin + new Box(-10, -16, 20, 24);
        for (int part = 0; part < shot.HitboxPartCount; part++)
            if (X2BusterControl.Intersects(shot.GetHitboxPart(part), inset)) return true;
        return false;
    }

    private void ScanWeapons()
    {
        // $2A:D001 finds the first eligible slot in the entire crystal.
        // $08:D79A restarts at the lowest slot with the selected area.
        var first = SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true);
        if (first == null) return;
        if (first is not INativeWeaponAttack
            { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true, NativeWeaponIndex: < 38 } attack)
        {
            first.Hit(this);
            return;
        }

        bool wide = UsesOuterArea(attack.NativeWeaponIndex);
        var contact = wide ? first : SnesObjectPoolController.FirstX2PlayerWeapon(this,
            includeOtherWeapons: true, overlaps: shot => shot.CanHit(this) && TouchesCore(shot));
        if (contact == null) return;
        selectedOuterArea = wide;
        try { contact.Hit(this); }
        finally { selectedOuterArea = null; }
    }

    private void RequestSatellite()
    {
        if (!Dispatcher.HasFreeEnemySlot || !Engine.Entities.TryCreate<QuartzSatellite>(out var result)) return;
        children.Add(result);
        result.Target.Launch(PixelOrigin);
    }

    protected override Box GetHitbox() => new(-24, -40, 48, 80);

    // $06:D870 selects the accepted rectangle before consulting the
    // weapon table. Other weapons must overlap the inset core at Y-4.
    internal static bool UsesOuterArea(int id) => id is 7 or 9 or 10 or 12 or 13 or 14 or 18 or 21 or
        23 or 24 or 25 or 26 or 27 or 28 or 30 or 31 or 32 or 33 or 34;

    // $06:F701, $06:F53A, and $06:F430 while the hit countdown runs.
    internal static int Response(int id, bool resistant) => RowResponse(id, resistant, UsesOuterArea(id));

    private static int RowResponse(int id, bool resistant, bool wide)
    {
        if (id == 7) return 128;
        if (resistant) return id switch { 4 => 8, 29 => 1, _ => 0 };
        if (wide) return id switch
        {
            9 or 10 or 12 or 13 => 1, 18 or 20 or 21 or >= 30 and <= 34 => 2,
            25 => 3, 26 => 5, 4 => 16, 36 => 7, 37 => 127, _ => 0
        };
        return id switch
        {
            3 or 5 or 6 or 29 => 2, 4 => 16, 10 => 3, 19 => 4, 36 => 7, 37 => 127, _ => 1
        };
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Phase is not (QuartzPhase.Active or QuartzPhase.Reaction) || damage <= 0) return false;
        if (attacker is INativeWeaponAttack
            { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true, NativeWeaponIndex: < 38 } shot)
        {
            bool wide = selectedOuterArea ?? UsesOuterArea(shot.NativeWeaponIndex);
            if (!wide && !TouchesCore(attacker)) return false;
            int response = RowResponse(shot.NativeWeaponIndex, hitTicks != 0, wide);
            if (response == 128)
            {
                HitResponse = HitResponse.REFLECT;
                try { return base.OnTakeDamage(attacker, ref damage); }
                finally { HitResponse = HitResponse.ACCEPT; }
            }
            damage = response;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage <= 0) return;
        bool large = attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true } weapon &&
            (selectedOuterArea ?? UsesOuterArea(weapon.NativeWeaponIndex));
        if (large) Fragments(0x8C, 0x8D);
        hitTicks = large ? 29 : 59;
        if (Health > 0)
        {
            Phase = QuartzPhase.Reaction;
            pose.Set(1);
        }
        CheckCrystal();
    }

    private void CheckCrystal()
    {
        if (cracked || Health >= 10) return;
        cracked = true;
        Fragments(0x8C, 0x8C, 0x8D, 0x8D, 0x8D);
        CrystalTerrain.Quartz(Engine, PixelOrigin, false);
    }
}
