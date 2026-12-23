using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using Keys = XSharp.Engine.Keys;

internal static class SpinningBladeSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        const string id = BaseEngine.SpinningBladeWeaponId;
        void Tick(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        X3SpinningBladeWeapon[] Shots() => engine.Entities.OfType<X3SpinningBladeWeapon>()
            .Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).OrderBy(w => w.Part).ToArray();
        void Check(bool ok, string step)
        {
            if (!ok) throw new InvalidOperationException($"{step}, X={engine.Player.State}, shooting={engine.Player.Shooting}, energy={engine.GetWeaponEnergy(id)} " +
                string.Join(", ", Shots().Select(w => $"{w.Part} {w.Origin} frame={w.CurrentAnimation?.CurrentFrame}")));
        }
        Check(engine.Player.Landed && engine.TryUnlockWeapon(id) && engine.TrySelectWeapon(id), "selection");
        foreach (var enemy in engine.Entities.OfType<Enemy>().Where(e => e.Alive).ToArray()) enemy.Kill();
        Tick(Keys.RIGHT);
        Tick();
        for (int i = 0; i < 190; i++) Tick(Keys.SHOT);
        int before = engine.GetWeaponEnergy(id);
        Tick();
        Check(engine.GetWeaponEnergy(id) == before - 768, "charged debit");
        for (int i = 0; i < 21; i++) Tick();
        var shot = Shots();
        Check(shot.Length == 3 && shot[0].Part == BladePart.Disc && shot[1].Part == BladePart.Hub &&
            shot[2].Part == BladePart.Cable && shot[1].Leader == shot[0] && shot[2].Leader == shot[0] &&
            shot[0].Origin.X - shot[1].Origin.X == 80 && shot[0].Damage > 0 &&
            shot[1].Damage == 0 && shot[2].Damage == 0 && engine.Player.Shooting, "extension");
        Tick(Keys.UP);
        for (int i = 0; i < 16; i++) Tick();
        shot = Shots();
        Check(shot.Length == 3 && shot[0].Origin.Y == shot[1].Origin.Y - 80 &&
            shot[2].CurrentAnimation.CurrentFrame == 42 && shot[1].Origin == shot[2].Origin, "upper arc");
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
        for (int pass = 0; pass < 2; pass++)
        {
            for (int i = 0; i < 32; i++) Tick();
            shot = Shots();
            Check(shot.Length == 3 && shot[0].Origin.Y == shot[1].Origin.Y + 80 &&
                shot[2].CurrentAnimation.CurrentFrame == 58 && engine.Player.Shooting, "lower arc");
            for (int i = 0; i < 60; i++) Tick();
            Check(Shots().Length == 0 && !engine.Player.Shooting, "retraction");
            if (pass != 0) break;
            state.Position = 0;
            using var reader = new BinaryReader(state, System.Text.Encoding.UTF8, true);
            engine.Deserialize(reader);
        }
        Tick(Keys.LEFT);
        Tick();
        for (int i = 0; i < 190; i++) Tick(Keys.SHOT);
        Tick();
        for (int i = 0; i < 21; i++) Tick();
        shot = Shots();
        Check(shot.Length == 3 && shot[0].Origin.X == shot[1].Origin.X - 80, "left extension");
        Tick(Keys.DOWN);
        for (int i = 0; i < 16; i++) Tick();
        shot = Shots();
        Check(shot.Length == 3 && shot[0].Origin.Y == shot[1].Origin.Y + 80 &&
            shot[2].CurrentAnimation.CurrentFrame == 58 && engine.Player.Shooting, "downward turn");
        Console.WriteLine("Spinning Blade OK. Both facings, both turns, firing pose, retraction and state restore.");
        return 0;
    }
}
