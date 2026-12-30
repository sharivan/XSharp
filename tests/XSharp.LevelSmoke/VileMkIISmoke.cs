using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class VileMkIISmoke
{
    internal static int Run(BaseEngine engine, string file, Action<Keys> input)
    {
        engine.LoadLevel(LevelDefinition.FromFile(file, StageVariant.VileAlive), 2);
        int frame = 0;
        var player = engine.Player;
        var boss = engine.Entities.OfType<VileMkII>().Single();
        var sounds = new List<byte>();
        engine.NativeSoundRequested += cue => sounds.Add(cue.Command);
        Until(() => player.Alive && player.Landed && !player.InputLocked && !player.PlayerSpawning, 500, "landing");
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        Require(!boss.Alive && !boss.Spawning, "early spawn");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 800, "opening"); }
        finally { input(Keys.NONE); }
        Until(() => boss.Alive && engine.BossBattle, 650, "admission");
        Require(engine.Boss == boss && engine.BossIntroducing && player.InputLocked &&
            boss.Room == new Vector(4864, 512), "wrong room or boss");
        int start = frame;
        int ticks = sounds.Count(c => c == 0x15);
        Until(() => boss.Control.Phase == VilePhase.Dialogue, 70, "arrival");
        Until(() => engine.Entities.OfType<X3CapsuleDialogueHUD>().Any(d => d.Alive && !d.MarkedToRemove), 8, "speaker");
        Require(engine.Entities.OfType<VileArmorPart>().Count(p => p.Alive) == 2, "pair");
        for (int i = 0; i < 1350 && boss.Control.Phase == VilePhase.Dialogue; i++)
        {
            input((i & 1) == 0 ? Keys.JUMP : Keys.NONE);
            BaseEngine.RunSingleFrame();
            frame++;
        }
        input(Keys.NONE);
        Until(() => boss.Control.Phase == VilePhase.Fill, 450, "dialogue");
        Require(engine.Entities.OfType<VileArmorPart>().Count(p => p.Alive && p.Visible) == 2, "armor");
        Until(() => !engine.BossIntroducing, 80, "intro");
        Require(boss.Health == 32 && !player.InputLocked && sounds.Count(c => c == 0x15) == ticks + 32, "HP fill");
        engine.PlayerGodMode = true;
        Until(() => boss.Control.Phase != VilePhase.Idle, 32, "first attack");
        Until(() => boss.Control.Phase == VilePhase.Idle, 500, "first recovery");
        player.Hurt(boss, 32);
        Require(!boss.Exploding && !boss.Blinking && boss.Health == 0 &&
            boss.Control.Phase == VilePhase.Wreck && player.InputLocked, "wreck");
        int wreck = frame;
        var parts = engine.Entities.OfType<VileArmorPart>().Where(p => p.Alive).ToArray();
        Require(parts.Length == 2 && parts.All(p => p.Palette != null) && boss.Palette != null, "indexed armor colors");
        Until(() => boss.WhiteSteps > 0, 68, "first palette step");
        Require(frame - wreck >= 61 && boss.WhiteSteps == 1 && (player.X3TaskCounter & 7) == 0,
            "wreck palette clock");
        int firstColor = frame;
        Until(() => boss.WhiteSteps == 7, 48, "palette progression");
        Require(frame == firstColor + 48, "palette cadence");
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
        int saveFrame = frame;
        var sample = SampleWreck();
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
        player = engine.Player;
        boss = engine.Entities.OfType<VileMkII>().Single();
        frame = saveFrame;
        Require(boss.WhiteSteps == 7 && SampleWreck() == sample, "palette, clocks or burst command after restore");
        Until(() => boss.Control.Phase == VilePhase.Change, 250, "wreck transfer");
        Require(frame == firstColor + 31 * 8 + 1 && boss.WhiteSteps == 31, "palette completion check");
        int transfer = frame;
        Until(() => boss.Control.Phase == VilePhase.Jump, 360, "pilot");
        Require(engine.Boss == boss && boss.Visible && boss.Health == 32 && !player.InputLocked &&
            sounds.Count(c => c == 0x15) == ticks + 64 &&
            !engine.Entities.OfType<VileArmorPart>().Any(p => p.Alive), "second HP fill");
        Until(() => engine.Entities.OfType<VileMkIIShot>().Any(p => p.Alive), 70, "fireball");
        // Give the aimed fireball enough runway for its first trail segment on either ejection side.
        player.Origin = new Vector(boss.Room.X + 128, player.Origin.Y);
        Until(() => boss.Control.Phase == VilePhase.Idle, 120, "pilot landing");
        Until(() => engine.Entities.OfType<VileFlameTrail>().Any(p => p.Alive), 30, "fire trail");
        Until(() => boss.Control.Phase == VilePhase.Climb, 32, "climb");
        Until(() => boss.Control.Phase == VilePhase.Idle, 400, "air attack recovery");
        Require(!player.IsCaptured, "immune capture");
        player.Hurt(boss, 32);
        Require(!boss.Exploding && !boss.Blinking && boss.Health == 0 && boss.Control.Phase == VilePhase.Retreat &&
            boss.Control.Destroyed && player.InputLocked, "pilot defeat");
        Until(() => engine.Entities.OfType<X3CapsuleDialogueHUD>().Any(d => d.Alive && !d.MarkedToRemove), 100, "farewell");
        Require(!boss.Exploding && boss.Control.Phase == VilePhase.Departure, "premature explosion");
        for (int i = 0; i < 1350 && !boss.Exploding; i++)
        {
            input((i & 1) == 0 ? Keys.JUMP : Keys.NONE);
            BaseEngine.RunSingleFrame();
            frame++;
        }
        input(Keys.NONE);
        Until(() => boss.Exploding, 400, "explosion after farewell");
        int defeat = frame;
        Until(() => !boss.Alive, 700, "explosion sequence");
        Require(!engine.Entities.OfType<VileArmorPart>().Any(p => p.Alive) &&
            !engine.Entities.OfType<VileMkIIShot>().Any(p => p.Alive) &&
            !engine.Entities.OfType<VileFlameTrail>().Any(p => p.Alive), "orphaned parts");
        Console.WriteLine($"VileMkII OK. Admission {start}, wreck {wreck}, first color {firstColor}, pilot {transfer}, restored clocks, 64 HP ticks, defeat {defeat}, cleanup {frame}.");
        return 0;

        (byte Task, byte Logic, int Steps, byte Cue) SampleWreck()
        {
            int offset = sounds.Count;
            for (int i = 0; i < 16; i++)
            {
                BaseEngine.RunSingleFrame();
                frame++;
            }
            var cues = sounds.Skip(offset).Where(c => c is 0x23 or 0x26).ToArray();
            Require(cues.Length == 1 && boss.WhiteSteps == 9, "wreck command interval");
            return (player.X3TaskCounter, player.X3LogicCounter, boss.WhiteSteps, cues[0]);
        }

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
