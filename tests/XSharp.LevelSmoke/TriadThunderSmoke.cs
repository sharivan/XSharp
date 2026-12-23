using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using Keys = XSharp.Engine.Keys;

internal static class TriadThunderSmoke
{
    public static int Run(BaseEngine engine, Action<Keys> input)
    {
        const string id = BaseEngine.TriadThunderWeaponId;
        static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
        void Tick(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        X3TriadThunderWeapon[] Shots(int actor) => engine.Entities.OfType<X3TriadThunderWeapon>()
            .Where(w => !w.MarkedToRemove && w.Actor == actor && (w.Alive || w.Spawning)).OrderBy(w => w.PartIndex).ToArray();

        engine.PlayerGodMode = true;
        Require(engine.LevelAssetsPrecached && engine.Player.Landed, "Expected grounded startup.");
        // $04:B6D6 selects $100 + weapon. Check the first armor color
        // and the binding itself before running another gameplay update.
        var buster = engine.Player.Palette;
        foreach (var (weapon, color) in new (string Id, int Color)[]
        {
            ("triad_thunder", 0x4F9A), ("gravity_well", 0x531C), ("spinning_blade", 0x6318),
            ("frost_shield", 0x7E3A), ("tornado_fang", 0x1EDE)
        })
        {
            Require(engine.TryUnlockWeapon(weapon) && engine.TrySelectWeapon(weapon), $"Missing X3 weapon {weapon}.");
            var palette = engine.Player.Palette;
            var name = engine.SelectedSpecialWeapon?.PlayerPaletteName;
            Require(name != null && palette != null && palette != buster && palette == engine.GetPaletteByName(name),
                $"Player palette missing for {weapon}.");
            Require(palette!.GetColor(4) == new XSharp.Graphics.Color((color & 31) * 8,
                (color >> 5 & 31) * 8, (color >> 10 & 31) * 8, 255), $"Incorrect player color for {weapon}.");
        }
        Require(engine.TrySelectWeapon(null!) && engine.Player.Palette == buster, "Buster palette was not restored.");
        Require(engine.TrySelectWeapon(id), "Missing X3 Triad Thunder.");
        foreach (var enemy in engine.Entities.OfType<Enemy>().Where(e => e.Alive).ToArray()) enemy.Kill();
        Tick(Keys.RIGHT);
        Tick();
        Tick(Keys.SHOT);
        Require(Shots(9).Length == 3 && engine.GetWeaponEnergy(id) == 6912, "Ordinary admission.");
        for (int i = 1; i <= 76; i++)
        {
            Tick();
            var nodes = Shots(9);
            Require(nodes.Length == 3 && nodes.All(n => (n.Damage > 0) == (i >= 8 && i < 76)), $"Node contact at {i}.");
            var arcs = Shots(27);
            if (i == 37) Require(arcs.Length == 0, "Early arc.");
            if (i == 38) Require(arcs.Length == 3 && arcs.All(a => a.PartIndex < 3), "Connecting arcs.");
            if (i == 76) Require(arcs.Length == 3 && arcs.All(a => a.PartIndex >= 16), "Outgoing arcs.");
        }
        for (int i = 0; i < 180; i++) Tick();
        Require(Shots(9).Length == 0 && Shots(27).Length == 0, "Ordinary cleanup.");
        int before = engine.GetWeaponEnergy(id);
        for (int i = 0; i < 190; i++) Tick(Keys.SHOT);
        Require(engine.GetWeaponEnergy(id) == before - 768, $"Repeat cost {before - engine.GetWeaponEnergy(id)}.");
        Tick();
        Require(Shots(18).Length == 1 && Shots(15).Length == 2, "Missing charged cast.");
        using var saved = new MemoryStream();
        for (int i = 1; i <= 212; i++)
        {
            Tick(Keys.RIGHT);
            if (i == 212) break;
            var field = Shots(18).Single();
            Require((field.Damage > 0) == (i >= 25 && i <= 210), $"Field contact at {i}.");
            // SteppedShakeControl toggles on the request tick, then displays on the following tick.
            if (i >= 25 && i <= 210)
                Require(field.CameraShakeOffset.Y == ((i - 25) % 8 is 1 or 3 ? 3 : 0), $"Camera pulse at {i}.");
            if (i == 70)
                using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
                    engine.Serialize(writer);
            if (i == 83) Require(Shots(15).All(w => !w.Visible), "Early ground release.");
            if (i == 84) Require(Shots(15).Count(w => w.Visible && w.Damage > 0) == 2, "Ground launch.");
            if (i == 86) Require(Shots(15).Length == 2 && Shots(15)[0].Origin.X < Shots(15)[1].Origin.X, "Ground separation.");
        }
        Require(Shots(18).Length == 0, "Field cleanup.");
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        for (int i = 71; i <= 84; i++) Tick(Keys.RIGHT);
        Require(Shots(15).Count(w => w.Visible && w.Damage > 0) == 2 && Shots(18).Single().Casting, "Cast lost across restore.");
        for (int i = 0; i < 280; i++) Tick();

        // Break a satellite rather than the leader. All three connected
        // arcs at images 13/19/13 have three fragments each.
        Tick(Keys.SHOT);
        for (int i = 0; i < 44; i++) Tick();
        Require(Shots(27).Length == 3, "No live triangle.");
        Shots(9)[1].Kill();
        Tick();
        var fragments = engine.Entities.OfType<X3TriadParticle>().Where(p => p.Alive || p.Spawning).ToArray();
        Require(fragments.Length == 9, $"Expected nine scatter particles, got {fragments.Length}.");
        Require(Shots(9).All(n => n.Damage == 0), "Remaining nodes kept damage after link loss.");
        Tick();
        Require(fragments.All(p => p.Velocity == p.LaunchVelocity && p.CurrentAnimation.CurrentFrame is 40 or 41),
            "Fragment service lost motion or selector.");
        for (int i = 0; i < 150; i++) Tick();
        Require(!engine.Entities.OfType<X3TriadParticle>().Any(p => p.Alive), "Scatter cleanup.");

        for (int i = 0; i < 190; i++) Tick(Keys.SHOT);
        for (int i = 0; i < 6; i++) Tick(Keys.JUMP | Keys.SHOT);
        Require(!engine.Player.Landed, "Air cast needs an airborne player.");
        using var air = new MemoryStream();
        using (var writer = new BinaryWriter(air, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        void RestoreAir()
        {
            air.Position = 0;
            using var reader = new BinaryReader(air, System.Text.Encoding.UTF8, true);
            engine.Deserialize(reader);
        }
        // Isolate the updraft flag from actual displacement. The turbine's
        // position and velocity behavior is tested in CommonEnemyIntegrationTests.
        int balance = engine.GetWeaponEnergy(id);
        engine.Player.SetUpdraft(engine.Player, true);
        Tick(Keys.JUMP);
        Require(Shots(18).Length == 0 && engine.GetWeaponEnergy(id) == balance, "Wind admitted charged attack.");
        RestoreAir();
        Tick(Keys.JUMP);
        Require(Shots(18).Length == 1 && engine.GetWeaponEnergy(id) < balance, "Air admission.");
        engine.Player.SetUpdraft(engine.Player, true);
        for (int i = 0; i < 4; i++) Tick();
        Require(Shots(18).Length == 0 && Shots(15).Length == 0, "Updraft failed to cancel the waiting field.");
        RestoreAir();
        Tick(Keys.JUMP);
        int airborne = 0;
        while (!engine.Player.Landed && airborne++ < 120)
        {
            Require(Shots(18).Single().Damage == 0, "Air cast released before landing.");
            Tick();
        }
        Require(engine.Player.Landed && airborne > 0, "Air cast failed to land.");
        for (int i = 0; i < 20; i++) Tick();
        Require(Shots(18).Single().Damage == 0, "Air time advanced the ground timer.");
        engine.Player.NoClip = true;
        for (int i = 0; i < 4; i++) Tick();
        Require(Shots(18).Length == 0 && Shots(15).Length == 0, "Interrupted cast retained field or ground arcs.");
        Console.WriteLine("PASS Triad Thunder ordinary, repeats, charged markers, shake, restore, link loss, air cast, wind and interruption.");
        return 0;
    }
}
