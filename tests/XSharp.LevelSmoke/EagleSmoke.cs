using System.Text;
using System.Text.Json;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;
using Phase = XSharp.Bosses.X1.StormEaglePhase;

internal static class EagleSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        bool fortress = engine.CurrentStage == 10;
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage is not (5 or 10) ||
            engine.CurrentCheckpoint?.Point != 1 || !engine.UseOriginalObjectSlots)
            throw new InvalidOperationException("Use X1/05 or X1/10 checkpoint 1 with --original-object-slots.");

        int entry = fortress ? 4224 : 7040, top = fortress ? 512 : 47, deck = fortress ? 656 : 224;
        var player = engine.Player;
        var camera = engine.Camera;
        var room = engine.Entities.OfType<EagleRoom>().Single();
        var music = new List<byte>();
        var sounds = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X1) music.Add(command); };
        engine.NativeSoundRequested += cue => { if (cue.Game == OriginalGame.X1) sounds.Add(cue.Command); };
        int frame = 0;
        Eagle? boss = null;
        Require(room.Origin.X == entry && room.Control.Phase == StormEagleRoomPhase.Waiting, "Missing event.");
        // Checkpoint 1 is far from the event. Stage only the approach, then walk across the boundary.
        player.Origin = (entry - 20, deck - 17);
        player.Velocity = Vector.NULL_VECTOR;
        engine.SetCameraConstraints(room.Origin, Array.Empty<Vector>(),
            new CameraConstraintRequest(entry - 256, entry + 256, top, top + 224, CameraConstraintEdges.All));
        camera.FocusOn = player;
        camera.SetOrigin((entry - 20, top + 112), false);
        for (int i = 0; i < 8; i++) Tick();
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
        var occupied = new List<int>();
        while (slots.HasFree)
        {
            int owner = 10000 + occupied.Count;
            Require(slots.TryAllocate(owner, out _), "Failed to reserve a test slot.");
            occupied.Add(owner);
        }
        input(Keys.RIGHT);
        try { Until(() => player.InputLocked, 60, "No event hold."); }
        finally { input(Keys.NONE); }
        Require(player.Origin.X > entry, "Early hold.");
        Until(() => camera.LeftTop.X == entry - 32, 180, "No alignment.");
        Tick();
        Require(player.InputLocked && engine.Boss is not Eagle && room.Control.Phase == StormEagleRoomPhase.Aligning,
            "A full pool did not keep the lock.");
        using var waiting = Save();
        Restore(waiting, frame);
        Tick();
        Require(player.InputLocked && engine.Boss is not Eagle, "Lost hold after restore.");
        slots = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
        foreach (int owner in occupied) slots.Release(owner, Vector.NULL_VECTOR);
        Until(() => engine.Boss is Eagle, 180, "No admission.");
        boss = (Eagle)engine.Boss;
        int admission = frame;
        Require(camera.LeftTop.X == entry - 32 && player.InputLocked, "Wrong camera alignment.");
        Until(() => boss.Control.Phase == Phase.Descending, 61, "No descent.");
        Require(boss.Origin.RoundToFloor() == new Vector(entry + 176, top), "Incorrect entrance.");
        Until(() => boss.Control.Phase == Phase.Landing, 180, "No landing.");
        int grounded = frame;
        Require(boss.Origin.Y.Floor() == deck - 28, "Wrong deck.");
        Until(() => boss.Control.Phase == Phase.ReleaseDelay, 112, "No gauge.");
        int filled = frame;
        Require(filled - grounded == 110 && boss.HealthHUD.Visible && boss.Health == 32 &&
            sounds.Count(x => x == 12) == 32, "Wrong fill.");
        Until(() => !player.InputLocked, 30, "No release.");
        Require(frame - filled == 30 && engine.BossBattle, "Incorrect delay.");
        int minimum = fortress ? 3840 : 6656;
        Require(engine.CameraConstraintsBox.Left == minimum && engine.CameraConstraintsBox.Right == minimum + 768,
            "Wrong horizontal bounds.");
        if (Consts.ENABLE_OST) Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x2E, 0x1E }), "Wrong music.");
        player.GodMode = true;
        Tick();
        int battle = frame;
        Require(boss.Control.Phase == Phase.Wind, "Missing wind.");
        var start = player.Origin;
        for (int i = 0; i < 6; i++) Tick();
        Require(player.Origin.X < start.X && engine.Entities.OfType<EagleWind>().Any(p => p.Alive), "Missing wind effect.");
        Until(() => boss.Control.Phase == Phase.WindRest && boss.Control.Timer == 1, 410, "No rest.");
        // Wind can push a stationary X off the deck. Exercise the children with their source on screen.
        player.Origin = (entry + 80, deck - 17);
        player.Velocity = Vector.NULL_VECTOR;
        camera.SetOrigin((entry + 96, top + 112), false);
        int rest = frame;
        using var first = Save();
        engine.RNG.UpdateSeed(1);
        Until(() => Shots(EagleShot.Kind.Egg) == 1, 180, "No egg.");
        Until(() => Shots(EagleShot.Kind.Hatchling) > 0, 60, "No hatch.");
        Require(Shots(EagleShot.Kind.Hatchling) == 4, "Wrong brood size.");
        int hatch = frame;
        using var brood = Save();
        for (int i = 0; i < 18; i++) Tick();
        var end = Snapshot();
        Require(end.Length > 0, "No surviving hatchlings.");
        Restore(brood, hatch);
        for (int i = 0; i < 18; i++) Tick();
        Require(Snapshot() == end, "Child replay diverged.");
        Restore(first, rest);
        engine.RNG.UpdateSeed(11);
        Until(() => Shots(EagleShot.Kind.Tornado) > 0, 23, "Missing tornado.");
        var tornado = engine.Entities.OfType<EagleShot>().Single(s => s.Alive);
        var launch = tornado.Origin;
        Until(() => tornado.Age == 56, 57, "Tornado expired.");
        Require(tornado.Origin == launch && tornado.Pose == 28 && sounds.Contains(0x5A), "Premature movement.");
        Tick();
        Require(tornado.Origin.X == launch.X - 4, "No tornado movement.");
        Restore(first, rest);
        engine.RNG.UpdateSeed(17);
        Until(() => boss.Control.Phase == Phase.Dive, 150, "Missing dive.");
        Require(boss.CurrentAnimation.CurrentFrame == 32 && sounds.Contains(0x0E), "Wrong dive.");
        Restore(first, rest);
        var probe = new Probe { NativeWeaponIndex = 8 };
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe, true);
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Health == 29 && boss.Control.HitCooldown == 59 && sounds.Contains(0x13), "Wrong damage.");
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Health == 29, "No cooldown.");
        probe.NativeWeaponIndex = 27;
        probe.Hurt(boss, 1);
        Tick();
        Require(boss.Control.Phase == Phase.Defeat && boss.Health == 0, "Missing lethal reaction.");
        if (engine.PlayerPhysics is StrictMegaManXPhysicsProfile)
            X1DefeatBodySmoke.Verify(engine, boss, Tick);
        Until(() => !boss.Alive, 700, "No retirement.");
        Require(defeats == 1, "Wrong defeat count.");
        if (fortress)
        {
            Require(!engine.BossBattle && !player.InputLocked && engine.CurrentCheckpoint?.Point == 2, "Rematch cleanup.");
            if (Consts.ENABLE_OST) Require(music.Last() == 0x1B, "No music return.");
        }
        Console.WriteLine(JsonSerializer.Serialize(new { eagle = true, fortress, admission, grounded, filled, battle, hatch, frame }));
        return 0;

        int Shots(EagleShot.Kind kind) => engine.Entities.OfType<EagleShot>().Count(s => s.Alive && s.TypeOfShot == kind);
        string Snapshot() => string.Join(";", engine.Entities.OfType<EagleShot>().Where(s => s.Alive)
            .Select(s => $"{s.Index}/{s.Origin}/{s.Velocity}/{s.Pose}/{s.Age}"));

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
            boss = engine.Entities.OfType<Eagle>().SingleOrDefault(b => b.Alive);
            if (boss == null) room = engine.Entities.OfType<EagleRoom>().Single();
        }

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
            if (!ok) throw new InvalidOperationException($"{message} Frame={frame}, X={player.Origin}, camera={camera.LeftTop}, " +
                $"locked={player.InputLocked}, room={room.Control?.Phase}, Eagle={boss?.Control?.Phase}@{boss?.Origin}, timer={boss?.Control?.Timer}, HP={boss?.Health}.");
        }
    }

    private sealed class Probe : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex { get; set; }
    }
}
