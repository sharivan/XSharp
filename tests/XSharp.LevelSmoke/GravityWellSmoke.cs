using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using Keys = XSharp.Engine.Keys;

internal static class GravityWellSmoke
{
    public static int Run(BaseEngine engine, Action<Keys> input)
    {
        const string id = BaseEngine.GravityWellWeaponId;
        static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
        void Tick(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        X3GravityWellWeapon[] Shots() => engine.Entities.OfType<X3GravityWellWeapon>()
            .Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).ToArray();
        engine.PlayerGodMode = true;
        Require(engine.LevelAssetsPrecached && engine.Player.Landed, "Expected grounded startup.");
        Require(engine.TryUnlockWeapon(id) && engine.TrySelectWeapon(id), "Missing X3 Gravity Well.");
        foreach (var enemy in engine.Entities.OfType<Enemy>().Where(e => e.Alive).ToArray()) enemy.Kill();
        Tick(Keys.RIGHT);
        Tick();
        Tick(Keys.SHOT);
        var first = Shots().Single();
        Require(!first.Charged && first.Visible && engine.GetWeaponEnergy(id) == 6912, "Ordinary shot admission.");
        var start = first.Origin;
        for (int i = 0; i < 60; i++) Tick(i == 20 ? Keys.SHOT : Keys.NONE);
        Require(Shots().Single() == first && first.Origin.X > start.X && first.FieldActive &&
            engine.GetWeaponEnergy(id) == 6912, "Travel, expansion or duplicate debit.");
        for (int i = 0; i < 240 && Shots().Length != 0; i++) Tick();
        Require(Shots().Length == 0, "Return failed.");
        // Initial press launches an ordinary well. Keep charging until its return.
        for (int i = 0; i < 320; i++) Tick(Keys.SHOT);
        Require(Shots().Length == 0, "Previous field still present at charge release.");
        int before = engine.GetWeaponEnergy(id);
        Tick();
        var charged = Shots().Single();
        Require(charged.Charged && !charged.Visible && engine.GetWeaponEnergy(id) == before - 256, $"Charged={charged.Charged}, visible={charged.Visible}, debit={before - engine.GetWeaponEnergy(id)}.");
        for (int i = 0; i < 35; i++) Tick();
        Require(!charged.Visible, "Early release.");
        Tick();
        Require(charged.Visible && charged.Origin.Y.Floor() == engine.Player.Origin.Y.Floor() - 44, "Grounded cast marker.");
        for (int i = 0; i < 60 && !charged.FieldActive; i++) Tick();
        Require(charged.FieldActive && !charged.Visible, "Missing global field.");
        (int x, int y, byte selector, int image, bool visible)[] Particles() =>
            engine.Entities.OfType<X3GravityParticle>().Where(p => p.Alive && !p.MarkedToRemove)
                .Select(p => (p.Origin.X.RawValue, p.Origin.Y.RawValue, p.Selector, p.CurrentAnimation.CurrentFrame, p.Visible))
                .OrderBy(p => p.Item2).ToArray();
        for (int i = 1; i <= 13; i++)
        {
            Tick();
            Require(Particles().Length == i / 4, $"Particle cadence at tick {i}.");
        }
        var snapshot = Particles();
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        int Lifetime()
        {
            int ticks = 0;
            while (Shots().Length > 0 && ticks < 310) { Tick(); ticks++; }
            return ticks;
        }
        for (int i = 0; i < 9; i++) Tick();
        var later = Particles();
        int duration = Lifetime();
        Require(duration == 301 - 22, $"Charged lifetime {duration}.");
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require(snapshot.SequenceEqual(Particles()), "Lost particles on restore.");
        for (int i = 0; i < 9; i++) Tick();
        Require(later.SequenceEqual(Particles()), "Particle RNG, motion or animation diverged after restore.");
        Require(Shots().Single().FieldActive && duration == Lifetime(), "Lost active field on restore.");
        for (int i = 0; i < 21; i++) Tick();
        Require(Particles().Length == 0, "Particles did not retire.");
        Console.WriteLine("PASS Gravity Well admission, return, charged cast, particle cadence, expiry and save/restore.");
        return 0;
    }
}
