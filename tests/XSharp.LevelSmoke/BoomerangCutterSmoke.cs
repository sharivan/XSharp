using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using Keys = XSharp.Engine.Keys;

internal static class BoomerangCutterSmoke
{
    public static int Run(BaseEngine engine, Action<Keys> input)
    {
        const string id = BaseEngine.BoomerangCutterWeaponId;
        static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
        void Tick(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        X1BoomerangCutterWeapon[] Shots() => engine.Entities.OfType<X1BoomerangCutterWeapon>()
            .Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).ToArray();

        engine.PlayerGodMode = true;
        Require(engine.LevelAssetsPrecached && engine.Player.Landed, "Expected grounded startup.");
        string[] expected = ["shotgun_ice", "boomerang_cutter", "spin_wheel", "speed_burner", "strike_chain",
            "crystal_hunter", "tornado_fang", "gravity_well", "triad_thunder", "frost_shield"];
        foreach (string weapon in expected)
        {
            Require(engine.TrySelectWeapon(weapon), "Missing from all: " + weapon);
            Tick();
            Require(engine.SelectedSpecialWeapon?.Id == weapon, "Selection changed: " + weapon);
        }
        Require(engine.TrySelectWeapon(id), "Cutter selection.");
        foreach (var enemy in engine.Entities.OfType<Enemy>().Where(e => e.Alive).ToArray()) enemy.Kill();
        Tick(Keys.RIGHT);
        Tick();
        Tick(Keys.SHOT);
        var normal = Shots().Single();
        Require(engine.GetWeaponEnergy(id) == 6912 && !normal.Charged, "Initial cost.");
        var start = normal.Origin;
        for (int i = 0; i < 18; i++) Tick();
        Require(normal.Origin == start + (81, 0), $"Straight flight {start} -> {normal.Origin}.");
        Tick();
        Require(normal.Origin.Y < start.Y, "No turn.");
        for (int i = 0; i < 120 && Shots().Length != 0; i++) Tick();
        Require(Shots().Length == 0 && engine.GetWeaponEnergy(id) == 7168, $"Catch energy {engine.GetWeaponEnergy(id)}.");
        var item = engine.DropSmallHealthRecover(engine.Player.Origin + (48, 0), 400);
        item.Static = true;
        Tick();
        Tick(Keys.SHOT);
        bool moved = false;
        for (int i = 0; i < 150 && Shots().Length != 0; i++)
        {
            Tick();
            if (item.Origin.X > engine.Player.Origin.X + 60) moved = true;
        }
        Require(moved && item.Collected && Shots().Length == 0 && engine.GetWeaponEnergy(id) == 7168,
            $"Cargo moved={moved}, collected={item.Collected}, at {item.Origin}, energy={engine.GetWeaponEnergy(id)}.");
        for (int i = 0; i < 190; i++) Tick(Keys.SHOT);
        Tick();
        var blades = Shots();
        Require(blades.Length == 4 && blades.All(w => w.Charged) && engine.GetWeaponEnergy(id) == 6656,
            $"Charged group {blades.Length}, energy {engine.GetWeaponEnergy(id)}.");
        Tick();
        Require(engine.Entities.OfType<X1BoomerangCutterTrail>().Count(t => t.Alive) == 4, "Missing trails.");
        for (int i = 0; i < 140; i++) Tick();
        Require(Shots().Length == 0 && !engine.Entities.OfType<X1BoomerangCutterTrail>().Any(t => t.Alive), "Cleanup.");
        Console.WriteLine("PASS all ten weapons, Cutter return and refund, charged blades, trails and cleanup.");
        return 0;
    }
}
