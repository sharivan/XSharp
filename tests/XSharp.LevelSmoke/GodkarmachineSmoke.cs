using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class GodkarmachineSmoke
{
    internal static int Run(BaseEngine engine, string file, Action<Keys> input)
    {
        engine.LoadLevel(LevelDefinition.FromFile(file, StageVariant.Original), 2);
        int frame = 0;
        var player = engine.Player;
        var boss = engine.Entities.OfType<Godkarmachine>().Single();
        var sounds = new List<byte>();
        engine.NativeSoundRequested += cue => sounds.Add(cue.Command);
        Until(() => player.Alive && player.Landed && !player.InputLocked && !player.PlayerSpawning, 500, "landing");
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle && d.Origin.Y > 1792 && d.Origin.Y < 2048);
        Require(!boss.Alive && !boss.Spawning, "early spawn");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 200, "opening"); }
        finally { input(Keys.NONE); }
        Until(() => boss.Alive && engine.BossBattle, 650, "admission");
        Require(engine.Boss == boss && engine.BossIntroducing && player.InputLocked &&
            boss.Room == new Vector(5632, 1792), "wrong room or boss");
        int start = frame;
        int ticks = sounds.Count(c => c == 0x15);
        Until(() => boss.Control.Phase == FusionPhase.Dialogue, 60, "arrival");
        Until(() => engine.Entities.OfType<X3CapsuleDialogueHUD>().Any(d => d.Alive && d.InitialMessageId == 0x4C), 8, "speaker");
        Require(engine.Entities.OfType<GodkarmachinePart>().Count(p => p.Alive) == 2, "pair");
        for (int i = 0; i < 1350 && boss.Control.Phase == FusionPhase.Dialogue; i++)
        {
            input((i & 1) == 0 ? Keys.JUMP : Keys.NONE);
            BaseEngine.RunSingleFrame();
            frame++;
        }
        input(Keys.NONE);
        Require(boss.Control.Phase != FusionPhase.Dialogue, "message close");
        Until(() => boss.Control.Phase == FusionPhase.Filling, 460, "merge");
        Require(boss.Visible && boss.Palette != null &&
            boss.BackgroundCameraPosition == new Vector(3840, 1536), "indexed body");
        Until(() => !engine.BossIntroducing, 80, "intro");
        Require(boss.Health == 32 && !player.InputLocked && sounds.Count(c => c == 0x15) == ticks + 32, "HP fill");
        engine.PlayerGodMode = true;
        Until(() => boss.Control.Phase != FusionPhase.Idle, 20, "first attack");
        Until(() => boss.Control.Phase == FusionPhase.Idle, 850, "first recovery");
        Require(!player.IsCaptured, "immune capture");
        player.Origin = boss.Room + (198, 175);
        Until(() => boss.Control.Phase == FusionPhase.Orbs, 62, "orb selection");
        Until(() => engine.Entities.OfType<GodkarmachineShot>().Count(p => p.Alive) == 2, 36, "orb pair");
        var orb = engine.Entities.OfType<GodkarmachineShot>().First(p => p.Alive);
        var origin = orb.Origin;
        Until(() => orb.Origin != origin, 34, "orb movement");
        Until(() => boss.Control.Phase == FusionPhase.Idle, 190, "orb recovery");
        player.Hurt(boss, 32);
        Require(boss.Exploding && boss.Health == 0, "defeat");
        int defeat = frame;
        Until(() => !boss.Alive, 700, "explosion sequence");
        Require(!engine.Entities.OfType<GodkarmachinePart>().Any(p => p.Alive) &&
            !engine.Entities.OfType<GodkarmachineShot>().Any(p => p.Alive), "orphaned parts");
        Console.WriteLine($"Godkarmachine OK. Admission {start}, dialogue, merge, 32 HP ticks, defeat {defeat}, cleanup {frame}.");
        return 0;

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
