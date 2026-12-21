using System.Text;
using System.Text.Json;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X3.NeonTigerPhase;
using Kind = XSharp.Bosses.X3.NeonTigerProjectileKind;
using Keys = XSharp.Engine.Keys;

internal static class NeonTigerSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X3 || engine.CurrentStage != 8 || engine.CurrentCheckpoint?.Point != 2)
            throw new InvalidOperationException("Use X3/08.xlevel at checkpoint 2 with the X3 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<NeonTiger>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0;
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X3) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X3) sounds.Add(cue.Command); };

        // X3/08 room. Walk through the authored second door.
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
            player.Origin.X == 7296 && camera.LeftTop == new Vector(7168, 1280), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(7416, 1447) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(7632, 1408) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
            "Expected the closed second door and dormant event $56.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the second door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control of X.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop == new Vector(7424, 1280) && !boss.Alive && !engine.BossBattle,
            "Incorrect scroll or early admission.");
        Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        int admitted = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0, "Incorrect boss or room lock.");

        Until(() => boss.Control.Phase == Phase.Falling, 180, "No descent.");
        int descent = frame;
        Require(descent == admitted + 2 && boss.Origin == new Vector(7632, 1248) && !boss.Control.Right &&
            boss.Control.Velocity == new Vector(0, 3) && boss.Visible, "Unexpected entry.");
        Advance(65);
        Require(boss.Control.Phase == Phase.Falling && boss.Origin.Y == 1443, "Early landing.");
        Tick();
        Require(boss.Control.Phase == Phase.Landing && boss.Origin.Y == 1447, "Incorrect floor correction.");
        Until(() => boss.Control.Phase == Phase.Filling, 150, "Missing introduction pose.");
        int filling = frame;
        Require(filling - descent == 126 && boss.Control.Phase == Phase.Filling && boss.Health == 0 && boss.Control.Timer == 2, "Unexpected fill start.");
        for (int i = 1; i <= 65; i++)
        {
            Tick();
            Require(boss.Control.Phase == Phase.Filling && player.InputLocked && engine.BossIntroducing &&
                boss.Health == i / 2 && boss.Control.Health == i / 2 &&
                sounds.Count(c => c == 0x15) == i / 2, "Wrong health cadence or early release.");
        }
        Tick();
        int battle = frame;
        Require(battle - descent == 192 && boss.Control.Phase == Phase.Combat && !engine.BossIntroducing && engine.BossBattle &&
            !player.InputLocked && boss.HealthHUD.Visible && boss.HealthHUD.Value == 32, "Bad combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing boss music.");

        engine.PlayerGodMode = true;
        input(Keys.SHOT);
        try { Advance(47); }
        finally { input(Keys.NONE); }
        Require(boss.Control.Step == 2 && boss.Control.Receiver != 0x0D && !player.ChargedBusterActive, "Charging alone caused a guard.");
        Until(() => boss.Control.Receiver == 0x0D && player.ChargedBusterActive, 10, "No guard on charged shot.");
        int guard = frame;
        Require(boss.Control.Script == 17, "Wrong guard animation.");
        engine.RNG.UpdateSeed(1);
        Until(() => Active(Kind.Ray), 110, "No ray volley.");
        int volley = frame;
        Require(sounds.Contains(0x72), "Missing launch cue.");
        var ray = engine.Entities.OfType<NeonTigerShot>().Single(e => e.Alive);
        Require(ray.Owner == boss && ray.Visible && ray.Control.Pose == 0 && ray.ContactDamage == 2,
            "Incorrect initial projectile state.");

        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        var trace = new List<string>();
        while (trace.Count < 114)
        {
            Tick();
            trace.Add(Observe());
        }
        Require(sounds.Count(c => c == 0x72) == 5, "Expected five ray launches.");
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        frame = volley;
        player = engine.Player;
        camera = engine.Camera;
        boss = engine.Entities.OfType<NeonTiger>().Single(b => b.Alive);
        Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        foreach (var expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Projectile or body diverged after restore.");
        }
        engine.RNG.UpdateSeed(2);
        Until(() => boss.Control.Action == NeonTigerAction.ToWall && boss.Control.Flight, 120, "No wall approach.");
        Until(() => boss.Control.Action == NeonTigerAction.WallChoice, 100, "Missed the left wall.");
        int wall = frame;
        Require(boss.Origin.X.Floor() == 7454 && boss.Control.Right && !boss.Control.Flight, "Incorrect wall correction or turn.");
        Until(() => Active(Kind.GroundClaw), 100, "Missing dive strike.");
        int claw = frame;
        Require(sounds.Contains(0x73) && boss.Origin.Y == FixedSingle.FromSubpixels(1447 * 256 + 128) &&
            engine.Entities.OfType<NeonTigerShot>().Any(e => e.Alive && e.Control.Contact && !e.Visible && e.ContactDamage == 8),
            "Incorrect claw contact or presentation.");

        engine.RNG.UpdateSeed(4);
        Until(() => boss.Control.Action == NeonTigerAction.Traverse && boss.Control.Leg == 3, 380, "Missing fourth leg.");
        Until(() => boss.Control.Action == NeonTigerAction.Idle, 120, "No return to the floor.");
        int traversal = frame;
        Require(boss.Origin.Y == FixedSingle.FromSubpixels(1447 * 256 + 128) && sounds.Contains(0x70), "Missed landing sound or floor.");

        engine.RNG.UpdateSeed(1);
        ShootDownTo(9);
        engine.RNG.UpdateSeed(2);
        Until(() => boss.Control.Action == NeonTigerAction.Charge && boss.Control.ChargeLevel == 1, 400,
            "Low HP charge unavailable.");
        int charge = frame;
        Require(boss.Control.Receiver == 1, "Charge not protected.");
        Until(() => boss.PaletteName.EndsWith(".Charge1"), 5, "Missing charge colors.");
        Until(() => boss.Control.Action == NeonTigerAction.Idle, 360, "Charge did not finish.");
        Require(boss.Control.Receiver == 0x19 && boss.Control.ChargeLevel == 0, "Charge did not restore vulnerability.");
        engine.RNG.UpdateSeed(1);
        var bar = boss.HealthHUD;
        int notifications = 0, notified = 0;
        bool correctDefeat = false;
        boss.BossDefeatedEvent += (source, killer) =>
        {
            notifications++;
            notified = frame + 1;
            correctDefeat = ReferenceEquals(source, boss) && ReferenceEquals(killer, player);
        };

        ShootDownTo(0);
        int lethal = frame;
        Require(boss.Control.Phase == Phase.Defeat && notifications == 0 && sounds.Contains(0x21), "Defeat or hit cue timing.");
        Until(() => boss.Exploding, 180, "Missing explosion.");
        Until(() => notifications > 0, 720, "No stage victory notification.");
        Until(() => !boss.Alive && !bar.Alive, 15, "The defeated boss or HUD failed to retire.");
        Require(notifications == 1 && correctDefeat && player.InputLocked &&
            !engine.Entities.OfType<NeonTigerShot>().Any(e => e.Alive), "Defeat failed to clean up the fight.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            neonTiger = true, admitted, descent, filling, battle, volley, wall, claw, traversal, charge, guard,
            snapshotFrames = trace.Count, lethal, notified, notifications, hp = boss.Health.Floor(), noRom = engine.ROMPath == null
        }));
        return 0;

        string Observe() => $"{boss.Control.Phase}/{boss.Control.Script}/{boss.Control.Pose}/{boss.Control.Timer}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{player.Velocity}/{camera.LeftTop}/{engine.RNG.Value}/" +
            string.Join(",", engine.Entities.OfType<NeonTigerShot>().Where(e => e.Alive).Select(e =>
                $"{e.Owner == boss}/{e.Control.Kind}/{e.Control.Angle}/{e.Origin}/{e.Velocity}/{e.Control.Pose}/{e.Visible}"));

        void ShootDownTo(int target)
        {
            while (boss.Health > target)
            {
                int hp = boss.Health.Floor();
                Until(() => boss.Visible && boss.Control.Receiver == 0x19 && boss.Control.Invulnerability == 0, 800,
                    "Boss never became vulnerable.");
                NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
                {
                    PlayerOwner = player, WeaponId = (byte)0, OverrideProfile = BusterProfile.X3,
                    InitialDirection = boss.Origin.X < player.Origin.X ? Direction.LEFT : Direction.RIGHT,
                    Origin = boss.Hitbox.Center
                });
                shot.Spawn();
                Until(() => boss.Health < hp, 12, "Placed buster missed the body.");
                Require(boss.Health == hp - 1 && boss.Control.Health == hp - 1 &&
                    (hp == 1 || boss.Control.Receiver == 1 && boss.Control.Invulnerability == 60),
                    "Unexpected damage or recovery.");
            }
        }

        bool Active(Kind kind) => engine.Entities.OfType<NeonTigerShot>().Any(p =>
            p.Owner == boss && p.Alive && !p.MarkedToRemove && p.Control.Kind == kind && p.Control.Contact);

        void Advance(int count)
        {
            for (int i = 0; i < count; i++) Tick();
        }

        void Until(Func<bool> condition, int budget, string message)
        {
            while (!condition() && budget-- > 0) Tick();
            Require(condition(), message);
        }

        void Tick()
        {
            int previous = boss.Control.Invulnerability;
            BaseEngine.RunSingleFrame();
            X3BossFlashCheck.Verify(boss, previous, boss.Control.Invulnerability, player.X3LogicCounter);
            frame++;
            Require(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying, "X died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException($"{message} Frame={frame}, X={player.Origin}, camera={camera.LeftTop}, " +
                    $"Tiger={boss.Control.Phase}/{boss.Control.Action}/{boss.Control.Step}/{boss.Control.Script}/{boss.Control.ScriptAge}@{boss.Origin}, " +
                    $"timer={boss.Control.Timer}, HP={boss.Health}, receiver={boss.Control.Receiver}, seed={engine.RNG.Value}.");
        }
    }
}
