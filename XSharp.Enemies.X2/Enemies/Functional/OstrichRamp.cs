using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;

namespace XSharp.Enemies.X2;

/// <summary>$29:97E7. A vertical obstruction becomes a one-in-two ramp.
/// The art is independent of the ten foreground cells below it.</summary>
internal sealed class OstrichRamp : X2RoomEnemy, IPlayerSolidContactSource
{
    internal const string SheetName = "X2 Ostrich Ramp";
    private enum Phase { Setup, Intact, Tipping, Ramp, Retire }
    private Phase phase;
    private ushort pattern;
    private bool converted;
    private int delay;
    private Direction contact;

    protected override string Sheet => SheetName;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override byte? OriginalObjectPalette => 4;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool ReflectCrystalHunter => true;
    protected override Box GetHitbox() => new(-8, -67, 16, 70);
    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact);

    [Precache]
    internal static void Precache()
    {
        const string path = "Objects/X2/OstrichRamp.bin";
        if (Engine.AssetExistsForPrecache(path))
            Engine.PrecacheObjectBank(path, [SheetName], 19, 3, 0, 0, 64, 1);
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
    }

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 7 ||
            engine.CurrentLevelPackage?.NativeControllersEnabled == false ||
            subtype is not (0 or 1 or 2 or 0x80)) return null!;
        X2EnemyFactories.EnsureDispatcher(engine);
        var wall = engine.Entities.Create<OstrichRamp>(new { Origin = origin }).Target;
        wall.pattern = subtype;
        wall.Place();
        return wall;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (Engine.GetPaletteByName(SheetName) != null) PaletteName = SheetName;
        phase = Phase.Setup;
        contact = Direction.NONE;
        delay = 0;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites) return;
        contact = Direction.NONE;
        if (phase == Phase.Retire)
        {
            RetireForProximity();
            return;
        }
        if (phase == Phase.Setup)
        {
            Origin -= (16, 0);
            Health = 15;
            phase = pattern == 0x80 || converted ? Phase.Ramp : Phase.Intact;
            if (phase == Phase.Intact) HitResponse = HitResponse.ACCEPT;
            return;
        }

        int left = Engine.Camera.Left.Floor(), top = Engine.Camera.Top.Floor();
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        if (X2ActorCulling.IsOutsideCamera(x, y, left, top))
        {
            Visible = false;
            phase = Phase.Retire;
            return;
        }

        switch (phase)
        {
            case Phase.Intact:
                FirstX2Weapon()?.Hit(this);
                // $29:9878 runs even if the preceding hit was lethal.
                RideChaser.ActiveBody(Engine)?.CheckWall(Hitbox);
                contact = X2MovingSolid.Probe(Engine.Player, PixelOrigin + (0, -32), 8, 35, out var push, out _);
                if (contact != Direction.NONE) Engine.Player.Origin += push;
                break;
            case Phase.Tipping:
                if (delay > 0) delay--;
                else
                {
                    ChangeForeground();
                    converted = true;
                    phase = Phase.Ramp;
                }
                break;
            case Phase.Ramp:
                Support(Engine.Player, x, y);
                break;
        }

        // $29:990A biases the wide visibility check only. The queue
        // stores the actor address and the restored X is used to draw.
        ShowPose(phase == Phase.Intact ? 0 : phase == Phase.Tipping ? 1 : 2);
        Visible = X2ActorCulling.IsInsideLargeDrawWindow(x + (phase == Phase.Ramp ? 32 : 0), y, left, top);
    }

    private void Support(Player? player, int x, int y)
    {
        if (player is not { Alive: true, Dying: false, NoClip: false }) return;
        int dx = player.Origin.X.Floor() - x;
        if (dx is < 1 or > 56) return;
        int target = y - 24 - dx / 2;
        if ((player.Origin.Y.Floor() - target) is < 1 or > 64) return;
        X2MovingSolid.SnapRampY(player, target);
        contact = Direction.DOWN;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        var row = X2CommonDamage.ClassThree;
        if (phase != Phase.Intact || damage <= 0 || attacker is not INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 } attack ||
            attack.NativeWeaponIndex >= row.Length) return false;
        int response = row[attack.NativeWeaponIndex];
        if (response != 0x80)
        {
            damage = response;
            return base.OnTakeDamage(attacker, ref damage);
        }
        HitResponse = HitResponse.REFLECT;
        try { return base.OnTakeDamage(attacker, ref damage); }
        finally { HitResponse = HitResponse.ACCEPT; }
    }

    protected override bool OnBreak()
    {
        if (phase == Phase.Intact && Health == 0)
        {
            HitResponse = HitResponse.IGNORE;
            phase = Phase.Tipping;
            delay = 4;
            PlayNativeSound(0x22, "Ostrich wall tipping");
        }
        return false;
    }

    private void ChangeForeground()
    {
        if (Engine.World?.ForegroundLayout is not { } layout) return;
        // $04:E518 and $04:E573, relative to the adjusted origin.
        ReadOnlySpan<int> maps = pattern == 0
            ? [0x1C, 0x1D, 0x1B, 0x23, 0x24, 0x25, 0x26, 0x314, 0x21, 0x22]
            : [0x1C, 0x1D, 0x2F, 0x27, 0x28, 0x29, 0x2A, 0x313, 0x2B, 0x2C];
        for (int i = 0; i < maps.Length; i++)
        {
            int x = i < 3 ? i + 2 : i < 8 ? i - 3 : i - 8;
            int y = i < 3 ? -2 : i < 8 ? -1 : 0;
            var cell = PixelOrigin + (16 * x, 16 * y) + Consts.WORLD_OFFSET;
            if (layout.BoundingBox.Contains(cell))
                layout.SetMapLocal(cell, Engine.ResolveLevelMap("ForegroundTilemap", maps[i]));
        }
    }
}
