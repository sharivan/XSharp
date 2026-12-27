using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>$08:F6CE. The foreground depicts the machine. Only its
/// stationary weapon receiver and the destruction script occupy an enemy slot.</summary>
internal sealed class X2SandMachine : X2RoomEnemy, ICameraShakeSource
{
    private enum Phase { Setup, Waiting, Breaking, Complete }
    private Phase phase;
    private int delay, command;
    private SteppedShakeControl shake = new();

    protected override string Sheet => string.Empty;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => new(-48, -48, 96, 96);
    public override bool OwnsWeaponCollisionPass => true;
    public override bool ReflectCrystalHunter => true;
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => new(shake.Offset, 0);

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheEntityAssets<SmallHealthRecover>();
        Engine.PrecacheEntityAssets<BigHealthRecover>();
        Engine.PrecacheEntityAssets<SmallAmmoRecover>();
        Engine.PrecacheEntityAssets<BigAmmoRecover>();
        Engine.PrecacheEntityAssets<LifeUp>();
    }

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 7 || subtype != 0 ||
            engine.CurrentLevelPackage?.NativeControllersEnabled == false) return null!;
        X2EnemyFactories.EnsureDispatcher(engine);
        var receiver = engine.Entities.Create<X2SandMachine>(new { Origin = origin }).Target;
        receiver.Place();
        return receiver;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        phase = Phase.Setup;
        delay = command = 0;
        shake.Begin(0, 3, 1);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites) return;
        switch (phase)
        {
            case Phase.Setup:
                Health = 10;
                HitResponse = HitResponse.ACCEPT;
                phase = Phase.Waiting;
                return;
            case Phase.Waiting:
                FirstX2Weapon()?.Hit(this);
                return;
            case Phase.Complete:
                PaletteAnimation.CompleteOstrichSand(this);
                Kill();
                return;
        }

        // $08:F702 counts the first call. Each subsequent strip waits
        // another two calls, with both bursts still issued after the last.
        if (delay == 0)
        {
            shake.Begin(120, 3, 1);
            delay = 120;
        }
        shake.Advance();
        if (--delay == 0)
        {
            delay = 2;
            ApplyStrip(command++);
            if (command == 7)
            {
                phase = Phase.Complete;
                for (int i = 0; i < 3; i++) RollPickup();
            }
        }
        int clock = Dispatcher.CurrentLogicCounter;
        Burst(clock);
        Burst(clock);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (phase != Phase.Waiting || damage <= 0) return false;
        // $06:F47C, class $17. $25 belongs to the released vehicle,
        // distinct from its ordinary fired shots and from an enemy rider.
        if (attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true,
            WeaponGame: OriginalGame.X2, NativeWeaponIndex: 4 or 0x25 } attack)
        {
            damage = attack.NativeWeaponIndex == 4 ? 16 : 127;
            return base.OnTakeDamage(attacker, ref damage);
        }
        HitResponse = HitResponse.REFLECT;
        try { return base.OnTakeDamage(attacker, ref damage); }
        finally { HitResponse = HitResponse.ACCEPT; }
    }

    protected override bool OnBreak()
    {
        if (phase == Phase.Waiting && Health == 0)
        {
            phase = Phase.Breaking;
            HitResponse = HitResponse.IGNORE;
        }
        return false;
    }

    private void Burst(int clock)
    {
        if ((clock & 15) == 0)
            PlayNativeSound((Engine.RNG.NextValue() & 1) == 0 ? (byte)0x23 : (byte)0x26, "Sand machine destruction");
        if ((clock & 3) != 0) return;
        int x = (Engine.RNG.NextValue() & 63) - 32;
        int y = (Engine.RNG.NextValue() & 63) - 32;
        Dispatcher.SpawnSilentExplosion(PixelOrigin + (x, y));
    }

    private void RollPickup()
    {
        // Row one at $06:B09E. The draw precedes the allocation attempt.
        byte roll = (byte)Engine.RNG.NextValue();
        if (roll < 145) Item.DropX2Health(Engine, PixelOrigin, large: roll >= 60);
        else if (roll < 240) Item.DropX2Ammo(Engine, PixelOrigin, large: roll >= 195);
        else X2RowZeroDrop.SpawnItem(Engine, PixelOrigin, 5);
    }

    private static void ApplyStrip(int index)
    {
        // Stage 07 commands $04:E4B2..E507 carry absolute map coordinates.
        // Command one restores the floor. The other six use zero-map strips.
        if (Engine.World?.ForegroundLayout is not { } layout || layout.Width < 4240 || layout.Height < 5088)
            return;
        var blank = Engine.ResolveLevelMap("ForegroundTilemap", 0);
        for (int i = 0; i < 8; i++)
        {
            if (index == 0)
            {
                layout.SetMapLocal(new Vector(4160, 4864 + 16 * i) + Consts.WORLD_OFFSET, blank);
                layout.SetMapLocal(new Vector(4176, 4864 + 16 * i) + Consts.WORLD_OFFSET, blank);
            }
            else
            {
                var cell = new Vector(4112 + 16 * i, 5088 - 16 * index) + Consts.WORLD_OFFSET;
                var map = index == 1 ? Engine.ResolveLevelMap("ForegroundTilemap", i + 15) : blank;
                layout.SetMapLocal(cell, map);
            }
        }
    }
}
