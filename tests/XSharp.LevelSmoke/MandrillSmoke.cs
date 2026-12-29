using System.Text;
using System.Text.Json;
using XSharp.Bosses.X1;
using Phase = XSharp.Bosses.X1.SparkMandrillState;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class MandrillSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        bool fortress = engine.CurrentStage == 11;
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage is not (6 or 11) ||
            engine.CurrentCheckpoint?.Point != 2)
            throw new InvalidOperationException("Use X1/06 or X1/11 checkpoint 2.");

        int left = fortress ? 1280 : 7424, top = fortress ? 512 : 768;
        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<Mandrill>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.Origin.X == left - 8);
        int frame = 0;
        var probe = new Probe();
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X1) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X1) sounds.Add(cue.Command); };

        Require(engine.PlayerPhysics is StrictMegaManXPhysicsProfile &&
            boss.Fortress == fortress && boss.Origin == new Vector(left + 208, top + 72), "Unexpected boss placement.");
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
        else Require(camera.LeftTop == new Vector(7168, 768) && player.Origin == new Vector(7296, 879) &&
            player.Landed && !player.PlayerSpawning, "Incorrect plant checkpoint.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop.X == left && !engine.BossBattle, "Early admission or wrong camera.");
        Until(() => door.State == BossDoorState.READY && boss.Control.Timer == 59, 180, "No admission.");
        int admission = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0 && !boss.Visible && camera.LeftTop.Y == top, "Incorrect boss lock.");
        Until(() => boss.Control.State == Phase.Reveal, 60, "No arrival.");
        Require(frame == admission + 59 && boss.Pose == 14 && boss.Control.Brightness == 31, "Incorrect reveal.");
        Until(() => boss.Control.State == Phase.ArrivalLand, 185, "No landing.");
        int landing = frame;
        Require(boss.Origin.Y.Floor() == top + 162 && sounds.Contains(0x4D), "Wrong floor contact.");
        Until(() => boss.Control.State == Phase.Ready, 250, "HP fill missing.");
        int filled = frame;
        Require(boss.Health == 32 && boss.HealthHUD.Visible && sounds.Count(c => c == 0x0C) == 32 &&
            player.InputLocked, "Incorrect gauge timing.");
        Require(landing - admission == 238 && frame - landing is 159 or 160, "Incorrect introduction timing.");
        if (Consts.ENABLE_OST) Require(music.Last() == 0x2E, "Missing introduction music.");
        using var ready = Save();
        engine.RNG.UpdateSeed(1);
        Until(() => boss.Control.State == Phase.Traverse, 150, "Failed to grab the ceiling.");
        Until(() => boss.Control.State == Phase.Drop, 240, "Failed to drop.");
        Until(() => boss.Control.State == Phase.Land, 65, "Failed to land after climb.");

        Restore(ready, filled);
        engine.RNG.UpdateSeed(2);
        Until(() => boss.Control.State == Phase.Impact, 125, "Failed to hit the wall.");
        Require(boss.Origin.X.Floor() == left + 57, "Wrong wall contact.");

        Restore(ready, filled);
        engine.RNG.UpdateSeed(3);
        Until(() => boss.Control.State == Phase.LeapFlight, 90, "Failed to jump.");
        for (int i = 0; i < 6; i++) Tick();
        Require(boss.Origin.Y.Floor() < top + 162, "No vertical motion.");
        Until(() => boss.Control.State == Phase.Land, 90, "Failed to land after leap.");

        Restore(ready, filled);
        music.Clear();
        engine.RNG.UpdateSeed(0);
        Until(() => boss.Control.State == Phase.DischargeStart, 30, "No discharge.");
        int battle = frame;
        Require(battle == filled + 30 && !player.InputLocked && !engine.BossIntroducing && engine.BossBattle &&
            player.Landed && !player.DeadByAbiss, "Incorrect combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.SequenceEqual(new byte[] { 0x1E }), "Missing fight music.");
        Until(() => boss.Control.State == Phase.DischargeRelease, 40, "No release.");
        int launch = frame;
        Require(launch == battle + 11 && sounds.Contains(0x44), "Incorrect spark launch timing.");
        Tick();
        Require(engine.Entities.OfType<MandrillShot>().Count(s => s.Alive && !s.Ice) == 2, "Missing sparks.");
        int saved = frame;
        using var snapshot = Save();
        var trace = new List<string>();
        for (int i = 0; i < 40; i++)
        {
            Tick();
            trace.Add(Observe());
        }
        Restore(snapshot, saved);
        foreach (string expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Body or spark diverged after restore.");
        }
        int defeats = 0;
        XSharp.Engine.Entities.Enemies.Bosses.BossDefeatedEvent countDefeat = (_, _) => defeats++;
        boss.BossDefeatedEvent += countDefeat;
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe, true);
        probe.NativeWeaponIndex = 0x0E;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Health == 29 && boss.Control.State == Phase.FreezeStart && boss.Control.HitTimer == 59 &&
            sounds.Contains(0x13), "Incorrect vulnerability.");
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Health == 29, "Immune row accepted a second hit.");
        Until(() => boss.Control.State == Phase.ThawRecovery, 120, "No thaw.");
        int thaw = frame;
        Require(sounds.Contains(0x4C) && engine.Entities.OfType<MandrillShot>().Count(s => s.Ice && s.Alive) == 16,
            "Missing fragments.");
        probe.NativeWeaponIndex = 0x1B;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Control.State == Phase.Defeat && boss.Health == 0, "Missing lethal immune override.");
        // Keep the fixture's closure outside both saves. Exercise the real
        // freeze delegate on the update straddling the first pose change.
        boss.BossDefeatedEvent -= countDefeat;
        int impact = frame;
        using (var hit = Save())
        {
            Tick();
            using var held = Save();
            Tick();
            Require(boss.Pose == 4 && engine.FreezingSpritesFrameCounter == 2, "Late defeat pose.");
            Restore(held, impact + 1);
            Require(boss.Pose == 3 && engine.FreezingSpritesFrameCounter == 1 &&
                ReferenceEquals(engine.OnFreezeSpritesComplete?.Target, boss), "Lost frozen body on restore.");
            Tick();
            Require(boss.Pose == 4 && engine.FreezingSpritesFrameCounter == 2, "Late restored defeat pose.");
            Restore(hit, impact);
        }
        boss.BossDefeatedEvent += countDefeat;
        X1DefeatBodySmoke.Verify(engine, boss, Tick);
        Until(() => !boss.Alive, 700, "Boss did not retire.");
        Require(defeats == 1 && !engine.Entities.OfType<MandrillShot>().Any(s => s.Alive),
            "Wrong defeat count or child leak.");
        if (fortress)
        {
            Require(engine.Boss?.GetType().Name == "DRexRoom" &&
                !engine.BossBattle && !player.InputLocked && !player.Invincible, "Final boss slot lost.");
            if (Consts.ENABLE_OST) Require(music.Last() == 0x1C, "Fortress music did not return.");
            Until(() => engine.CameraConstraintsBox.Right == 1792, 90, "Fortress gate remained closed.");
        }
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            mandrill = true, fortress, admission, landing, filled, battle, launch, thaw, cleared = frame,
            noRom = engine.ROMPath == null
        }));
        return 0;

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
            boss = engine.Entities.OfType<Mandrill>().Single(b => b.Alive);
            Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        }

        string Observe() => $"{boss.Control.State}/{boss.Control.Animation}/{boss.Control.FacingRight}/{boss.Pose}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{camera.LeftTop}/{engine.RNG.Value}/" +
            $"{boss.Control.Timer}/{boss.Control.HitTimer}/" + string.Join(";", engine.Entities.OfType<Sprite>()
                .Where(s => s.Alive && s.GetType().Name.StartsWith("Mandrill"))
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
                    $"Mandrill={boss.Control.State}/{boss.Control.Animation}/{boss.Pose}@{boss.Origin}, " +
                    $"timer={boss.Control.Timer}, HP={boss.Health}, admitted={engine.BossBattle}, seed={engine.RNG.Value}.");
        }
    }

    private sealed class Probe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex { get; set; } = 13;
    }
}
