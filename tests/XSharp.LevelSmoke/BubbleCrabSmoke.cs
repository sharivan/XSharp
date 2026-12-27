using System.Text;
using System.Text.Json;
using XSharp.Bosses.X2;
using Phase = XSharp.Bosses.X2.BubbleCrabControl.Phase;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class BubbleCrabSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        bool rematch = engine.CurrentStage == 12;
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage is not (3 or 12) ||
            engine.CurrentCheckpoint?.Point != (rematch ? 0 : 3))
            throw new InvalidOperationException("Use X2/03 at checkpoint 3 or X2/12 at checkpoint 0 with the X2 profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<BubbleCrab>().SingleOrDefault() ??
            throw new InvalidOperationException("Missing the packaged Bubble Crab event $1E/00.");
        int frame = 0;
        var wheel = new WheelProbe();
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X2) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X2) sounds.Add(cue.Command); };

        if (rematch)
            EnterRematch();
        else
        {
            var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
            // X2/03 room. Walk through the authored second door.
            Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
                player.Origin == new Vector(3712, 671) && camera.LeftTop == new Vector(3584, 512), "Unexpected checkpoint landing.");
            Require(door.Origin == new Vector(3832, 663) && door.State == BossDoorState.READY &&
                boss.Origin == new Vector(3968, 663) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
                "Expected the closed second door and dormant event $1E.");
            input(Keys.RIGHT);
            try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the second door."); }
            finally { input(Keys.NONE); }
            Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
            Require(player.CrossingBossDoor && player.InputLocked, "Door never took control of X.");
            Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
            Require(camera.LeftTop.X == 3840 && !boss.Alive && !engine.BossBattle,
                "Incorrect scroll or early admission.");
            Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        }
        int admitted = frame;
        int top = rematch ? 1024 : 512, left = rematch ? 256 : 3840;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0 && camera.LeftTop == new Vector(left, top) && !player.DeadByAbiss,
            "Incorrect boss or room lock.");

        Until(() => boss.Control.State == Phase.Drop, 10, "No descent.");
        int descent = frame;
        Require(boss.Origin == new Vector(left + 208, top + (rematch ? 64 : 0)) &&
            boss.Waterline == 0 && boss.GetSurfaceY(player.Origin) == null && !player.Underwater,
            "Direct checkpoint entry exposed the private water position before the first move.");
        Tick();
        Require(boss.Waterline == top + 239 && boss.GetSurfaceY(player.Origin) == top + 239,
            "The first $1C/04 movement did not publish the waterline.");
        Until(() => boss.Control.State == Phase.Landing, 60, "No landing.");
        int landing = frame;
        var fraction = rematch ? (FixedSingle)1 / 2 : (FixedSingle)3 / 8;
        Require(boss.Origin == new Vector(left + 208, top + 175 + fraction) &&
            landing - descent == (rematch ? 24 : 30), "Wrong landing.");
        Until(() => boss.Control.State == Phase.Delay, 150, "No challenge.");
        Require(frame - landing == 141 && boss.Waterline == top + 112 &&
            engine.CurrentWaterSurface == top + 112 && player.Underwater &&
            !boss.IsSubmerged(new Vector(left + 60, top + 112)) && boss.IsSubmerged(new Vector(left + 60, top + 113)) &&
            engine.Entities.OfType<BubbleCrabEffect>().Any(e => e.Alive || e.Spawning) && sounds.Contains(0x75), "Incorrect challenge timing, water or cue.");
        Until(() => boss.Control.State == Phase.Fill, 80, "No fill.");
        int filling = frame;
        Require(boss.Control.Timer == 2 && boss.Health == 0 && !engine.Entities.OfType<BubbleCrabEffect>().Any(e => e.Alive), "Missing fill delay.");
        Tick();
        for (int i = 0; i < 64; i++)
        {
            Tick();
            Require(boss.Control.Health == 1 + i / 2 && boss.Health == boss.Control.Health &&
                player.InputLocked && engine.BossIntroducing, "Unexpected HP cadence or early unlock.");
        }
        Tick();
        int battle = frame;
        Require(!player.InputLocked && !engine.BossIntroducing && engine.BossBattle && boss.HealthHUD.Visible &&
            boss.Control.State == Phase.Battle && boss.Health == 32 &&
            sounds.Count(c => c == 0x15) == 32, "Incorrect combat handoff.");
        if (Consts.ENABLE_OST)
            Require(rematch ? music.LastOrDefault() == 0x1A && !music.Contains(0x27) :
                music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing boss music.");

        engine.PlayerGodMode = true;
        Until(() => boss.Control.BarrierActive && boss.Control.BarrierHealth == 35, 1600, "Barrier did not form.");
        int barrier = frame;
        Require(boss.Shield is { Alive: true, Visible: true } && boss.Control.BodyProtected && sounds.Contains(0x71),
            "No linked barrier.");
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(wheel, true);
        wheel.Hurt(boss, 1);
        Require(boss.Health == 32, "Body took damage through the barrier.");
        BusterLemon lemon = engine.Entities.Create<BusterLemon>(new { Shooter = player, Origin = boss.Shield!.Origin });
        lemon.Spawn();
        Until(() => boss.Control.BarrierHealth < 35, 10, "Lemon missed barrier.");
        Require(boss.Control.BarrierHealth == 32 && boss.Health == 32, "Wrong barrier resistance.");
        wheel.Hurt(boss.Shield, 1);
        Tick();
        Require(boss.Control.Barrier == BubbleCrabControl.BarrierMode.Burst && boss.Control.BarrierHealth == 0,
            "Wheel did not burst barrier.");
        int volley = frame;
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        var trace = new List<string>();
        while (trace.Count < 12)
        {
            Tick();
            Require(boss.Control.BodyProtected == (trace.Count < 10), "Wrong protection window.");
            trace.Add(Observe());
        }
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        frame = volley;
        player = engine.Player;
        camera = engine.Camera;
        boss = engine.Entities.OfType<BubbleCrab>().Single(b => b.Alive);
        Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        foreach (var expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Projectile or body diverged after restore.");
        }
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        if (rematch)
        {
            // The first approach leaves X 21 pixels from Crab.
            Until(() => boss.Control.Current == BubbleCrabControl.Action.Guard, 600, "No close guard in the rematch.");
            ClearGuard(150);
        }

        // Crab can land near X again. An immune player standing still
        // keeps triggering guard after each vertical jump ($07:C2B7).
        int shotDeadline = frame + 2600;
        while (frame < shotDeadline && !Shots().Any())
        {
            if (rematch && boss.Control.Current == BubbleCrabControl.Action.Guard && boss.Control.Substate == 0)
                ClearGuard(System.Math.Min(150, shotDeadline - frame));
            else
                Tick();
        }
        Require(Shots().Any(), "No linked shot or summon.");
        int firstShot = frame;
        for (int i = 0; i < 160; i++) Tick();
        while (boss.Health > 0)
        {
            Until(() => !boss.Control.BodyProtected && boss.Control.HitTimer == 0, 1900, "Never vulnerable.", true);
            int hp = boss.Health.Floor();
            wheel.Hurt(boss, 1);
            Tick();
            Require(boss.Control.Health == System.Math.Max(0, hp - 3) && boss.Control.Health == boss.Health,
                "Wrong wheel damage.");
        }
        int lethal = frame, stoppedLine = boss.Waterline;
        X2BossOpening.CheckBurst(engine, boss, Tick, visitsToRegistration: 62);
        Require(frame == lethal + 63 && boss.Exploding && player.InputLocked && engine.CurrentWaterSurface == stoppedLine &&
            boss.Waterline == stoppedLine, "Defeat lost the waterline or skipped the opening hold.");
        Until(() => !boss.Alive, 620, "No clear.");
        Require(defeats == 1 && !Shots().Any() && !engine.Entities.OfType<BubbleCrabBarrier>().Any(e => e.Alive),
            "Incorrect defeat cleanup.");
        if (rematch)
        {
            Require(!engine.BossBattle && !engine.BossIntroducing && engine.Boss == null &&
                !player.InputLocked && music.LastOrDefault() == 0x2C &&
                engine.CurrentWaterSurface == null && engine.CurrentCheckpoint?.Point == 0 && engine.ObjectTile == 0,
                "The rematch left an active boss, water or incorrect fortress state.");
        }
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            bubbleCrab = true, rematch, admitted, descent, landing, filling, battle, barrier, firstShot, lethal,
            stoppedLine, cleared = frame,
            noRom = engine.ROMPath == null
        }));
        return 0;

        void ClearGuard(int budget)
        {
            int crabX = boss.Origin.X.Floor();
            Require(System.Math.Abs(player.Origin.X.Floor() - crabX) < 24, "Guard outside close range.");
            // Aim 28 pixels beyond the room midpoint, on the side with more space.
            bool right = crabX < left + 128;
            input((right ? Keys.RIGHT : Keys.LEFT) | Keys.JUMP);
            try
            {
                Until(() => right ? player.Origin.X >= left + 156 : player.Origin.X <= left + 100,
                    budget, "X could not clear the guard.");
            }
            finally { input(Keys.NONE); }
        }

        void EnterRematch()
        {
            // X2/12 contains the room and event $1E but no playable $40/04
            // pad or checkpoint 4. Stage a test crossing through the existing
            // transfer service. It moves X and restarts the event scanner.
            Require(!boss.Alive && !boss.Spawning && !engine.BossBattle && engine.Boss != boss &&
                boss.SpawnOnCameraColumn && boss.Origin == new Vector(384, 1175) &&
                engine.ObjectTile == 0 && engine.CurrentWaterSurface == null, "The hub claimed a boss or water.");
            camera.FocusOn = null!;
            camera.StopMoving();
            player.NoClip = true;
            player.Velocity = Vector.NULL_VECTOR;
            engine.NoCameraConstraints = true;

            // A view containing the event, one pixel short of the room page,
            // must not claim this encounter or turn on the adjacent water.
            camera.SetOrigin((383, 1152), false);
            player.Origin = (303, 1088);
            Tick();
            Require(!boss.CanSpawnFromProximity() && !boss.Spawning && !boss.Alive &&
                !engine.BossBattle && engine.CurrentWaterSurface == null, "The neighboring page activated Crab.");

            camera.SetOrigin((128, 896), false);
            player.Origin = (47, 832);
            SceneTransferTrigger transfer = engine.Entities.Create<SceneTransferTrigger>(new
            {
                Origin = new Vector(48, 832), Destination = new Vector(256, 1024), LockColumn = false,
                Orientation = SplitterTriggerOrientation.VERTICAL, SpawnOnNear = false
            });
            transfer.Spawn();
            Until(() => transfer.LastObservedSide(player) == SplitterTriggerDirection.BACKWARD, 8,
                "The test transfer did not observe the starting side.");
            player.Origin = (48, 832);
            Tick();
            // $06:AC44 +4..+11 supplies these four integer words.
            Require(camera.LeftTop == new Vector(256, 1024) && player.Origin == new Vector(304, 1088) &&
                engine.CurrentCheckpoint?.Point == 0 && engine.ObjectTile == 0,
                "The transfer changed checkpoint/resources or missed the selected room.");
            engine.NoCameraConstraints = false;
            engine.SetCameraConstraints((384, 1152), Array.Empty<Vector>(),
                new CameraConstraintRequest(256, 512, 1024, 1248, CameraConstraintEdges.All));
            player.NoClip = false;
            camera.FocusOn = player;
            Until(() => boss.Alive && engine.BossBattle, 90, "The room scanner did not admit the placed Crab.");
            Require(boss.Control.Rematch && !music.Contains(0x27), "The rematch ran the ordinary entrance.");
        }

        string Observe() => $"{boss.Control.State}/{boss.Control.Current}/{boss.Control.Animation}/{boss.Control.AnimationAge}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{camera.LeftTop}/{engine.RNG.Value}/{boss.Waterline}/" +
            $"{boss.Shield?.Origin}/{boss.Shield?.Visible}/{boss.Control.Barrier}/{boss.Control.BarrierHealth}/" +
            string.Join(",", Shots().Select(e => $"{e.Projectile.Role}/{e.Projectile.State}/{e.Origin}/{e.Velocity}/{e.Visible}"));

        IEnumerable<BubbleCrabShot> Shots() => engine.Entities.OfType<BubbleCrabShot>().Where(p =>
            p.Owner == boss && (p.Alive || p.Spawning) && !p.MarkedToRemove);

        void Until(Func<bool> condition, int budget, string message, bool breakShield = false)
        {
            while (!condition() && budget-- > 0)
            {
                if (breakShield && boss.Control.BarrierActive && boss.Control.BarrierHealth > 0) wheel.Hurt(boss.Shield!, 1);
                Tick();
            }
            Require(condition(), message);
        }

        void Tick()
        {
            var before = (boss.Control.State, boss.Control.Current, boss.Control.Barrier);
            BaseEngine.RunSingleFrame();
            if (before != (boss.Control.State, boss.Control.Current, boss.Control.Barrier))
                Console.WriteLine($"{frame}: {boss.Control.State}/{boss.Control.Current}/{boss.Control.Barrier} {boss.Origin} {boss.Health} {boss.Waterline}");
            frame++;
            Require(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying, "X died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException($"{message} Frame={frame}, X={player.Origin}, camera={camera.LeftTop}, " +
                    $"BubbleCrab={boss.Control.State}/{boss.Control.Current}/{boss.Control.AnimationAge}@{boss.Origin}, " +
                    $"timer={boss.Control.Timer}, HP={boss.Health}, shield={boss.Control.Barrier}/{boss.Control.BarrierHealth}, water={boss.Waterline}, seed={engine.RNG.Value}.");
        }
    }

    private sealed class WheelProbe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex => 10;
    }
}
