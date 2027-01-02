using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Entities.Enemies.Bosses.RangdaBangda;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class PenguinRematchSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, Action? advance = null)
    {
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 10 || engine.CurrentCheckpoint?.Point != 0)
            throw new InvalidOperationException("Use X1/10 checkpoint 0.");
        const int left = 1536, top = 1280;
        var player = engine.Player;
        var camera = engine.Camera;
        var penguin = engine.Entities.OfType<ChillPenguin>().Single();
        var door = engine.Entities.OfType<BossDoor>().Single(d => d.Origin.X == left - 8);
        int frame = 0;
        var music = new List<byte>();
        engine.NativeMusicRequested += (game, command) => { if (game == OriginalGame.X1) music.Add(command); };
        Require(engine.Boss is RangdaBangda { Alive: false }, "Missing final occupant.");
        player.Origin = (left - 36, top + 111);
        player.Velocity = Vector.NULL_VECTOR;
        // Enter the door's event column from the left. Starting at
        // the final scroll limit skips the native selector $07.
        engine.SetCameraConstraints(door.Origin, Array.Empty<Vector>(),
            new CameraConstraintRequest(left - 384, left, top, top + 224, CameraConstraintEdges.All));
        camera.FocusOn = player;
        camera.SetOrigin((left - 216, top + 128), false);
        for (int i = 0; i < 8; i++) Tick();
        input(Keys.RIGHT);
        try { Until(() => door.State == BossDoorState.OPENING, 180, "X did not reach the door."); }
        finally { input(Keys.NONE); }
        Until(() => door.State == BossDoorState.OPEN, 180, "No open.");
        Until(() => door.State == BossDoorState.CLOSING, 300, "No closing.");
        Require(engine.Boss is RangdaBangda { Alive: false } && !engine.BossBattle, "Early handoff.");
        Until(() => engine.BossBattle, 180, "No handoff.");
        CheckSlots();
        int admission = frame;
        Require(engine.Boss == penguin && engine.BossIntroducing && player.InputLocked &&
            !penguin.Visible && camera.LeftTop == new Vector(left, top), "Wrong room occupant.");
        Until(() => penguin.Visible, 62, "No entrance.");
        int entrance = frame;
        Require(entrance - admission == 60 && penguin.Origin == new Vector(1744, 1288), "Wrong entry position.");
        Until(() => penguin.HealthFilling, 120, "No fill.");
        Require(engine.CurrentCheckpoint?.Point == 0 && engine.CameraConstraintsBox.Right == left + 256, "Early gate.");
        int fill = frame;
        Until(() => !engine.BossIntroducing, 66, "No battle.");
        int battle = frame;
        Require(battle - fill == 64 && penguin.Health == 32 && !player.InputLocked && engine.BossBattle, "Incorrect release.");
        if (Consts.ENABLE_OST) Require(music.TakeLast(2).SequenceEqual(new byte[] { 0x2E, 0x1E }), "Wrong boss music.");

        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, true)) engine.Serialize(writer);
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, true)) engine.Deserialize(reader);
        player = engine.Player;
        camera = engine.Camera;
        penguin = engine.Entities.OfType<ChillPenguin>().Single();
        Require(engine.Boss == penguin && engine.BossBattle, "Lost rematch on restore.");
        CheckSlots();
        Until(() => penguin.State is not (ChillPenguinState.IDLE or ChillPenguinState.INTRODUCING), 160, "No first action.");
        int defeats = 0;
        penguin.BossDefeatedEvent += (_, _) => defeats++;
        penguin.Die();
        Until(() => !penguin.Alive, 700, "No retirement.");
        Require(defeats == 1 && !engine.BossBattle && !player.InputLocked && !player.Invincible &&
            engine.Boss is RangdaBangda { Alive: false }, "Lost final occupant.");
        if (Consts.ENABLE_OST) Require(music.Last() == 0x1B, "No stage music return.");
        int retired = frame;
        var gate = engine.Entities.OfType<ClearGate>().Single(g => g.Alive);
        var open = engine.ResolveLevelMap("ForegroundTilemap", 2);
        for (int row = 0; row < 3; row++)
        {
            var cell = gate.Origin + new Vector(0, row * 16);
            Require(engine.World.ForegroundLayout.GetMapFrom(cell) != open, "Premature gate change.");
            Until(() => engine.World.ForegroundLayout.GetMapFrom(cell) == open, row == 0 ? 62 : 10, "Missing gate change.");
            Require(frame - retired - row * 10 is 59 or 60, "Incorrect gate timing.");
        }
        Require(engine.CurrentCheckpoint?.Point == 1, "No checkpoint.");
        Require(engine.CameraConstraintsBox.Right == left + 256, "Early camera unlock.");
        Tick();
        Require(engine.CameraConstraintsBox.Right == 3584, "No gate.");
        Console.WriteLine(JsonSerializer.Serialize(new { penguinRematch = true, admission, entrance, fill, battle, cleared = frame }));
        return 0;

        void CheckSlots()
        {
            var palette = engine.Entities.OfType<PaletteAnimation>().Single(p => p.Alive);
            if (!engine.UseOriginalObjectSlots) return;
            var effects = engine.Entities.OfType<SnesObjectPoolController>().Single(p => p.StartAddress == 0x1928).Pool;
            var enemies = engine.Entities.OfType<SnesObjectPoolController>().Single(p => p.StartAddress == 0x0E68).Pool;
            Require(effects.TryGetOwnedSlot(palette.Index, out _) && enemies.FreeCount == 14 &&
                enemies.TryGetOwnedSlot(penguin.Index, out _), "Wrong event pools.");
        }

        void Until(Func<bool> condition, int budget, string message)
        {
            while (!condition() && budget-- > 0) Tick();
            Require(condition(), message);
        }

        void Tick()
        {
            if (advance == null) BaseEngine.RunSingleFrame();
            else advance();
            frame++;
            Require(ReferenceEquals(player, engine.Player) && player.Alive && !player.Dying, "Died or restarted.");
        }

        void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException($"{message} Frame {frame}, X={player.Origin}, camera={camera.LeftTop}, " +
                $"boss={engine.Boss?.GetType().Name}, active={penguin.Alive}, penguin={penguin.Origin}, gate={engine.CameraConstraintsBox}, right={engine.CameraConstraintsBox.Right}, point={engine.CurrentCheckpoint?.Point}.");
        }
    }
}
