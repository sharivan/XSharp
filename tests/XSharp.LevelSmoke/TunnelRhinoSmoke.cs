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
using Phase = XSharp.Bosses.X3.TunnelRhinoControl.Phase;
using Kind = XSharp.Bosses.X3.TunnelRhinoControl.DrillKind;
using Keys = XSharp.Engine.Keys;

internal static class TunnelRhinoSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        if (engine.CurrentGame != OriginalGame.X3 || engine.CurrentStage != 7 || engine.CurrentCheckpoint?.Point != 2)
            throw new InvalidOperationException("Use X3/07.xlevel at checkpoint 2 with the X3 player profile.");

        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<TunnelRhino>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle);
        int frame = 0;
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X3) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X3) sounds.Add(cue.Command); };

        // X3/07 room. Walk through the authored second door.
        Require(player.Alive && player.Landed && !player.PlayerSpawning && !player.InputLocked &&
            player.Origin.X == 5760 && camera.LeftTop == new Vector(5632, 256), "Unexpected checkpoint landing.");
        Require(door.Origin == new Vector(5880, 423) && door.State == BossDoorState.READY &&
            boss.Origin == new Vector(5920, 384) && !boss.Alive && !boss.Spawning && !engine.BossBattle,
            "Expected the closed second door and dormant event $55.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the second door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control of X.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop == new Vector(5888, 256) && !boss.Alive && !engine.BossBattle,
            "Incorrect scroll or early admission.");
        Until(() => door.State == BossDoorState.READY && boss.Alive && engine.BossBattle, 300, "No room admission.");
        int admitted = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0, "Incorrect boss or room lock.");

        Until(() => boss.Control.State == Phase.Drop, 180, "No descent.");
        int descent = frame;
        Require(descent == admitted + 1 && boss.Origin == new Vector(6096, 224) && !boss.Control.FacingRight &&
            boss.Control.StoredVelocity == new Vector(0, 3) && boss.Visible, "Unexpected entry.");
        Advance(65);
        Require(boss.Control.State == Phase.Drop && boss.Origin.Y == 419, "Early landing.");
        Tick();
        Require(boss.Control.State == Phase.Landing && boss.Origin.Y == 424, "Incorrect floor correction.");
        Until(() => boss.Control.State == Phase.Fill, 150, "Missing introduction pose.");
        int filling = frame;
        Require(filling - descent == 163 && boss.Control.State == Phase.Fill && boss.Health == 0 && boss.Control.TicksLeft == 2, "Unexpected fill start.");
        for (int i = 1; i <= 65; i++)
        {
            Tick();
            Require(boss.Control.State == Phase.Fill && player.InputLocked && engine.BossIntroducing &&
                boss.Health == i / 2 && boss.Control.Health == i / 2 &&
                sounds.Count(c => c == 0x15) == i / 2, "Wrong health cadence or early release.");
        }
        Tick();
        int battle = frame;
        Require(battle - descent == 229 && boss.Control.State == Phase.ChargeStart && !engine.BossIntroducing && engine.BossBattle &&
            !player.InputLocked && boss.HealthHUD.Visible && boss.HealthHUD.Value == 32, "Bad combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x27, 0x1A }), "Missing boss music.");

        engine.PlayerGodMode = true;
        engine.RNG.UpdateSeed(1);
        Until(() => boss.Control.State == Phase.Brake, 45, "Did not brake on crossing the midpoint.");
        int brake = frame;
        Require(sounds.Contains(0x72), "Missing brake cue.");
        if (engine.UseOriginalObjectSlots) CheckContestedSpread();
        Until(() => Shots(Kind.Spread) == 3 && sounds.Contains(0x70), 48, "Missing spread or launch cue.");
        int spread = frame;
        Require(boss.Control.OutstandingDrills == 3, "Missing reservation.");
        engine.RNG.UpdateSeed(4);

        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        var trace = new List<string>();
        while (trace.Count < 90)
        {
            Tick();
            trace.Add(Observe());
        }
        Require(sounds.Contains(0x73), "No embedded drill pulse.");
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        frame = spread;
        player = engine.Player;
        camera = engine.Camera;
        boss = engine.Entities.OfType<TunnelRhino>().Single(b => b.Alive);
        Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        CheckSpreadRetirement();
        Until(() => Shots(Kind.Line) == 3, 1300, "No full line volley.");
        int volley = frame;
        Until(() => boss.Control.State == Phase.Impact, 160, "Missing wall impact.");
        Require(boss.Origin.X == 5934 || boss.Origin.X == 6097, "Incorrect wall correction.");
        Require(sounds.Contains(0x49), "Missing normal impact cue.");
        CheckImpact(Phase.Impact, 50, 2);
        engine.RNG.UpdateSeed(2);
        ShootDownTo(11);
        Until(() => boss.Control.State == Phase.Rush, 900, "No low-health rush.");
        int rush = frame;
        Require(boss.Control.Receiver == 0x0D && boss.ContactDamage == 5, "Incorrect rush contact.");
        Until(() => boss.Control.State == Phase.RushImpact, 60, "Missing rush impact.");
        CheckImpact(Phase.RushImpact, 60, 3);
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
        Require(boss.Control.State == Phase.Defeated && notifications == 0 && sounds.Contains(0x21), "Defeat or hit cue timing.");
        Until(() => boss.Exploding, 180, "Missing explosion.");
        Until(() => notifications > 0, 720, "No stage victory notification.");
        Until(() => !boss.Alive && !bar.Alive, 15, "The defeated boss or HUD failed to retire.");
        Require(notifications == 1 && correctDefeat && player.InputLocked &&
            !engine.Entities.OfType<TunnelRhinoDrill>().Any(e => e.Alive), "Defeat failed to clean up the fight.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            tunnelRhino = true, admitted, descent, filling, battle, brake, spread, volley, rush,
            snapshotFrames = trace.Count, lethal, notified, notifications, hp = boss.Health.Floor(), noRom = engine.ROMPath == null
        }));
        return 0;

        string Observe() => $"{boss.Control.State}/{boss.Control.Selector}/{boss.Control.Frame}/{boss.Control.TicksLeft}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{player.Velocity}/{camera.LeftTop}/{engine.RNG.Value}/" +
            string.Join(",", engine.Entities.OfType<TunnelRhinoDrill>().Where(e => e.Alive).Select(e =>
                $"{e.Owner == boss}/{e.Control.Kind}/{e.Control.Number}/{e.Origin}/{e.Velocity}/{e.Control.Pose}/{e.Visible}"));

        void CheckContestedSpread()
        {
            var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
            Require(pool.FreeCount == 8, "Unexpected projectile before the first spread.");
            using var before = new MemoryStream();
            using (var writer = new BinaryWriter(before, Encoding.UTF8, true)) engine.Serialize(writer);
            // Only the fourth record is available. Its prior occupant left both fractions.
            const int first = 100000;
            for (int i = 0; i < 8; i++)
                Require(pool.TryAllocate(first + i, out _), "Cannot reserve the shared projectile bank.");
            pool.Release(first + 3, (0.25, 0.75));
            Until(() => Shots(Kind.Spread) != 0, 48, "Failed to use the last shared slot.");
            Require(Shots(Kind.Spread) == 1 && pool.FreeCount == 0 && boss.Control.OutstandingDrills == 3,
                $"Unexpected partial spread. Active={Shots(Kind.Spread)}, free={pool.FreeCount}.");
            var drill = engine.Entities.OfType<TunnelRhinoDrill>().Single(d => d.Alive);
            Require(drill.Control.Number == 3 && drill.ControllerPriority == -97 &&
                pool.TryGetOwnedSlot(drill.Index, out var slot) && slot.Address == 0x13D8 &&
                drill.Origin == slot.ApplyFractions(drill.Origin) && drill.Control.Origin == drill.Origin,
                $"Wrong first-free drill or stale coordinates at {drill.Origin}.");
            before.Position = 0;
            using (var reader = new BinaryReader(before, Encoding.UTF8, true)) engine.Deserialize(reader);
            frame = brake;
            player = engine.Player;
            camera = engine.Camera;
            boss = engine.Entities.OfType<TunnelRhino>().Single(b => b.Alive);
            Require(SnesObjectPoolController.X3EnemyProjectiles(engine).Pool.FreeCount == 8,
                "Test reservations leaked across restore.");
        }

        void CheckSpreadRetirement()
        {
            var drills = engine.Entities.OfType<TunnelRhinoDrill>()
                .Where(d => d.Alive && d.Owner == boss && d.Control.Kind == Kind.Spread).ToArray();
            Require(drills.Length == 3 && boss.Control.OutstandingDrills == 3, "Incomplete spread at restore.");
            var slots = SnesObjectPoolController.X3EnemyProjectiles(engine)?.Pool;
            if (slots != null)
                Require(slots.FreeCount == 5 && drills.All(d => slots.TryGetOwnedSlot(d.Index, out _)),
                    "Lost native projectile ownership in the restored spread.");
            int marginTicks = 0;
            for (int i = 0; i < 800; i++)
            {
                var view = engine.WorldCameraLeftTop;
                var previous = drills.Select(d => (d.Visible, d.Control.Removed)).ToArray();
                bool finished = true;
                Tick();
                if (i < trace.Count)
                    Require(Observe() == trace[i], "Projectile or body diverged after restore.");
                for (int j = 0; j < drills.Length; j++)
                {
                    var d = drills[j];
                    if (slots != null)
                        Require(slots.TryGetOwnedSlot(d.Index, out _) == !previous[j].Removed,
                            "The physical slot must survive the reservation release dispatch.");
                    if (previous[j].Removed)
                    {
                        Require(!d.Alive || d.MarkedToRemove, "Retired drill kept its slot.");
                        continue;
                    }
                    finished = false;
                    Require(d.Alive && !d.MarkedToRemove && d.Control.Removed == !previous[j].Visible,
                        $"Spread {d.Control.Number} released out of order at {d.Origin}.");
                    int dx = d.Origin.X.Floor() - view.X.Floor();
                    int dy = d.Origin.Y.Floor() - view.Y.Floor();
                    bool inside = dx is >= -32 and < 288 && dy is >= -32 and < 256;
                    Require(d.Visible == inside, $"Wrong drill visibility at ({dx}, {dy}).");
                    if (inside && (dx is < 0 or >= 256 || dy is < 0 or >= 224)) marginTicks++;
                }
                Require(boss.Control.OutstandingDrills == drills.Count(d => !d.Control.Removed),
                    "Drill reservation and slot lifetime diverged.");
                if (finished && i + 1 >= trace.Count)
                {
                    Require(marginTicks > 0, "No drill crossed the submission margin.");
                    return;
                }
            }
            Require(false, "Embedded drills failed to retire.");
        }

        void CheckImpact(Phase phase, int duration, int strength)
        {
            // The wall contact itself consumes tick one. Both body timers last 60 updates.
            var room = camera.LeftTop;
            for (int tick = 1; tick <= 60; tick++)
            {
                if (tick > 1) Tick();
                if (phase == Phase.RushImpact)
                    Require(!player.IsCaptured && !player.EncounterHeld, $"God mode failed at rush impact tick {tick}.");
                bool active = tick < duration;
                var offset = new Vector(active && tick % 2 == 0 ? strength : 0, 0);
                Require(boss.Control.State == phase && boss.Control.TicksLeft == 61 - tick &&
                    boss.CameraShakeActive == active && boss.CameraShakeOffset == offset &&
                    camera.LeftTop == room && engine.WorldCameraLeftTop == room + offset,
                    $"{phase} tick {tick} expected {offset}, received {boss.CameraShakeOffset}.");
            }
        }

        void ShootDownTo(int target)
        {
            while (boss.Health > target)
            {
                int hp = boss.Health.Floor();
                Until(() => boss.Visible && boss.Control.Receiver == 0x18 && boss.Control.FlashTicks == 0 &&
                    boss.Control.State is not (Phase.Delay or Phase.RushStart) &&
                    !engine.Entities.OfType<TunnelRhinoDrill>().Any(d => d.Alive && d.Visible &&
                        X3BusterControl.Intersects(boss.Hitbox, d.Hitbox)), 800,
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
                    (hp == 1 || boss.Control.Receiver == 1 && boss.Control.FlashTicks == 60),
                    "Unexpected damage or recovery.");
            }
        }

        int Shots(Kind kind) => engine.Entities.OfType<TunnelRhinoDrill>().Count(p =>
            p.Owner == boss && p.Alive && !p.MarkedToRemove && p.Control.Kind == kind && p.Visible);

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
            int previous = boss.Control.FlashTicks;
            BaseEngine.RunSingleFrame();
            X3BossFlashCheck.Verify(boss, previous, boss.Control.FlashTicks, player.X3LogicCounter);
            frame++;
            Require(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying, "X died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException($"{message} Frame={frame}, X={player.Origin}, camera={camera.LeftTop}, " +
                    $"Rhino={boss.Control.State}/{boss.Control.Selector}/{boss.Control.SelectorAge}@{boss.Origin}, " +
                    $"timer={boss.Control.TicksLeft}, HP={boss.Health}, receiver={boss.Control.Receiver}, seed={engine.RNG.Value}.");
        }
    }
}
