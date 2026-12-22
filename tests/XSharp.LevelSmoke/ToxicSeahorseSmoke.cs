using System.Text;
using System.Text.Json;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;
using Move = XSharp.Bosses.X3.ToxicSeahorseControl.Move;

internal static class ToxicSeahorseSmoke
{
    private readonly record struct Sample(int Mode, Move Action, int Step, int Timer, int Jumps, bool Right,
        int Animation, int Pose, int FrameTime, int Receiver, int Flash, int Damage, Vector Position,
        Vector Velocity, Vector Sprite, int HP, int Gauge, Vector Player, Vector PlayerSpeed, Vector Camera, ushort Seed);

    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X3 || engine.CurrentStage != 4 || engine.CurrentCheckpoint?.Point != 2)
            throw new InvalidOperationException("Use X3/04.xlevel at checkpoint 2 with the X3 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<ToxicSeahorse>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0, advanced = 0, delayed = 0;
        var newborns = new List<(ToxicSeahorseProjectile Shot, Vector Origin, Vector Velocity, bool Later)>();
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X3) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X3) sounds.Add(cue.Command); };

        // X3/04 events 129 and 131. Walk through the authored second door.
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
            player.Origin.X == 6016 && camera.LeftTop == new Vector(5888, 1024), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(6136, 1191) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(6304, 1152) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
            "Expected the closed second door and dormant event $57.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the second door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control of X.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop == new Vector(6144, 1024) && !boss.Alive && !engine.BossBattle,
            "Incorrect scroll or early admission.");
        Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        int admitted = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0, "Incorrect boss or room lock.");

        Until(() => boss.Control.Mode == 0 && boss.Control.Action == 4 && boss.Control.Substep == 2,
            180, "Seahorse never started descending.");
        int descent = frame;
        Require(boss.Control.Origin == new Vector(6344, 992) && boss.Origin == boss.Control.Origin &&
            !boss.Control.FacingRight && boss.Control.Velocity == new Vector(0, 3) &&
            boss.Control.Animation == 4 && boss.Control.Pose == 8 && boss.Control.FrameTime == 224,
            "Wrong entry origin, animation or speed.");
        // $13:E59A submits against the previous foreground scroll. Exercise
        // the upper boundary while the body continues its descent offscreen.
        var pulse = engine.Entities.Create<ScreenShake>(new
        {
            StartOnSpawn = true, Duration = (byte)6, Amplitude = new Vector(0, 16)
        }).Target;
        pulse.Spawn();
        int visibleUpdates = 0, hiddenUpdates = 0;
        for (int i = 1; i <= 8; i++)
        {
            int top = engine.WorldCameraLeftTop.Y.Floor();
            Tick();
            bool expected = boss.Origin.Y.Floor() >= top - 32;
            Require(boss.Origin.Y == 992 + 3 * i && boss.Control.Animation == 4 &&
                boss.Control.FrameTime == 224 - i && boss.Visible == expected && camera.LeftTop.Y == 1024,
                $"Descent visibility mismatch at foreground Y={top}, visible={boss.Visible}.");
            if (expected) visibleUpdates++;
            else hiddenUpdates++;
        }
        Require(visibleUpdates > 0 && hiddenUpdates > 0, "Shake did not cross the top submission boundary.");
        pulse.Kill();
        Advance(53);
        Require(boss.Origin == new Vector(6344, 1175) && boss.Control.Substep == 2,
            "The entry probed solid terrain before passing camera Y + 152.");
        Until(() => boss.Control.Substep == 4, 8, "Seahorse missed the floor.");
        var standing = new Vector(6344, 1190);
        Require(boss.Control.Origin == standing && boss.Origin == standing &&
            boss.Control.Timer == 20 && boss.Control.Animation == 0x12, "Wrong landing at Y=1216.");
        Advance(20);
        Require(boss.Control.Substep == 4 && boss.Control.Timer == 0, "Landing skipped the zero check.");
        Tick();
        Require(boss.Control.Substep == 6 && boss.Control.Animation == 0x16 &&
            boss.Control.FrameTime == 3, "Incorrect entrance pose.");
        Advance(28);
        Require(boss.Control.Substep == 6 && boss.Control.Flags == 0x80, "Lost the entrance end marker.");
        Tick();
        int filling = frame;
        Require(boss.Control.Substep == 8 && boss.Control.Timer == 2 && boss.Health == 0,
            "Unexpected start of health filling.");
        for (int i = 1; i <= 65; i++)
        {
            Tick();
            Require(engine.BossIntroducing && player.InputLocked && boss.Control.Mode == 0 &&
                boss.Control.Substep == 8 && boss.Control.Health == i / 2 && boss.Health == i / 2 &&
                sounds.Count(c => c == 0x15) == i / 2, "Wrong health cadence or early release.");
        }

        // The low-byte seed 2 repeats, selecting one jump and the nonzero attack roll.
        engine.RNG.UpdateSeed(2);
        Tick();
        int battle = frame;
        Require(boss.Control.Mode == 2 && At(Move.Jump, 0) && boss.Control.JumpsLeft == 1 &&
            boss.Control.Timer == 30 && boss.Control.Receiver == 0x15 && boss.Control.ContactDamage == 2 &&
            engine.BossBattle && !engine.BossIntroducing && !player.InputLocked &&
            boss.HealthHUD.Visible && boss.HealthHUD.Value == 32, "Wrong combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing introduction or battle music.");

        engine.PlayerGodMode = true;
        var dx = FixedSingle.FromSubpixels((player.Origin.X.Floor() - standing.X.Floor()) * 4);
        Advance(8);
        Require(At(Move.Jump, 2) && boss.Control.Flags == 0x80 && boss.Control.Velocity == new Vector(dx, -7),
            "Wrong takeoff marker or stored jump velocity.");
        Tick();
        Require(At(Move.Jump, 4) && boss.Control.Origin == standing, "Advanced movement on the takeoff marker.");
        Tick();
        Require(boss.Control.Velocity == new Vector(dx, -6.75) &&
            boss.Control.Origin == standing + boss.Control.Velocity, "Wrong order of gravity and integration.");

        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        int jump = frame;
        var saved = Observe();
        var trace = new List<Sample>();
        while (At(Move.Jump, 4) && trace.Count < 70)
        {
            Tick();
            trace.Add(Observe());
        }
        Require(At(Move.Jump, 6) && boss.Control.Origin.Y == 1190 && boss.Control.Animation == 0x12 &&
            trace.Any(s => s.Animation == 5 && s.Velocity.Y > 0) && sounds.Contains(0x42),
            "Missing descent, landing cue or floor correction.");
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        frame = jump;
        player = engine.Player;
        camera = engine.Camera;
        boss = engine.Entities.OfType<ToxicSeahorse>().Single(b => b.Alive);
        Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss) &&
            engine.BossBattle && !engine.BossIntroducing && Observe() == saved, "Save lost Seahorse or its HUD.");
        foreach (var expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Jump diverged after restore.");
        }

        engine.PlayerGodMode = true;
        engine.RNG.UpdateSeed(2);
        Until(() => At(Move.Single, 0), 18, "The landing did not select a single shot.");
        Advance(9);
        Require(boss.Control.Timer == 1 && Projectiles() == 0, "Premature shot.");
        Tick();
        int single = frame;
        Require(At(Move.Single, 2) && boss.Control.Timer == 30 && boss.Control.Animation == 6,
            "Missing single orb startup.");
        Until(() => Projectiles() == 1, 3, "No active X3 projectile $23.");
        Until(() => At(Move.Single, 6), 40, "The single launch marker never arrived.");
        Require(boss.Control.Animation == 7 && boss.Control.Timer == 30, "Wrong single release state.");
        Advance(30);
        Require(At(Move.Recovery, 0) && boss.Control.Timer == 120, "Missing recovery.");

        int interceptions = 0;
        var bar = boss.HealthHUD;
        int notifications = 0, notified = 0;
        bool correctDefeat = false;
        boss.BossDefeatedEvent += (source, killer) =>
        {
            notifications++;
            notified = frame + 1;
            correctDefeat = ReferenceEquals(source, boss) && ReferenceEquals(killer, player);
        };

        // Place real buster actors at the receiver. The sequence exercises damage,
        // flash expiry and the low-HP branch independently of controller aim.
        ShootDownTo(31);
        Require(sounds.Contains(0x21), "Expected a damage cue.");
        ShootDownTo(15);
        if (engine.UseOriginalObjectSlots)
            Require(advanced > 0 && delayed > 0, "Expected acid splits on both sides of the dispatcher cursor.");
        Until(() => At(Move.Pair, 0), 480, "The next attack below 16 HP was not the pair.");
        int priorPairs = sounds.Count(c => c == 0x74);
        Advance(13);
        Require(At(Move.Pair, 2) && boss.Control.Flags == 0x40 && sounds.Count(c => c == 0x74) == priorPairs,
            "Incorrect paired release marker.");
        Tick();
        int pair = frame;
        Require(At(Move.Pair, 4) && boss.Control.Timer == 8 && sounds.Count(c => c == 0x74) == priorPairs + 1,
            "Missed the two-shot release cue.");
        Until(() => Projectiles() >= 2, 3, "Paired release failed to admit both children.");
        Until(() => At(Move.Recovery, 0), 8, "Missing recovery after paired release.");

        // Seed 1 selects liquid and replacement column 56 at $06:ECEA.
        engine.RNG.UpdateSeed(1);
        Advance(120);
        Require(At(Move.Liquid, 0), "Missed the liquid branch at low HP.");
        Tick();
        int liquid = frame;
        Require(At(Move.Liquid, 2) && boss.Control.Receiver == 0x0D && boss.Control.ContactDamage == 4,
            "Wrong liquid receiver or contact damage.");
        var dissolving = boss.Origin;
        Until(() => At(Move.Liquid, 4), 128, "The liquid palette failed to converge.");
        Require(frame - liquid == 116 && sounds.Contains(0x70), "Missing palette poll or dissolve sound.");
        Advance(50);
        int submerged = frame;
        Require(At(Move.Liquid, 8) && boss.Control.Timer == 120 && boss.Origin == dissolving + (0, 256),
            "Wrong hidden-page placement.");
        Advance(119);
        Require(boss.Alive && boss.Control.Timer == 1 && boss.Origin == dissolving + (0, 256),
            "Seahorse retired or returned too early.");
        Tick();
        int returned = frame;
        Require(At(Move.Liquid, 10) && boss.Origin == dissolving + (6200 - dissolving.X.Floor(), 0) &&
            sounds.Contains(0x71), "Wrong liquid return origin or cue.");
        engine.RNG.UpdateSeed(2);
        Until(() => At(Move.Liquid, 14), 45, "No restoration phase.");
        int restoring = frame;
        Until(() => At(Move.Jump, 0), 128, "The original palette never returned.");
        Require(frame - restoring == 116 && boss.Control.Receiver == 0x15 &&
            boss.Control.ContactDamage == 2 && boss.Health == 15 && boss.Control.Health == 15 &&
            camera.LeftTop == new Vector(6144, 1024), "Lost the normal receiver, HP or camera after the return.");

        ShootDownTo(0);
        int lethal = frame;
        Require(boss.Control.Mode == 4 && boss.Control.Animation == 2 && notifications == 0,
            "Expected the defeat pose before victory.");
        Until(() => boss.Exploding, 180, "Missing explosion.");
        Require(player.InputLocked && notifications == 0, "Missing defeat lock or premature victory.");
        Until(() => Projectiles() == 0, 120, "Projectiles outlived the defeat transition.");
        Until(() => notifications > 0, 720, "No stage victory notification.");
        Until(() => !boss.Alive && !bar.Alive, 15, "The defeated boss or HUD failed to retire.");
        Require(notifications == 1 && correctDefeat && player.InputLocked,
            "Expected one victory notification for the current player.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            toxicSeahorse = true, admitted, descent, filling, battle, jump, snapshotFrames = trace.Count,
            single, pair, liquid, submerged, returned, restoring, lethal, notified, notifications, interceptions,
            hp = boss.Health.Floor(), noRom = engine.ROMPath == null
        }));
        return 0;

        bool At(Move move, int step) =>
            boss.Control.Mode == 2 && boss.Control.CurrentMove == move && boss.Control.Substep == step;

        int Projectiles() => engine.Entities.OfType<INativeProjectileContact>().Count(p =>
            p.ProjectileGame == OriginalGame.X3 && p.NativeProjectileId == 0x23 &&
            p is Entity { Alive: true, MarkedToRemove: false });

        void ShootDownTo(int target)
        {
            while (boss.Control.Health > target)
            {
                int hp = boss.Control.Health;
                Until(() => boss.Visible && boss.Control.Receiver == 0x15 && boss.Control.FlashTime == 0 &&
                    boss.Control.CurrentMove == Move.Recovery && boss.Control.Timer is >= 5 and <= 100,
                    480, "No vulnerable recovery window.");
                Require(boss.Health == hp && boss.Control.Health == hp && notifications == 0,
                    "Unexpected HP or victory before the next shot.");
                // $00:D9BB dispatches the acid slots before the body. If a returning orb
                // intercepts a lemon, require its native debit before trying the next shot.
                var acid = engine.Entities.OfType<ToxicSeahorseProjectile>()
                    .Where(p => p.Alive && !p.MarkedToRemove && p.Owner == boss && !p.Control.IsDroplet)
                    .Select(p => (Actor: p, HP: p.Control.Health)).ToArray();
                bool Intercepted() => acid.Any(p => p.Actor.Control.Health == System.Math.Max(0, p.HP - 3) && p.HP > 0);
                NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
                {
                    PlayerOwner = player, WeaponId = (byte)0, OverrideProfile = BusterProfile.X3,
                    InitialDirection = boss.Origin.X < player.Origin.X ? Direction.LEFT : Direction.RIGHT,
                    Origin = boss.Hitbox.Center
                });
                shot.Spawn();
                Until(() => boss.Health < hp || Intercepted(), 12,
                    $"Buster missed both Seahorse and the acid orbs at {hp} HP.");
                if (Intercepted())
                {
                    interceptions++;
                    Require(boss.Health == hp && boss.Control.Health == hp && interceptions < 32,
                        "Orb interception double-debited the hit or exhausted the test budget.");
                    continue;
                }
                Require(boss.Health == hp - 1 && boss.Control.Health == hp - 1 &&
                    (hp == 1 || boss.Control.Receiver == 1 && boss.Control.FlashTime == 60),
                    "Unexpected X3 buster damage or missing recovery receiver.");
            }
        }

        Sample Observe() => new(boss.Control.Mode, boss.Control.CurrentMove, boss.Control.Substep,
            boss.Control.Timer, boss.Control.JumpsLeft, boss.Control.FacingRight, boss.Control.Animation,
            boss.Control.Pose, boss.Control.FrameTime, boss.Control.Receiver, boss.Control.FlashTime,
            boss.Control.ContactDamage, boss.Control.Origin, boss.Control.Velocity, boss.Origin,
            boss.Health.RawValue, boss.HealthHUD.Value.RawValue, player.Origin, player.Velocity,
            camera.LeftTop, engine.RNG.Value);

        void Advance(int count)
        {
            for (int i = 0; i < count; i++) Tick();
        }

        void Until(Func<bool> condition, int budget, string message)
        {
            while (!condition() && budget-- > 0) Tick();
            Require(condition(), message);
        }

        // $00:DC59 visits each physical record once in ascending order. On a
        // wall split the parent survives, and the droplets share its integer XY.
        void CheckDropletDispatch()
        {
            foreach (var (shot, origin, velocity, later) in newborns)
            {
                Require(shot.Alive && shot.Control.Age == (later ? 1 : 0) &&
                    shot.Origin == (later ? origin + velocity + new Vector(0, 0.25) : origin),
                    $"Wrong first droplet motion for priority {shot.ControllerPriority}, later={later}.");
                if (later) advanced++;
                else delayed++;
            }
            newborns.Clear();
            if (advanced != 0 && delayed != 0) return;
            var shots = engine.Entities.OfType<ToxicSeahorseProjectile>()
                .Where(s => s.Owner == boss && (s.Spawning || s.Alive) && !s.MarkedToRemove).ToArray();
            foreach (var shot in shots.Where(s => s.Control.IsDroplet && s.FrameCounter == 0))
            {
                var parent = shots.FirstOrDefault(p => p.Control.State == ToxicSeahorseProjectileControl.Phase.Launched &&
                    p.Origin.RoundToFloor() == shot.Origin.RoundToFloor());
                if (parent == null) continue;
                bool later = shot.ControllerPriority > parent.ControllerPriority;
                Require(shot.Alive == later && shot.Control.Age == 0 && (!shot.Alive || !shot.Visible), "A new droplet moved or drew on its creation tick.");
                if (later ? advanced == 0 : delayed == 0)
                    newborns.Add((shot, shot.Origin, shot.Control.Velocity, later));
            }
        }

        void Tick()
        {
            int previous = boss.Control.FlashTime;
            BaseEngine.RunSingleFrame();
            X3BossFlashCheck.Verify(boss, previous, boss.Control.FlashTime, player.X3LogicCounter);
            frame++;
            if (engine.UseOriginalObjectSlots && (advanced == 0 || delayed == 0))
                CheckDropletDispatch();
            Require(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying, "X died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException($"{message} Frame={frame}, X={player.Origin}, camera={camera.LeftTop}, " +
                    $"Seahorse={boss.Control.Mode}/{boss.Control.Action}/{boss.Control.Substep}@{boss.Origin}, " +
                    $"timer={boss.Control.Timer}, HP={boss.Health}, receiver={boss.Control.Receiver}, seed={engine.RNG.Value}.");
        }
    }
}
