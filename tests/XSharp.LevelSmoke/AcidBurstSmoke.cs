using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using Keys = XSharp.Engine.Keys;

internal static class AcidBurstSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        const string id = BaseEngine.AcidBurstWeaponId;
        void Tick(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        X3AcidBurstWeapon[] Shots() => engine.Entities.OfType<X3AcidBurstWeapon>()
            .Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).OrderBy(w => w.Part).ToArray();
        void Check(bool ok, string step)
        {
            if (!ok) throw new InvalidOperationException($"{step}, X={engine.Player.State}, energy={engine.GetWeaponEnergy(id)} " +
                string.Join(", ", Shots().Select(w => $"{w.Part} {w.Origin} {w.Velocity} dmg={w.Damage} frame={w.CurrentAnimation?.CurrentFrame}")));
        }
        engine.PlayerGodMode = true;
        Check(engine.Player.Landed && engine.TryUnlockWeapon(id) && engine.TrySelectWeapon(id), "selection");
        foreach (var enemy in engine.Entities.OfType<Enemy>().Where(e => e.Alive).ToArray()) enemy.Kill();
        if (engine.CurrentStage == 4)
        {
            engine.NoCameraConstraints = true;
            engine.Camera.FocusOn = null!;
            LevelAnimationSmoke.VisitX3WaterMarker(engine, 960);
            engine.Camera.SetOrigin((3100, 1024), false);
            engine.Player.Origin = (3040, 1040);
            engine.Player.Static = true;
            engine.Player.Direction = Direction.RIGHT;
            for (int i = 0; i < 3; i++) Tick();
        }
        else
        {
            Tick(Keys.RIGHT);
            Tick();
        }

        int energy = engine.GetWeaponEnergy(id);
        Tick(Keys.DOWN | Keys.SHOT);
        Check(Shots().Length == 1 && engine.GetWeaponEnergy(id) == energy - 256, "single shot");
        if (engine.CurrentStage != 4)
        {
            var ball = Shots().Single();
            Check(ball.Velocity.X == 0 && ball.Velocity.Y == 5 && ball.NativeWeaponIndex == 7, "downward shot");
            for (int i = 0; i < 10 && ball.Damage != 0; i++) Tick();
            Check(ball.Surface == AcidSurface.Floor && ball.Damage == 0 && ball.CurrentAnimation.CurrentFrame == 33, "floor");
            for (int i = 0; i < 20; i++) Tick();
            Check(Shots().Length == 1, "early fragments");
            Tick();
            var drops = Shots().Where(w => w.Part == AcidPart.Droplet).ToArray();
            Check(drops.Length == 4 && drops.All(w => w.NativeWeaponIndex == 24 && w.Damage == 0), "four fragments");
            for (int i = 0; i < 9; i++) Tick();
            Check(drops.All(w => w.Damage == 0), "fragment lock");
            Tick();
            Check(drops.All(w => w.Damage > 0), "armed fragments");
        }
        else Check(!Shots()[0].Visible && Shots()[0].Damage == 0, "submerged shot");

        for (int i = 0; i < 130 && Shots().Length != 0; i++) Tick();
        Check(Shots().Length == 0, "expired shot");
        for (int i = 0; i < 190; i++) Tick(Keys.SHOT);
        energy = engine.GetWeaponEnergy(id);
        Tick();
        Check(engine.GetWeaponEnergy(id) == energy - 512, "charged debit");
        var pair = Shots();
        if (engine.CurrentStage == 4)
        {
            Check(pair.Length == 1 && pair[0].Part == AcidPart.High && !pair[0].Visible && pair[0].Damage == 0, "dissolving");
            var origin = pair[0].Origin;
            for (int i = 0; i < 5; i++) Tick();
            Check(engine.Entities.OfType<X3FrostBubble>().Count(b => b.Alive && b.RiseVertically && b.Velocity.Y == -2) == 3,
                "vertical bubbles");
            for (int i = 5; i < 60; i++) Tick();
            Check(Shots().Length == 1 && pair[0].Origin == origin, "stationary underwater");
            Tick();
            Check(Shots().Length == 0, "dissolved");
        }
        else
        {
            Check(pair.Length == 2 && pair[0].Part == AcidPart.High && pair[1].Part == AcidPart.Low &&
                pair[0].Velocity == (FixedSingle.FromSubpixels(192), -5) && pair[1].Velocity == (2, -3) &&
                pair.All(w => w.NativeWeaponIndex == 16), "charged trajectories");
            for (int i = 0; i < 60 && Shots().Length == 2; i++) Tick();
            Check(Shots().Any(w => w.Part == AcidPart.Splash && w.Damage > 0 && w.NativeWeaponIndex == 16), "charged splash");
            for (int i = 0; i < 40; i++)
            {
                Tick();
                Check(!Shots().Any(w => w.Part == AcidPart.Droplet), "charged fragments");
            }
        }
        Console.WriteLine($"Acid Burst passed on X3/{engine.CurrentStage:D2}.");
        return 0;
    }
}
