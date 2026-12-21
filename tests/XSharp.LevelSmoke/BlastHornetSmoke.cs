using System.Text;
using System.Text.Json;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;
using Phase = XSharp.Bosses.X3.BlastHornetControl.Phase;

internal static class BlastHornetSmoke
{
    private readonly record struct Sample(Phase State, int Animation, int Age, int Index, Vector Position,
        Vector StoredSpeed, Vector Sprite, int HP, int Gauge, Vector Player, Vector Camera, ushort Seed);

    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X3 || engine.CurrentStage != 1 || engine.CurrentCheckpoint?.Point != 2)
            throw new InvalidOperationException("Use X3/01.xlevel at checkpoint 2 with the X3 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<BlastHornet>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0, pulses = 0;
        bool arrived = false;
        var music = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X3) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X3 && cue.Command == 0x15) pulses++; };
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
            player.Origin.X == 7808 && camera.LeftTop == new Vector(7680, 2048), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(7928, 2199) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(8096, 2208) && !boss.Alive && !boss.Spawning, "Missing dormant $53 or second door.");

        DoorReplay.ActivateBarrier(engine, enhanced: false);
        DoorReplay? capture = null;
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the second door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control of X.");
        for (int i = 0; i < 24; i++) Tick();
        Require(door.State == BossDoorState.OPEN, "Expected a scroll in progress.");
        var replay = capture = new DoorReplay(engine, door);
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop == new Vector(7936, 2048) && !boss.Alive && !engine.BossBattle,
            "Incorrect scroll or early admission.");
        arrived = true;
        Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        int admitted = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0, "Incorrect boss or room lock.");

        WaitFor(Phase.Delay, 180);
        Require(!boss.Visible, "Hornet became visible before its first animation update.");
        Require(boss.Control.Origin == new Vector(8144, 2016) && !boss.Control.FacingRight,
            "Wrong entry origin or facing.");
        Tick();
        Require(boss.Visible && boss.Animations["Wings"].CurrentFrame == 1, "Incorrect first wing pose.");
        WaitFor(Phase.Descent, 90);
        capture = null;
        WaitFor(Phase.EntryPause, 90);
        Require(boss.Control.Origin == new Vector(8144, 2145.5) && boss.Control.Velocity == new Vector(0, -4.75),
            "Entry braking lost its fractional position or stored speed.");
        WaitFor(Phase.Fill, 210);
        int filling = frame;
        for (int i = 1; i <= 65; i++)
        {
            Tick();
            Require(engine.BossIntroducing && player.InputLocked && boss.Control.State == Phase.Fill &&
                boss.Control.Health == i / 2 && boss.Health == i / 2, "Wrong health cadence or early release.");
        }
        Tick();
        int battle = frame;
        Require(boss.Control.State == Phase.Rise && engine.BossBattle && !engine.BossIntroducing &&
            !player.InputLocked && boss.HealthHUD.Visible && boss.HealthHUD.Value == 32 && pulses == 32,
            "The health bar, fill sounds or combat handoff did not match.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing introduction or battle music.");

        // The first orbit gate is index 16. Request a dive without overriding the body's movement.
        engine.PlayerGodMode = true;
        WaitFor(Phase.Orbit, 12);
        engine.RNG.UpdateSeed(1);
        WaitFor(Phase.DiveWindup, 20);
        Require(boss.Control.OrbitIndex == 16 && boss.Control.Origin == new Vector(8133, 2105.5),
            "Orbit did not preserve the half pixel at the first gate.");
        NativeX3Buster lemon = engine.Entities.Create<NativeX3Buster>(new
        {
            PlayerOwner = player, WeaponId = (byte)0, OverrideProfile = BusterProfile.X3,
            InitialDirection = Direction.RIGHT, Origin = boss.Hitbox.Center
        });
        lemon.Spawn();
        Until(() => boss.Health < 32, 12, "The X3 buster missed Hornet during windup.");
        Require(boss.Health == 31 && boss.Control.Health == 31, "One lemon must remove one HP.");
        Require(boss.Palette.Name == "X3.BlastHornet.Hit" &&
            boss.Palette.GetColor(2).R == 136 && boss.Palette.GetColor(1).B == 224,
            "Hornet body slot 15 or separate effect color changed.");
        WaitFor(Phase.Dive, 100);
        var launch = boss.Control.Origin;
        Tick();
        Require(boss.Control.State == Phase.Dive && boss.Control.Velocity.Y > 0 &&
            boss.Control.Origin == launch + boss.Control.Velocity, "The dive did not integrate its stored velocity.");

        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        int dive = frame;
        var saved = Observe();
        var trace = new List<Sample>();
        while (boss.Control.State == Phase.Dive && trace.Count < 160)
        {
            Tick();
            trace.Add(Observe());
        }
        Require(trace.Count > 1 && boss.Control.State == Phase.Pullback, "Dive never resolved terrain contact.");
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        frame = dive;
        player = engine.Player;
        camera = engine.Camera;
        boss = engine.Entities.OfType<BlastHornet>().Single(b => b.Alive);
        Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss) &&
            engine.BossBattle && !engine.BossIntroducing && Observe() == saved, "Save lost the moving boss or HUD.");
        foreach (var expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Dive diverged after restore.");
        }

        WaitFor(Phase.Return, 60);
        WaitFor(Phase.PrepareVolley, 240);
        WaitFor(Phase.VolleyRelease, 10);
        Require(VolleyCount() == 0, "Volley appeared before its release marker.");
        WaitFor(Phase.VolleyEnd, 40);
        Until(() => VolleyCount() == 5, 5, "The first release did not create five live projectiles.");
        int volley = frame;
        WaitFor(Phase.Orbit, 50);
        Require(boss.Health == 31 && boss.Control.Health == 31 && boss.HealthHUD.Value == 31 &&
            camera.LeftTop == new Vector(7936, 2048), "The volley changed HP or lost the room camera.");
        int returned = frame;
        const string wellId = BaseEngine.GravityWellWeaponId;
        engine.TryUnlockWeapon(wellId);
        Require(engine.TrySelectWeapon(wellId), "Gravity Well unavailable in the X3 package.");
        try { input(Keys.RIGHT); Tick(); input(Keys.SHOT); Tick(); }
        finally { input(Keys.NONE); }

        Until(() => boss.Control.Gravity.Active, 80, "The ordinary field missed Hornet.");
        var well = engine.Entities.OfType<X3GravityWellWeapon>().Single(w => w.Alive && !w.MarkedToRemove);
        Require(!well.Charged && well.PlayerOwner == player && well.FieldActive && boss.Health == 31,
            "Capture did not come from X's ordinary field or debited HP immediately.");
        Until(() => boss.Control.Health < 31, 25, "Gravity Well never pulsed.");
        Require(well.FieldActive && boss.Control.Gravity.Active && boss.Health == 30 && boss.HealthHUD.Value == 30,
            "First pulse did not remove exactly one HP.");
        Until(() => !boss.Control.Gravity.Active, 175, "Hornet failed to recover after field expiry.");
        Require(!well.FieldActive && boss.Control.State == Phase.Pullback &&
            boss.Control.Health == 27 && boss.Health == 27 && boss.HealthHUD.Value == 27,
            "Expected four pulses and recovery into pullback.");
        int gravityReleased = frame;
        int notifications = 0, notified = 0;
        bool correctDefeat = false;
        boss.BossDefeatedEvent += (source, killer) =>
        {
            notifications++;
            notified = frame + 1;
            correctDefeat = ReferenceEquals(source, boss) && ReferenceEquals(killer, player);
        };

        // A live Gravity Well ends the weapon scan even after its field turns off.
        Until(() => !well.Alive || well.MarkedToRemove, 180, "The expired well still occupied a weapon slot.");
        engine.PlayerGodMode = true;
        ShootDownTo(19);
        // The low-HP decision is made on return from a dive. Leave time for
        // the tracker and first bee even if the tracker locks immediately.
        WaitFor(Phase.TrackerDelay, 1500);
        WaitFor(Phase.TrackerWindup, 300);
        Until(() => HasChild(BlastHornetControl.ShotKind.Tracker), 5, "No live $21 tracker at low HP.");
        int tracker = frame;
        Require(boss.Control.BeesRemaining == 4, "Tracker did not initialize four bees.");
        WaitFor(Phase.Dispatch, 100);
        Tick();
        Require(boss.Control.State == Phase.BeeDelay && boss.Control.BeesRemaining == 3,
            "The first successful bee dispatch did not consume exactly one slot.");
        Until(() => HasChild(BlastHornetControl.ShotKind.Bee), 5, "Bee dispatch produced no live child.");
        int bee = frame;

        var bar = boss.HealthHUD;
        ShootDownTo(0);
        int lethal = frame;
        Require(boss.Control.State == Phase.Defeat && !boss.Exploding && notifications == 0,
            "The lethal hit skipped Hornet's fall.");
        WaitFor(Phase.Fall, 4);
        Require(player.InputLocked, "X remained mobile during the defeat fall.");
        Until(() => boss.Control.Timer == 29, 120, "Hornet did not land and start its defeat countdown.");
        int landed = frame;
        Require(boss.Control.State == Phase.Fall && !boss.Exploding && notifications == 0,
            "The explosion started before the floor countdown.");
        WaitFor(Phase.Explosions, 36);
        Require(frame - landed == 30 && boss.Exploding && player.InputLocked && notifications == 0,
            "Wrong floor delay or missing defeat lock.");
        Until(() => notifications > 0, 720, "No stage victory notification.");
        Until(() => !boss.Alive && !bar.Alive, 15, "The defeated boss or HUD failed to retire.");
        Require(notifications == 1 && correctDefeat && player.InputLocked && boss.Control.State == Phase.Removed,
            "Expected exactly one stage victory from Hornet for the current player.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            blastHornet = true, admitted, filling, pulses, battle, dive, snapshotFrames = trace.Count,
            volley, returned, gravityReleased, tracker, bee, lethal, landed, notified, notifications,
            hp = boss.Health.Floor(), noRom = engine.ROMPath == null
        }));
        replay.Verify(engine);
        return 0;

        bool HasChild(BlastHornetControl.ShotKind kind) => engine.Entities.OfType<BlastHornetProjectile>()
            .Any(p => p.Alive && !p.MarkedToRemove && p.Kind == kind);

        void ShootDownTo(int target)
        {
            for (int hp = boss.Control.Health; hp > target; hp--)
            {
                Until(() => boss.Visible && !boss.Control.Gravity.Active && boss.Control.Receiver == 0x12 &&
                    boss.Control.FlashTicks == 0, 180, "Hornet never restored its normal receiver.");
                Require(boss.Health == hp && boss.Control.Health == hp && notifications == 0,
                    "HP changed or victory was signalled before the next buster hit.");
                NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
                {
                    PlayerOwner = player, WeaponId = (byte)0, OverrideProfile = BusterProfile.X3,
                    InitialDirection = boss.Origin.X < player.Origin.X ? Direction.LEFT : Direction.RIGHT,
                    Origin = boss.Hitbox.Center
                });
                shot.Spawn();
                Until(() => boss.Health < hp, 12, $"Buster missed Hornet at {hp} HP.");
                Require(boss.Health == hp - 1 && boss.Control.Health == hp - 1 &&
                    (hp == 1 || boss.Control.Receiver == 1 && boss.Control.FlashTicks > 0),
                    "Unexpected X3 buster damage or missing flash receiver.");
                if (hp > 1)
                {
                    Require(boss.Palette.Name == "X3.BlastHornet.Hit", "No immediate damage flash.");
                    for (int i = 0; i < 4; i++)
                    {
                        Tick();
                        string expected = (player.X3LogicCounter & 2) == 0 ? "X3.BlastHornet.Hit" : "X3.BlastHornet";
                        Require(boss.Palette.Name == expected, $"Wrong damage bank at {player.X3LogicCounter}.");
                    }
                }
            }
        }

        int VolleyCount() => engine.Entities.OfType<BlastHornetProjectile>().Count(p =>
            p.Alive && !p.MarkedToRemove && p.Kind == BlastHornetControl.ShotKind.Volley);

        Sample Observe() => new(boss.Control.State, boss.Control.Animation, boss.Control.AnimationAge,
            boss.Control.OrbitIndex, boss.Control.Origin, boss.Control.Velocity, boss.Origin,
            boss.Health.RawValue, boss.HealthHUD.Value.RawValue, player.Origin, camera.LeftTop, engine.RNG.Value);

        void WaitFor(Phase state, int budget) =>
            Until(() => boss.Control.State == state, budget, $"Missing Hornet phase {state}.");

        void Until(Func<bool> condition, int budget, string message)
        {
            while (!condition() && budget-- > 0) Tick();
            Require(condition(), message);
        }

        void Tick()
        {
            int previous = boss.Control.FlashTicks;
            BaseEngine.RunSingleFrame();
            X3BossFlashCheck.Verify(boss, previous, boss.Control.FlashTicks, player.X3LogicCounter);
            frame++;
            if (player.CrossingBossDoor) DoorReplay.CheckBarrier(engine);
            capture?.Record(engine);
            if (arrived)
                Require(camera.LeftTop == new Vector(7936, 2048), "Camera left the destination room after crossing.");
            Require(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying, "X died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException($"{message} Frame={frame}, X={player.Origin}, camera={camera.LeftTop}, " +
                    $"Hornet={(boss.Alive ? boss.Control.State.ToString() : "inactive")}@{boss.Origin}, HP={boss.Health}.");
        }
    }
}
