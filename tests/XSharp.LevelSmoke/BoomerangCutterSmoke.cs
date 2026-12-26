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
        string[] expected = [
            "shotgun_ice", "chameleon_sting", "boomerang_cutter", "rolling_shield",
            "spin_wheel", "speed_burner", "strike_chain", "crystal_hunter", "bubble_splash",
            "tornado_fang", "gravity_well", "spinning_blade", "triad_thunder", "frost_shield",
            "acid_burst", "parasitic_bomb", "ray_splasher"
        ];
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
        // $82:8456 changes phase on movement 17 but $82:8479 first runs on 18.
        // Walk out of the launch position to create overlap on both movements.
        var home = engine.Player.Origin;
        Tick(Keys.SHOT);
        var crossing = Shots().Single();
        for (int i = 1; i <= 16; i++) Tick();
        engine.Player.Origin = crossing.Origin + (8, 0);
        Tick();
        Require(Shots().SingleOrDefault() == crossing && engine.GetWeaponEnergy(id) == 6912,
            $"Premature catch on movement 17, energy {engine.GetWeaponEnergy(id)}.");
        Tick();
        Require(Shots().Length == 0 && engine.GetWeaponEnergy(id) == 7168,
            $"No catch on movement 18, player {engine.Player.Origin}, blade {crossing.Origin}.");
        engine.Player.Origin = home;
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
        // Child admission can be deferred until after the first weapon pass.
        // Check actual submitted frames instead of recomputing them from the controller.
        var first = blades.Select(w => w.Origin.RoundToFloor()).ToArray();
        var launch = blades.Select(w => (w.Origin - w.Velocity).RoundToFloor()).ToArray();
        void CheckTrails(int marker, XSharp.Math.Fixed.Geometry.Vector[] expectedPositions)
        {
            var pending = engine.Entities.OfType<X1BoomerangCutterTrail>().Where(t => t.Alive).ToList();
            foreach (var position in expectedPositions)
            {
                var match = pending.Find(t => t.Origin == position && t.CurrentAnimation.CurrentFrame == 9 + marker);
                Require(match != null, $"Trail {marker} expected {position}, got " +
                    string.Join(", ", pending.Select(t => $"{t.Origin}/{t.CurrentAnimation.CurrentFrame}")));
                pending.Remove(match!);
            }
            Require(pending.Count == 0, "Unexpected additional trails.");
        }
        CheckTrails(9, launch);
        Tick();
        CheckTrails(10, first);
        Tick();
        CheckTrails(11, launch);
        // Snapshot during rotation, when both the velocity table and the delayed trail history matter.
        for (int i = 0; i < 13; i++) Tick();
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
        const string shieldId = BaseEngine.RollingShieldWeaponId;
        Require(engine.TrySelectWeapon(shieldId), "Shield selection.");
        Tick(Keys.SHOT);
        var orb = engine.Entities.OfType<X1RollingShieldWeapon>().Single(s => !s.MarkedToRemove);
        var muzzle = orb.Origin;
        for (int i = 0; i < 10; i++) Tick();
        Require(orb.Alive && !orb.Charged && orb.Origin.X > muzzle.X && engine.GetWeaponEnergy(shieldId) == 6912,
            $"Shield launch: {muzzle} -> {orb.Origin}, energy {engine.GetWeaponEnergy(shieldId)}.");
        for (int i = 0; i < 160 && orb.Alive; i++) Tick();
        Require(!orb.Alive, "Shield did not leave the screen.");
        for (int i = 0; i < 190; i++) Tick(Keys.SHOT);
        Require(engine.GetWeaponEnergy(shieldId) == 6656, "Holding Shot should emit one ordinary orb.");
        Tick();
        Require(engine.GetWeaponEnergy(shieldId) == 6144, "Release should cost two additional units.");
        for (int i = 0; i < 45; i++) Tick();
        var shield = engine.Entities.OfType<X1RollingShieldWeapon>().Single(s => s.Alive);
        Require(shield.Charged && shield.Origin == engine.Player.Origin && shield.Damage > 0,
            $"Charged={shield.Charged}, center={shield.Origin}, player={engine.Player.Origin}, damage={shield.Damage}.");
        using var pulsing = new MemoryStream();
        using (var writer = new BinaryWriter(pulsing, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
        (string Name, bool Visible, int Frame) ObserveShield()
        {
            Tick();
            return (shield.PaletteName, shield.Visible, shield.CurrentAnimation.CurrentFrame);
        }
        var cycle = Enumerable.Range(0, 13).Select(_ => ObserveShield()).ToArray();
        Require(cycle.Select(s => s.Name).Distinct().Count() == 5 && cycle[0] == cycle[10],
            "Expected all five shield palettes and a ten-tick cycle.");
        pulsing.Position = 0;
        using (var reader = new BinaryReader(pulsing, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
        shield = engine.Entities.OfType<X1RollingShieldWeapon>().Single(s => s.Alive);
        foreach (var expectedFrame in cycle)
            Require(ObserveShield() == expectedFrame, "Shield palette, blink or frame changed after restore.");
        shield.Reflect();
        for (int i = 0; i < 14; i++) Tick();
        Require(!shield.Alive, "Shield did not dissipate.");
        engine.PlayerGodMode = false;
        const string stingId = BaseEngine.ChameleonStingWeaponId;
        Require(engine.TrySelectWeapon(stingId) && !engine.Player.IsDamageImmune, "Sting needs a vulnerable player.");
        Tick(Keys.SHOT);
        for (int i = 0; i < 21; i++) Tick();
        var rays = engine.Entities.OfType<X1ChameleonStingWeapon>()
            .Where(w => w.Alive && w.FragmentNumber != 0).OrderBy(w => w.FragmentNumber).ToArray();
        Require(rays.Length == 3 && rays[0].Velocity.Y == 0 && rays[1].Velocity.Y == -3 &&
            rays[2].Velocity.Y == 3 && rays.All(w => w.Velocity.X == 6), $"Sting split count {rays.Length}.");
        for (int i = 0; i < 60; i++) Tick();
        for (int i = 0; i < 190; i++) Tick(Keys.SHOT);
        Tick();
        X1ChameleonStingWeapon Cloak() => engine.Entities.OfType<X1ChameleonStingWeapon>().Single(w => w.Alive && w.Charged);
        Require(engine.Player.Camouflaged && Cloak().ProtectionRemaining == 480 &&
            engine.GetWeaponEnergy(stingId) == 5888, $"Sting protection={engine.Player.Camouflaged}, energy={engine.GetWeaponEnergy(stingId)}.");
        var hp = engine.Player.Health;
        Cloak().Hurt(engine.Player, 2);
        Require(engine.Player.Health == hp && engine.Player.IsDamageImmune, "Cloaked player took damage.");
        for (int i = 0; i < 133; i++) Tick();
        using var cloaked = new MemoryStream();
        using (var writer = new BinaryWriter(cloaked, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
        Require(engine.TrySelectWeapon(shieldId) && !engine.Player.IsDamageImmune, "Switch did not release protection.");
        cloaked.Position = 0;
        using (var reader = new BinaryReader(cloaked, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
        Require(engine.Player.Camouflaged && Cloak().ProtectionRemaining == 347, "Cloak timer lost after restore.");
        for (int i = 0; i < 346; i++) Tick();
        Require(engine.Player.Camouflaged && Cloak().ProtectionRemaining == 1, "Cloak expired early.");
        Tick();
        Require(!engine.Player.Camouflaged && !engine.Player.IsDamageImmune, "Cloak lasted too long.");
        inventory.Set("boomerang_cutter,frost_shield", force: true);
        Require(engine.TrySelectWeapon("frost_shield"), "Cross-game selection.");
        engine.LoadLevel(engine.CurrentLevelDefinition);
        for (int i = 0; i < 420; i++) Tick();
        Require(inventory.String == "boomerang_cutter,frost_shield" && engine.SelectedSpecialWeapon?.Id == "frost_shield" &&
            engine.GetWeaponEnergy(id) == 6656, "Level reload changed inventory, selection or ammunition.");
        Console.WriteLine($"PASS {expected.Length} weapons, Sting split and cloak restore, Rolling Shield shots, Cutter return, cargo, charged blades, trail replay and inventory reload.");
        return 0;
    }
}
