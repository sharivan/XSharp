using System.Text;
using System.Text.Json;
using XSharp.Bosses.X1;
using static XSharp.Bosses.X1.LaunchOctopusControl;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class OctopusSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        bool fortress = engine.CurrentStage == 11;
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage is not (1 or 11) ||
            engine.CurrentCheckpoint?.Point != (fortress ? 0 : 2))
            throw new InvalidOperationException("Use X1/01 checkpoint 2 or X1/11 checkpoint 0.");

        int left = fortress ? 2304 : 7424, top = fortress ? 768 : 512;
        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<Octopus>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.Origin.X == left - 8);
        int frame = 0;
        var probe = new Probe();
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X1) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X1) sounds.Add(cue.Command); };

        Require(engine.PlayerPhysics is StrictMegaManXPhysicsProfile &&
            boss.Fortress == fortress && boss.Origin == new Vector(left + 192, top), "Unexpected boss placement.");
        Require(door.StartBossBattle, "Incorrect door flag.");
        if (fortress)
        {
            Require(engine.Boss?.GetType().Name == "DRexRoom", "Missing final boss.");
            // The checkpoint does not border the refight. Stage the approach
            // before the real door, without triggering the boss or gate manually.
            player.Origin = (left - 48, top + 175);
            player.Velocity = Vector.NULL_VECTOR;
            engine.SetCameraConstraints(door.Origin, Array.Empty<Vector>(),
                new CameraConstraintRequest(left - 256, left, top, top + 224,
                    CameraConstraintEdges.Left | CameraConstraintEdges.Right |
                    CameraConstraintEdges.Top | CameraConstraintEdges.Bottom));
            camera.FocusOn = player;
            camera.SetOrigin((left - 128, top + 128), false);
            for (int i = 0; i < 8; i++) Tick();
        }
        else Require(camera.LeftTop == new Vector(7168, 512) && player.Landed && !player.PlayerSpawning, "Incorrect checkpoint.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop.X == left && !engine.BossBattle, "Early admission or wrong camera.");
        Until(() => door.State == BossDoorState.READY && boss.Control?.Timer == 59, 180, "No admission.");
        int admission = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0 && !boss.Visible && camera.LeftTop.Y == top, "Incorrect admission.");
        Until(() => boss.Visible, 62, "Boss did not enter.");
        Require(frame == admission + 60 && boss.Origin == new Vector(left + 192, top - 16), "Bad entry position.");
        Until(() => boss.Control.Step == 4, 260, "No landing.");
        int grounded = frame;
        Until(() => boss.Control.Step == 6, 65, "No gauge fill.");
        int filled = frame;
        Require(grounded - admission == 242 && filled == grounded + 63 && player.InputLocked && boss.Health == 32 && boss.HealthHUD.Visible &&
            sounds.Count(c => c == 0x0C) == 32, "Incorrect gauge timing.");
        Until(() => boss.Control.State == Phase.Battle, 140, "No release.");
        int battle = frame;
        Require(battle - filled == 109 && !player.InputLocked && engine.BossBattle, "Battle handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x2E, 0x1E }), "Missing fight music.");
        player.GodMode = true;
        engine.RNG.UpdateSeed(1);
        Until(() => Shots(ChildKind.Torpedo) == 3, 14, "No torpedo volley.");
        int volley = frame;
        Require(volley - battle == 7 && sounds.Contains(0x1E), "Missing launch cue.");
        using var shots = Save();
        string[] observed = new string[24];
        for (int i = 0; i < observed.Length; i++) { Tick(); observed[i] = Observe(); }
        Restore(shots, volley);
        foreach (string expected in observed) { Tick(); Require(Observe() == expected, "Shot restore diverged."); }
        Until(() => boss.Control.Timer == 1 && boss.Control.Step == 8, 180, "No decision.");
        int decision = frame;
        using var first = Save();
        input(Keys.RIGHT | Keys.SHOT);
        try { Tick(); }
        finally { input(Keys.NONE); }
        Until(() => boss.Health < 32, 22, "Buster missed.");
        Require(boss.Health == 31 && sounds.Contains(0x13), "Wrong buster receiver.");
        Restore(first, decision);
        if (engine.UseOriginalObjectSlots)
        {
            var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
            Require(slots.FreeCount == 8, "Old torpedoes retained slots.");
            for (int i = 0; i < 7; i++)
                Require(slots.TryAllocate(10000 + i, out _), "Could not reserve test slots.");
            int launches = sounds.Count(c => c == 0x1E);
            engine.RNG.UpdateSeed(31);
            Until(() => Shots(ChildKind.Torpedo) == 1, 15, "Partial torpedo volley failed.");
            Require(slots.FreeCount == 0 && sounds.Count(c => c == 0x1E) == launches + 1, "Partial launch cue.");
            Restore(first, decision);
            var enemies = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
            int owner = 10000;
            while (enemies.HasFree) Require(enemies.TryAllocate(owner++, out _), "Enemy test allocation.");
            launches = sounds.Count(c => c == 0x1E);
            engine.RNG.UpdateSeed(22);
            Until(() => boss.Control.Action == Attack.Homing && boss.Control.Step == 4, 65, "Suppressed launch.");
            Require(Shots(ChildKind.HomingMissile) == 0 && sounds.Count(c => c == 0x1E) == launches + 1,
                "Homing cue must precede the first allocation.");
            Restore(first, decision);
        }
        engine.RNG.UpdateSeed(22);
        Tick();
        Require(boss.Control.Action == Attack.Homing, "Homing branch.");
        Until(() => Shots(ChildKind.HomingMissile) == 4, 65, "Missing missiles.");
        int homing = frame;
        Restore(first, decision);
        Require((boss.Control.X - player.Origin.X).Floor() is > 0 and < 80, "Expected near decision row.");
        engine.RNG.UpdateSeed(7);
        Tick();
        Require(boss.Control.Action == Attack.Whirlpool, "Whirlpool branch.");
        Until(() => boss.Control.VortexActive, 55, "No vortex.");
        int whirl = frame;
        Until(() => sounds.Contains(0x31), 8, "Missing vortex cue.");
        Until(() => boss.Control.Step == 8, 210, "No release on floor.");
        Require(!player.IsCaptured && player.Health > 0, "God mode capture.");
        Until(() => !boss.Control.ExtendedCollider, 160, "No ceiling.");
        Restore(first, decision);
        player.GodMode = false;
        engine.RNG.UpdateSeed(7);
        Until(() => player.CaptureOwner == boss, 260, "No capture.");
        int capture = frame;
        var playerFraction = player.Origin - player.Origin.RoundToFloor();
        var anchor = new Vector(boss.Control.X, boss.Control.Y + 32) + playerFraction;
        int beforeHealth = player.Health.Floor();
        int drains = sounds.Count(c => c == 0x4F);
        for (int i = 0; i < 31; i++)
        {
            Tick();
            Require(player.Origin == anchor, $"Incorrect capture anchor on hold {i + 1}, expected {anchor}.");
        }
        Require(player.Health == beforeHealth && boss.Control.DrainClock == 1, "Early drain.");
        using var held = Save();
        Tick();
        Require(player.Health == beforeHealth - 1 && boss.Health == 32 && sounds.Count(c => c == 0x4F) == drains + 1,
            "Wrong drain at maximum boss health.");
        Require(player.Origin == anchor, "Incorrect capture anchor.");
        int escapeTimer = boss.Control.Timer;
        input(Keys.JUMP);
        try
        {
            Tick();
            Require(boss.Control.Timer == escapeTimer - 17, "Escape press was ignored.");
            Tick();
            Require(boss.Control.Timer == escapeTimer - 18, "Held escape counted twice.");
            for (int i = 0; i < 32 && player.IsCaptured; i++)
            {
                input((i & 1) == 0 ? Keys.LEFT : Keys.RIGHT);
                Tick();
            }
        }
        finally { input(Keys.NONE); }
        Require(!player.IsCaptured && boss.Control.Step == 8 && !player.InputLocked && player.Origin == anchor, "Failed to escape at the held position.");
        Restore(held, capture + 31);
        Require(player.CaptureOwner == boss && player.Origin == anchor, "Lost capture owner or position.");
        player.GodMode = true;
        Tick();
        Require(!player.IsCaptured && player.Health == beforeHealth && boss.Control.Step == 8 &&
            sounds.Count(c => c == 0x4F) == drains + 1, "Cancelled drain still applied.");
        Restore(first, decision);
        player.GodMode = true;
        engine.RNG.UpdateSeed(31);
        Tick();
        Require(boss.Control.Action == Attack.StandingVolley, "Standing volley branch.");
        Until(() => Shots(ChildKind.Torpedo) > 0, 20, "Missing standing torpedo.");
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe, true);
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        for (int i = 0; i < 3; i++)
        {
            Until(() => boss.Control.Recovery == 0 && !boss.Control.ExtendedCollider, 420, "Immunity stuck.");
            probe.Hurt(boss, 1);
            Tick();
            Require(boss.Control.CutterHitsLeft == 2 - i && boss.Health == 31 - i && boss.Control.Recovery == 59,
                "Cutter damage or arm count.");
        }
        Tick();
        Require(engine.Entities.OfType<OctopusFragment>().Count(t => t.Alive) == 4, "No fragments.");
        probe.NativeWeaponIndex = 0x1B;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Control.State == Phase.Defeat && boss.Health == 0, "Missing lethal reaction.");
        X1DefeatBodySmoke.Verify(engine, boss, Tick);
        Until(() => !boss.Alive, 700, "Boss did not retire.");
        Require(defeats == 1 && !engine.Entities.OfType<OctopusShot>().Any(s => s.Alive),
            "Wrong defeat count or child leak.");
        if (fortress)
        {
            Require(engine.Boss?.GetType().Name == "DRexRoom" &&
                !engine.BossBattle && !player.InputLocked && !player.Invincible, "Final boss slot lost.");
            if (Consts.ENABLE_OST) Require(music.Last() == 0x1C, "Fortress music did not return.");
            Until(() => engine.CameraConstraintsBox.Right == 2816, 90, "Fortress gate remained closed.");
        }
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            octopus = true, fortress, engine.UseOriginalObjectSlots, admission, grounded, filled, battle, volley, homing, whirl, capture, cleared = frame,
            noRom = engine.ROMPath == null
        }));
        return 0;

        int Shots(ChildKind kind) => engine.Entities.OfType<OctopusShot>().Count(s => s.Alive && s.Shot?.Kind == kind);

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
            boss = engine.Entities.OfType<Octopus>().Single(b => b.Alive);
            Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        }

        string Observe() => $"{boss.Control.State}/{boss.Control.Action}/{boss.Control.Right}/{boss.Pose}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{camera.LeftTop}/{engine.RNG.Value}/" +
            $"{boss.Control.Timer}/{boss.Control.Recovery}/" + string.Join(";", engine.Entities.OfType<Sprite>()
                .Where(s => s.Alive && s.GetType().Name.StartsWith("Octopus"))
                .Select(s => $"{s.Index}/{s.Origin}/{s.Velocity}/{s.CurrentAnimation?.CurrentFrame}"));

        void Until(Func<bool> condition, int budget, string message)
        {
            while (!condition() && budget-- > 0) Tick();
            Require(condition(), message);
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
                    $"Octopus={boss.Control?.State}/{boss.Control?.Action}/{boss.Control?.Step}/{boss.Pose}@{boss.Origin}, " +
                    $"timer={boss.Control?.Timer}, HP={boss.Health}, admitted={engine.BossBattle}, seed={engine.RNG.Value}.");
        }
    }

    private sealed class Probe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex { get; set; } = 13;
    }
}
