using System.Text;
using System.Text.Json;
using XSharp.Bosses.X2;
using Phase = XSharp.Bosses.X2.CrystalSnailControl.Phase;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class CrystalSnailSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 6 || engine.CurrentCheckpoint?.Point != 3)
            throw new InvalidOperationException("Use X2/06.xlevel at checkpoint 3 with the X2 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<CrystalSnail>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0;
        var magnet = new Probe();
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X2) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X2) sounds.Add(cue.Command); };

        // X2/06 room. Walk through the authored second door.
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
            player.Origin == new Vector(5248, 687) && camera.LeftTop == new Vector(5120, 512), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(5368, 679) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(5584, 512) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
            "Expected the closed second door and dormant event $1D.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the second door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control of X.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop.X == 5376 && !boss.Alive && !engine.BossBattle,
            "Incorrect scroll or early admission.");
        Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        int admitted = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0 && camera.LeftTop.Y == 512 && !player.DeadByAbiss, "Incorrect boss or room lock.");

        Until(() => boss.Control.State == Phase.Drop, 10, "No descent.");
        int descent = frame;
        Require(boss.Origin == new Vector(5584, 512) && boss.Control.ShellAnimation, "Wrong entry position.");
        Until(() => boss.Control.State == Phase.Bounce, 430, "No spin alignment.");
        int bounce = frame;
        Until(() => boss.Control.State == Phase.Pause, 260, "No landing.");
        Require(sounds.Count(c => c == 0x73) == 5, "Expected five shell contacts.");
        Until(() => boss.Control.State == Phase.Fill, 175, "No HP fill.");
        int filling = frame;
        Require(boss.Health == 0 && boss.HealthHUD.Visible && sounds.Contains(0x70), "Incorrect roar.");
        for (int i = 1; i <= 65; i++)
        {
            Tick();
            Require(boss.Health == i / 2 && player.InputLocked && engine.BossIntroducing, "Unexpected HP cadence.");
        }
        Tick();
        int battle = frame;
        Require(!player.InputLocked && !engine.BossIntroducing && engine.BossBattle &&
            boss.Control.State == Phase.Idle && boss.Health == 32 && sounds.Count(c => c == 0x15) == 32 &&
            boss.Origin.Y.Floor() == 681, "Incorrect combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing boss music.");

        engine.PlayerGodMode = true;
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(magnet, true);
        magnet.Hurt(boss, 1);
        Tick();
        Require(boss.Control.State == Phase.Eject && boss.Health == 29 && boss.Control.HurtTicks == 119, "No shell ejection.");
        Until(() => boss.DetachedShell is { Alive: true }, 105, "Shell missing.");
        int detached = frame;
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        var trace = new List<string>();
        for (int i = 0; i < 15; i++)
        {
            Tick();
            trace.Add(Observe());
        }
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        frame = detached;
        player = engine.Player;
        camera = engine.Camera;
        boss = engine.Entities.OfType<CrystalSnail>().Single(b => b.Alive);
        Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        foreach (var expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Detached shell or body diverged after restore.");
        }
        Until(() => boss.Health == 27, 70, "No two-point wall impact.");
        Until(() => boss.Control.State == Phase.Rejoin, 1500, "Failed to retrieve shell.");
        int rejoin = frame;
        Until(() => boss.Control.SlowTicks > 0, 450, "No time attack.");
        int slow = frame;
        Require(boss.Control.SlowTicks == 599 && boss.DetachedShell == null && sounds.Contains(0x44), "Wrong time activation.");
        int held = 0, heldShots = 0, movingShots = 0;
        bool warped = false;
        input(Keys.RIGHT | Keys.SHOT);
        for (int i = 0; i < 30; i++)
        {
            if (i == 8) input(Keys.RIGHT);
            var shot = engine.Entities.OfType<BusterLemon>().FirstOrDefault(s => s.Alive && !s.MarkedToRemove);
            var shotStart = shot?.Origin;
            var start = player.Origin;
            bool freeze = boss.HoldNextPlayerPass;
            Tick();
            Require(boss.Control.SlowTicks == 598 - i, "Boss time stopped.");
            if (freeze)
            {
                held++;
                Require(player.Origin == start, "Player advanced on a held update.");
            }
            if (shot is { Alive: true, MarkedToRemove: false })
            {
                Require(freeze == (shot.Origin == shotStart), "Weapon pass did not follow the slow latch.");
                if (freeze) heldShots++;
                else movingShots++;
                if (heldShots >= 4 && movingShots >= 4) shot.Kill();
            }
            warped |= boss.Distortion?.Active == true;
        }
        input(Keys.NONE);
        Require(held == 15 && heldShots >= 4 && movingShots >= 4 && warped && sounds.Contains(0x45), "Incorrect stagger, warp or pulse.");
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        Until(() => engine.Entities.OfType<CrystalSnailShot>().Any(s => s.Alive && s.NativeProjectileId == 0x0B), 2400, "No crystal volley.");
        int volley = frame;
        Require(sounds.Contains(0x42), "No launch cue.");
        magnet.NativeWeaponIndex = 4;
        while (boss.Health > 0)
        {
            Until(() => !boss.Control.Sheltered && boss.Control.HurtTicks == 0, 900, "No opening.");
            int hp = boss.Health.Floor();
            magnet.Hurt(boss, 1);
            Tick();
            Require(boss.Health == System.Math.Max(0, hp - 16), "Unexpected receiver damage.");
        }
        Require(!boss.HoldNextPlayerPass, "Player still held on defeat.");
        Require(boss.Control.State == Phase.Defeat && boss.Control.Animation is 23 or 24 &&
            boss.CurrentAnimation.CurrentFrame == (boss.Control.Animation == 24 ? 10 : 38),
            "Missing Crystal Snail defeat pose on the lethal hit.");
        X2BossOpening.CheckBurst(engine, boss, Tick, visitsToRegistration: 62);
        Until(() => !boss.Alive, 700, "No clear.");
        Require(defeats == 1 && !engine.Entities.OfType<CrystalSnailShell>().Any(e => e.Alive) &&
            !engine.Entities.OfType<CrystalSnailShot>().Any(e => e.Alive), "Incorrect defeat cleanup.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            crystalSnail = true, admitted, descent, bounce, filling, battle, detached, rejoin, slow, volley, cleared = frame,
            noRom = engine.ROMPath == null
        }));
        return 0;

        string Observe() => $"{boss.Control.State}/{boss.Control.Step}/{boss.Control.Animation}/{boss.Control.AnimationAge}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{camera.LeftTop}/{engine.RNG.Value}/" +
            $"{boss.DetachedShell?.Origin}/{boss.DetachedShell?.Velocity}/{boss.DetachedShell?.Status}";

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
                    $"CrystalSnail={boss.Control.State}/{boss.Control.Step}/{boss.Control.AnimationAge}@{boss.Origin}, " +
                    $"timer={boss.Control.Timer}, HP={boss.Health}, slow={boss.Control.SlowTicks}, seed={engine.RNG.Value}.");
        }
    }

    private sealed class Probe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex { get; set; } = 13;
    }
}
