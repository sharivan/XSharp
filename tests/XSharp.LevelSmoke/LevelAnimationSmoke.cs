using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;

internal static class LevelAnimationSmoke
{
    internal static int RunCheckpointBackground(BaseEngine engine)
    {
        for (int i = 0; i < 10; i++) BaseEngine.RunSingleFrame();
        var follow = engine.Entities.OfType<BackgroundFollow>().Single();
        var point = engine.CurrentCheckpoint;
        var expected = point.Scroll switch
        {
            0 => BackgroundFollowMode.Half,
            12 => BackgroundFollowMode.HalfX,
            14 => BackgroundFollowMode.Full,
            16 => BackgroundFollowMode.Hold,
            _ => throw new InvalidDataException($"Unexpected scroll program {point.Scroll}.")
        };
        Require(follow.Alive && follow.Mode == expected && follow.Offset == point.ForceBackground,
            $"Unexpected follow mode {follow.Mode} or offset {follow.Offset} for checkpoint {point.Point}.");
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        var start = point.CameraPos;
        for (int step = 0; step <= 12; step++)
        {
            Vector pos = start + new Vector(step, step);
            engine.Camera.SetOrigin(pos + new Vector(128, 128), false);
            BaseEngine.RunSingleFrame();
            Vector target = expected == BackgroundFollowMode.Hold ? point.BackgroundPos :
                point.ForceBackground + new Vector(expected == BackgroundFollowMode.Full ? pos.X.Floor() : pos.X.Floor() >> 1,
                    expected == BackgroundFollowMode.Half ? pos.Y.Floor() >> 1 : pos.Y.Floor());
            Require(follow.BackgroundCameraPosition == target,
                $"At {engine.Camera.LeftTop} expected {target}, got {follow.BackgroundCameraPosition}.");
        }
        Console.WriteLine($"PASS: checkpoint {point.Point} tracks {expected} with {follow.Offset}");
        return 0;
    }

    internal static int RunForegroundBlend(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var blend = engine.Entities.OfType<ForegroundBlend>().Single();
        Require(blend.Alive && !blend.Active, "Unexpected initial foreground blend.");
        engine.Player.GodMode = engine.Player.NoClip = true;
        engine.Player.Velocity = default;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        void Step(int x)
        {
            engine.Camera.SetOrigin((x, 384), false);
            engine.Player.Origin = (x, 384);
            BaseEngine.RunSingleFrame();
            Require(blend.Active == (x >= 5184 && x < 6976),
                $"Wrong foreground blend at {x}, player {engine.Player.Origin}, camera {engine.Camera.LeftTop}.");
        }
        for (int x = 4800; x <= 7296; x += 8) Step(x);
        for (int x = 7296; x >= 4800; x -= 8) Step(x);
        Console.WriteLine("PASS: X1 stage 02 foreground transitions in both directions");
        return 0;
    }

    internal static int RunSceneTransfer(BaseEngine engine)
    {
        var line = engine.Entities.OfType<XSharp.Engine.Entities.Triggers.SceneTransferTrigger>().Single();
        for (int i = 0; i < 300; i++) BaseEngine.RunSingleFrame();
        var player = engine.Player;
        player.GodMode = player.NoClip = true;
        player.Velocity = default;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        engine.CameraConstraintsBox = new Box(7936, 1280, 256, 6880);
        for (int top = 1280; top <= 1600; top += 4)
        {
            engine.Camera.SetOrigin((8064, top + 128), false);
            player.Origin = (8064, top + 110);
            BaseEngine.RunSingleFrame();
        }
        Require(line.Alive, $"Missing shaft crossing at {line.Origin}, camera {engine.Camera.LeftTop}.");
        player.Origin = (8064, 1712);
        BaseEngine.RunSingleFrame();
        Require(engine.Camera.LeftTop == new Vector(256, 2048) && player.Origin == new Vector(384, 2160),
            $"Unexpected shaft transfer to {player.Origin}, camera {engine.Camera.LeftTop}.");
        Require(engine.CurrentCheckpoint.Point == 1 && line.KilledOnOffscreen,
            $"Unexpected checkpoint {engine.CurrentCheckpoint.Point} or stale crossing.");
        Console.WriteLine("PASS: scene transfer from X1 stage 03 checkpoint 1");
        return 0;
    }

    internal static int RunBackgroundCrossing(BaseEngine engine, bool skip, Action<XSharp.Engine.Keys> input)
    {
        Require(engine.CurrentStage == 0 && engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X3,
            "Expected X3 intro from checkpoint 0.");
        var intro = engine.Entities.OfType<CameraIntro>().Single();
        int startup = 0, steps = 0;
        while (!intro.Playing && startup++ < 300)
            BaseEngine.RunSingleFrame();
        Require(intro.Playing && engine.Camera.LeftTop == new Vector(258, 256), "Missing first pre-READY camera step.");
        steps = 1;
        while (intro.Playing && steps < 1153)
        {
            Require(!engine.Player.Alive && engine.CurrentCheckpoint.Point == 0, "Premature player spawn or checkpoint change.");
            if (skip && steps == 10) input(XSharp.Engine.Keys.START);
            BaseEngine.RunSingleFrame();
            input(XSharp.Engine.Keys.NONE);
            steps++;
            if (intro.Playing)
                Require(engine.Camera.LeftTop == new Vector(256 + 2 * steps, 256),
                    $"Unexpected camera at step {steps}: {engine.Camera.LeftTop}.");
        }
        Require(steps == (skip ? 11 : 1152) && engine.CurrentCheckpoint.Point == 1 &&
            engine.Camera.LeftTop == new Vector(2560, 1024), $"Intro handoff at {steps}, camera {engine.Camera.LeftTop}.");
        for (int i = 0; i < 250; i++) BaseEngine.RunSingleFrame();
        Require(engine.Player.Alive && engine.Player.Landed && engine.Player.CollisionBox.Bottom == 1215,
            $"Landing failed at {engine.Player.Origin}, foot {engine.Player.CollisionBox.Bottom}, HP {engine.Player.Health}.");
        BackgroundFollow Driver() => engine.Entities.OfType<BackgroundFollow>().Single();
        var line = engine.Entities.OfType<XSharp.Engine.Entities.Triggers.BackgroundScrollTrigger>()
            .Single(t => t.Origin == new Vector(3392, 1376));
        Require(Driver().Mode == BackgroundFollowMode.HalfX && Driver().Offset == new Vector(-512, 0),
            $"Wrong initial follow state {Driver().Mode} {Driver().Offset}.");
        engine.Player.GodMode = engine.Player.NoClip = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        engine.Player.Velocity = default;
        // Enter the event column with the camera's leading edge before centering it.
        engine.Camera.SetOrigin((3264, 1376), false);
        void Move(int y)
        {
            engine.Player.Origin = (3392, y);
            BaseEngine.RunSingleFrame();
        }
        for (int i = 0; i < 6; i++) Move(1375);
        Require(line.Alive, $"Missing crossing at {line.Origin}, camera {engine.Camera.LeftTop}, player {engine.Player.Origin}.");
        engine.Camera.SetOrigin((3392, 1376), false);
        Move(1376);
        Require(Driver().Offset == new Vector(-256, -768) && Driver().Mode == BackgroundFollowMode.HalfX,
            $"Wrong forward offset {Driver().Offset} at {engine.Player.Origin}.");
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        Vector[] Return()
        {
            var positions = new Vector[32];
            for (int i = 0; i < positions.Length; i++)
            {
                Move(1375);
                Require(Driver().Offset == new Vector(-512, 0), "Reverse crossing was lost.");
                positions[i] = Driver().BackgroundCameraPosition;
            }
            return positions;
        }
        var expected = Return();
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        Require(expected.SequenceEqual(Return()), "Background diverged after restoring a crossing.");
        Console.WriteLine(JsonSerializer.Serialize(new { backgroundCrossing = true, steps, skip, snapshotFrames = expected.Length, muted = true }));
        return 0;
    }

    internal static int Run(BaseEngine engine)
    {
        Require(engine.CurrentStage == 8 && engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X2, "Expected the regenerated Gator map.");
        var scroll = engine.Entities.OfType<BackgroundScroll>().Single();
        var shake = engine.Entities.OfType<ScreenShake>().Single();
        foreach (var enemy in engine.Entities.OfType<Enemy>().ToArray()) { enemy.SpawnOnNear = enemy.Respawnable = false; enemy.Kill(); }
        engine.Player.GodMode = engine.Player.NoClip = true;
        engine.Player.Origin = new(128, 650); engine.Player.Velocity = Vector.NULL_VECTOR;
        engine.Camera.FocusOn = null!; engine.NoCameraConstraints = true;
        engine.Camera.SetOrigin(new(128, 624), false);
        var animation = engine.Entities.OfType<PaletteAnimation>().First(a => a.Program.EndsWith("22.json"));
        if (!animation.Alive && !animation.Spawning) animation.Spawn();
        for (int i = 0; i < 4; i++) Tick();
        var colors = new HashSet<string>(); int pulses = 0;
        for (int i = 0; i < 160; i++)
        {
            var before = scroll.BackgroundCameraPosition; var camera = engine.Camera.Origin;
            Tick();
            Require(scroll.BackgroundCameraPosition.X == (before.X + 1) % 8192, "Background lost its own horizontal clock.");
            Require(engine.Camera.Origin == camera, "Presentation shake moved the tracking camera.");
            Require(scroll.BackgroundCameraPosition.Y == engine.Camera.Top.Floor() / 2,
                $"Wrong vertical background parallax: scroll={scroll.BackgroundCameraPosition}, cameraTop={engine.Camera.Top}, scale={scroll.CameraScale}, speed={scroll.Speed}, initial={scroll.InitialScroll}.");
            Require(shake.CameraShakeOffset.X is var x && (x == 0 || x == 2) && shake.CameraShakeOffset.Y == 0, "Wrong native shake offset.");
            if (shake.CameraShakeOffset.X == 2) pulses++;
            colors.Add(Palette());
        }
        Require(pulses > 0 && colors.Count > 1, "Native shake or palette animation never ran.");
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        var first = Observe(80); snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        Require(first.SequenceEqual(Observe(80)), "Scroll/palette/shake/RNG failed full snapshot continuation.");
        Console.WriteLine(JsonSerializer.Serialize(new { levelAnimation = true, palette = true, backgroundScroll = true,
            foregroundOnlyShake = !shake.AffectBackground, snapshotFrames = 80, noRom = engine.ROMPath == null, muted = true }));
        return 0;

        void Tick() => BaseEngine.RunSingleFrame();
        string Palette() => string.Join(',', Enumerable.Range(48, 16).Select(i => engine.ForegroundPalette.GetColor(i).ToBgra()));
        string[] Observe(int count)
        {
            var result = new string[count];
            for (int i = 0; i < count; i++)
            {
                Tick(); var currentScroll = engine.Entities.OfType<BackgroundScroll>().Single();
                var currentShake = engine.Entities.OfType<ScreenShake>().Single();
                var currentAnimation = engine.Entities.OfType<PaletteAnimation>().First(a => a.Alive && !a.MarkedToRemove && a.Program.EndsWith("22.json"));
                result[i] = $"{currentScroll.BackgroundCameraPosition}:{currentShake.CameraShakeOffset}:{currentAnimation.AnimationFrame}:{currentAnimation.Remaining}:{engine.RNG.Value}:{Palette()}";
            }
            return result;
        }
    }
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
}
