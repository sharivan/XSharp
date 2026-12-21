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
using Phase = XSharp.Bosses.X3.GravityBeetleControl.Phase;
using ShotKind = XSharp.Bosses.X3.GravityBeetleControl.ShotKind;

internal static class GravityBeetleSmoke
{
    private readonly record struct Sample(Phase State, int Script, int Pose, int Age, int Receiver, int Recovery, int Checks,
        Vector Position, Vector StoredSpeed, Vector Sprite, int HP, int Gauge, Vector Player, Vector Camera, ushort Seed);

    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X3 || engine.CurrentStage != 3 || engine.CurrentCheckpoint?.Point != 2)
            throw new InvalidOperationException("Use X3/03.xlevel at checkpoint 2 with the X3 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<GravityBeetle>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0, pulses = 0;
        var music = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X3) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X3 && cue.Command == 0x15) pulses++; };
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
            player.Origin.X == 6528 && camera.LeftTop == new Vector(6400, 256), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(6648, 391) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(6816, 384) && !boss.Alive && !boss.Spawning, "Missing dormant $59 or second door.");

        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the second door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control of X.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop == new Vector(6656, 256) && !boss.Alive && !engine.BossBattle,
            "Incorrect scroll or early admission.");
        Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        int admitted = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0, "Incorrect boss or room lock.");

        WaitFor(Phase.EntryDelay, 180);
        Require(boss.Control.Origin == new Vector(6864, 224) && !boss.Control.FacingRight &&
            boss.Control.Velocity == new Vector(0, 3), "Wrong entry origin, facing or speed.");
        WaitFor(Phase.Descending, 12);
        WaitFor(Phase.EntryLanding, 100);
        var standing = boss.Control.Origin;
        Require(standing == new Vector(6864, 423) && boss.Origin == standing,
            "The body missed the floor at Y=448.");
        WaitFor(Phase.EntrancePose, 30);
        WaitFor(Phase.Filling, 210);
        int filling = frame;
        for (int i = 1; i <= 65; i++)
        {
            Tick();
            Require(engine.BossIntroducing && player.InputLocked && boss.Control.State == Phase.Filling &&
                boss.Control.Health == i / 2 && boss.Health == i / 2, "Wrong health cadence or early release.");
        }

        // The shared seed selects one landing check and the two-marker throw.
        engine.RNG.UpdateSeed(1);
        Tick();
        int battle = frame;
        Require(boss.Control.State == Phase.Ready && engine.BossBattle && !engine.BossIntroducing &&
            !player.InputLocked && boss.HealthHUD.Visible && boss.HealthHUD.Value == 32 && pulses == 32 &&
            boss.Control.Receiver == 0x14 && boss.Control.LandingChecks == 1, "Wrong combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing introduction or battle music.");

        engine.PlayerGodMode = true;
        WaitFor(Phase.Crouching, 90);
        WaitFor(Phase.Jumping, 60);
        Require(boss.Control.Velocity == new Vector(-1, -3.75) &&
            boss.Control.Origin == standing + boss.Control.Velocity, "Incorrect takeoff integration.");
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        int jump = frame;
        var saved = Observe();
        var trace = new List<Sample>();
        while (boss.Control.State == Phase.Jumping && trace.Count < 120)
        {
            Tick();
            trace.Add(Observe());
        }
        // The terrain resolver corrects whole pixels only, preserving the last half pixel.
        Require(boss.Control.State == Phase.Landing && boss.Control.Origin == new Vector(6827, 423.5) &&
            trace.Any(s => s.Script == 4 && s.StoredSpeed.Y > 0), "Jump did not descend and resolve the floor.");
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        frame = jump;
        player = engine.Player;
        camera = engine.Camera;
        boss = engine.Entities.OfType<GravityBeetle>().Single(b => b.Alive);
        Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss) &&
            engine.BossBattle && !engine.BossIntroducing && Observe() == saved, "Save lost the moving boss or HUD.");
        foreach (var expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Jump diverged after restore.");
        }

        engine.PlayerGodMode = true;
        engine.RNG.UpdateSeed(1);
        WaitFor(Phase.DoubleThrow, 60);
        Require(!HasOrb(ShotKind.Horizontal) && !HasOrb(ShotKind.Vertical), "Orb spawned before the throw.");
        NativeX3Buster lemon = engine.Entities.Create<NativeX3Buster>(new
        {
            PlayerOwner = player, WeaponId = (byte)0, OverrideProfile = BusterProfile.X3,
            InitialDirection = Direction.RIGHT, Origin = boss.Hitbox.Center
        });
        lemon.Spawn();
        Until(() => boss.Health < 32, 12, "The X3 buster missed Beetle during windup.");
        Require(boss.Health == 31 && boss.Control.Health == 31 && boss.Control.Receiver == 1 &&
            boss.Control.RecoveryTicks > 0, "Expected one damage and the recovery receiver.");
        Until(() => HasOrb(ShotKind.Horizontal), 100, "The first marker produced no live horizontal orb.");
        int horizontal = frame;
        Require(!HasOrb(ShotKind.Vertical) && boss.Control.Receiver == 0x14 && boss.Control.RecoveryTicks == 0,
            "Premature vertical release or missing receiver restoration.");
        Until(() => HasOrb(ShotKind.Vertical), 100, "The second marker produced no live vertical orb.");
        int vertical = frame;
        WaitFor(Phase.Ready, 80);
        Require(boss.Health == 31 && boss.Control.Health == 31 && boss.HealthHUD.Value == 31 &&
            camera.LeftTop == new Vector(6656, 256), "The throw changed HP or lost the room camera.");
        int returned = frame;
        int notifications = 0, notified = 0;
        bool correctDefeat = false;
        boss.BossDefeatedEvent += (source, killer) =>
        {
            notifications++;
            notified = frame + 1;
            correctDefeat = ReferenceEquals(source, boss) && ReferenceEquals(killer, player);
        };

        // Keep X near the middle so successive jumps land inside the field decision range.
        input(Keys.RIGHT);
        try { Until(() => player.Origin.X >= 6780, 120, "X did not reach the middle of the room."); }
        finally { input(Keys.NONE); }
        engine.RNG.UpdateSeed(1);
        ShootDownTo(15);
        WaitFor(Phase.GravityField, 720);
        Require(!boss.Control.FieldActive, "Field latched before the release marker.");
        Until(() => boss.Control.FieldActive, 100, "The release marker did not latch the field.");
        int released = frame;
        Until(() => engine.Entities.OfType<GravityBeetleProjectile>().Any(p =>
            p.Alive && !p.MarkedToRemove && p.Owner == boss && p.Field is { Anchored: true }),
            150, "The low-HP field failed to reach the ceiling.");
        var field = engine.Entities.OfType<GravityBeetleProjectile>().Single(p =>
            p.Alive && !p.MarkedToRemove && p.Owner == boss && p.Field is { Anchored: true });
        Require(field.NativeProjectileId == 0x22 && field.Shot.Kind == ShotKind.Field &&
            field.Shot.Velocity == new Vector(0, -2), "Unexpected field projectile.");
        int anchored = frame;
        Until(() => engine.Entities.OfType<GravityBeetleFieldEffect>().Any(e => e.Alive && !e.MarkedToRemove),
            5, "The anchored field did not start its window.");
        var effect = engine.Entities.OfType<GravityBeetleFieldEffect>().Single(e => e.Alive && !e.MarkedToRemove);
        // $04:DBC6 samples the current floor and ceiling, after the player's sweep.
        Require(player.Landed && !player.TakingDamage, "Expected X on the floor at field activation.");
        engine.PlayerGodMode = false;
        int pulled = 0;
        try
        {
            player.Invincible = true;
            input(Keys.JUMP);
            for (int i = 0; i < 60; i++)
            {
                if (i == 4) input(Keys.NONE);
                Tick();
                if (player.Landed)
                {
                    if (pulled > 0) break;
                    continue;
                }
                Require(!player.BlockedUp && !player.TakingDamage && !player.IsCaptured,
                    "The short jump was interrupted.");
                Require(player.Origin == player.RequestedPhysicsOrigin + new Vector(0, -0.125),
                    $"Expected exactly one pull after motion on airborne tick {pulled}, requested={player.RequestedPhysicsOrigin}.");
                pulled++;
            }
            Require(pulled >= 2 && player.Landed, "X must leave the floor and land under the field.");
            var floor = player.Origin;
            Tick();
            Require(player.Landed && player.Origin == floor, "The field moved grounded X.");
        }
        finally
        {
            input(Keys.NONE);
            player.Invincible = false;
            engine.PlayerGodMode = true;
        }
        var bar = boss.HealthHUD;
        ShootDownTo(1);
        Require(field.Alive && field.Field.Anchored && effect.Alive && effect.Window.Expansion == 0 &&
            effect.Window.Closing == 0 && boss.Control.FieldActive, "The field expired before defeat.");
        ShootDownTo(0);
        int lethal = frame;
        Require(boss.Control.State == Phase.Defeated && boss.Control.Script == 12 && notifications == 0,
            "Expected Beetle's defeat pose before stage victory.");
        Until(() => boss.Exploding, 180, "The lethal hit never started the explosion sequence.");
        Require(player.InputLocked && notifications == 0, "Missing defeat lock or premature victory.");
        Until(() => !field.Alive, 120, "The defeated boss left its field active.");
        Require(effect.Alive && effect.Window.Closing > 0, "The window did not close independently of the field.");
        Until(() => !effect.Alive, 100, "The closing window failed to retire.");
        int closed = frame;
        Require(notifications == 0 && !engine.Entities.OfType<GravityBeetleProjectile>().Any(p =>
            p.Alive && !p.MarkedToRemove && p.Owner == boss), "Victory preceded projectile cleanup.");
        Until(() => notifications > 0, 720, "No stage victory notification.");
        Until(() => !boss.Alive && !bar.Alive, 15, "The defeated boss or HUD failed to retire.");
        Require(notifications == 1 && correctDefeat && player.InputLocked,
            "Expected exactly one stage victory from Beetle for the current player.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            gravityBeetle = true, admitted, filling, pulses, battle, jump, snapshotFrames = trace.Count,
            horizontal, vertical, returned, released, anchored, pulled, lethal, closed, notified, notifications,
            hp = boss.Health.Floor(), noRom = engine.ROMPath == null
        }));
        return 0;

        void ShootDownTo(int target)
        {
            for (int hp = boss.Control.Health; hp > target; hp--)
            {
                // A field forces a reflective dash after landing. Avoid shooting across the switch.
                Until(() => boss.Visible && boss.Control.Receiver == 0x14 && boss.Control.RecoveryTicks == 0 &&
                    boss.Control.State != Phase.Landing, 480, "Beetle never restored its normal receiver.");
                Require(boss.Health == hp && boss.Control.Health == hp && notifications == 0,
                    "HP changed or victory was signalled before the next buster hit.");
                NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
                {
                    PlayerOwner = player, WeaponId = (byte)0, OverrideProfile = BusterProfile.X3,
                    InitialDirection = boss.Origin.X < player.Origin.X ? Direction.LEFT : Direction.RIGHT,
                    Origin = boss.Hitbox.Center
                });
                shot.Spawn();
                Until(() => boss.Health < hp, 12, $"Buster missed Beetle at {hp} HP.");
                Require(boss.Health == hp - 1 && boss.Control.Health == hp - 1 &&
                    (hp == 1 || boss.Control.Receiver == 1 && boss.Control.RecoveryTicks > 0),
                    "Unexpected X3 buster damage or missing recovery receiver.");
            }
        }

        bool HasOrb(ShotKind kind) => engine.Entities.OfType<GravityBeetleProjectile>().Any(p =>
            p.Alive && !p.MarkedToRemove && p.NativeProjectileId == 0x22 && p.Orb != null &&
            p.Shot.Kind == kind && p.Shot.Velocity == (kind == ShotKind.Horizontal ? new Vector(-3, 0) : new Vector(0, -3)));

        Sample Observe() => new(boss.Control.State, boss.Control.Script, boss.Control.Pose, boss.Control.FrameTicks,
            boss.Control.Receiver, boss.Control.RecoveryTicks, boss.Control.LandingChecks, boss.Control.Origin,
            boss.Control.Velocity, boss.Origin, boss.Health.RawValue, boss.HealthHUD.Value.RawValue,
            player.Origin, camera.LeftTop, engine.RNG.Value);

        void WaitFor(Phase state, int budget) =>
            Until(() => boss.Control.State == state, budget, $"Missing Beetle phase {state}.");

        void Until(Func<bool> condition, int budget, string message)
        {
            while (!condition() && budget-- > 0) Tick();
            Require(condition(), message);
        }

        void Tick()
        {
            int previous = boss.Control.RecoveryTicks;
            BaseEngine.RunSingleFrame();
            X3BossFlashCheck.Verify(boss, previous, boss.Control.RecoveryTicks, player.X3LogicCounter);
            frame++;
            Require(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying, "X died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException($"{message} Frame={frame}, X={player.Origin}, camera={camera.LeftTop}, " +
                    $"Beetle={(boss.Alive ? boss.Control.State.ToString() : "inactive")}@{boss.Origin}, HP={boss.Health}.");
        }
    }
}
