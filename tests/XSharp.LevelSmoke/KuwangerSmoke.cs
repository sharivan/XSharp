using System.Text;
using System.Text.Json;
using XSharp.Bosses.X1;
using Phase = XSharp.Bosses.X1.KuwangerPhase;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class KuwangerSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        bool fortress = engine.CurrentStage == 9;
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage is not (7 or 9) ||
            engine.CurrentCheckpoint?.Point != (fortress ? 3 : 2))
            throw new InvalidOperationException("Use X1/07 checkpoint 2 or X1/09 checkpoint 3.");

        int left = fortress ? 4096 : 1792, top = fortress ? 256 : 0;
        var player = engine.Player;
        var camera = engine.Camera;
        var boss = engine.Entities.OfType<Kuwanger>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.Origin.X == left - 8);
        int frame = 0;
        var probe = new Probe();
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X1) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X1) sounds.Add(cue.Command); };

        Require(engine.PlayerPhysics is StrictMegaManXPhysicsProfile &&
            boss.Fortress == fortress && boss.Origin == new Vector(left + 128, top + 40), "Unexpected boss placement.");
        Require(door.StartBossBattle != fortress, "Incorrect door flag.");
        if (fortress)
        {
            Require(engine.Boss is XSharp.Engine.Entities.Enemies.Bosses.Bosspider.Bosspider, "Missing final boss.");
            // The checkpoint does not border the refight. Stage the approach
            // before the real door, without triggering the boss or gate manually.
            player.Origin = (left - 96, top + 95);
            player.Velocity = Vector.NULL_VECTOR;
            engine.SetCameraConstraints(door.Origin, Array.Empty<Vector>(),
                new CameraConstraintRequest(left - 256, left, top, top + 224,
                    CameraConstraintEdges.Left | CameraConstraintEdges.Right |
                    CameraConstraintEdges.Top | CameraConstraintEdges.Bottom));
            camera.FocusOn = player;
            camera.SetOrigin((left - 128, top + 128), false);
            for (int i = 0; i < 8; i++) Tick();
        }
        else Require(player.Origin == new Vector(1664, 95) && camera.LeftTop == new Vector(1536, 0) &&
            !boss.Alive && !boss.Spawning, "Incorrect tower checkpoint.");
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
        Until(() => boss.Control.Phase == Phase.Sweep, 60, "No arrival.");
        Require(frame == admission + 60 && boss.Origin == new Vector(left + 16, top + 40) &&
            boss.Control.Horizontal == 4096 && boss.Control.Animation == 24, "Wrong first sweep.");
        Until(() => boss.Control.Phase == Phase.Charge, 101, "No charge.");
        Require(frame == admission + 161 && boss.Origin == new Vector(left + 208, top + 168), "Sweep mismatch.");
        Until(() => boss.Control.Phase == Phase.Ready, 112, "HP fill missing.");
        int filled = frame;
        Require(boss.Health == 32 && boss.HealthHUD.Visible && sounds.Count(c => c == 0x0C) == 32 &&
            player.InputLocked && frame - admission is 272 or 273, "Incorrect gauge timing.");
        Until(() => boss.Control.Phase == Phase.StartDash, 30, "No player release.");
        int battle = frame;
        Require(battle == filled + 30 && !player.InputLocked && !engine.BossIntroducing && engine.BossBattle &&
            player.Landed && !player.DeadByAbiss, "Incorrect combat handoff.");
        if (Consts.ENABLE_OST)
            Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x2E, 0x1E }), "Missing fight music.");
        if (fortress) Require(engine.CameraConstraintsBox.Right == left + 256, "The gate opened early.");

        using var start = Save();
        player.Origin = (left + 184, top + 175);
        player.Velocity = Vector.NULL_VECTOR;
        var initialHP = player.Health;
        Until(() => player.IsCaptured, 8, "Missing capture.");
        Require(player.CaptureOwner == boss && boss.Control.Phase == Phase.Hold &&
            player.Origin.X.Floor() == left + 176 && sounds.Contains(0x52), "Incorrect capture owner or pin.");
        int grabbed = frame;
        Until(() => boss.Control.Phase == Phase.Toss, 34, "No lift.");
        Require(frame == grabbed + 34 && player.Origin.Y.Floor() == top + 167, "Incorrect first lift.");
        Until(() => player.Origin.Y.Floor() == top + 34, 17, "No ceiling.");
        Require(player.IsCaptured && player.Health == initialHP, "Early release or damage.");
        Tick();
        Require(!player.IsCaptured && player.Health == initialHP - 4 && frame == grabbed + 52, "Wrong impact.");
        Restore(start, battle);

        engine.RNG.UpdateSeed(1);
        Until(() => boss.Control.Phase == Phase.Rest, 15, "No dash recovery.");
        engine.RNG.UpdateSeed(8);
        Until(() => boss.Control.Phase == Phase.StartWarp, 20, "No warp.");
        Until(() => boss.Control.Phase == Phase.Warp, 30, "No hidden travel.");
        Require(boss.Control.Hidden && boss.ContactDamage == 0, "Warp still harmful.");
        Until(() => boss.Control.Phase == Phase.WarpRecovery, 55, "No warp recovery.");
        Require(!boss.Control.Hidden && boss.Visible && boss.Control.X == boss.Control.WarpTarget, "Wrong warp landing.");
        Restore(start, battle);

        engine.RNG.UpdateSeed(1);
        Tick();
        Require(boss.Control.Timer == 8 && boss.Control.Horizontal == -1024 && sounds.Contains(0x53), "Wrong first dash.");
        Until(() => boss.Control.Phase == Phase.Dash, 6, "No dash.");
        Until(() => engine.Entities.OfType<KuwangerShot>().Any(a => a.Alive && a.Trail && a.Visible), 7, "No trail.");
        Until(() => boss.Control.Phase == Phase.Throw, 30, "No throw.");
        Until(() => boss.Control.HornAway, 38, "No horn.");
        int launch = frame;
        engine.RNG.UpdateSeed(RNG.INITIAL_SEED);
        Tick();
        Require(engine.Entities.OfType<KuwangerShot>().Any(a => a.Alive && a.Horn && a.Owner == boss),
            "Missing live horn.");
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
            Require(Observe() == expected, "Body or horn diverged after restore.");
        }
        Until(() => !boss.Control.HornAway, 300, "Horn failed to return.");
        int caught = frame;
        Require(sounds.Contains(0x51), "Missing horn sound.");

        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe, true);
        probe.NativeWeaponIndex = 7;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Health == 29 && boss.Control.Timer == 24 && boss.Control.Invulnerability == 59 &&
            sounds.Contains(0x13), "Incorrect vulnerability.");
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Health == 29, "Immune row accepted a second hit.");
        // Supply an odd residual warp countdown on one route. $87:8CC5
        // queues the lethal body directly and bypasses $87:8CE3..8CED.
        if (fortress)
            typeof(BoomerKuwangerControl).GetProperty(nameof(BoomerKuwangerControl.Flicker),
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(boss.Control, 1);
        probe.NativeWeaponIndex = 0x1B;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Control.Phase == Phase.Defeat && boss.Health == 0, "Missing lethal immune override.");
        Require(boss.Visible && (!fortress || boss.Control.Flicker == 1), "Flicker suppressed the lethal pose.");
        X1DefeatBodySmoke.Verify(engine, boss, Tick);
        Until(() => !boss.Alive, 700, "Boss did not retire.");
        Require(defeats == 1 && !engine.Entities.OfType<KuwangerShot>().Any(s => s.Alive),
            "Wrong defeat count or child leak.");
        if (fortress)
        {
            Require(engine.Boss is XSharp.Engine.Entities.Enemies.Bosses.Bosspider.Bosspider &&
                !engine.BossBattle && !player.InputLocked && !player.Invincible, "Final boss slot lost.");
            if (Consts.ENABLE_OST) Require(music.Last() == 0x1A, "Fortress music did not return.");
            Until(() => engine.CameraConstraintsBox.Right == 5376, 90, "Fortress gate remained closed.");
        }
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            kuwanger = true, fortress, admission, filled, battle, launch, caught, cleared = frame,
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
            boss = engine.Entities.OfType<Kuwanger>().Single(b => b.Alive);
            Require(ReferenceEquals(engine.Boss, boss) && ReferenceEquals(boss.HealthHUD.Boss, boss), "Lost boss reference.");
        }

        string Observe() => $"{boss.Control.Phase}/{boss.Control.Animation}/{boss.Control.FacingRight}/{boss.Control.AnimationAge}/" +
            $"{boss.Origin}/{boss.Velocity}/{boss.Health}/{player.Origin}/{camera.LeftTop}/{engine.RNG.Value}/" +
            $"{boss.Control.HornX}/{boss.Control.HornY}/" + string.Join(";", engine.Entities.OfType<Sprite>()
                .Where(s => s.Alive && s.GetType().Name.StartsWith("Kuwanger"))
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
                    $"Kuwanger={boss.Control.Phase}/{boss.Control.Animation}/{boss.Control.AnimationAge}@{boss.Origin}, " +
                    $"timer={boss.Control.Timer}, HP={boss.Health}, admitted={engine.BossBattle}, seed={engine.RNG.Value}.");
        }
    }

    private sealed class Probe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex { get; set; } = 13;
    }
}
