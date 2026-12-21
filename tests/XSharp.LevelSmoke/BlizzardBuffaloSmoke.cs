using System.Text;
using System.Text.Json;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;
using Phase = XSharp.Bosses.X3.BlizzardBuffaloControl.Phase;

internal static class BlizzardBuffaloSmoke
{
    private readonly record struct Sample(Phase State, int Timer, int Selector, int Frame, int Remaining,
        Vector Origin, Vector Velocity, Vector SpriteOrigin, int Health, int Gauge, int Receiver, int ContactDamage,
        Vector Player, Vector PlayerVelocity, int PlayerHealth, bool Locked, Vector Camera, ushort Seed,
        bool Shattering, Vector Shake);

    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X3 || engine.CurrentStage != 2 || engine.CurrentCheckpoint?.Point != 2)
            throw new InvalidOperationException("Use X3/02.xlevel at checkpoint 2 with the X3 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        bool checkingEntry = false;
        var boss = engine.Entities.OfType<BlizzardBuffalo>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0, firstIce = 0;
        var music = new List<byte>();
        var sounds = new List<NativeSoundRequest>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X3) music.Add(command); };
        engine.NativeSoundRequested += sounds.Add;
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.NoClip && !player.InputLocked &&
            player.Origin.X == 5760 && camera.LeftTop == new Vector(5632, 768), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(5880, 919) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(6048, 880) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
            "Expected the closed second door and dormant event $52.");

        // Only controller input moves X. The regular door owns the scroll and activation.
        input(Keys.RIGHT);
        try
        {
            Until(() => door.State == BossDoorState.OPENING, 180, "X never reached the second door.");
        }
        finally
        {
            input(Keys.NONE);
        }
        Until(() => door.State == BossDoorState.OPEN, 180, "The second door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "The door did not take control of X.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "The crossing did not reach its destination.");
        Require(camera.LeftTop == new Vector(5888, 768) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
            "Incorrect door scroll or premature boss admission.");
        checkingEntry = true;
        Until(() => door.State == BossDoorState.READY && engine.BossBattle && boss.Alive, 300,
            "Closing the door did not admit Buffalo.");
        int admitted = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0, "The introduction lost its room or player lock.");

        // $03:C8A1 uses the camera page for the entry Y and the live left scroll for X.
        WaitFor(Phase.Entering, 240);
        Require(boss.Control.Origin == new Vector(camera.Left.Floor() + 320, 911) &&
            boss.Control.Velocity == new Vector(-2, 0), "Incorrect entry position or speed.");
        WaitFor(Phase.Braking, 100);
        Require(boss.Control.Origin == new Vector(camera.Left.Floor() + 192, 911), "Incorrect brake point.");
        WaitFor(Phase.Announcing, 60);
        WaitFor(Phase.Filling, 120);
        int filling = frame;
        Require(boss.Control.Health == 0 && boss.Health == 0, "Buffalo started filling with nonzero HP.");
        for (int tick = 1; tick <= 65; tick++)
        {
            Tick();
            Require(engine.BossIntroducing && player.InputLocked && boss.Control.State == Phase.Filling &&
                boss.Control.Health == tick / 2 && boss.Health == tick / 2, "Incorrect fill cadence or early unlock.");
        }
        Tick();
        int battle = frame;
        Require(sounds.Count(r => r.Command == 0x15 && r.Action == "Blizzard Buffalo") == 32, "Wrong HP fill cue count.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing X3 introduction or battle music.");
        Require(boss.Control.State == Phase.WaitingForAction && !engine.BossIntroducing && engine.BossBattle &&
            !player.InputLocked && boss.Health == 32 && boss.MaxHealth == 32 &&
            boss.HealthHUD.Visible && boss.HealthHUD.Value == 32, "The full health bar did not release X.");
        // Event 123 extends the horizontal limits beyond the one-screen door scroll.
        var bounds = engine.CameraConstraintsBox;
        checkingEntry = false;
        // $03:DDD3 requests the whole arena. $00:E3B9 expands the effective
        // right edge from the camera by two while X stands left of center.
        var controller = engine.Entities.OfType<XSharp.Engine.Entities.X3CameraBoundsController>().Single();
        var requested = controller.RequestedBounds;
        Require(requested.MinX == 5888 && requested.MaxX + camera.Width == 6400 &&
            requested.MinY == 768 && requested.MaxY + camera.Height == 992,
            $"Incorrect combat camera request {requested}.");
        Require(bounds.Left == 5888 && bounds.Right == 5888 + camera.Width + 2 &&
            bounds.Top == 768 && bounds.Bottom == 992, $"Incorrect effective camera limits {bounds}.");

        WaitFor(Phase.Choosing, 90);
        WaitFor(Phase.PreparingCharge, 12);
        WaitFor(Phase.Charging, 60);
        int charging = frame;
        var start = boss.Control.Origin;
        for (int i = 0; i < 8; i++) Tick();
        Require(boss.Control.State == Phase.Charging && boss.Control.Origin == start + (-24, 0) &&
            boss.Control.Velocity == new Vector(-3, 0), "The opening charge did not move left at three pixels per update.");

        using var save = new MemoryStream();
        using (var writer = new BinaryWriter(save, Encoding.UTF8, true))
            engine.Serialize(writer);
        int savedFrame = frame;
        var saved = Observe();
        var expected = new List<Sample>();
        UntilRecorded(Phase.ChargePause, 130);
        Require(boss.Control.Timer == 60 && boss.Control.Origin.X < start.X, "The charge timed out instead of hitting the wall.");
        Require(boss.ShatteringIce && boss.Control.Origin == new Vector(5938, 911) &&
            sounds.Any(r => r.Command == 0x49 && r.Action == "Blizzard Buffalo"), "Missing wall response.");
        UntilRecorded(Phase.ChargeRecovery, 90);
        Require(!boss.ShatteringIce, "The impact signal outlasted the charge pause.");
        UntilRecorded(Phase.WaitingForAction, 60);

        save.Position = 0;
        using (var reader = new BinaryReader(save, Encoding.UTF8, true))
            engine.Deserialize(reader);
        frame = savedFrame;
        player = engine.Player;
        camera = engine.Camera;
        boss = engine.Entities.OfType<BlizzardBuffalo>().Single(b => b.Alive);
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossBattle && !engine.BossIntroducing &&
            ReferenceEquals(boss.HealthHUD.Boss, boss) && Observe() == saved, "Snapshot lost the in-progress charge.");
        foreach (var sample in expected)
        {
            Tick();
            Require(Observe() == sample, "Resuming the opening charge changed the fight.");
        }
        Require(boss.Control.State == Phase.WaitingForAction && engine.BossBattle && boss.Alive &&
            boss.Health == 32 && boss.HealthHUD.Value == 32, "The first combat cycle did not recover.");

        int recovered = frame;
        // Branch from the replayed charge. Only the random choice is fixed. The host
        // still moves, tests the real player box, acquires the grip and places X.
        {
            void ReadBranch(MemoryStream source, int atFrame)
            {
                source.Position = 0;
                using var branchReader = new BinaryReader(source, Encoding.UTF8, true);
                engine.Deserialize(branchReader);
                frame = atFrame;
                player = engine.Player;
                camera = engine.Camera;
                boss = engine.Entities.OfType<BlizzardBuffalo>().Single(b => b.Alive);
                Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss),
                    "The grab branch lost the restored boss or gauge.");
            }

            void RequireGrip()
            {
                var body = boss.Control;
                var anchor = body.Origin.RoundToFloor() + (body.Facing == Direction.RIGHT ? 24 : -24, -6);
                Require(body.State == Phase.Carrying && player.IsCaptured && ReferenceEquals(player.CaptureOwner, boss) &&
                    player.Static && !player.InputLocked && !player.CheckCollisionWithWorld &&
                    !player.CheckCollisionWithSolidSprites && !player.CheckTouchingEntities &&
                    player.Origin == anchor && player.Velocity == Vector.NULL_VECTOR,
                    "Buffalo did not hold X at the moving horn anchor.");
            }

            // The first rising ice shot and the throwing body overlap for a few
            // updates. One lemon in both boxes must debit only the ice receiver.
            engine.PlayerGodMode = true;
            // Face into the arena. A left-facing throw here embeds in the door
            // on its first movement and shatters on the body on the next update.
            input(Keys.RIGHT);
            try { WaitFor(Phase.Choosing, 45); }
            finally { input(Keys.NONE); }
            engine.RNG.UpdateSeed(2);
            WaitFor(Phase.Throwing, 10);
            Until(() => engine.Entities.OfType<BlizzardProjectile>().Any(p => p.Alive && p.Ice?.Visible == true),
                80, "The first shard never reached its weapon pass.");
            var shard = engine.Entities.OfType<BlizzardProjectile>().Single(p => p.Alive && p.Ice?.Visible == true);
            Require(shard.Ice!.State == BlizzardIceControl.Phase.Flight && shard.Ice.Right &&
                shard.Hitbox.IsOverlaping(boss.Hitbox) && boss.Control.Receiver == 0x13 && shard.Health == 6,
                "The shard did not initially overlap the exposed body.");
            NativeX3Buster probe = engine.Entities.Create<NativeX3Buster>(new
            {
                PlayerOwner = player, WeaponId = (byte)0, OverrideProfile = BusterProfile.X3,
                InitialDirection = Direction.LEFT, Origin = shard.Hitbox.Center
            });
            probe.Spawn();
            Tick();
            Require(shard.Health == 3 && shard.Ice!.Health == 3 && probe.Damage == 0 && boss.Health == 32,
                $"Ice interception failed. Shard={shard.Health}/{shard.Ice.Health} {shard.Ice.State} at {shard.Origin}, " +
                $"shot={probe.Damage} at {probe.Origin}.");
            Require(sounds.Any(r => r.Command == 0x70 && r.Action == "Blizzard Buffalo"), "Missing ice attack cue.");
            firstIce = 0;
            engine.PlayerGodMode = false;
            ReadBranch(save, savedFrame);
            WaitFor(Phase.WaitingForAction, 160);
            Require(frame == recovered, "The interception branch changed the original fight.");

            // Walk out of the corner without taking another passive hit during the wind-up.
            engine.PlayerGodMode = true;
            input(Keys.RIGHT);
            try { WaitFor(Phase.Choosing, 45); }
            finally { input(Keys.NONE); }
            Require(boss.Control.Visible && boss.Control.LiveShards == 0 && (player.Origin.Y.Floor() & 128) != 0,
                "The restored room did not reach the grounded four-way attack choice.");
            engine.RNG.UpdateSeed(4); // NextValue() == 4. The low two bits select the grab.
            Tick();
            Require(boss.Control.State == Phase.PreparingGrab, "The second attack did not select the grab.");
            WaitFor(Phase.GrabRun, 60);
            engine.PlayerGodMode = false;
            Require(player.CanBeCapturedBy(boss) && !player.Static, "X was ineligible for the grab.");
            var beforeGrip = (player.Static, player.CheckCollisionWithWorld, player.CheckCollisionWithSolidSprites,
                player.CheckTouchingEntities);
            var gripHealth = player.Health;
            Until(() => boss.Control.State != Phase.GrabRun, 120, "The grab run did not reach X.");
            RequireGrip();

            // Restoring mid-grip also exercises the adapter's serialized player reference.
            using var gripSave = new MemoryStream();
            using (var gripWriter = new BinaryWriter(gripSave, Encoding.UTF8, true))
                engine.Serialize(gripWriter);
            var heldAt = player.Origin;
            ReadBranch(gripSave, frame);
            RequireGrip();
            Tick();
            RequireGrip();
            Require(player.Origin != heldAt && player.Health == gripHealth,
                "The restored grip did not move X safely with Buffalo.");

            engine.PlayerGodMode = true;
            Require(player.GodMode && !player.IsCaptured && player.CaptureOwner == null &&
                beforeGrip == (player.Static, player.CheckCollisionWithWorld, player.CheckCollisionWithSolidSprites,
                    player.CheckTouchingEntities), "God Mode did not immediately release X and restore collisions.");
            for (int i = 0; i < 4; i++)
            {
                Tick();
                Require(!player.IsCaptured && player.CaptureOwner == null && !player.Static &&
                    !player.InputLocked && player.Health == gripHealth, "The canceled grip reclaimed or hurt X.");
            }

            // Rejoin the original victory test with the same RNG, actors and frame count.
            engine.PlayerGodMode = false;
            ReadBranch(save, savedFrame);
            Require(Observe() == saved, "The grab branch changed the opening snapshot.");
            foreach (var row in expected)
            {
                Tick();
                Require(Observe() == row, "The grab branch changed the charge replay.");
            }
            Require(frame == recovered && firstIce == 0, "The grab branch leaked into the victory test.");
        }
        engine.PlayerGodMode = true;
        int notifications = 0;
        bool correctDefeat = false;
        XSharp.Engine.Entities.Enemies.Bosses.BossDefeatedEvent noteVictory = (source, killer) =>
        {
            notifications++;
            correctDefeat = ReferenceEquals(source, boss) && ReferenceEquals(killer, player);
        };
        boss.BossDefeatedEvent += noteVictory;

        void ProbeBeam()
        {
            // The external listener captures the test harness. Keep it out of the save.
            boss.BossDefeatedEvent -= noteVictory;
            int branchFrame = frame, branchIce = firstIce, shards = boss.Control.LiveShards;
            var before = Observe();
            bool god = engine.PlayerGodMode;
            using var branch = new MemoryStream();
            using (var writer = new BinaryWriter(branch, Encoding.UTF8, true))
                engine.Serialize(writer);
            try
            {
                Until(() => boss.Control.State == Phase.WaitingForAction && boss.Control.Timer >= 16 &&
                    boss.Control.LiveShards == 0 && boss.Control.FlashTicks == 0, 4500,
                    "Buffalo never cleared the shards for a beam choice.");

                // Stage X on the open side of the arena, inside the beam's vertical span.
                int x = boss.Origin.X.Floor();
                int sign = x < 6144 ? 1 : -1;
                player.Origin = (x + sign * 96, 920);
                player.Velocity = Vector.NULL_VECTOR;
                camera.SetOrigin(player.Origin);
                WaitFor(Phase.Choosing, 45);
                Require(boss.Control.Visible && boss.Control.LiveShards == 0 && player.Landed &&
                    (player.Origin.Y.Floor() & 128) != 0, "Beam choice was not on the grounded four-way path.");
                engine.RNG.UpdateSeed(1); // NextValue() & 3 == 1 selects the beam below 17 HP.
                Tick();
                Require(boss.Control.State == Phase.PreparingBeam && boss.Control.Receiver == 0x0D,
                    "The 16 HP choice did not arm Buffalo's beam.");
                WaitFor(Phase.Beam, 90);
                var emitter = engine.Entities.OfType<BlizzardProjectile>()
                    .Single(p => p.Beam != null && (p.Alive || p.Spawning) && !p.MarkedToRemove);
                var beam = emitter.Beam!;
                Until(() => emitter.Alive && beam.Visible, 10, "The beam emitter never became visible.");
                Require(beam.Right == (sign > 0), "Buffalo fired away from X.");

                void BeamTick()
                {
                    int timer = boss.Control.Timer, edge = beam.LeadingX;
                    bool expanding = beam.Mode == BlizzardBeamControl.State.Expanding;
                    Tick();
                    Require(emitter.Alive && emitter.Origin == beam.Origin && boss.Control.State == Phase.Beam &&
                        boss.Control.Timer == timer - 1 && boss.Control.LiveShards == 0 &&
                        boss.Health == 16 && boss.Control.Health == 16, "Beam contact changed the hold or body HP.");
                    if (expanding)
                        Require(beam.LeadingX == edge + sign * 4, "The beam tip did not advance four pixels.");
                }

                BeamTick(); // The weapon pass uses the emitter's previous visibility.
                for (int attempt = 0; attempt < 2; attempt++)
                {
                    Require(emitter.Health == 32, "The live beam did not refresh its receiver to 32 HP.");
                    // Emitter offset 26 + 13 puts a radius-4 lemon outside the body's
                    // radius 34 but inside the emitter's inclusive radius 10.
                    NativeX3Buster lemon = engine.Entities.Create<NativeX3Buster>(new
                    {
                        PlayerOwner = player, WeaponId = (byte)0, OverrideProfile = BusterProfile.X3,
                        InitialDirection = beam.Right ? Direction.LEFT : Direction.RIGHT,
                        Origin = emitter.Hitbox.Center + (sign * 13, 0)
                    });
                    lemon.Spawn();
                    for (int i = 0; i < 4 && emitter.Health == 32; i++) BeamTick();
                    Require(emitter.Health == 29 && lemon.Damage == 0,
                        "Receiver $02 did not consume the normal buster for three HP.");
                    BeamTick();
                    Require(emitter.Health == 32, "Emitter damage survived the next weapon pass.");
                }

                engine.PlayerGodMode = false;
                for (int i = 0; i < 90 && !player.EncounterHeld; i++) BeamTick();
                Require(player.EncounterHeld && player.InputLocked && !player.IsCaptured &&
                    beam.WindowActive && (beam.LeadingX - player.Origin.X.Floor()) * sign >= 0,
                    "The expanding beam did not freeze X in its span.");
                var freeze = engine.Entities.OfType<BlizzardFreeze>().Single(f => f.Alive && !f.MarkedToRemove);
                BeamTick();
                Require(freeze.Control.Alive && player.EncounterHeld, "The freeze was not sustained.");
                BlizzardProjectile.Interrupt(boss);
                Until(() => !freeze.Alive && !emitter.Alive && !player.EncounterHeld, 8,
                    "Forced teardown left the emitter or its freeze active.");
                Require(!player.InputLocked && !player.IsCaptured, "The interrupted beam retained control of X.");
            }
            finally
            {
                engine.PlayerGodMode = god;
                branch.Position = 0;
                using var reader = new BinaryReader(branch, Encoding.UTF8, true);
                engine.Deserialize(reader);
                player = engine.Player;
                camera = engine.Camera;
                boss = engine.Entities.OfType<BlizzardBuffalo>().Single(b => b.Alive);
                frame = branchFrame;
                firstIce = branchIce;
                boss.BossDefeatedEvent += noteVictory;
            }
            Require(Observe() == before && boss.Control.LiveShards == shards && player.GodMode == god &&
                ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss) &&
                engine.BossBattle && notifications == 0, "The beam branch changed the victory test.");
        }

        int firstHit = 0;
        for (int hp = 32; hp > 0; hp--)
        {
            if (hp == 16) ProbeBeam();
            // Observe an actual thrown child before lower HP enables the beam.
            if (hp == 17 && firstIce == 0)
                Until(() => firstIce != 0, 4500, "No active ice projectile accompanied a throw.");
            // A shard checks weapons before its owner. Do not count an intercepted shot
            // as an attempted body hit. Keep the entire probe away from the screen edge.
            Until(() => boss.Control.Visible && boss.Control.Receiver == 0x13 &&
                boss.Control.State != Phase.Choosing && boss.Origin.X >= camera.Left + 8 &&
                boss.Origin.X <= camera.Left + 248 &&
                !engine.Entities.OfType<BlizzardProjectile>().Any(p => p.Alive && !p.MarkedToRemove &&
                    p.Hitbox.IsOverlaping(boss.Hitbox)), 1600, "No exposed, vulnerable Buffalo pose.");
            Require(boss.Health == hp && boss.Control.Health == hp && notifications == 0,
                "Unexpected HP change or premature defeat notification.");
            NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
            {
                PlayerOwner = player,
                WeaponId = (byte) 0,
                OverrideProfile = BusterProfile.X3,
                InitialDirection = boss.Origin.X < player.Origin.X ? Direction.LEFT : Direction.RIGHT,
                Origin = boss.Hitbox.Center
            });
            shot.Spawn();
            Until(() => boss.Health < hp, 20, "The X3 buster did not hit Buffalo.");
            if (hp == 32) firstHit = frame;
            Require(boss.Health == hp - 1 && boss.Control.Health == hp - 1,
                "The X3 buster did not debit exactly one HP.");
            if (hp > 1)
            {
                Require(boss.Control.Receiver == 1 && boss.Control.FlashTicks > 0,
                    "A nonlethal hit failed to activate Buffalo's flash receiver.");
                Require(boss.Palette.Name == "X3.BlizzardBuffalo.Hit", "No immediate damage flash.");
                if (hp == 32)
                {
                    Require(boss.Palette.GetColor(1).R == 176 && boss.Palette.GetColor(19).R == 184,
                        "Buffalo body slot 10 or separate effect color changed.");
                    for (int i = 0; i < 4; i++)
                    {
                        Tick();
                        string expectedBank = (player.X3LogicCounter & 2) == 0 ? "X3.BlizzardBuffalo.Hit" : "X3.BlizzardBuffalo";
                        Require(boss.Palette.Name == expectedBank, $"Wrong damage bank at {player.X3LogicCounter}.");
                    }
                }
            }
        }
        int defeated = frame;
        Require(firstIce > recovered && boss.Control.State == Phase.Defeated && boss.Exploding &&
            player.InputLocked && notifications == 0, "Lethal damage did not begin the defeat sequence.");
        Until(() => notifications != 0, 720, "The defeat sequence never notified the stage.");
        Require(notifications == 1 && correctDefeat && player.InputLocked,
            "The stage did not receive a single Buffalo victory for the current player.");

        Console.WriteLine(JsonSerializer.Serialize(new
        {
            blizzardBuffalo = true, admitted, filling, battle, charging, recovered,
            firstHit, firstIce, defeated, notified = frame, notifications,
            snapshotFrames = expected.Count, hp = boss.Health.Floor(), playerHP = player.Health.Floor(),
            cameraLeft = camera.Left.Floor(), cameraTop = camera.Top.Floor(), noRom = engine.ROMPath == null
        }));
        return 0;

        Sample Observe()
        {
            var body = boss.Control;
            return new(body.State, body.Timer, body.Selector, body.Frame, body.Remaining, body.Origin, body.Velocity,
                boss.Origin, boss.Health.RawValue, boss.HealthHUD.Value.RawValue, body.Receiver, body.ContactDamage,
                player.Origin, player.Velocity, player.Health.RawValue, player.InputLocked, camera.LeftTop, engine.RNG.Value,
                boss.ShatteringIce, boss.CameraShakeOffset);
        }

        void UntilRecorded(Phase phase, int budget)
        {
            while (boss.Control.State != phase && budget-- > 0)
            {
                Tick();
                expected.Add(Observe());
            }
            Require(boss.Control.State == phase, $"Missing charge transition to {phase}.");
        }

        void WaitFor(Phase phase, int budget) =>
            Until(() => boss.Control.State == phase, budget, $"Buffalo did not enter {phase}.");

        void Until(Func<bool> condition, int budget, string failure)
        {
            while (!condition() && budget-- > 0) Tick();
            Require(condition(), failure);
        }

        void Tick()
        {
            int previous = boss.Control.FlashTicks;
            BaseEngine.RunSingleFrame();
            X3BossFlashCheck.Verify(boss, previous, boss.Control.FlashTicks, player.X3LogicCounter);
            frame++;
            if (checkingEntry)
                Require(camera.LeftTop == new Vector(5888, 768), "Camera left the room during Buffalo's entry.");
            if (firstIce == 0 && boss.Alive && boss.Control.LiveShards > 0 &&
                engine.Entities.OfType<BlizzardProjectile>().Any(ice => ice.Alive && !ice.MarkedToRemove))
                firstIce = frame;
            Require(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying,
                "X died or the map restarted.");
        }

        void Require(bool ok, string failure)
        {
            if (ok) return;
            string phase = boss.Alive ? boss.Control.State.ToString() : "inactive";
            throw new InvalidOperationException($"{failure} Frame={frame}, X={player.Origin}, locked={player.InputLocked}, " +
                $"camera={camera.LeftTop}, Buffalo={phase}@{boss.Origin}, HP={boss.Health}.");
        }
    }
}
