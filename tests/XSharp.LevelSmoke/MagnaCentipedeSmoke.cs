using System.Text;
using System.Text.Json;
using XSharp.Bosses.X2;
using Phase = XSharp.Bosses.X2.MagnaCentipedeState;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class MagnaCentipedeSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 5 || engine.CurrentCheckpoint?.Point != 3)
            throw new InvalidOperationException("Use X2/05.xlevel at checkpoint 3 with the X2 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<MagnaCentipede>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0;
        var probe = new Probe();
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X2) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X2) sounds.Add(cue.Command); };

        // X2/05 room. Walk through the authored second door.
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
            player.Origin == new Vector(7296, 1471) && camera.LeftTop == new Vector(7168, 1296), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(7416, 1463) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(7616, 1466) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
            "Expected the closed second door and dormant event $34.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the second door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control of X.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop.X == 7424 && !boss.Alive && !engine.BossBattle,
            "Incorrect scroll or early admission.");
        Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        int admitted = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0 && camera.LeftTop.Y == 1296 && !player.DeadByAbiss, "Incorrect boss or room lock.");

        Until(() => boss.Control.State == Phase.Arriving, 8, "No arrival.");
        Require(boss.Visible && boss.Control.Assembly == 0x42 && boss.Origin == new Vector(7616, 1466) &&
            boss.CurrentAnimation.Scale < 1 && boss.CurrentAnimation.VerticalScale < boss.CurrentAnimation.Scale,
            "Wrong entry position or scale.");
        Until(() => boss.Control.State == Phase.Waiting, 32, "No materialization.");
        int materialized = frame;
        Require(boss.Control.Assembly == 0x3F && boss.CurrentAnimation.Scale == 1 &&
            boss.CurrentAnimation.VerticalScale == null && boss.Tail != null && sounds.Contains(0x70), "Missing tail or arrival cue.");
        Until(() => boss.Control.State == Phase.Posing, 60, "No introduction pose.");
        Require(frame == materialized + 60 && boss.Tail.Alive && boss.Tail.Visible, "Incorrect introduction timing.");
        Until(() => boss.Control.State == Phase.FillingGauge, 60, "No HP fill.");
        int filling = frame;
        Require(boss.Health == 0 && boss.HealthHUD.Visible && frame == materialized + 109, "Incorrect pose duration.");
        for (int i = 1; i <= 65; i++)
        {
            Tick();
            Require(boss.Health == i / 2 && player.InputLocked && engine.BossIntroducing, "Unexpected HP cadence.");
        }
        Tick();
        int battle = frame;
        Require(!player.InputLocked && !engine.BossIntroducing && engine.BossBattle &&
            boss.Control.State == Phase.Idle && boss.Health == 32 && sounds.Count(c => c == 0x15) == 32 &&
            boss.Origin.Y.Floor() == 1466, "Incorrect combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing boss music.");

        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe, true);
        // Branch from one decision. Exercise both attacks without injecting states.
        Until(() => boss.Control.AttackWait == 1, 22, "No attack decision.");
        int decision = frame;
        using var start = Save();
        engine.RNG.UpdateSeed(2);
        Until(() => boss.Control.Captive, 220, "The magnet never caught X.");
        Require(ReferenceEquals(player.CaptureOwner, boss) && player.IsCaptured && !player.InputLocked && sounds.Contains(0x72),
            "The grab must own movement while preserving physical input for struggle.");
        int captured = frame;
        using var grip = Save();
        Until(() => player.MagneticDrain == 1, 60, "First drain missing.");
        Until(() => player.CaptureOwner == null, 150, "Throw did not release X.");
        Require(!player.InputLocked && !boss.Control.Captive && sounds.Contains(0x73), "Incorrect throw cleanup.");
        Restore(grip, captured);
        engine.PlayerGodMode = true;
        Tick();
        Until(() => boss.Control.State == Phase.Idle, 65, "Interrupted grab failed to end.");
        Require(player.CaptureOwner == null && !player.InputLocked && player.MagneticDrain == 0,
            "Lost capture continued to drain X.");
        Restore(start, decision);
        engine.PlayerGodMode = true;
        engine.RNG.UpdateSeed(1);
        Until(() => boss.Control.TailHidden && boss.Control.State == Phase.TailVolley, 125, "No tail volley.");
        Until(() => engine.Entities.OfType<MagnaCentipedeTailShot>().Count(s => s.Alive) == 4, 5, "Missing tail segments.");
        int volley = frame;
        Require(sounds.Contains(0x51), "Missing launch cue.");
        using var snapshot = Save();
        var trace = new List<string>();
        for (int i = 0; i < 100; i++)
        {
            Tick();
            trace.Add(Observe());
        }
        Restore(snapshot, volley);
        foreach (var expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Tail or body diverged after restore.");
        }
        Until(() => boss.Control.State == Phase.Idle && !boss.Control.TailHidden, 1200, "Tail never returned.");
        int rejoined = frame;
        Require(boss.Tail.Visible && sounds.Contains(0x52) && sounds.Contains(0x53), "Missing return or cues.");
        int hits = sounds.Count(c => c == 0x21);
        probe.NativeWeaponIndex = 0x20;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Health == 28 && boss.Control.State == Phase.TailBreak && boss.Control.HitWait == 119 &&
            sounds.Count(c => c == 0x21) == hits + 1, "Missing weakness hit.");
        Until(() => boss.Control.TailBroken, 130, "Tail did not break.");
        int broken = frame;
        Until(() => engine.Entities.OfType<MagnaCentipedeShot>().Count(s => s.Alive && !s.MarkedToRemove) == 3,
            1000, "No projectile volley.");
        Require(sounds.Contains(0x7B), "Missing projectile sound.");
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        probe.NativeWeaponIndex = 4;
        foreach (int hp in new[] { 12, 4, 0 })
        {
            probe.Hurt(boss, 1);
            Tick();
            Require(boss.Health == hp, "Incorrect normal or hurt receiver damage.");
        }
        Require(sounds.Count(c => c == 0x21) == hits + 4, "Wrong number of hit sounds.");
        Require(boss.Control.State == Phase.Defeat && boss.Control.Animation == 0x12 && !boss.Visible,
            "Magna Centipede must select the defeat script without submitting at t0.");
        Tick();
        Require(boss.Visible && boss.CurrentAnimation.CurrentFrame == 35, "Missing first defeat pose at t1.");
        X2BossOpening.CheckBurst(engine, boss, Tick, visitsToRegistration: 61);
        Until(() => !boss.Alive, 700, "No clear.");
        Require(defeats == 1 && !engine.Entities.OfType<MagnaCentipedeTail>().Any(e => e.Alive) &&
            !engine.Entities.OfType<MagnaCentipedeShot>().Any(e => e.Alive), "Incorrect defeat cleanup.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            magnaCentipede = true, admitted, materialized, filling, battle, captured, volley, rejoined, broken, cleared = frame,
            noRom = engine.ROMPath == null
        }));
        return 0;

        MemoryStream Save()
        {
            var data = new MemoryStream();
            using var writer = new BinaryWriter(data, Encoding.UTF8, true);
            engine.Serialize(writer);
            return data;
        }

        void Restore(MemoryStream data, int position)
        {
            data.Position = 0;
            using var reader = new BinaryReader(data, Encoding.UTF8, true);
            engine.Deserialize(reader);
            frame = position;
            player = engine.Player;
            camera = engine.Camera;
            boss = engine.Entities.OfType<MagnaCentipede>().Single(b => b.Alive);
            Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        }

        string Observe() => $"{boss.Control.State}/{boss.Control.Phase}/{boss.Control.Animation}/{boss.AnimationAge}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{camera.LeftTop}/{engine.RNG.Value}/" +
            $"{boss.Tail?.Origin}/{boss.Tail?.Visible}/" + string.Join(";", engine.Entities.OfType<Sprite>()
                .Where(s => s.Alive && s.GetType().Name.StartsWith("MagnaCentipede"))
                .Select(s => $"{s.Index}/{s.Origin}/{s.Velocity}/{s.CurrentAnimation?.CurrentFrame}"));

        void Until(Func<bool> condition, int budget, string message)
        {
            while (!condition() && budget-- > 0) Tick();
            Require(condition(), message);
        }

        void Tick()
        {
            BaseEngine.RunSingleFrame();
            frame++;
            Require(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying, "X died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException($"{message} Frame={frame}, X={player.Origin}, camera={camera.LeftTop}, state={player.State}, locked={player.InputLocked}, landed={player.Landed}, v={player.Velocity}, frame={engine.FrameCounter}, " +
                    $"MagnaCentipede={boss.Control.State}/{boss.Control.Phase}/{boss.AnimationAge}@{boss.Origin}, " +
                    $"timer={boss.Control.Delay}, HP={boss.Health}, tail={boss.Control.TailHidden}, seed={engine.RNG.Value}.");
        }
    }

    private sealed class Probe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex { get; set; } = 13;
    }
}
