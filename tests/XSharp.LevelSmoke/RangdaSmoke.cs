using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Bosses.X1;
using Stage = XSharp.Bosses.X1.RangdaRoom.Stage;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class RangdaSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 10 || engine.CurrentCheckpoint?.Point != 3)
            throw new InvalidOperationException("Use X1/10 checkpoint 3.");
        const int left = 5120, top = 0;
        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Boss as RangdaRoom ?? throw new InvalidOperationException("No final boss.");
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.Origin.X == left - 8);
        int frame = 0;
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 200, "X did not reach the final door."); }
        finally { input(Keys.NONE); }
        Until(() => engine.BossBattle, 520, "Door did not start battle.");
        int admission = frame;
        Until(() => boss.HealthFilling, 150, "No fill.");
        int fill = frame;
        Require(player.InputLocked && camera.LeftTop == new Vector(left, top), "Room not locked during fill.");
        Until(() => !engine.BossIntroducing, 70, "No battle.");
        int battle = frame;
        Require(boss.Health == 32 && !player.InputLocked && engine.BossBattle, "Incorrect release.");
        Require(fill - admission == 33 && battle - fill == 65, "Wrong introduction cadence.");
        player.GodMode = true;
        var parts = Parts();
        Require(parts.Length == 3 && parts.Count(p => p.IsNose) == 1 &&
            parts.All(p => p.Health == (p.IsNose ? 12 : 10) && !p.AcceptShots), "Invalid components.");
        var probe = new Probe { NativeWeaponIndex = 8 };
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe, true);
        foreach (var part in parts) probe.Hurt(part, 1);
        Require(parts.Sum(p => p.Health.Floor()) == 32, "Closed parts accepted damage.");
        Until(() => Parts().Any(p => p.AcceptShots && !p.IsNose), 55, "No active eye.");
        var eye = Parts().Single(p => p.AcceptShots);
        BusterLemon lemon = engine.Entities.Create<BusterLemon>(new
        {
            Shooter = player, Origin = eye.Origin, InitialDirection = Direction.RIGHT
        });
        lemon.Spawn();
        Until(() => eye.Health < 10, 6, "Real buster missed exposed eye.");
        probe.Hurt(eye, 1);
        Tick();
        Require(eye.Health == 9 && boss.Health == 31 && eye.Cooldown > 0, "Component damage or cooldown.");
        Until(() => boss.Phase == Stage.Closing, 1300, "No walls.");
        int closing = frame;
        for (int i = 0; i < 35; i++) Tick();
        Require(engine.Entities.OfType<RangdaWall>().Count(w => w.Alive) == 2, "Missing moving walls.");
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, Encoding.UTF8, true)) engine.Serialize(writer);
        stream.Position = 0;
        using (var reader = new BinaryReader(stream, Encoding.UTF8, true)) engine.Deserialize(reader);
        player = engine.Player;
        camera = engine.Camera;
        boss = (RangdaRoom)engine.Boss;
        Require(boss.Phase == Stage.Closing, "Missing wall state after restore.");
        Until(() => Parts().Any(p => p.IsNose && p.AcceptShots), 145, "No vulnerable nose.");
        int nose = frame;
        Require(player.Origin.X >= left + 80 && player.Origin.X < left + 176, "Wall left X inside the geometry.");
        for (int row = 1; row <= 11; row++)
        {
            CheckMap(4, row, 601);
            CheckMap(11, row, 599);
        }
        Until(() => boss.Phase == Stage.Opening, 1200, "Nose never returned.");
        Until(() => boss.Phase == Stage.Choose, 90, "No reopening.");
        int restored = frame;
        foreach (bool east in new[] { false, true })
            for (int col = 1; col <= 4; col++)
                for (int row = 0; row < 11; row++)
                    CheckMap(east ? 15 - col : col, row + 1, RangdaWall.RestoredMap(col, east, row));

        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        probe.NativeWeaponIndex = 4;
        Until(() =>
        {
            foreach (var part in Parts().Where(p => p.AcceptShots)) probe.Hurt(part, 1);
            return boss.Phase == Stage.Pause;
        }, 1100, "Failed to defeat all parts.");
        int retired = frame;
        Require(boss.Health == 0, "Health did not reach zero.");
        for (int x = 5; x <= 10; x++) CheckMap(x, 13, 4);
        Until(() => defeats > 0, 560, "Missing victory.");
        Require(defeats == 1 && frame - retired == 549 && !Parts().Any(), "Wrong defeat sequence.");
        Console.WriteLine(JsonSerializer.Serialize(new { rangda = true, admission, fill, battle, closing, nose, restored, retired, frame }));

        RangdaPart[] Parts() => engine.Entities.OfType<RangdaPart>().Where(p => p.Alive && !p.MarkedToRemove).ToArray();

        void CheckMap(int x, int y, int id) =>
            Require(engine.World.ForegroundLayout.GetMapFrom(boss.At(16 * x, 16 * y)) ==
                engine.ResolveLevelMap("ForegroundTilemap", id), $"Wrong map at {x},{y}.");
        return 0;

        void Until(Func<bool> condition, int budget, string message)
        {
            while (!condition() && budget-- > 0) Tick();
            Require(condition(), message);
        }

        void Tick()
        {
            BaseEngine.RunSingleFrame();
            frame++;
            Require(ReferenceEquals(player, engine.Player) && player.Alive && !player.Dying, "Died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException($"{message} Frame {frame}, X={player.Origin}, camera={camera.LeftTop}, " +
                $"boss={engine.Boss?.GetType().Name}, active={boss.Alive}, origin={boss.Origin}, hp={boss.Health}, phase={boss.Phase}, parts={string.Join("/", Parts().Select(p => $"{p.Origin} {p.Health} {p.CurrentAnimationName}"))}.");
        }
    }

    private sealed class Probe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex { get; set; }
    }
}
