using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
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
        Require(engine.TryUnlockWeapon(id) && engine.TrySelectWeapon(id), "Missing X3 Triad Thunder.");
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
        for (int i = 1; i <= 211; i++)
        {
            Tick(Keys.RIGHT);
            if (i == 211) break;
            var field = Shots(18).Single();
            Require((field.Damage > 0) == (i >= 25 && i < 210), $"Field contact at {i}.");
            // SteppedShakeControl toggles on the request tick, then displays on the following tick.
            if (i >= 25 && i < 210)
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
        Console.WriteLine("PASS Triad Thunder ordinary, repeats, charged markers, shake and restore.");
        return 0;
    }
}
