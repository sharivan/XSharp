using System.Text;
using System.Text.Json;
using XSharp.Bosses.X2;
using Phase = XSharp.Bosses.X2.WheelGatorControl.Phase;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class WheelGatorSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, Action? advance = null)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 8 || engine.CurrentCheckpoint?.Point != 3)
            throw new InvalidOperationException("Use X2/08.xlevel at checkpoint 3 with the X2 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<WheelGator>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0;
        var probe = new Probe();
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X2) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X2) sounds.Add(cue.Command); };

        // X2/08 room. Walk through the authored second door.
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
            player.Origin == new Vector(3712, 1391) && camera.LeftTop == new Vector(3584, 1280), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(3832, 1383) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(3968, 1384) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
            "Expected the closed second door and dormant event $3C.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the second door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked && boss.Surface != null, "Door never took control of X.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop.X == 3840 && !boss.Alive && !engine.BossBattle,
            "Incorrect scroll or early admission.");
        Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        int admitted = frame;
        // Checkpoint 3. The room service has been moving since the camera
        // passed the source, including the visits before $3C wakes.
        Require(player.Origin.Y.Floor() == 1469 && boss.Surface?.Sample(player.Origin.X.Floor()) == 253,
            "The oil and X did not reach the admission sample together.");
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0 && camera.LeftTop.Y == 1280 && !player.DeadByAbiss, "Incorrect boss or room lock.");

        Until(() => boss.Control.Current == Phase.IntroRise, 12, "No arrival.");
        int arrival = frame;
        Require(arrival == admitted + 12 && boss.Visible && boss.Surface is { Alive: true } && boss.Control.Selector == 5 &&
            boss.Origin.X == 4024 && boss.Control.Y256 == 1512 * 256 + 64 && boss.Control.Upward == 1984,
            "Incorrect first rise.");
        Until(() => boss.Control.Current == Phase.Fill, 54, "No HP fill.");
        int filling = frame;
        Require(boss.Health == 0 && boss.HealthHUD.Visible && frame == arrival + 54 && boss.Control.Y == 1465,
            "Incorrect landing.");
        for (int i = 1; i <= 123; i++)
        {
            Tick();
            Require(boss.Health == System.Math.Max(0, i - 58) / 2 && player.InputLocked &&
                engine.BossIntroducing, "Unexpected HP cadence.");
        }
        Tick();
        int battle = frame;
        Require(!player.InputLocked && !engine.BossIntroducing && engine.BossBattle &&
            boss.Control.Current == Phase.Dive && boss.Health == 32 && sounds.Count(c => c == 0x15) == 32 &&
            sounds.Contains(0x14), "Incorrect combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing boss music.");

        Until(() => boss.Control.Current == Phase.Sink, 23, "No dive.");
        Require(boss.Surface is { WaveActive: true } && boss.Control.Timer == 224, "Missing wave or sink timer.");
        int sinking = frame;
        using var snapshot = Save();
        var trace = new List<string>();
        for (int i = 0; i < 60; i++)
        {
            Tick();
            trace.Add(Observe());
        }
        Restore(snapshot, sinking);
        foreach (var expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Surface, child or body diverged after restore.");
        }
        Until(() => boss.Control.Current == Phase.Ambush, 550, "No ambush.");
        int ambush = frame;
        using var start = Save();
        Until(() => boss.Control.Captured, 55, "Player was not captured.");
        Require(ReferenceEquals(player.CaptureOwner, boss) && player.IsCaptured && sounds.Contains(0x70),
            "Missing capture binding or sound.");
        Until(() => boss.Control.Current == Phase.Bite, 150, "No bite.");
        int bite = frame;
        var life = player.Health;
        Until(() => player.Health < life, 80, "No bite damage.");
        Require(frame == bite + 80 && player.Health == life - 1, "Incorrect bite timing or damage.");
        try
        {
            for (int i = 0; i < 36; i++)
            {
                input(i % 2 == 0 ? Keys.LEFT : Keys.RIGHT);
                Tick();
            }
        }
        finally { input(Keys.NONE); }
        Require(boss.Control.Current == Phase.Escape, "Struggle did not escape.");
        Until(() => !player.IsCaptured, 48, "Player is still pinned.");

        Restore(start, ambush);
        engine.PlayerGodMode = true;
        Until(() => boss.Control.Current == Phase.Decide, 55, "God mode did not prevent capture.");
        int decision = frame;
        using var branch = Save();
        // A real X2 pellet entering the mouth must be consumed before the
        // ordinary guard receiver can reflect it. Stand on the far side.
        player.Origin = new Vector(4016, 1472);
        player.Direction = Direction.LEFT;
        engine.RNG.UpdateSeed(12);
        Until(() => boss.Control.Current == Phase.Intercept, 56, "No guard.");
        engine.RNG.UpdateSeed(RNG.INITIAL_SEED);
        input(Keys.SHOT);
        try { Tick(); }
        finally { input(Keys.NONE); }
        Until(() => boss.Control.Current == Phase.Swallow, 60, "The mouth did not intercept the pellet.");
        int guard = frame;
        Require(boss.Health == 32 && boss.Control.CaughtWeapon == 0, "Invalid swallow response.");
        Until(() => boss.Control.Current == Phase.Spit, 114, "Pellet did not trigger the counter.");
        Until(() => boss.Control.Count == 4, 180, "Missing counter shots.");
        Require(sounds.Count(c => c == 0x13) >= 4, "Missing counter sounds.");

        Restore(branch, decision);
        engine.RNG.UpdateSeed(4);
        Tick();
        Require(boss.Control.Current == Phase.Volley, "No volley.");
        Until(() => boss.Control.Count == 1, 130, "No first wheel.");
        int volley = frame;
        Tick();
        Require(engine.Entities.OfType<WheelGatorShot>().Any(s => s.Alive &&
            s.Projectile.Role == WheelGatorControl.ChildKind.FirstWheel), "First wheel missing.");

        Restore(branch, decision);
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe, true);
        probe.NativeWeaponIndex = 4;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Health == 16, "Incorrect normal receiver.");
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Health == 8, "Incorrect flash receiver.");
        Until(() => boss.Control.Current == Phase.Decide, 1000, "No second decision.");
        engine.RNG.UpdateSeed(8);
        Tick();
        engine.RNG.UpdateSeed(RNG.INITIAL_SEED);
        Until(() => boss.Control.Current == Phase.Charge, 520, "No drill charge.");
        int charge = frame;
        Until(() => boss.Control.Current == Phase.Grind, 82, "No wall impact.");
        Until(() => boss.Control.Current == Phase.Drop, 60, "No drill drop.");
        Require(sounds.Contains(0x71) && sounds.Contains(0x72), "Missing drill sound.");
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        var oil = boss.Surface ?? throw new InvalidOperationException("Missing room surface.");
        probe.Hurt(boss, 1);
        Tick();
        int lethal = frame;
        Require(boss.Health == 0 && boss.Control.Current == Phase.Defeat, "Missing lethal hit.");
        Require(boss.Control.Selector == 10 && boss.CurrentAnimation.CurrentFrame == 33,
            "Missing Wheel Gator defeat pose on the lethal hit.");
        X2BossOpening.CheckBurst(engine, boss, Tick, visitsToRegistration: 62);
        Until(() => defeats != 0, 581, "No clear.");
        int cleared = frame;
        Require(cleared == lethal + 644 && player.VictoryTimer == 480, "Wrong room clear signal.");
        Tick();
        Require(!boss.Alive && !engine.Entities.OfType<WheelGatorShot>().Any(e => e.Alive), "Incorrect defeat cleanup.");
        // Event $45 belongs to the room. Retiring $3C must leave it active
        // through the victory wait and teleport out of the camera.
        Until(() => !player.Visible, 386, "X did not leave the room.");
        Require(defeats == 1 && player.StageExitActive && player.VictoryTimer == 93 &&
            frame == cleared + 387 && oil.Alive && !oil.MarkedToRemove &&
            ReferenceEquals(oil, engine.Entities.OfType<WheelGatorArena>().Single(e => e.Alive)),
            "Incorrect oil lifetime or victory exit.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            wheelGator = true, admitted, arrival, filling, battle, sinking, ambush, bite, guard, volley, charge, cleared, departed = frame,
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
            boss = engine.Entities.OfType<WheelGator>().Single(b => b.Alive);
            Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        }

        string Observe() => $"{boss.Control.Current}/{boss.Control.Shape}/{boss.Control.Selector}/{boss.Control.AnimationAge}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{camera.LeftTop}/{engine.RNG.Value}/" +
            $"{boss.Surface?.Control.Height256}/{boss.Surface?.Sample(4000)}/" + string.Join(";", engine.Entities.OfType<Sprite>()
                .Where(s => s.Alive && s.GetType().Name.StartsWith("WheelGator"))
                .Select(s => $"{s.Index}/{s.Origin}/{s.Velocity}/{s.CurrentAnimation?.CurrentFrame}"));

        void Until(Func<bool> condition, int budget, string message)
        {
            while (!condition() && budget-- > 0) Tick();
            Require(condition(), message);
        }

        void Tick()
        {
            if (advance == null) BaseEngine.RunSingleFrame();
            else advance();
            frame++;
            Require(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying, "X died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException($"{message} Frame={frame}, X={player.Origin}, camera={camera.LeftTop}, state={player.State}, locked={player.InputLocked}, landed={player.Landed}, v={player.Velocity}, frame={engine.FrameCounter}, " +
                    $"WheelGator={boss.Control.Current}/{boss.Control.Shape}/{boss.Control.AnimationAge}@{boss.Origin}, " +
                    $"timer={boss.Control.Timer}, HP={boss.Health}, arena={boss.Surface?.Alive}, seed={engine.RNG.Value}.");
        }
    }

    private sealed class Probe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex { get; set; } = 13;
    }
}
