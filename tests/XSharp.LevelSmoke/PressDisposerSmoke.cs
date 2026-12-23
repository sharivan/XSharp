using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class PressDisposerSmoke
{
    internal static int Run(BaseEngine engine, string file, Action<Keys> input)
    {
        engine.LoadLevel(LevelDefinition.FromFile(file, StageVariant.BitAndByteDestroyed), 3);
        int frame = 0;
        var player = engine.Player;
        var boss = engine.Entities.OfType<PressDisposer>().Single();
        var sounds = new List<byte>();
        engine.NativeSoundRequested += cue => sounds.Add(cue.Command);
        Until(() => player.Alive && player.Landed && !player.InputLocked && !player.PlayerSpawning, 500, "landing");
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle && d.Origin.Y > 1536 && d.Origin.Y < 1792);
        Require(!boss.Alive && !boss.Spawning, "early spawn");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 200, "opening"); }
        finally { input(Keys.NONE); }
        Until(() => boss.Alive && engine.BossBattle, 650, "admission");
        Require(engine.Boss == boss && engine.BossIntroducing && player.InputLocked &&
            boss.Room == new Vector(5632, 1536), "wrong room or boss");
        int start = frame;
        int ticks = sounds.Count(c => c == 0x15);
        Until(() => !engine.BossIntroducing, 100, "intro");
        Require(!player.InputLocked && boss.Health == 32 && sounds.Count(c => c == 0x15) == ticks + 32, "HP fill");
        Require(Floor() == CollisionData.RIGHT_CONVEYOR, "belt");
        engine.PlayerGodMode = true;
        Until(() => engine.Entities.OfType<PressDisposerShot>().Any(s => s.Alive && !s.IsCargo), 30, "nozzle");
        var first = engine.Entities.OfType<PressDisposerShot>().First(s => s.Alive && !s.IsCargo);
        var origin = first.Origin;
        Until(() => first.Origin.Y > origin.Y && first.Origin.X < origin.X, 5, "shot trajectory");
        Until(() => engine.Entities.OfType<PressDisposerShot>().Any(s => s.Alive && s.IsCargo), 80, "cargo");
        Until(() => first.Velocity == Vector.NULL_VECTOR, 90, "shot landing");
        Require(first.Alive && first.Origin.Y == boss.Room.Y + 187, "residue");
        Until(() => boss.Control.Phase == PressPhase.Down, 850, "slam");
        Require(boss.Control.Offset == 80 && sounds.Contains(0x49) &&
            boss.BackgroundCameraPosition == new Vector(3840, 1200), "impact");
        var nozzle = engine.Entities.OfType<PressDisposerPart>().Single(p => p.Alive && p.AcceptShots);
        player.Hurt(nozzle, 32);
        Require(boss.Control.NozzleHealth == 0 && boss.Health == 32, "independent nozzle");
        Until(() => boss.Control.Phase == PressPhase.Flooding, 320, "flood attack");
        Until(() => boss.SurfaceY == 199, 50, "liquid rise");
        Until(() => boss.Control.Flooded, 150, "flood completion");
        Require(boss.SurfaceY == 176 && engine.Entities.OfType<PressDisposerPart>()
            .Any(p => p.Visible && p.Origin == boss.Room + (0, 176)), "liquid layer");
        Require(Floor() != CollisionData.RIGHT_CONVEYOR && boss.Control.Timer == 50, "stopped belt");
        player.Hurt(boss, 32);
        Require(boss.Exploding && boss.Health == 0 && Floor() != CollisionData.RIGHT_CONVEYOR, "defeat");
        int defeat = frame;
        Until(() => !boss.Alive, 700, "explosion sequence");
        Require(!engine.Entities.OfType<PressDisposerPart>().Any(p => p.Alive) &&
            !engine.Entities.OfType<PressDisposerShot>().Any(p => p.Alive), "orphaned parts");
        Console.WriteLine($"Press Disposer OK. Admission {start}, defeat {defeat}, 32 HP ticks, flood, belt restored, cleanup {frame}.");
        return 0;

        CollisionData Floor() => engine.World.ForegroundLayout.GetMapFrom(boss.Room + (72, 200) + Consts.WORLD_OFFSET).CollisionData;
        void Until(Func<bool> condition, int limit, string name)
        {
            while (!condition() && limit-- > 0)
            {
                BaseEngine.RunSingleFrame();
                frame++;
            }
            Require(condition(), name);
        }
        void Require(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException($"{name} at {frame}, X={player.Origin} camera={engine.Camera.LeftTop} " +
                $"boss={boss.Origin} room={boss.Room} HP={boss.Health} phase={boss.Control.Phase} timer={boss.Control.Timer}.");
        }
    }
}
