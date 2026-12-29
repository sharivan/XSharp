using System.Text;
using System.Text.Json;
using XSharp.Bosses.X1;
using Phase = XSharp.Bosses.X1.MammothPhase;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class MammothSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        bool fortress = engine.CurrentStage == 11;
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage is not (4 or 11) ||
            engine.CurrentCheckpoint?.Point != (fortress ? 0 : 2))
            throw new InvalidOperationException("Use X1/04 checkpoint 2 or X1/11 checkpoint 0.");

        int left = fortress ? 3584 : 7680, top = 512;
        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<Mammoth>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.Origin.X == left - 8);
        int frame = 0;
        var probe = new Probe();
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X1) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X1) sounds.Add(cue.Command); };

        Require(engine.PlayerPhysics is StrictMegaManXPhysicsProfile &&
            boss.Fortress == fortress && boss.Origin == new Vector(left + 255, top + 160), "Unexpected boss placement.");
        Require(door.StartBossBattle, "Incorrect door flag.");
        if (fortress)
        {
            Require(engine.Boss?.GetType().Name == "DRexRoom", "Missing final boss.");
            // The checkpoint does not border the refight. Stage the approach
            // before the real door, without triggering the boss or gate manually.
            player.Origin = (left - 48, top + 143);
            player.Velocity = Vector.NULL_VECTOR;
            engine.SetCameraConstraints(door.Origin, Array.Empty<Vector>(),
                new CameraConstraintRequest(left - 256, left, top, top + 224,
                    CameraConstraintEdges.Left | CameraConstraintEdges.Right |
                    CameraConstraintEdges.Top | CameraConstraintEdges.Bottom));
            camera.FocusOn = player;
            camera.SetOrigin((left - 128, top + 128), false);
            for (int i = 0; i < 8; i++) Tick();
        }
        else Require(camera.LeftTop == new Vector(7424, 512) && player.Landed && !player.PlayerSpawning, "Incorrect checkpoint.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop.X == left && !engine.BossBattle, "Early admission or wrong camera.");
        var arrival = player.Origin;
        Until(() => door.State == BossDoorState.READY && boss.Control?.Timer == 59, 180, "No admission.");
        int admission = frame;
        var initial = player.Origin;
        var speed = player.Velocity;
        Require(speed == new Vector(FixedSingle.FromSubpixels(376), FixedSingle.FromSubpixels(960)),
            "Stored door speed changed.");
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && player.Standing && boss.Health == 0 && !boss.Visible && camera.LeftTop.Y == top,
            "Door did not hand X to the waiting controller.");
        var beltStep = FixedSingle.FromSubpixels(128);
        // USA $81:8B4D and $84:98FA. Collision still runs during the closing
        // animation. The first displacement is on the update that touches down.
        if (!fortress)
            Require(initial == new Vector(7742 + FixedSingle.FromSubpixels(96), 687) &&
                initial.X - arrival.X == 69 * beltStep, "Closing belt displacement.");

        using var entry = Save();
        Approach(Keys.NONE);
        int approach = frame;
        var locked = player.Origin;
        var lockedBoss = boss.Origin;
        if (!fortress)
            Require(approach - admission == 287 && locked.X == 7885 + FixedSingle.FromSubpixels(96),
                "Factory approach changed.");
        Restore(entry, admission);
        Approach(Keys.RIGHT);
        Require(frame == approach && player.Origin == locked && boss.Origin == lockedBoss,
            "Held input changed the approach.");
        for (int i = 1; i <= 147; i++)
        {
            Tick();
            if (i < 147)
                Require(player.Origin == locked && player.InputLocked && player.Standing && player.Velocity == speed,
                    "Player moved before the health sequence released the wait.");
            if (i < 147) VerifyWait();
            if (i == 84)
                Require(boss.Control.Step == 8 && boss.Health == 32 && boss.HealthHUD.Visible &&
                    sounds.Count(c => c == 0x0C) == 32, "Incorrect gauge timing.");
        }
        int filled = approach + 84;
        int battle = frame;
        Require(boss.Control.Phase == Phase.Combat && !player.InputLocked && engine.BossBattle &&
            player.Origin.X == locked.X + beltStep, "Battle handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x2E, 0x1E }), "Missing fight music.");
        using var jump = Save();
        input(Keys.LEFT);
        try { Until(() => boss.Control.Step == 8, 100, "No grounded slam."); }
        finally { input(Keys.NONE); }
        Require(player.EncounterHeld && boss.Control.StunClock == 0 && boss.CameraShakeOffset.Y == 3, "Stun not applied.");
        for (int i = 0; i < 29; i++) Tick();
        Require(player.EncounterHeld, "Stun ended early.");
        Tick();
        Require(!player.EncounterHeld, "Stun persisted after 30 updates.");
        Restore(jump, battle);
        player.GodMode = true;
        Until(() => boss.Control.Step == 8, 100, "No landing.");
        int landing = frame;
        Require(sounds.Contains(0x4D) && boss.Control.StunClock == 29 && !player.EncounterHeld, "Landing stun bypass.");
        input(Keys.LEFT);
        try { Until(() => boss.Control.Timer == 21, 55, "No recovery."); }
        finally { input(Keys.NONE); }
        Until(() => boss.Control.Timer == 1, 21, "No decision.");
        Require((boss.Origin.X - player.Origin.X).Floor() is > 20 and < 80, "Expected close band to the left.");
        int decision = frame;
        Require(landing - battle == 76, $"First landing took {landing - battle} frames from battle release.");
        using var first = Save();
        input(Keys.RIGHT | Keys.SHOT);
        try { Tick(); }
        finally { input(Keys.NONE); }
        Until(() => boss.Health < 32, 18, "No player buster hit.");
        Require(boss.Health == 31, "Wrong buster damage.");
        Restore(first, decision);
        engine.RNG.UpdateSeed(15);
        Tick();
        Require(boss.Control.Attack == MammothAttack.Reverse, "No reversal.");
        Until(() => sounds.Contains(0xA1), 23, "No reversal sound.");
        int reversal = frame;
        Until(() => boss.Control.BeltScript == 3, 60, "No belt reversal.");
        Require(frame == reversal + 60 && Material() == 55, "Wrong belt strip or timing.");
        Restore(first, decision);
        Require(Material() == 56, "Belt did not restore.");
        engine.RNG.UpdateSeed(4);
        Tick();
        Require(boss.Control.Attack == MammothAttack.Oil, "No oil.");
        Until(() => sounds.Contains(0x56), 105, "No splash.");
        var oil = engine.Entities.OfType<MammothShot>().Single(s => s.Alive);
        Require(oil.Control.Phase == MammothShotPhase.Puddle, "No puddle.");
        int splash = frame;
        using var puddle = Save();
        for (int i = 0; i < 12; i++) Tick();
        string observed = Observe();
        Restore(puddle, splash);
        for (int i = 0; i < 12; i++) Tick();
        Require(Observe() == observed, "Restored projectile diverged.");
        oil = engine.Entities.OfType<MammothShot>().Single(s => s.Alive);
        // Isolate contact with the moving puddle from the next random attack.
        MammothShot.Launch(boss, new(MammothProjectile.Fire, (ushort)oil.Origin.X.Floor(),
            (ushort)(oil.Origin.Y.Floor() - 6), true));
        Until(() => oil.Control.Phase == MammothShotPhase.Igniting, 5, "Fire did not ignite oil.");
        Require(sounds.Contains(0x5C), "Missing ignition cue.");
        Until(() => oil.Control.Phase == MammothShotPhase.Burning, 24, "Flame did not rise.");
        Require(oil.Control.BurnRemaining == 180, "Burn duration.");
        sounds.Clear();
        Restore(first, decision);
        engine.RNG.UpdateSeed(10);
        Tick();
        Require(boss.Control.Attack == MammothAttack.Fire, "No fire.");
        Until(() => sounds.Contains(0x5B), 24, "No fire shot.");
        int fire = frame;
        Require(engine.Entities.OfType<MammothShot>().Any(s => s.Alive && s.Velocity.X != 0), "Fire did not move.");
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe, true);
        // An intact trunk has a different exit from the three-cut path below.
        // $82:95F0 copies the body's new step before testing $14 at $82:95FF.
        using (var intact = Save())
        {
            byte previousColumn = probe.NativeWeaponIndex;
            probe.NativeWeaponIndex = 0x1B;
            probe.Hurt(boss, 1);
            Tick();
            var attached = engine.Entities.OfType<MammothTrunk>().Single(t => t.Alive);
            Require(boss.Control.Phase == Phase.Defeat && !attached.Detached && attached.Visible,
                "The attached trunk did not enter defeat.");
            Until(() => boss.ExplodingFrameCounter == 313, 380, "Missing last visible defeat step.");
            Require(attached.Alive && !attached.MarkedToRemove && attached.Visible && !attached.Detached,
                "Attached trunk retired too early.");
            Tick();
            Require(boss.Alive && boss.ExplodingFrameCounter == 314 && !attached.Alive &&
                !engine.Entities.OfType<MammothTrunk>().Any(t => t.Alive),
                "Attached trunk survived the first hidden defeat step.");
            Restore(intact, fire);
            probe.NativeWeaponIndex = previousColumn;
            Require(!engine.Entities.OfType<MammothTrunk>().Single(t => t.Alive).Detached,
                "Restoration lost the attached trunk.");
        }
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        for (int i = 0; i < 3; i++)
        {
            Until(() => boss.Control.HitClock == 0, 60, "Immunity stuck.");
            probe.Hurt(boss, 1);
            Tick();
            Require(boss.Control.TrunkStrength == 2 - i && boss.Health == 31 - i && boss.Control.HitClock == 59,
                "Cutter damage or trunk count.");
        }
        Require(engine.Entities.OfType<MammothTrunk>().Single(t => t.Alive).Detached, "No detachment.");
        probe.NativeWeaponIndex = 0x1B;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Control.Phase == Phase.Defeat && boss.Health == 0, "Missing lethal reaction.");
        Require(Material() == (fortress ? 56 : 59), "Wrong floor after defeat.");
        X1DefeatBodySmoke.Verify(engine, boss, Tick);
        Until(() => !boss.Alive, 700, "Boss did not retire.");
        Require(defeats == 1 && !engine.Entities.OfType<MammothShot>().Any(s => s.Alive),
            "Wrong defeat count or child leak.");
        if (fortress)
        {
            Require(engine.Boss?.GetType().Name == "DRexRoom" &&
                !engine.BossBattle && !player.InputLocked && !player.Invincible, "Final boss slot lost.");
            if (Consts.ENABLE_OST) Require(music.Last() == 0x1C, "Fortress music did not return.");
            Until(() => engine.CameraConstraintsBox.Right == 4352, 90, "Fortress gate remained closed.");
        }
        int cleared = frame;
        if (fortress)
        {
            var finalBoss = engine.Boss;
            var finalDoor = engine.Entities.OfType<BossDoor>().Single(d => d.Origin.X == 4344);
            input(Keys.RIGHT);
            try
            {
                // The exit corridor starts 32 pixels above the arena floor.
                Until(() => player.Origin.X >= 3904 && player.Landed, 280, "Exit ledge unreachable.");
                input(Keys.RIGHT | Keys.JUMP);
                for (int i = 0; i < 10; i++) Tick();
                input(Keys.RIGHT);
                Until(() => finalDoor.State == BossDoorState.OPENING, 360, "Final door unreachable after the refight.");
            }
            finally { input(Keys.NONE); }
            Require(engine.CurrentCheckpoint?.Point == 5 && !engine.BossBattle, "Incorrect final checkpoint or early battle.");
            Until(() => engine.BossBattle, 500, "Final door failed to admit the encounter.");
            Require(ReferenceEquals(engine.Boss, finalBoss) && ReferenceEquals(engine.DelayedAction?.Target, finalBoss)
                && engine.BossIntroducing && camera.LeftTop == new Vector(4352, 512),
                "Final door targeted a different boss.");
        }
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            mammoth = true, fortress, admission, approach, filled, battle, landing, reversal, splash, fire, cleared, frame,
            noRom = engine.ROMPath == null
        }));
        return 0;

        int Material() => (int)engine.World.ForegroundLayout.GetMapFrom(new Vector(left + 96, 704) + Consts.WORLD_OFFSET).CollisionData;

        MemoryStream Save()
        {
            var data = new MemoryStream();
            using var writer = new BinaryWriter(data, Encoding.UTF8, true);
            engine.Serialize(writer);
            return data;
        }

        void Restore(MemoryStream data, int position)
        {
            data.Position = 0;
            using var reader = new BinaryReader(data, Encoding.UTF8, true);
            engine.Deserialize(reader);
            frame = position;
            player = engine.Player;
            camera = engine.Camera;
            boss = engine.Entities.OfType<Mammoth>().Single(b => b.Alive);
            Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        }

        string Observe() => $"{boss.Control.Phase}/{boss.Control.Animation}/{boss.Control.Right}/{boss.Pose}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{camera.LeftTop}/{engine.RNG.Value}/" +
            $"{boss.Control.Timer}/{boss.Control.HitClock}/" + string.Join(";", engine.Entities.OfType<Sprite>()
                .Where(s => s.Alive && s.GetType().Name.StartsWith("Mammoth"))
                .Select(s => $"{s.Index}/{s.Origin}/{s.Velocity}/{s.CurrentAnimation?.CurrentFrame}"));

        void Until(Func<bool> condition, int budget, string message)
        {
            while (!condition() && budget-- > 0) Tick();
            Require(condition(), message);
        }

        // Snes9x USA, factory checkpoint 2. The grounded $1E script
        // restarts after admission and cycles the same 172-update sequence.
        void VerifyWait()
        {
            int elapsed = frame - admission;
            int image = ((elapsed - 1) % 172) switch
            {
                < 80 => 0, < 84 => 1, < 92 => 2, < 96 => 1,
                < 144 => 0, < 148 => 1, < 152 => 2, < 156 => 1,
                < 160 => 0, < 164 => 1, < 168 => 2, _ => 1
            };
            Require(player.X1StandPresentation?.Image == image, $"Wrong waiting image, expected {image}.");
            if (fortress) return;
            // The expansion captures screen X before the belt pass. Effective
            // bounds widen after the camera pass, and full HP restores centre.
            int cameraX = elapsed switch
            {
                <= 60 => left,
                61 => left + 1,
                < 371 => System.Math.Min(left + 112, player.Origin.X.Floor() - 91),
                _ => System.Math.Max(7757, left + 112 - 2 * (elapsed - 370))
            };
            Require(camera.LeftTop == new Vector(cameraX, top), $"Expected factory camera X={cameraX}.");
        }

        void Approach(Keys keys)
        {
            input(keys);
            try
            {
                for (int i = 1; i <= 400; i++)
                {
                    var before = player.Origin;
                    Tick();
                    VerifyWait();
                    if (i == 92 && keys == Keys.NONE)
                    {
                        // Restore after the camera has left the door and before
                        // the lock. Dropping the captured focus would recenter X.
                        using var moving = Save();
                        Restore(entry, admission);
                        Restore(moving, admission + i);
                        VerifyWait();
                    }
                    bool stopped = boss.Control.Step == 4;
                    Require(player.InputLocked && player.Standing && player.Velocity == speed &&
                        player.Origin == before + new Vector(stopped ? 0 : beltStep, 0),
                        "Only the belt should carry X until the proximity lock.");
                    if (i < 60) Require(!boss.Visible, "Boss entered too soon.");
                    if (i == 60)
                        Require(boss.Visible && boss.Origin.X == left + 319 && engine.CameraConstraintsBox.Right == left + 368 &&
                            engine.Entities.OfType<MammothTrunk>().Single(t => t.Alive).Visible, "Offscreen entrance failed.");
                    if (!stopped) continue;
                    Require(i > 60 && boss.Origin.X.Floor() - before.X.Floor() == 127,
                        "Approach did not stop on the first integer distance under 128.");
                    return;
                }
                Require(false, "No approach lock.");
            }
            finally { input(Keys.NONE); }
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
                    $"Mammoth={boss.Control?.Phase}/{boss.Control?.Animation}/{boss.Pose}@{boss.Origin}, " +
                    $"timer={boss.Control?.Timer}, HP={boss.Health}, admitted={engine.BossBattle}, seed={engine.RNG.Value}.");
        }
    }

    private sealed class Probe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex { get; set; } = 13;
    }
}
