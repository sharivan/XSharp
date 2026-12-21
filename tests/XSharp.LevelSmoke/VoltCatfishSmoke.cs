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
using Phase = XSharp.Bosses.X3.VoltCatfishPhase;

internal static class VoltCatfishSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X3 || engine.CurrentStage != 5 || engine.CurrentCheckpoint?.Point != 2)
            throw new InvalidOperationException("Use X3/05.xlevel at checkpoint 2 with the X3 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<VoltCatfish>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0;
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X3) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X3) sounds.Add(cue.Command); };

        // X3/05 room. Walk through the authored second door.
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
            player.Origin.X == 3200 && camera.LeftTop == new Vector(3072, 2816), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(3320, 2967) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(3488, 2928) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
            "Expected the closed second door and dormant event $58.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the second door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control of X.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop == new Vector(3328, 2816) && !boss.Alive && !engine.BossBattle,
            "Incorrect scroll or early admission.");
        Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        int admitted = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0, "Incorrect boss or room lock.");

        Until(() => At(Phase.Drop), 180, "No descent.");
        int descent = frame;
        Require(boss.Origin == new Vector(3536, 2784) && !boss.Control.FacingRight &&
            boss.Control.Velocity == new Vector(0, 3) && boss.Control.Animation == 4, "Unexpected entry.");
        Advance(61);
        Require(At(Phase.Drop) && boss.Origin.Y == 2967, "Early landing.");
        Tick();
        Require(At(Phase.Landing) && boss.Origin.Y == 2967 && boss.Control.Timer == 20 &&
            boss.Control.Animation == 7, "Incorrect floor correction.");
        Advance(20);
        Require(At(Phase.Landing) && boss.Control.Timer == 0, "Landing skipped the zero check.");
        Tick();
        Require(At(Phase.Intro) && boss.Control.Animation == 2, "Missing introduction pose.");
        Advance(20);
        int filling = frame;
        Require(At(Phase.Fill) && boss.Health == 0 && boss.Control.Timer == 2, "Unexpected fill start.");
        for (int i = 1; i <= 65; i++)
        {
            Tick();
            Require(At(Phase.Fill) && player.InputLocked && engine.BossIntroducing &&
                boss.Health == i / 2 && boss.Control.Health == i / 2 &&
                sounds.Count(c => c == 0x15) == i / 2, "Wrong health cadence or early release.");
        }
        Tick();
        int battle = frame;
        Require(At(Phase.JumpStart) && !engine.BossIntroducing && engine.BossBattle &&
            !player.InputLocked && boss.HealthHUD.Visible && boss.HealthHUD.Value == 32, "Bad combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing boss music.");

        engine.PlayerGodMode = true;
        engine.RNG.UpdateSeed(2);
        Until(() => At(Phase.SingleRecovery), 150, "Missing single shot.");
        int single = frame;
        Until(() => Shots(VoltCatfishProjectile.Single) == 1, 3, "Single shot was not placed.");
        // The volley is only allowed when facing into the room. Move X away from the entry wall.
        input(Keys.RIGHT);
        try { Until(() => player.Origin.X >= 3455, 95, "Could not move into the arena."); }
        finally { input(Keys.NONE); }
        engine.RNG.UpdateSeed(1);
        Until(() => At(Phase.WaitForSecond), 540, "No first volley.");
        int volley = frame;
        Require(Shots(VoltCatfishProjectile.FirstVolley) == 3, "First volley needs three actors.");
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        var trace = new List<string>();
        while (!At(Phase.FinishVolley) && trace.Count < 280)
        {
            Tick();
            trace.Add(Observe());
        }
        Require(At(Phase.FinishVolley) && sounds.Contains(0x3C) && sounds.Contains(0x3D) &&
            sounds.Contains(0x3E), "Missing wall or return acknowledgements.");
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        frame = volley;
        player = engine.Player;
        camera = engine.Camera;
        boss = engine.Entities.OfType<VoltCatfish>().Single(b => b.Alive);
        Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        foreach (var expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Projectile or body diverged after restore.");
        }
        int finish = frame;
        Require(boss.Control.ProjectileCount == 2, "Expected two finisher actors.");
        engine.RNG.UpdateSeed(2);
        var bar = boss.HealthHUD;
        int notifications = 0, notified = 0;
        bool correctDefeat = false;
        boss.BossDefeatedEvent += (source, killer) =>
        {
            notifications++;
            notified = frame + 1;
            correctDefeat = ReferenceEquals(source, boss) && ReferenceEquals(killer, player);
        };

        ShootDownTo(15);
        Until(() => At(Phase.ChargeDelay), 460, "No central charge.");
        int charge = frame;
        Require(sounds.Contains(0x74), "Charge effect cue missing.");
        Advance(20);
        Require(At(Phase.ChargeWind) && boss.Control.Receiver == 0x0D && sounds.Contains(0x70) &&
            engine.Entities.OfType<VoltCatfishCharge>().Any(e => e.Alive && e.Visible), "Missing electric charge.");
        Advance(72);
        Require(At(Phase.ChargePause) && boss.Control.ProjectileCount == 2, "Missing charge pair.");
        Advance(20);
        Require(At(Phase.Pulsing) && Shots(VoltCatfishProjectile.ChargePair) == 2 &&
            sounds.Contains(0x71), "Missing attached pair or pulse cue.");
        int pulses = 0;
        for (int i = 0; i < 328; i++)
        {
            Tick();
            if (boss.Control.Projectile == VoltCatfishProjectile.Pulse)
                pulses += boss.Control.ProjectileCount;
        }
        Require(At(Phase.DashStart) && pulses == 24 && sounds.Count(c => c == 0x48) == 8,
            $"Wrong pulse cadence ({pulses} shots).");
        Tick();
        int dash = frame;
        Require(At(Phase.Dash) && boss.ContactDamage == 6, "Missing dash contact damage.");
        Until(() => At(Phase.IdleStart), 65, "Dash missed the arena wall.");
        Require(boss.ContactDamage == 2 && boss.Control.Receiver == 0x16, "Wall failed to restore receiver.");
        ShootDownTo(0);
        int lethal = frame;
        Require(At(Phase.Defeated) && notifications == 0, "Defeat or notification timing.");
        Until(() => boss.Exploding, 180, "Missing explosion.");
        Until(() => notifications > 0, 720, "No stage victory notification.");
        Until(() => !boss.Alive && !bar.Alive, 15, "The defeated boss or HUD failed to retire.");
        Require(notifications == 1 && correctDefeat && player.InputLocked &&
            !engine.Entities.OfType<VoltCatfishShot>().Any(e => e.Alive), "Defeat failed to clean up the fight.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            voltCatfish = true, admitted, descent, filling, battle, single, volley, finish, charge, pulses, dash,
            snapshotFrames = trace.Count, lethal, notified, notifications, hp = boss.Health.Floor(), noRom = engine.ROMPath == null
        }));
        return 0;

        string Observe() => $"{boss.Control.Phase}/{boss.Control.Animation}/{boss.Control.Pose}/{boss.Control.Timer}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{player.Velocity}/{camera.LeftTop}/{engine.RNG.Value}/" +
            string.Join(",", engine.Entities.OfType<VoltCatfishShot>().Where(e => e.Alive).Select(e =>
                $"{e.Owner == boss}/{e.Control.Kind}/{e.Control.Index}/{e.Control.State}/{e.Origin}/{e.Velocity}/{e.Control.Pose}/{e.Visible}"));

        void ShootDownTo(int target)
        {
            while (boss.Health > target)
            {
                int hp = boss.Health.Floor();
                Until(() => boss.Visible && boss.Control.Receiver == 0x16 && boss.Control.FlashTime == 0, 800,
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
                    (hp == 1 || boss.Control.Receiver == 1 && boss.Control.FlashTime == 60),
                    "Unexpected damage or recovery.");
            }
        }

        bool At(Phase phase) => boss.Control.Phase == phase;

        int Shots(VoltCatfishProjectile kind) => engine.Entities.OfType<VoltCatfishShot>().Count(p =>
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
            int previous = boss.Control.FlashTime;
            BaseEngine.RunSingleFrame();
            X3BossFlashCheck.Verify(boss, previous, boss.Control.FlashTime, player.X3LogicCounter);
            frame++;
            Require(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying, "X died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException($"{message} Frame={frame}, X={player.Origin}, camera={camera.LeftTop}, " +
                    $"Catfish={boss.Control.Phase}/{boss.Control.AnimationAge}@{boss.Origin}, " +
                    $"timer={boss.Control.Timer}, HP={boss.Health}, receiver={boss.Control.Receiver}, seed={engine.RNG.Value}.");
        }
    }
}
