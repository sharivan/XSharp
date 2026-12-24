using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Enemies.X1;
using XSharp.Graphics.X1;
using XSharp.NPCs.X1;
using Keys = XSharp.Engine.Keys;

internal static class IntroRescueSmoke
{
    // The upper BG2 hull must cover the foreground sky gradient. Empty
    // cells below it reveal the sky color, including at the right edge.
    private static void VerifyCarrierFrame(DX9Engine engine, string? capturePath)
    {
        using var surface = engine.Device.GetRenderTarget(0);
        using var stream = SharpDX.Direct3D9.Surface.ToStream(surface, SharpDX.Direct3D9.ImageFileFormat.Png);
        if (capturePath != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capturePath)!);
            using var output = File.Create(capturePath);
            stream.CopyTo(output);
            stream.Position = 0;
        }
        using var image = new System.Drawing.Bitmap(stream);
        int hull = 0, sky = 0, black = 0;
        for (int y = 0; y < 108; y++)
        for (int x = 0; x < 256; x++)
        {
            int rgb = image.GetPixel((2 * x + 1) * image.Width / 512, (2 * y + 1) * image.Height / 448).ToArgb() & 0xFFFFFF;
            if (y < 32 && rgb is 0x400040 or 0x584880 or 0x7860B0 or 0x282038) hull++;
            if (y >= 92 && rgb == 0x503848) sky++;
            if (y >= 92 && rgb == 0) black++;
        }
        if (hull < 500 || sky < 1024 || black > 256)
            throw new InvalidOperationException($"Carrier compositing failed: hull={hull}, sky={sky}, black={black}.");
        Console.WriteLine($"Carrier compositing: hull={hull}, sky={sky}, black={black}.");
    }

    internal static int Run(BaseEngine engine, Action<Keys> input, string? capturePath)
    {
        var player = engine.Player;
        var carrier = engine.Entities.OfType<RoadAttackerCarrier>().Single();
        var events = new List<string>();
        var poses = new List<int>();
        var playerPoses = new HashSet<(IntroPlayerControl.Phase Mode, int Image)>();
        var deliveries = new Dictionary<RoadAttackerClamp, HashSet<int>>(ReferenceEqualityComparer.Instance);
        var panels = new HashSet<Dialogue>(ReferenceEqualityComparer.Instance);
        int frame = 0;
        void Record(string name)
        {
            events.Add(name);
            Console.WriteLine($"{frame} {name}");
        }
        carrier.BossArrival += _ => Record("arrival");
        carrier.PassengerLanded += _ => Record("landed");
        carrier.EncounterReady += _ => Record("fight");
        carrier.ReadyToBoard += _ => Record("boarding");
        carrier.Departed += _ => Record("departed");
        int? exitLeft = null;
        carrier.EncounterEnded += _ =>
        {
            exitLeft = engine.Camera.Left.Floor();
            Record("ended");
        };
        engine.LevelLoading += _ => Record("reload");

        // Start before the carrier trigger. Survive contact with the cars,
        // then present a low-HP target to the actual stun shot.
        engine.PlayerGodMode = true;
        // This shortcut skips the background and palette triggers at 4800 and 6144.
        engine.BackgroundTile = 1;
        engine.Palette = 3;
        player.Origin = (6624, 430);
        engine.Camera.SetOrigin(player.Origin);
        bool verifiedHull = false;
        Zero? support = null;
        bool approaching = true, battle = false, captured = false, teleported = false;
        // The slow path taps Jump once per 30 updates. Allow for all
        // eight pages, including glyph delays, confirmation and scrolling.
        var music = new List<byte>();
        engine.NativeMusicRequested += (game, command) =>
        {
            if (game == XSharp.Engine.Content.OriginalGame.X1)
                music.Add(command);
        };
        var farewellPages = new HashSet<int>();
        for (; frame < 8000; frame++)
        {
            if (!battle && events.Contains("arrival"))
            {
                battle = true;
                engine.PlayerGodMode = false;
                player.Health = 2;
            }
            if (engine.Player != player || !player.Alive || player.Dying)
                throw new InvalidOperationException($"Unexpected player loss at {frame}.");
            captured |= player.IsCaptured;
            if (carrier.GetRescueControl(player) is { Image: >= 0 } control)
            {
                var pose = carrier.GetPlayerPose(player);
                var palette = carrier.GetPlayerPaletteName(player);
                const string sheet = "X1IntroPlayer";
                // The unarmored recoil cells follow the five conversation poses.
                // Image 53 also needs the separate body overlay in cell 8.
                PlayerPoseOverlay? expected = control.Assembly == 0x66
                    ? new PlayerPoseOverlay(sheet, control.Image)
                    : player.SpriteSheetName == "X" && engine.PlayerArmorParts == ArmorParts.None
                        ? control.Image switch
                        {
                            51 => new PlayerPoseOverlay(sheet, 5),
                            52 => new PlayerPoseOverlay(sheet, 6),
                            53 => new PlayerPoseOverlay(sheet, 7, Body: 8),
                            _ => null
                        }
                        : null;
                var expectedPalette = control.Assembly != 0x66 && (control.Flags & 0x40) != 0 ? "flashingPalette" : sheet;
                if (expected.HasValue ? pose != expected || palette != expectedPalette : pose is not { UseEquipment: true })
                    throw new InvalidOperationException($"Wrong player pose for {control.Mode}/{control.Image} at {frame}: {pose}, palette={palette}.");
                playerPoses.Add((control.Mode, control.Image));
            }
            teleported |= player.Teleporting;
            var panel = engine.Entities.OfType<Dialogue>().SingleOrDefault(d => d.Active);
            if (panel != null && !player.IsCaptured)
                farewellPages.Add(panel.PageIndex);
            if (panel is { Visible: true, SelectedLanguage: "en-US" } &&
                typeof(Dialogue).GetField("nativeCanvas", System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance)!.GetValue(panel) is null)
                throw new InvalidOperationException($"Missing X1 glyph layer at {frame}.");
            if (panel != null && panels.Add(panel))
                Record(player.IsCaptured ? "warning" : "farewell");
            foreach (var clamp in engine.Entities.OfType<RoadAttackerClamp>().Where(c => c.Alive && !c.MarkedToRemove))
            {
                if (!deliveries.TryGetValue(clamp, out var seen))
                    deliveries[clamp] = seen = [];
                if (!clamp.Visible || clamp.CurrentAnimation.CurrentFrame != clamp.Image
                    || engine.GetSprites(clamp.Layer)[clamp.Priority] != clamp)
                    throw new InvalidOperationException($"Incorrect carrier clamp sprite at {frame}.");
                seen.Add(clamp.Image);
                if (!verifiedHull && clamp.Image == 4)
                {
                    VerifyCarrierFrame((DX9Engine)engine, capturePath);
                    verifiedHull = true;
                }
            }
            var ally = engine.Entities.OfType<Zero>().SingleOrDefault(n => n.Alive);
            if (ally != null)
            {
                support ??= ally;
                if (!ReferenceEquals(support, ally))
                    throw new InvalidOperationException($"Zero was replaced during the rescue at {frame}.");
                int pose = ally.CurrentAnimation.Name == "Intro" ? ally.CurrentAnimation.CurrentFrame : -1;
                var orb = ally.GetAnimation(2);
                if (pose >= 0 && (orb.Visible != (pose is >= 8 and <= 10) || orb.Visible && orb.CurrentFrame != pose - 8))
                    throw new InvalidOperationException($"Unexpected charge image for Zero pose {pose} at {frame}.");
                if (poses.Count == 0 || poses[^1] != pose)
                    poses.Add(pose);
            }

            approaching &= player.Origin.X < 7248;
            Keys keys = Keys.NONE;
            if (panel != null)
                keys = frame % 30 == 0 ? Keys.JUMP : Keys.NONE;
            else if (!battle && approaching)
                keys = Keys.RIGHT;
            else if (!battle && engine.Entities.OfType<RoadAttacker>().FirstOrDefault(c => c.Alive) is { } car)
            {
                bool left = car.Origin.X < player.Origin.X;
                if (player.Direction != (left ? Direction.LEFT : Direction.RIGHT))
                    keys = left ? Keys.LEFT : Keys.RIGHT;
                if (frame % 6 == 0)
                    keys |= Keys.SHOT;
            }
            input(keys);
            int previous = music.Count;
            BaseEngine.RunSingleFrame();
            if (music.Count != previous &&
                engine.GetSoundChannelByIndex(3).Stream.Source?.Names.Contains($"Native/X1/Music/{music[^1]:X2}") != true)
                throw new InvalidOperationException($"Music {music[^1]:X2} missing from the OST channel at {frame}.");
            if (events.Contains("reload"))
                break;
            if (exitLeft.HasValue && engine.Camera.Left.Floor() != exitLeft)
                throw new InvalidOperationException($"Camera moved during the Intro exit at {frame}.");
        }

        foreach (var mode in Enum.GetValues<IntroPlayerControl.Phase>())
        {
            int[] images = mode switch
            {
                IntroPlayerControl.Phase.Stun => [51, 52, 53, 0],
                IntroPlayerControl.Phase.Grip => [4],
                _ => [0, 2, 3]
            };
            if (!images.All(i => playerPoses.Contains((mode, i))))
                throw new InvalidOperationException($"Missing {mode} poses: {string.Join(", ", playerPoses)}");
        }
        Console.WriteLine($"Intro music: {string.Join(", ", music.Select(c => c.ToString("X2")))}");
        if (!music.SequenceEqual(new byte[] { 0x23, 0x24, 0x25, 0x26 }))
            throw new InvalidOperationException("Incorrect Intro music sequence.");
        Console.WriteLine($"Zero poses: {string.Join(", ", poses.Distinct())}");
        // Two retirements unlock the encounter. A missed car may prompt another delivery.
        Console.WriteLine($"Carrier clamp poses per delivery: {string.Join(", ", deliveries.Values.Select(s => s.Count))}");
        if (!verifiedHull || deliveries.Count < 2 || deliveries.Values.Any(images => !images.SetEquals(Enumerable.Range(0, 10))))
            throw new InvalidOperationException($"Incomplete clamp deliveries: {string.Join(", ", deliveries.Values.Select(s => s.Count))} poses.");
        int[] departure = [12, 13, 14, 15, 16, 17];
        if (!events.SequenceEqual(new[] { "arrival", "landed", "fight", "warning", "boarding", "departed", "farewell", "ended", "reload" })
            || !captured || !teleported || !poses.TakeLast(6).SequenceEqual(departure)
            || !new[] { 0, 1, 2, 3, 4, 6, 7, 8, 9, 10, 11, 18 }.All(poses.Contains)
            || !farewellPages.SetEquals(Enumerable.Range(0, 8)))
            throw new InvalidOperationException($"Encounter diverged at {frame}: {string.Join(", ", events)}, captured={captured}, teleported={teleported}, pages={farewellPages.Count}.");

        input(Keys.NONE);
        for (int i = 0; i < 420; i++)
            BaseEngine.RunSingleFrame();
        if (engine.Player is not { Alive: true, InputLocked: false, IsCaptured: false, Teleporting: false } ||
            engine.Entities.OfType<Zero>().Any() || engine.Entities.OfType<Dialogue>().Any(d => d.Active))
            throw new InvalidOperationException("Intro encounter state leaked into the reloaded level.");
        var start = engine.Player.Origin;
        input(Keys.RIGHT);
        for (int i = 0; i < 20; i++)
            BaseEngine.RunSingleFrame();
        input(Keys.NONE);
        if (engine.Camera.Left.Floor() == exitLeft)
            throw new InvalidOperationException("The exit camera lock survived the Intro reload.");
        if (engine.Player.Origin.X <= start.X)
            throw new InvalidOperationException("X did not respond to movement after the Intro reload.");
        Console.WriteLine("PASS X1 Intro deliveries, capture, Zero rescue, departure, player exit and reload.");
        return 0;
    }
}
