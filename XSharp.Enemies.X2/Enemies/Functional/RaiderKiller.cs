using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum RaiderPhase
{
    Enter, Camera, Delay, Window, Expand, Fade, Scan, Wait, Brighten, Transfer, Dim, Release, Fight, Defeat
}

/// <summary>X2 $03:9E84. Stage 05 owns the scanner count and the body
/// owns the room, the introductory handshakes and its linked special shot.</summary>
internal sealed partial class RaiderKiller : X2RoomEnemy
{
    internal const string SheetName = "X2.RaiderKiller";
    internal const string ShotSheet = "X2.RaiderKiller.Projectile";
    private const string SoundContext = "Song-13";
    private static readonly string[] Palettes = [SheetName, ShotSheet, SheetName + ".1", SheetName + ".2", SheetName + ".3"];
    protected override string Sheet => SheetName;
    private RaiderAnimation pose = new();
    private int timer, hitTicks, blink, blinkReload;
    private bool finished;
    internal RaiderPhase Phase { get; private set; }
    internal int CompletedPasses { get; private set; }
    internal int Pose => pose.Frame;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, SoundContext);
        const string path = "Objects/X2/RaiderKiller.bin";
        if (Engine.AssetExistsForPrecache(path))
            Engine.PrecacheObjectBank(path, Palettes, 192, 44, 0, 0, 96, Palettes.Length);
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<TargetingScanner>();
        Engine.PrecacheEntityAssets<RaiderProjectile>();
    }

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        if (subtype != 0) return null!;
        X2EnemyFactories.EnsureDispatcher(engine);
        var actor = engine.Entities.Create<RaiderKiller>(new { Origin = origin }).Target;
        actor.Place();
        return actor;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Phase = RaiderPhase.Enter;
        Action = RaiderAction.Select;
        CompletedPasses = hitTicks = timer = 0;
        finished = false;
        pose.Set(0);
        if (Engine.GetPaletteByName(SheetName) != null) PaletteName = SheetName;
        ground = Origin.Y.Floor();
    }

    protected override void OnThink()
    {
        base.OnThink();
        byte clock = Dispatcher.CurrentLogicCounter;
        if (Phase == RaiderPhase.Defeat)
        {
            Defeat(clock);
            return;
        }
        if (Engine.Player is not { Alive: true, Dying: false } player)
        {
            if (Phase != RaiderPhase.Enter) Kill();
            return;
        }
        if (Phase != RaiderPhase.Fight)
        {
            Introduce(player, clock);
            return;
        }
        Fight(player);
        if (!player.NoClip && IntersectsInclusiveHitboxes(player)) OnContactDamage(player);
        // $03:A0FF scans once after the action, even for a stationary
        // weapon. The first overlap consumes this visit, including a zero
        // response or reflection. Lethal hits branch before the countdown.
        SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true)?.Hit(this);
        if (Phase == RaiderPhase.Defeat) return;
        ShowPose(pose.Frame);
        if (hitTicks != 0)
        {
            hitTicks--;
            if ((clock & 2) != 0 && Engine.GetPaletteByName("flashingPalette") != null) PaletteName = "flashingPalette";
            else SelectPalette(CompletedPasses);
        }
        else if (PaletteName == "flashingPalette") SelectPalette(CompletedPasses);
    }

    private void SelectPalette(int scans)
    {
        string name = Palettes[scans == 0 ? 0 : scans + 1];
        if (Engine.GetPaletteByName(name) != null) PaletteName = name;
    }

    // $08:D752 and $08:D79A both use the descriptor at +$20. Its
    // fifth byte is zero in all four poses. The next record is not a
    // separate weapon receiver.
    public override bool OwnsWeaponCollisionPass => true;
    public override bool UsesInclusiveWeaponContact => true;
    public override bool ReflectCrystalHunter => true;
    internal int HitTicks => hitTicks;

    protected override Box GetHitbox() => Action switch
    {
        RaiderAction.Rise => new(-25, -31, 40, 72),      // $06:CE30
        RaiderAction.Descend => new(-33, -25, 62, 44),   // $06:CE3A
        RaiderAction.Hover => new(-26, -23, 50, 44),     // $06:CE44
        _ => new(-34, -33, 58, 60)                       // $06:CE26
    };

    public override bool OwnsPlayerCollisionPass => true;

    // $06:F6DB and $06:F430. The weapon check precedes the hit-timer decrement.
    internal static int Response(int index, bool resistant) => index switch
    {
        7 => 128,
        _ when resistant => index switch { 4 => 8, 29 => 1, _ => 0 },
        3 or 22 => 2, 14 or 35 => 3, 23 => 6, 36 => 7, 4 => 16, 37 => 127, _ => 1
    };

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Phase != RaiderPhase.Fight) return false;
        if (attacker is Weapon or INativeWeaponAttack && !IntersectsInclusiveHitboxes(attacker)) return false;
        if (attacker is INativeWeaponAttack
            { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true, NativeWeaponIndex: < 38 } shot)
        {
            int response = Response(shot.NativeWeaponIndex, hitTicks != 0);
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
        if (damage > 0 && Health > 0) hitTicks = 30;
    }

    protected override byte NativeDamageCommand => 0x21;

    protected override bool OnBreak()
    {
        if (Phase == RaiderPhase.Defeat) return finished;
        if (Phase != RaiderPhase.Fight) return base.OnBreak();
        Phase = RaiderPhase.Defeat;
        timer = 0;
        Velocity = Vector.NULL_VECTOR;
        if (Health > 0) InitializeHealth(0);
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        CheckTouchingEntities = false;
        return false;
    }

    private void Defeat(byte clock)
    {
        // $03:A45B..A4E4. Four sixty-visit intervals, with progressively
        // shorter blinking. The last expiry restores the exit and retires.
        if (timer == 0)
        {
            timer = 60;
            blink = blinkReload = 7;
            return;
        }
        if (--timer == 0)
        {
            blinkReload -= 2;
            if (blinkReload < 0)
            {
                finished = true;
                Break();
                return;
            }
            blink = blinkReload;
            timer = 60;
        }
        if ((clock & 15) == 0)
            PlayNativeSound((Engine.RNG.NextValue() & 1) == 0 ? (byte)0x23 : (byte)0x26, "Raider Killer destruction");
        if ((clock & 3) == 0)
        {
            Vector offset = (-23 + (Engine.RNG.NextValue() & 44), -25 + (Engine.RNG.NextValue() & 48));
            if (Engine.Entities.Count < Consts.MAX_ENTITIES)
                Engine.SpawnExplosion(PixelOrigin + offset, ExplosionEffectSound.NONE, SoundGame);
        }
        ShowPose(pose.Frame);
        if (--blink >= 0) return;
        blink = blinkReload;
        Visible = false;
    }

    protected override void OnDeath()
    {
        ReleaseInput();
        ReleaseRoom();
        if (scanner?.Target is { Alive: true } scan) scan.Kill();
        scanner = null;
        if (linkedShot?.Target is { Alive: true } shot) shot.Kill();
        linkedShot = null;
        base.OnDeath();
    }
}
