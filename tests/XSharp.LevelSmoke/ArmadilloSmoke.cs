using System.Text;
using System.Text.Json;
using XSharp.Bosses.X1;
using Phase = XSharp.Bosses.X1.ArmoredArmadilloState;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class ArmadilloSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        bool fortress = engine.CurrentStage == 11;
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage is not (3 or 11) ||
            engine.CurrentCheckpoint?.Point != (fortress ? 0 : 2))
            throw new InvalidOperationException("Use X1/03 checkpoint 2 or X1/11 checkpoint 0.");

        int left = fortress ? 256 : 5120, top = fortress ? 512 : 2560;
        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<Armadillo>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.Origin.X == left - 8);
        int frame = 0;
        var probe = new Probe();
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X1) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X1) sounds.Add(cue.Command); };

        Require(engine.PlayerPhysics is StrictMegaManXPhysicsProfile &&
            boss.Fortress == fortress && boss.Origin == new Vector(left + 208, top + 8), "Unexpected boss placement.");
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
        else Require(camera.LeftTop == new Vector(4864, 2560) && player.Origin == new Vector(4992, 2671) &&
            player.Landed && !player.PlayerSpawning, "Incorrect mine checkpoint.");
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "Door never opened.");
        Require(player.CrossingBossDoor && player.InputLocked, "Door never took control.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "Crossing did not finish.");
        Require(camera.LeftTop.X == left && !engine.BossBattle, "Early admission or wrong camera.");
        Until(() => door.State == BossDoorState.READY && boss.Control.Delay == 59, 180, "No admission.");
        int admission = frame;
        Require(ReferenceEquals(engine.Boss, boss) && engine.BossIntroducing && player.InputLocked &&
            !player.CrossingBossDoor && boss.Health == 0 && !boss.Visible && camera.LeftTop.Y == top, "Incorrect boss lock.");
        Until(() => boss.Control.State == Phase.Drop, 60, "No entry.");
        Require(frame == admission + 59 && boss.Control.RoundBounds && boss.Visible, "Wrong drop.");
        Until(() => boss.Control.State == Phase.Rebound, 50, "No first impact.");
        int impact = frame;
        Require(boss.Control.VelocityY > 0 && !boss.Control.RoundBounds, "Wrong rebound.");
        Until(() => boss.Control.State == Phase.Settle, 70, "No landing.");
        int landing = frame;
        Until(() => boss.Control.State == Phase.Ready, 157, "HP fill missing.");
        int filled = frame;
        Require(boss.Health == 32 && boss.HealthHUD.Visible && sounds.Count(c => c == 0x0C) == 32 &&
            player.InputLocked && filled - landing is 148 or 149, "Incorrect gauge timing.");
        Until(() => boss.Control.State == Phase.Jump, 10, "No release.");
        int battle = frame;
        Require(battle == filled + 10 && !player.InputLocked && engine.BossBattle, "Battle handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x2E, 0x1E }), "Missing fight music.");
        Until(() => boss.Control.State == Phase.Roll, 80, "No rolling.");
        int roll = frame;
        Require(boss.Control.Deflects && boss.Control.VelocityX == -1536, "Unprotected first roll.");
        engine.RNG.UpdateSeed(9);
        using var checkpoint = Save();
        Until(() => boss.Control.State == Phase.Ricochet, 45, "Failed to bounce.");
        Require(sounds.Contains(0x48) && boss.Control.VelocityY == 1083, "No bounce cue or wrong speed.");
        Require(boss.CameraShakeOffset == new Vector(3, 0), "First ricochet did not start horizontal shake.");
        Restore(checkpoint, roll);
        engine.RNG.UpdateSeed(0);
        Until(() => boss.Control.State == Phase.Open, 45, "Did not uncurl.");
        Require(boss.CameraShakeOffset == Vector.NULL_VECTOR, "Opening from a roll started an impact shake.");
        Require(boss.Control.RoundBounds && !boss.Control.Ball, "Opening bounds changed too early.");
        Tick();
        Require(!boss.Control.RoundBounds, "Opening bounds changed too late.");
        Until(() => boss.Control.State == Phase.Volley, 100, "No volley.");
        int volley = frame;
        Require(impact - admission == 94 && landing - impact == 33 && roll - battle == 46, "Entry timing changed.");
        using var exposed = Save();
        engine.RNG.UpdateSeed(0);
        input(Keys.SHOT);
        try { Tick(); }
        finally { input(Keys.NONE); }
        Until(() => boss.Health < 32, 18, "Exposed body did not take a real buster hit.");
        Require(boss.Health == 31 && boss.Control.State == Phase.HurtStart && boss.Control.Invulnerability == 60,
            "Unexpected exposed buster response.");
        Restore(exposed, volley);
        engine.RNG.UpdateSeed(9);
        input(Keys.SHOT);
        try { Until(() => boss.Control.Guarding, 14, "The buster did not provoke a guard."); }
        finally { input(Keys.NONE); }
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe, true);
        probe.NativeWeaponIndex = 1;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Control.State == Phase.CounterStart && boss.Health == 32, "Guard failed to counter.");
        Tick();
        int start = frame;
        Require(boss.Control.State == Phase.Counter && sounds.Contains(0x4E), "Missing charge cue.");
        Until(() => boss.Control.State == Phase.CounterRecovery, 110, "No counter burst.");
        Require(frame == start + 108 && sounds.Contains(2), "Counter fired at the wrong marker.");
        Tick();
        var rays = engine.Entities.OfType<ArmadilloShot>().Where(s => s.Alive).Select(s => s.Velocity).ToArray();
        Require(rays.Length == 8 && rays.Distinct().Count() == 8 && !rays.Contains(Vector.NULL_VECTOR),
            "Incomplete or stationary radial burst.");
        Restore(exposed, volley);
        sounds.Clear();
        Until(() => sounds.Contains(0x33), 24, "Missing shot.");
        Tick();
        Require(frame == volley + 25 && engine.Entities.OfType<ArmadilloShot>().Any(s => s.Alive && s.Velocity.X == -3), "Shot missing or stationary.");
        int saved = frame;
        using var snapshot = Save();
        var trace = new List<string>();
        for (int i = 0; i < 25; i++)
        {
            Tick();
            trace.Add(Observe());
        }
        Restore(snapshot, saved);
        foreach (string expected in trace)
        {
            Tick();
            Require(Observe() == expected, "Body or projectile diverged after restore.");
        }
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        probe.NativeWeaponIndex = 12;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Health == 29 && boss.Control.State == Phase.ShockStart && boss.Control.Invulnerability == 180 &&
            sounds.Contains(0x13), "Incorrect vulnerability.");
        Until(() => boss.Control.ArmorLost, 120, "No armor loss.");
        int shed = frame;
        Require(sounds.Contains(0x47) && engine.Entities.OfType<ArmadilloFragment>().Count(s => s.Alive && s.Velocity.Y < 0) == 5,
            "Missing armor fragments.");
        Until(() => boss.Control.Invulnerability == 0, 95, "Immunity stuck.");
        probe.NativeWeaponIndex = 0x1B;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Control.State == Phase.Defeated && boss.Health == 0, "Missing lethal reaction.");
        X1DefeatBodySmoke.Verify(engine, boss, Tick);
        Until(() => !boss.Alive, 700, "Boss did not retire.");
        Require(defeats == 1 && !engine.Entities.OfType<ArmadilloShot>().Any(s => s.Alive),
            "Wrong defeat count or child leak.");
        if (fortress)
        {
            Require(engine.Boss?.GetType().Name == "DRexRoom" &&
                !engine.BossBattle && !player.InputLocked && !player.Invincible, "Final boss slot lost.");
            if (Consts.ENABLE_OST) Require(music.Last() == 0x1C, "Fortress music did not return.");
            Until(() => engine.CameraConstraintsBox.Right == 768, 90, "Fortress gate remained closed.");
        }
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            armadillo = true, fortress, admission, impact, landing, filled, battle, roll, volley, shed, cleared = frame,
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
            boss = engine.Entities.OfType<Armadillo>().Single(b => b.Alive);
            Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        }

        string Observe() => $"{boss.Control.State}/{boss.Control.Selector}/{boss.Control.Facing}/{boss.Pose}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{camera.LeftTop}/{engine.RNG.Value}/" +
            $"{boss.Control.Delay}/{boss.Control.Invulnerability}/" + string.Join(";", engine.Entities.OfType<Sprite>()
                .Where(s => s.Alive && s.GetType().Name.StartsWith("Armadillo"))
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
                    $"Armadillo={boss.Control.State}/{boss.Control.Selector}/{boss.Pose}@{boss.Origin}, " +
                    $"timer={boss.Control.Delay}, HP={boss.Health}, admitted={engine.BossBattle}, seed={engine.RNG.Value}.");
        }
    }

    private sealed class Probe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex { get; set; } = 13;
    }
}
