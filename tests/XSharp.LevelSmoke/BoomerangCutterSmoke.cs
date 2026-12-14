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
        // Snapshot during rotation, when both the velocity table and the delayed trail history matter.
        for (int i = 0; i < 15; i++) Tick();
        var inventory = engine.Console.Variables["player_weapons"];
        string owned = inventory.String;
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        (Type Kind, XSharp.Math.Fixed.Geometry.Vector Position, XSharp.Math.Fixed.Geometry.Vector Velocity, int Frame, bool Visible)[] Observe()
        {
            Tick();
            return Shots().Cast<XSharp.Engine.Entities.Sprite>()
                .Concat(engine.Entities.OfType<X1BoomerangCutterTrail>().Where(t => t.Alive))
                .Select(s => (s.GetType(), s.Origin, s.Velocity, s.CurrentAnimation.CurrentFrame, s.Visible))
                .ToArray();
        }
        var continuation = Enumerable.Range(0, 40).Select(_ => Observe()).ToArray();
        Require(continuation[0].Length == 8, "Expected four blades and four trails in the saved sequence.");
        inventory.Set("none", force: true);
        Require(engine.SelectedSpecialWeapon == null && inventory.String == "none", "Inventory removal.");
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require(inventory.String == owned && engine.SelectedSpecialWeapon?.Id == id &&
            engine.GetWeaponEnergy(id) == 6656, "Restoring the inventory changed selection or ammunition.");
        for (int i = 0; i < continuation.Length; i++)
            Require(continuation[i].SequenceEqual(Observe()), $"Blade or trail diverged at resumed tick {i + 1}.");
        for (int i = 0; i < 100; i++) Tick();
        Require(Shots().Length == 0 && !engine.Entities.OfType<X1BoomerangCutterTrail>().Any(t => t.Alive), "Cleanup.");
        inventory.Set("boomerang_cutter,frost_shield", force: true);
        Require(engine.TrySelectWeapon("frost_shield"), "Cross-game selection.");
        engine.LoadLevel(engine.CurrentLevelDefinition);
        for (int i = 0; i < 420; i++) Tick();
        Require(inventory.String == "boomerang_cutter,frost_shield" && engine.SelectedSpecialWeapon?.Id == "frost_shield" &&
            engine.GetWeaponEnergy(id) == 6656, "Level reload changed inventory, selection or ammunition.");
        Console.WriteLine("PASS all ten weapons, Cutter return, cargo, charged blades, trail replay and inventory reload.");
        return 0;
    }
}
