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
using Keys = XSharp.Engine.Keys;

internal static class CrushCrawfishSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X3 || engine.CurrentStage != 6 || engine.CurrentCheckpoint?.Point != 2)
            throw new InvalidOperationException("Use X3/06.xlevel at checkpoint 2 with the X3 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<CrushCrawfish>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0;
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X3) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X3) sounds.Add(cue.Command); };

        // X3/06 room. Walk through the authored second door.
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
            player.Origin.X == 6016 && camera.LeftTop == new Vector(5888, 1536), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(6136, 1639) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(6176, 1664) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
            "Expected the closed second door and dormant event $54.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the second door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control of X.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop == new Vector(6144, 1536) && !boss.Alive && !engine.BossBattle,
            "Incorrect scroll or early admission.");
        Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        int admitted = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0, "Incorrect boss or room lock.");

        Until(() => boss.Control.State == 4 && boss.Control.Step == 2, 180, "No descent.");
        int descent = frame;
        Require(descent == admitted + 1 && boss.Origin == new Vector(6336, 1504) && !boss.Control.FacingRight &&
            boss.Control.Velocity == new Vector(0, 3) && boss.Visible, "Unexpected entry.");
        Advance(65);
        Require(boss.Control.Step == 2 && boss.Origin.Y == 1699, "Early landing.");
        Tick();
        Require(boss.Control.Step == 4 && boss.Origin.Y == 1703, "Incorrect floor correction.");
        Until(() => boss.Control.Step == 8, 150, "Missing introduction pose.");
        int filling = frame;
        Require(filling - descent == 141 && boss.Control.Step == 8 && boss.Health == 0 && boss.Control.Timer == 2, "Unexpected fill start.");
        for (int i = 1; i <= 65; i++)
        {
            Tick();
            Require(boss.Control.Step == 8 && player.InputLocked && engine.BossIntroducing &&
                boss.Health == i / 2 && boss.Control.Health == i / 2 &&
                sounds.Count(c => c == 0x15) == i / 2, "Wrong health cadence or early release.");
        }
        Tick();
        int battle = frame;
        Require(battle - descent == 207 && boss.Control.Mode == 2 && boss.Control.State == 0 && !engine.BossIntroducing && engine.BossBattle &&
            !player.InputLocked && boss.HealthHUD.Visible && boss.HealthHUD.Value == 32, "Bad combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing boss music.");

        // Close the distance for the first dash. Hold a single direction for
        // a whole window, then alternate fresh button presses for the second.
        input(Keys.RIGHT);
        try { Until(() => player.CaptureOwner == boss, 45, "No dash grab."); }
        finally { input(Keys.NONE); }
        int grab = frame;
        int hpBefore = player.Health.Floor();
        input(Keys.RIGHT);
        Advance(30);
        Require(player.CaptureOwner == boss && boss.Control.Timer == 161,
            "A held direction should not escape the claw.");
        for (int i = 0; i < 30; i++)
        {
            input(i % 2 == 0 ? Keys.LEFT : Keys.NONE);
            Tick();
        }
        input(Keys.NONE);
        Require(!player.IsCaptured && player.Falling && boss.Control.State == 8 && player.Health == hpBefore - 1,
            "Failed to escape or incorrect damage during capture.");
        int escape = frame;
        engine.PlayerGodMode = true;
        JumpAtSelection();
        Until(() => Shots(CrushCrawfishProjectile.Claw) == 1, 100, "No detachable claw.");
        int claw = frame;
        var detached = engine.Entities.OfType<CrushCrawfishShot>().Single(e => e.Alive);
        Require(detached.Owner == boss && detached.Control.Kind == CrushCrawfishProjectile.Claw &&
            detached.SpriteSheetName == boss.SpriteSheetName, "Lost claw ownership or shared graphics.");
        Require(!boss.Control.ClawAttached && sounds.Contains(0x70), "Attached flag or throw cue missing.");

        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        var trace = new List<string>();
        while (!boss.Control.ClawAttached && trace.Count < 200)
        {
            Tick();
            trace.Add(Observe());
        }
        Require(boss.Control.ClawAttached && trace.Count > 2, "Missing return signal.");
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        frame = claw;
        player = engine.Player;
        camera = engine.Camera;
        boss = engine.Entities.OfType<CrushCrawfish>().Single(b => b.Alive);
        Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        foreach (var expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Projectile or body diverged after restore.");
        }
        Until(() => boss.Control.State == 8, 16, "Claw did not return to idle.");
        JumpAtSelection();
        Until(() => Shots(CrushCrawfishProjectile.Volley) > 0, 100, "No volley.");
        int volley = frame;
        Until(() => sounds.Count(c => c == 0x72) == 2, 110, "Expected two volley cues.");
        Require(!player.IsCaptured && player.Health == hpBefore - 1, "God mode failed.");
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
        Require(boss.Control.Mode == 4 && notifications == 0 && sounds.Contains(0x21), "Defeat or hit cue timing.");
        Until(() => boss.Exploding, 180, "Missing explosion.");
        Until(() => notifications > 0, 720, "No stage victory notification.");
        Until(() => !boss.Alive && !bar.Alive, 15, "The defeated boss or HUD failed to retire.");
        Require(notifications == 1 && correctDefeat && player.InputLocked &&
            !engine.Entities.OfType<CrushCrawfishShot>().Any(e => e.Alive), "Defeat failed to clean up the fight.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            crushCrawfish = true, admitted, descent, filling, battle, grab, escape, claw, volley,
            snapshotFrames = trace.Count, lethal, notified, notifications, hp = boss.Health.Floor(), noRom = engine.ROMPath == null
        }));
        return 0;

        string Observe() => $"{boss.Control.Mode}/{boss.Control.State}/{boss.Control.Step}/{boss.Control.Selector}/{boss.Control.Pose}/{boss.Control.Timer}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{player.Velocity}/{camera.LeftTop}/{engine.RNG.Value}/" +
            string.Join(",", engine.Entities.OfType<CrushCrawfishShot>().Where(e => e.Alive).Select(e =>
                $"{e.Owner == boss}/{e.Control.Kind}/{e.Control.DistanceTicks}/{e.Control.State}/{e.Origin}/{e.Velocity}/{e.Control.Pose}/{e.Visible}"));

        void JumpAtSelection()
        {
            Until(() => boss.Control.State == 8 && boss.Control.Timer == 12, 120, "No decision window.");
            input(Keys.JUMP);
            try { Advance(13); }
            finally { input(Keys.NONE); }
            Require((player.Origin.Y.Floor() & 255) < 144, "Failed to jump above the attack threshold.");
        }

        void ShootDownTo(int target)
        {
            while (boss.Health > target)
            {
                int hp = boss.Health.Floor();
                Until(() => boss.Visible && boss.Control.Receiver == 0x17 && boss.Control.HitCooldown == 0, 800,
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
                    (hp == 1 || boss.Control.Receiver == 1 && boss.Control.HitCooldown == 60),
                    "Unexpected damage or recovery.");
            }
        }

        int Shots(CrushCrawfishProjectile kind) => engine.Entities.OfType<CrushCrawfishShot>().Count(p =>
            p.Owner == boss && p.Alive && !p.MarkedToRemove && p.Control.Kind == kind);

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
            int previous = boss.Control.HitCooldown;
            BaseEngine.RunSingleFrame();
            X3BossFlashCheck.Verify(boss, previous, boss.Control.HitCooldown, player.X3LogicCounter);
            frame++;
            Require(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying, "X died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException($"{message} Frame={frame}, X={player.Origin}, camera={camera.LeftTop}, " +
                    $"Crawfish={boss.Control.Mode}/{boss.Control.State}/{boss.Control.Step}/{boss.Control.AnimationAge}@{boss.Origin}, " +
                    $"timer={boss.Control.Timer}, HP={boss.Health}, receiver={boss.Control.Receiver}, seed={engine.RNG.Value}.");
        }
    }
}
