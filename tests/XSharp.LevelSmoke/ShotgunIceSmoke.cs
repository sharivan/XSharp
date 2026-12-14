using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using Keys = XSharp.Engine.Keys;

internal static class ShotgunIceSmoke
{
    public static int Run(BaseEngine engine, Action<Keys> input)
    {
        const string id = BaseEngine.ShotgunIceWeaponId;
        static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
        void Tick(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        X1ShotgunIceWeapon[] Shots() => engine.Entities.OfType<X1ShotgunIceWeapon>()
            .Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).ToArray();

        var player = engine.Player;
        engine.PlayerGodMode = true;
        Require(engine.LevelAssetsPrecached && player.Landed, "Expected grounded startup.");
        Require(engine.TryUnlockWeapon(id) && engine.TrySelectWeapon(id), "Missing Shotgun Ice.");
        foreach (var enemy in engine.Entities.OfType<Enemy>().Where(e => e.Alive).ToArray()) enemy.Kill();
        Tick(Keys.RIGHT);
        Tick();
        Tick(Keys.SHOT);
        var shot = Shots().Single();
        Require(!shot.Charged && engine.GetWeaponEnergy(id) == 6912, "Ordinary admission.");
        var start = shot.Origin;
        Tick();
        Require(shot.Origin.X == start.X + 8 && engine.Entities.OfType<X1ShotgunIceEffect>().Any(),
            $"Initial movement or trail failed at {start} -> {shot.Origin}.");
        shot.Reflect();
        Tick();
        Require(Shots().Count(w => w.FragmentNumber > 0) == 5, "Expected five reflected pieces.");
        for (int i = 0; i < 130; i++) Tick();
        Require(Shots().Length == 0, "Fan leaked.");
        for (int i = 0; i < 190; i++) Tick(Keys.SHOT);
        Tick();
        var sled = Shots().Single();
        Require(sled.Charged && engine.GetWeaponEnergy(id) == 6272, $"Sled or energy {engine.GetWeaponEnergy(id)}.");
        int wait = 0;
        while (sled.CollisionData != CollisionData.SOLID && wait++ < 100) Tick();
        Require(wait >= 50 && wait < 100, $"Sled failed to land at {sled.Origin} after {wait}.");
        for (int i = 0; i < 10; i++) Tick(Keys.JUMP);
        for (int i = 0; i < 10; i++) Tick(Keys.RIGHT);
        for (int i = 0; i < 30 && !player.Landed; i++) Tick();
        Require(player.Landed && (player.Hitbox.Bottom - sled.Hitbox.Top).Abs <= 1,
            $"Mount failed at {player.Origin}, bottom {player.Hitbox.Bottom} on {sled.Origin}, top {sled.Hitbox.Top}.");
        var x = player.Origin.X;
        var sx = sled.Origin.X.Floor();
        for (int i = 0; i < 22; i++) Tick();
        Require(player.Landed && player.Origin.X > x && player.Origin.X - x == sled.Origin.X.Floor() - sx,
            $"Carry failed from {x} to {player.Origin}, sled {sx} to {sled.Origin}.");
        for (int i = 0; i < 6; i++) Tick(Keys.JUMP);
        Require(!player.Landed && player.Velocity.Y < 0, "Jump failed.");
        sled.Reflect();
        Tick();
        Require(engine.Entities.OfType<X1ShotgunIceEffect>().Count(p => p.DebrisIndex >= 0) == 6, "Missing debris.");
        Console.WriteLine($"Shotgun Ice passed. Landing {wait}, rider travel {player.Origin.X - x}.");
        return 0;
    }
}
