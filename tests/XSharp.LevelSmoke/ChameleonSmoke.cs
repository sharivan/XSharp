using System.Text;
using System.Text.Json;
using XSharp.Bosses.X1;
using static XSharp.Bosses.X1.StingChameleonControl;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class ChameleonSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        bool fortress = engine.CurrentStage == 11;
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage is not (2 or 11) ||
            engine.CurrentCheckpoint?.Point != (fortress ? 0 : 2))
            throw new InvalidOperationException("Use X1/02 checkpoint 2 or X1/11 checkpoint 0.");

        int left = fortress ? 768 : 7936, top = 256;
        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<Chameleon>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.Origin.X == left - 8);
        int frame = 0;
        var probe = new Probe();
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X1) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X1) sounds.Add(cue.Command); };

        Require(engine.PlayerPhysics is StrictMegaManXPhysicsProfile &&
            boss.Fortress == fortress && boss.Origin == new Vector(left + 208, top + 64), "Unexpected boss placement.");
        Require(door.StartBossBattle, "Incorrect door flag.");
        if (fortress)
        {
            Require(engine.Boss?.GetType().Name == "DRex", "Missing final boss.");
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
        else Require(camera.LeftTop == new Vector(7680, 256) && player.Landed && !player.PlayerSpawning, "Incorrect checkpoint.");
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
        Until(() => boss.Control.State == Phase.Hover, 62, "No entrance.");
        Require(frame == admission + 59 && boss.Pose == 6, "Entry timing.");
        Until(() => boss.Visible, 100, "No reveal.");
        Require(boss.Origin == new Vector(left + 208, top + 94) && sounds.Contains(0x76), "Bad entry position.");
        Until(() => boss.Control.State == Phase.EntryLand, 160, "No landing.");
        int grounded = frame;
        Until(() => boss.Control.State == Phase.Fill, 190, "No gauge.");
        int gauge = frame;
        Require(gauge == grounded + 188 && boss.Pose == 21, "Wrong gauge pose.");
        Until(() => boss.Control.State == Phase.ResumePose, 65, "No gauge fill.");
        int filled = frame;
        Require(filled == gauge + 63 && boss.Pose == 21 && player.InputLocked && boss.Health == 32 && boss.HealthHUD.Visible &&
            sounds.Count(c => c == 0x0C) == 32, "Incorrect gauge timing.");
        Until(() => boss.Control.State == Phase.Choose, 19, "No release.");
        int battle = frame;
        Require(battle - filled == 17 && !player.InputLocked && engine.BossBattle, "Battle handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x2E, 0x1E }), "Missing fight music.");
        player.GodMode = true;
        using var first = Save();
        player.Origin = new Vector(left + 154, player.Origin.Y);
        input(Keys.SHOT | Keys.RIGHT);
        try { Tick(); }
        finally { input(Keys.NONE); }
        Until(() => boss.Health < 32, 9, "Buster missed.");
        Require(boss.Health == 31 && sounds.Contains(0x13), "Wrong buster receiver.");
        Restore(first, battle);
        engine.RNG.UpdateSeed(1);
        Until(() => boss.Control.State == Phase.Volley, 58, "No volley.");
        int windup = frame;
        Until(() => sounds.Contains(0x79), 12, "Missing volley cue.");
        Require(frame - windup == 8 && Shots() == 0, "Incorrect spread allocation update.");
        Tick();
        int volley = frame;
        Require(Shots() == 3 && engine.Entities.OfType<ChameleonShot>().All(s => s.Motion != null),
            "Darts should initialize on the next shot pass.");
        using var shots = Save();
        string[] observed = new string[24];
        for (int i = 0; i < observed.Length; i++) { Tick(); observed[i] = Observe(); }
        Restore(shots, volley);
        foreach (string expected in observed) { Tick(); Require(Observe() == expected, "Shot restore diverged."); }
        Until(() => boss.Control.State == Phase.VolleyRest && boss.Control.Timer == 1, 40, "No volley rest.");
        engine.RNG.UpdateSeed(12);
        Until(() => boss.Control.Hidden, 3, "No cloak.");
        Require(boss.Visible && boss.IgnoreShots, "Premature disappearance or enabled collision.");
        Until(() => !boss.Visible, 99, "Fade did not finish.");
        int faded = frame;
        Until(() => !boss.Control.Hidden, 460, "Reveal did not finish.");
        Require(boss.Visible && boss.IgnoreShots && boss.Health == 32, "First reveal should suppress weapons.");
        Tick();
        Require(!boss.IgnoreShots, "Weapon receiver remained disabled.");
        Restore(first, battle);
        if (engine.UseOriginalObjectSlots)
        {
            var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
            for (int i = 0; i < 8; i++)
                Require(slots.TryAllocate(10000 + i, out _), "Could not reserve test slots.");
            int launches = sounds.Count(c => c == 0x79);
            engine.RNG.UpdateSeed(1);
            Until(() => boss.Control.State == Phase.VolleyRest, 90, "Suppressed volley.");
            Require(Shots() == 0 && sounds.Count(c => c == 0x79) == launches + 1, "Full pool lost volley sound.");
            Restore(first, battle);
        }
        engine.RNG.UpdateSeed(7);
        Until(() => boss.Control.State == Phase.Rain, 76, "No rain.");
        int rain = frame;
        Tick();
        Require(Shots() == 0, "Premature spike dispatch.");
        Tick();
        Require(Shots() == 1, "Missing first spike.");
        Require(sounds.Contains(0x7B), "Missing spike cue.");
        // $80:E169 toggles bit 7 before applying the first three-pixel offset.
        Require(boss.CameraShakeOffset.X == 0, "Premature shake.");
        Tick();
        Require(boss.CameraShakeOffset.X == 3, "Missing shake.");
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe, true);
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Health == 29 && boss.Control.HitTimer == 59 && boss.Control.State == Phase.StartRecoil &&
            sounds.Contains(0x13), "Wrong cutter response.");
        Tick();
        Require(boss.Control.State == Phase.Recoil && boss.Pose == 0, "Missing recoil.");
        probe.NativeWeaponIndex = 0x1B;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Control.State == Phase.Defeat && boss.Health == 0, "Missing lethal reaction.");
        Until(() => boss.ExplodingFrameCounter == 4, 90, "Defeat stalled.");
        Require(boss.Pose == 4, "Defeat skipped the second recoil pose.");
        Until(() => boss.ExplodingFrameCounter == 8, 5, "Defeat stalled.");
        Require(boss.Pose == 5, "Defeat did not hold the final pose.");
        Until(() => !boss.Alive, 700, "Boss did not retire.");
        Require(defeats == 1 && !engine.Entities.OfType<ChameleonShot>().Any(s => s.Alive),
            "Wrong defeat count or child leak.");
        if (fortress)
        {
            Require(engine.Boss?.GetType().Name == "DRex" &&
                !engine.BossBattle && !player.InputLocked && !player.Invincible, "Final boss slot lost.");
            if (Consts.ENABLE_OST) Require(music.Last() == 0x1C, "Fortress music did not return.");
            Until(() => engine.CameraConstraintsBox.Right == 1280, 90, "Fortress gate remained closed.");
            Require(engine.CurrentCheckpoint?.Point == 2 && engine.CurrentCheckpoint.CameraPos == new Vector(1024, 256),
                "Gate did not record the next checkpoint.");
        }
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            chameleon = true, fortress, engine.UseOriginalObjectSlots, admission, grounded, filled, battle, volley, faded, rain, cleared = frame,
            noRom = engine.ROMPath == null
        }));
        return 0;

        int Shots() => engine.Entities.OfType<ChameleonShot>().Count(s => s.Alive);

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
            boss = engine.Entities.OfType<Chameleon>().Single(b => b.Alive);
            Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        }

        string Observe() => $"{boss.Control.State}/{boss.Control.Script}/{boss.Control.FacingRight}/{boss.Pose}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{camera.LeftTop}/{engine.RNG.Value}/" +
            $"{boss.Control.Timer}/{boss.Control.HitTimer}/" + string.Join(";", engine.Entities.OfType<Sprite>()
                .Where(s => s.Alive && s.GetType().Name.StartsWith("Chameleon"))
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
                    $"Chameleon={boss.Control?.State}/{boss.Control?.Script}/{boss.Control?.ScriptTicks}/{boss.Pose}@{boss.Origin}, " +
                    $"timer={boss.Control?.Timer}, HP={boss.Health}, admitted={engine.BossBattle}, seed={engine.RNG.Value}.");
        }
    }

    private sealed class Probe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex { get; set; } = 13;
    }
}
