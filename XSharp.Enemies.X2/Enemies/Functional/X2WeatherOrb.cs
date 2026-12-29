using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Stage 02, type three $20. The pedestal receives weapon hits.
/// The independent small object $19 owns the weather queue and light.</summary>
internal sealed class X2WeatherOrb : X2RoomEnemy, IPlayerSolidContactSource
{
    internal const string SheetName = "X2.WeatherOrb";
    private static readonly string[] Indications =
        [SheetName, SheetName + ".Heat", SheetName + ".Clear", SheetName + ".Cold", SheetName + ".Storm"];

    // $06:F40A, receiver one. Only eight columns also request weather.
    internal static ReadOnlySpan<byte> Responses =>
    [
        3, 5, 10, 8, 48, 4, 5, 1, 2, 3, 5, 4, 20, 1, 5, 48, 3, 5, 6,
        10, 1, 5, 1, 1, 3, 16, 32, 3, 1, 10, 3, 6, 6, 2, 6, 1, 7, 127
    ];
    internal static byte? Climate(int column) => column switch
    {
        0x07 or 0x10 => 10,
        0x08 or 0x11 => 8,
        0x0C or 0x15 => 0,
        0x0E or 0x17 => 2,
        _ => null
    };

    protected override string Sheet => SheetName;
    protected override Box GetHitbox() => new(-14, -16, 28, 32);
    public override bool CanBeCrystallized => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool UsesSingleHitFlash => false;
    public override byte? OriginalObjectPalette => lastHit == Engine.FrameCounter && Health > 0 ? (byte)0 : (byte)5;
    public override byte? OriginalObjectPriority => 2;
    internal int Pose { get; private set; }
    internal int Remaining { get; private set; }
    internal int Indication { get; private set; }
    internal int Feedback { get; private set; }
    internal bool Spent { get; private set; }
    private long lastHit;
    private Direction contact, wall;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheObjectBank("Objects/X2/WeatherOrb.bin", Indications, 29, 7, 0, 0, 32, 5, 32,
            fallback: typeof(X2WeatherOrb).Assembly);
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
    }

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 2 || subtype != 0 ||
            engine.CurrentLevelPackage?.NativeControllersEnabled == false) return null!;
        X2EnemyFactories.EnsureDispatcher(engine);
        var actor = engine.Entities.Create<X2WeatherOrb>(new { Origin = origin }).Target;
        actor.Place();
        return actor;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(64);
        HitResponse = HitResponse.ACCEPT;
        contact = wall = Direction.NONE;
        lastHit = -1;
        Spent = false;
        Feedback = Indication = Pose = 0;
        Remaining = 16;
    }

    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        Spent || IsCrystallized ? default : new(contact, wall);

    private void Publish(int indication)
    {
        // $04:99F7 still allows the command and local timer at zero HP.
        if (Engine.Player is { } player && (player.Health.Floor() & 0x7F) != 0)
            Indication = indication;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2,
            NativeWeaponIndex: < 38 } shot ? Responses[shot.NativeWeaponIndex] : 0;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Spent || lastHit == Engine.FrameCounter || attacker is not INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2, NativeWeaponIndex: < 38 } shot ||
            !base.OnTakeDamage(attacker, ref damage)) return false;

        lastHit = Engine.FrameCounter;
        if (Climate(shot.NativeWeaponIndex) is byte code)
        {
            IX2WeatherSource.Find(this)?.RequestClimate(code);
            Publish(code switch { 2 => 1, 0 => 2, 10 => 3, _ => 4 });
            Feedback = 60;
        }
        return true;
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (Health <= 0) return;
        int next = Health < 32 ? 1 : 0;
        if (next != Pose)
        {
            Pose = next;
            Remaining = 16;
        }
    }

    protected override bool OnBreak()
    {
        if (!Spent)
        {
            Spent = true;
            HitResponse = HitResponse.IGNORE;
            contact = wall = Direction.NONE;
        }
        return false;
    }

    protected override void OnExplode() { }

    private void BreakPedestal()
    {
        // $04:9984 attempts both groups before the drop's PRNG draw.
        // Fragment velocity draws belong to the later small-slot pass.
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 10 && pool.HasFree && Engine.Entities.TryCreate<X2EnemyDebris>(out var result); i++)
        {
            var chip = result.Target;
            if (!pool.TryAllocate(chip.Index, out var slot))
                throw new InvalidOperationException("Weather fragment allocation changed during fracture.");
            chip.AssignNativeSlot(slot);
            if (slot.Address != 0) pool.WriteRetainedWord(chip.Index, 0x0C, 0);
            chip.FragmentSubtype = i < 5 ? (byte)0xB6 : (byte)0xB7;
            chip.Origin = PixelOrigin;
            chip.Spawn();
        }
        Pose = 4;
        Remaining = 16;
        PlayNativeSound(0x2C, "Weather orb fracture");
        if ((byte)Engine.RNG.NextValue() == 255)
            X2RowZeroDrop.SpawnItem(Engine, PixelOrigin, 1);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Spent)
        {
            if (Pose != 4) BreakPedestal();
        }
        else if (!IsCrystallized)
        {
            // The visit that reaches zero still retains the old palette.
            if (Feedback > 0) Feedback--;
            else Publish(0);
            var player = Engine.Player;
            contact = X2MovingSolid.Probe(player, PixelOrigin, 14, 16, out var correction, out wall);
            if (contact != Direction.NONE) player.Origin += correction;
            FirstX2Weapon()?.Hit(this);
            if (--Remaining == 0) Remaining = 16;
        }

        var camera = Engine.Camera;
        if (!IsCrystallized && X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
                camera.Left.Floor(), camera.Top.Floor()))
        {
            if (Spent) Kill();
            else RetireForProximity();
            return;
        }
        string palette = lastHit == Engine.FrameCounter && Health > 0 ? "flashingPalette" : Indications[Indication];
        if (Engine.GetPaletteByName(palette) != null) PaletteName = palette;
        ShowPose(Pose);
    }
}
