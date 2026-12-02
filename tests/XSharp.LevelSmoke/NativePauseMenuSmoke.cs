using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Menus;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Graphics.Snes;

internal static class NativePauseMenuSmoke
{
    public static int RunMusic(BaseEngine engine, Action<XSharp.Engine.Keys> input)
    {
        var music = engine.GetSoundChannelByIndex(3);
        engine.Player.Invincible = true;
        music.Volume = 0.73f;
        float[] effects = Enumerable.Range(0, 8).Select(i => engine.GetSoundChannelByIndex(i).Volume).ToArray();
        void Tick(XSharp.Engine.Keys keys)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        long frame = engine.FrameCounter;
        var rng = engine.RNG.Value;
        Require(music.Playing, "The demo stage music was not playing before pause.");
        Tick(XSharp.Engine.Keys.START);
        for (int i = 0; i < 100; i++)
        {
            Tick(XSharp.Engine.Keys.NONE);
            Require(engine.Paused && engine.FrameCounter == frame && engine.RNG.Value == rng, "Music fade advanced the paused stage.");
            if (i == 25)
            {
                float gain = music.TransitionGain;
                Require(gain > 102 / 254f && gain < 1, "The opening music fade was absent.");
                using var saved = new MemoryStream();
                using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
                    engine.Serialize(writer);
                Tick(XSharp.Engine.Keys.NONE);
                saved.Position = 0;
                using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
                    engine.Deserialize(reader);
                music = engine.GetSoundChannelByIndex(3);
                Require(music.TransitionGain == gain, "Save/load lost its in-progress music gain.");
            }
            for (int channel = 0; channel < 8; channel++)
                if (channel != 3)
                    Require(engine.GetSoundChannelByIndex(channel).TransitionGain == 1 && engine.GetSoundChannelByIndex(channel).Volume == effects[channel], "Pause attenuated an effect channel.");
        }
        Require(music.Playing && music.Volume == 0.73f && music.TransitionGain == 102 / 254f, "Paused music did not keep playing at the native reduced gain.");
        Tick(XSharp.Engine.Keys.START);
        var actualEnvelope = (NativePauseMusicEnvelope)typeof(BaseEngine).GetField("nativePauseMusic", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var expectedEnvelope = new NativePauseMusicEnvelope();
        expectedEnvelope.Restore(actualEnvelope.Snapshot);
        int closingUpdates = 0;
        for (int i = 0; engine.Paused && i < 128; i++)
        {
            expectedEnvelope.Advance();
            Tick(XSharp.Engine.Keys.NONE);
            closingUpdates++;
            Require(music.TransitionGain == expectedEnvelope.Gain, "The closing scene advanced its audio clock incorrectly.");
        }
        //X3's longer visual restore can outlast the independent audio ramp.
        Require(!engine.Paused && music.TransitionGain > 102 / 254f && music.TransitionGain <= 1, "Music did not restore during the visual return.");
        float gainAtVisualReturn = music.TransitionGain;
        for (int i = 0; i < 90; i++)
        {
            expectedEnvelope.Advance();
            Tick(XSharp.Engine.Keys.NONE);
            Require(music.TransitionGain == expectedEnvelope.Gain, "Gameplay advanced its audio clock incorrectly.");
        }
        Require(music.Playing && music.Volume == 0.73f && music.TransitionGain == 1, "Music did not restore the configured volume.");
        Require(music is NAudioSoundChannel { Muted: true, OutputVolume: 0 }, "The music test became audible.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            nativePauseMusic = true,
            game = engine.PauseMenu.SourceGame.ToString(),
            closingUpdates,
            gainAtVisualReturn,
            heldGain = 102 / 254f,
            finalGain = music.TransitionGain,
            progressiveAttenuation = true,
            independentAudioClock = true,
            musicOnlyMixing = true,
            pausedSaveLoad = true,
            frozenSimulation = true,
            preservedUserVolume = true,
            muted = true
        }));
        return 0;
    }
    public static int RunDemoDefault(BaseEngine engine, Action<XSharp.Engine.Keys> input, Action<Action?> beforePresent)
    {
        Require(engine.PauseMenu.SourceGame == OriginalGame.X1 && engine.GameManager is DemoGameManager && engine.LevelAssetsPrecached,
            "The Penguin demo did not prepare its default X1 menu.");
        RunResponsive(engine, input, null, beforePresent);
        void Tick(XSharp.Engine.Keys keys)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        long frame = engine.FrameCounter;
        var rng = engine.RNG.Value;
        var position = engine.Player.Origin;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        Tick(XSharp.Engine.Keys.NONE);
        Tick(XSharp.Engine.Keys.RIGHT);
        Tick(XSharp.Engine.Keys.NONE);
        Tick(XSharp.Engine.Keys.START);
        Require(engine.NativePausePhase == NativePauseMenuPhase.Active && engine.RNG.Value == rng && requests.Any(r => r.Game == OriginalGame.X1 && r.Command == 0x74),
            "The transient demo escaped or missed its native denial cue.");
        Tick(XSharp.Engine.Keys.NONE);
        Tick(XSharp.Engine.Keys.LEFT);
        Tick(XSharp.Engine.Keys.NONE);
        Tick(XSharp.Engine.Keys.START);
        for (int tick = 0; engine.Paused && tick < 128; tick++)
            Tick(XSharp.Engine.Keys.NONE);
        Require(!engine.Paused && engine.FrameCounter == frame + 1 && engine.Player.Origin == position,
            "The demo failed its native menu return or advanced paused gameplay.");
        Require(requests.Any(r => r.Game == OriginalGame.X1 && r.Command == 0x2C), "The demo did not request its native navigation cue.");
        engine.NativeSoundRequested -= requests.Add;
        Console.WriteLine("Penguin demo: default X1 menu, small built-in asset package, unchanged gameplay profiles, transient-session Escape denial, native cues, responsive GPU readback, saved layout and native resume passed (muted).");
        return 0;
    }
    public static int RunSceneBrightness(BaseEngine engine, Action<XSharp.Engine.Keys> input, Action<Action?> beforePresent)
    {
        var dx = (DX9Engine) engine;
        var hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        engine.Player.Invincible = true;
        void Tick(XSharp.Engine.Keys keys)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        NativePauseMenuClock Clock() => (NativePauseMenuClock) typeof(BaseEngine).GetField("nativePauseClock", hidden)!.GetValue(engine)!;
        string screen = Path.GetTempFileName(), raw = Path.GetTempFileName();
        int pixels = 0;
        try
        {
            foreach (int target in new[] { 0, 7, 15 })
            {
                engine.SceneBrightness = target;
                Tick(XSharp.Engine.Keys.NONE);
                Tick(XSharp.Engine.Keys.START);
                Require(engine.Paused && Clock().Timing.SceneBrightness == target, "Pause lost its scene-lighting context.");
                long frame = engine.FrameCounter;
                var rng = engine.RNG.Value;
                var position = engine.Player.Origin;
                for (int i = 0; engine.NativePausePhase != NativePauseMenuPhase.Active && i < 96; i++)
                    Tick(XSharp.Engine.Keys.NONE);
                Tick(XSharp.Engine.Keys.NONE);
                Tick(XSharp.Engine.Keys.START);
                int resume = Clock().Timing.GameplayAt;
                for (int relative = 1; relative < resume; relative++)
                {
                    Tick(XSharp.Engine.Keys.NONE);
                    Require(engine.Paused && engine.FrameCounter == frame && engine.RNG.Value == rng && engine.Player.Origin == position, "Lighting transition advanced gameplay early.");
                    if (relative == 20)
                    {
                        using var saved = new MemoryStream();
                        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
                            engine.Serialize(writer);
                        engine.SceneBrightness = 15 - target;
                        saved.Position = 0;
                        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
                            engine.Deserialize(reader);
                        Require(engine.SceneBrightness == target && Clock().Timing.SceneBrightness == target, "State restoration lost scene or menu brightness.");
                    }
                }
                Tick(XSharp.Engine.Keys.NONE);
                Require(!engine.Paused && engine.SceneBrightness == target && engine.FrameCounter == frame + 1, "Resume changed the saved scene intensity or its native return frame.");
                if (target == 15)
                    continue;
                beforePresent(() =>
                {
                    using var surface = dx.Device.GetRenderTarget(0);
                    SharpDX.Direct3D9.Surface.ToFile(surface, screen, SharpDX.Direct3D9.ImageFileFormat.Png);
                    var texture = (XSharp.Graphics.DX9Texture) typeof(BaseEngine).GetField("stageTexture", hidden)!.GetValue(engine)!;
                    using var unfaded = texture.GetSurfaceLevel(0);
                    SharpDX.Direct3D9.Surface.ToFile(unfaded, raw, SharpDX.Direct3D9.ImageFileFormat.Png);
                });
                Tick(XSharp.Engine.Keys.NONE);
                beforePresent(null);
                using var actual = new System.Drawing.Bitmap(screen);
                using var source = new System.Drawing.Bitmap(raw);
                uint[] sample = new uint[1];
                // The scene target is 1024x896, projected into 768x672 here.
                // Avoid exact source-texel boundaries, where point sampling may
                // choose either neighbor because of rasterizer interpolation.
                for (int y = 49; y < 384; y += 24)
                    for (int x = 97; x < 640; x += 24)
                    {
                        int sx = x * source.Width / actual.Width, sy = y * source.Height / actual.Height;
                        sample[0] = unchecked((uint) source.GetPixel(sx, sy).ToArgb());
                        SnesMasterBrightness.Apply(sample, target);
                        uint color = unchecked((uint) actual.GetPixel(x, y).ToArgb());
                        Require(sample[0] == color, $"Scene intensity {target} at {x},{y} / {sx},{sy}: expected {sample[0]:X8}, actual {color:X8}, source {source.GetPixel(sx, sy).ToArgb():X8}; screen {actual.Width}x{actual.Height}, source {source.Width}x{source.Height}.");
                        pixels++;
                    }
            }
            Console.WriteLine($"Native scene lighting: black/partial/full admission and resume, paused save/load, frozen simulation and {pixels} scene GPU samples passed (muted).");
            return 0;
        }
        finally { beforePresent(null); File.Delete(screen); File.Delete(raw); }
    }

    public static int RunResponsive(BaseEngine engine, Action<XSharp.Engine.Keys> input, string? capture, Action<Action?> beforePresent)
    {
        var dx = (DX9Engine) engine;
        var hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        void Tick(XSharp.Engine.Keys keys)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        Tick(XSharp.Engine.Keys.START);
        for (int i = 0; engine.NativePausePhase != NativePauseMenuPhase.Active && i < 96; i++)
            Tick(XSharp.Engine.Keys.NONE);
        Tick(XSharp.Engine.Keys.NONE);
        Tick(XSharp.Engine.Keys.NONE);
        Require(engine.Paused, "Responsive menu failed to open.");
        long frame = engine.FrameCounter;
        var rng = engine.RNG.Value;
        var position = engine.Player.Origin;
        string temporary = Path.GetTempFileName();
        long compared = 0;
        try
        {
            foreach (var size in new[] { new System.Drawing.Size(1280, 720), new System.Drawing.Size(600, 900), new System.Drawing.Size(768, 672) })
            {
                bool sliding = engine.PauseMenuPageTransitioning;
                dx.Control.ClientSize = size;
                Tick(XSharp.Engine.Keys.NONE);
                Tick(XSharp.Engine.Keys.NONE);
                if (sliding)
                    Require(engine.PauseMenuPageTransitioning, "Resize lost the in-progress host-page slide.");
                string path = capture == null ? temporary : Path.Combine(Path.GetDirectoryName(capture)!, Path.GetFileNameWithoutExtension(capture) + $"-{size.Width}x{size.Height}.png");
                // SWAPEFFECT_DISCARD makes the backbuffer undefined after Present.
                // Capture the completed scene before presentation, including after resize.
                bool captured = false;
                beforePresent(() =>
                {
                    using var surface = dx.Device.GetRenderTarget(0);
                    SharpDX.Direct3D9.Surface.ToFile(surface, path, SharpDX.Direct3D9.ImageFileFormat.Png);
                    captured = true;
                });
                Tick(XSharp.Engine.Keys.NONE);
                beforePresent(null);
                Require(captured, "No completed scene was captured before Present.");
                using var image = new System.Drawing.Bitmap(path);
                Require(image.Width == size.Width && image.Height == size.Height, "Resize retained the old backbuffer.");
                var pixels = (uint[]?) typeof(BaseEngine).GetField("nativePauseViewportPixels", hidden)!.GetValue(engine);
                int width, height;
                if (pixels == null)
                {
                    pixels = (uint[]) typeof(BaseEngine).GetField("nativePausePixels", hidden)!.GetValue(engine)!;
                    width = 256;
                    height = 224;
                }
                else
                {
                    width = (int) typeof(BaseEngine).GetField("nativePauseViewportWidth", hidden)!.GetValue(engine)!;
                    height = (int) typeof(BaseEngine).GetField("nativePauseViewportHeight", hidden)!.GetValue(engine)!;
                }
                // Sample every logical texel at its projected center. D3D9's
                // point sampler may choose either side of an exact UV boundary.
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        int px = (int) ((x + 0.5) * image.Width / width), py = (int) ((y + 0.5) * image.Height / height);
                        uint actual = unchecked((uint) image.GetPixel(px, py).ToArgb());
                        uint expected = pixels[y * width + x];
                        if (actual != expected)
                        {
                            File.WriteAllBytes(path + ".expected.bgra", MemoryMarshal.AsBytes(pixels.AsSpan()).ToArray());
                            throw new InvalidOperationException($"Responsive GPU texel mismatch at {x},{y}, sample {px},{py}, canvas {width}x{height}, expected {expected:X8}, actual {actual:X8} in {size.Width}x{size.Height}.");
                        }
                        compared++;
                    }
                Require(engine.FrameCounter == frame && engine.RNG.Value == rng && engine.Player.Origin == position, "Resizing advanced paused gameplay.");
                if (size.Width == 600 && engine.PauseMenu.SourceGame == OriginalGame.X3)
                {
                    Tick(XSharp.Engine.Keys.RWS);
                    for (int i = 0; i < 8; i++)
                        Tick(XSharp.Engine.Keys.NONE);
                    Require(engine.PauseMenuPageTransitioning, "X3 host-page slide did not start before resizing.");
                }
            }
            void ConfigureLayout(NativePauseLayoutMode mode)
            {
                // Profile configuration belongs to loading, just like state restoration.
                using var scope = (IDisposable) typeof(BaseEngine).GetMethod("BeginAssetPrecache", hidden)!.Invoke(engine, null)!;
                engine.PauseMenu = engine.PauseMenu with
                {
                    NativeLayout = mode
                };
            }
            ConfigureLayout(NativePauseLayoutMode.Original);
            using var saved = new MemoryStream();
            using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
                engine.Serialize(writer);
            ConfigureLayout(NativePauseLayoutMode.Responsive);
            saved.Position = 0;
            using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
                engine.Deserialize(reader);
            Require(engine.PauseMenu.NativeLayout == NativePauseLayoutMode.Original, "Saved menu lost its layout policy.");
            Console.WriteLine($"{engine.PauseMenu.SourceGame} responsive layout: wide, portrait, native return, live resize, saved layout and {compared} exact GPU pixels passed (muted).");
            return 0;
        }
        finally { beforePresent(null); File.Delete(temporary); }
    }

    public static int RunResourceTiming(BaseEngine engine, Action<XSharp.Engine.Keys> input)
    {
        Require(engine.PauseMenu.SourceGame == OriginalGame.X2 && engine.CurrentLevelPackage.Stage is 4 or 8,
            "Resource timing smoke requires the imported X2 Stag or Gator stage.");
        engine.Player.Invincible = true;
        var hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        if (engine.CurrentLevelPackage.Stage == 4)
            typeof(BaseEngine).GetMethod("SetPackageResources", hidden)!.Invoke(engine, [new XSharp.Engine.IO.LevelResourceState(3, 0, 3)]);
        // Independent native stage captures: Stag Final Climb and post-READY Gator.
        int expectedFade = engine.CurrentLevelPackage.Stage == 4 ? 50 : 33;
        int gameplay = expectedFade + 9;
        void Tick(XSharp.Engine.Keys keys)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        NativePauseMenuClock Clock() => (NativePauseMenuClock) typeof(BaseEngine).GetField("nativePauseClock", hidden)!.GetValue(engine)!;
        Tick(XSharp.Engine.Keys.START);
        for (int i = 0; engine.NativePausePhase != NativePauseMenuPhase.Active && i < 96; i++)
            Tick(XSharp.Engine.Keys.NONE);
        Tick(XSharp.Engine.Keys.NONE);
        Tick(XSharp.Engine.Keys.START);
        Require(engine.NativePausePhase == NativePauseMenuPhase.Closing && Clock().Snapshot.Frame == 0, "Native close was not admitted.");
        Require(Clock().Timing.ClosingFadeInFirst == expectedFade, "Runtime ignored the source resource workload.");
        long frame = engine.FrameCounter;
        var rng = engine.RNG.Value;
        var position = engine.Player.Origin;
        using var start = new MemoryStream();
        using (var writer = new BinaryWriter(start, Encoding.UTF8, true))
            engine.Serialize(writer);
        foreach (bool late in new[] { false, true })
        {
            start.Position = 0;
            using (var reader = new BinaryReader(start, Encoding.UTF8, true))
                engine.Deserialize(reader);
            for (int relative = 1; relative < gameplay; relative++)
            {
                Tick(relative >= expectedFade + (late ? 1 : 0) ? XSharp.Engine.Keys.JUMP : XSharp.Engine.Keys.NONE);
                Require(engine.Paused && engine.FrameCounter == frame && engine.RNG.Value == rng && engine.Player.Origin == position,
                    "Resource restore advanced gameplay before its native return.");
                int brightness = relative <= 8 ? System.Math.Max(0, 15 - 2 * relative) : relative < expectedFade ? 0 : System.Math.Min(15, 2 * (relative - expectedFade + 1));
                Require(Clock().Brightness == brightness, "Resource restore brightness disagrees with the independent stage trace.");
                if (relative == expectedFade - 2)
                {
                    using var saved = new MemoryStream();
                    using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
                        engine.Serialize(writer);
                    Tick(XSharp.Engine.Keys.NONE);
                    saved.Position = 0;
                    using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
                        engine.Deserialize(reader);
                    Require(Clock().Snapshot.Frame == relative && Clock().Timing.ClosingFadeInFirst == expectedFade,
                        "Save/load lost the selected resource clock.");
                }
            }
            Tick(XSharp.Engine.Keys.JUMP);
            Require(!engine.Paused && engine.Player.PressedJump == late && engine.FrameCounter == frame + 1,
                "Resource close changed the native buffered-input boundary.");
        }
        Console.WriteLine($"X2 resource restore: stage {engine.CurrentLevelPackage.Stage}, fade {expectedFade}, gameplay {gameplay}; native brightness, input gate, save/load and frozen simulation passed (muted).");
        return 0;
    }

    public static void ConfigureZeroParts(BaseEngine engine)
    {
        if (engine.PauseMenu.SourceGame != OriginalGame.X2)
            throw new ArgumentException("Zero-part smoke requires the X2 equipment menu.");
        for (int slot = 2; slot <= 8; slot++)
        {
            string id = "zero-parts-fixture-" + slot;
            engine.RegisterSpecialWeapon(new(id, "Zero-part fixture", 28, 1), _ => false);
            engine.BindNativePauseMenuWeapon(slot, id);
        }
    }
    public static int RunZeroParts(BaseEngine engine, Action<XSharp.Engine.Keys> input)
    {
        var manager = (CampaignGameManager) engine.GameManager;
        engine.Player.Invincible = true;
        Require(engine.TryUnlockWeapon("native-menu-fixture"), "Missing fixture weapon.");
        manager.Context.ZeroParts = X2ZeroParts.Head | X2ZeroParts.Legs;
        void Tick(XSharp.Engine.Keys keys)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        void Settle()
        {
            Tick(XSharp.Engine.Keys.NONE);
            Tick(XSharp.Engine.Keys.NONE);
        }
        Tick(XSharp.Engine.Keys.START);
        for (int i = 0; engine.NativePausePhase != NativePauseMenuPhase.Active && i < 96; i++)
            Tick(XSharp.Engine.Keys.NONE);
        Settle();
        long frame = engine.FrameCounter;
        var rng = engine.RNG.Value;
        var raster = (INativePauseMenuRaster) typeof(BaseEngine).GetField("nativePauseRaster", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        X2PauseMenuView View() => (X2PauseMenuView) typeof(BaseEngine).GetMethod("GetNativePauseView", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null)!;
        string capture = Path.GetTempFileName();
        void Compare(int expectedParts)
        {
            Require(View().ZeroPartsMask == (int) manager.Context.ZeroParts, "Campaign progress did not reach the X2 view.");
            uint[] expected = new uint[256 * 224];
            raster.Render(expected, View() with
            {
                ZeroPartsMask = expectedParts
            });
            var actual = (uint[]) typeof(BaseEngine).GetField("nativePausePixels", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
            Require(expected.AsSpan().SequenceEqual(actual), "Recovered-part presentation did not follow the native story gate.");
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
            using var image = new System.Drawing.Bitmap(capture);
            int sx = image.Width / 256, sy = image.Height / 224;
            for (int y = 0; y < 224; y++)
                for (int x = 0; x < 256; x++)
                    Require(unchecked((uint) image.GetPixel(x * sx + sx / 2, y * sy + sy / 2).ToArgb()) == expected[y * 256 + x],
                        "Recovered-part GPU readback differed from the native raster.");
        }
        try
        {
            Compare(5);
            manager.Context.ZeroParts = X2ZeroParts.Body;
            Tick(XSharp.Engine.Keys.NONE);
            using var pending = new MemoryStream();
            using (var writer = new BinaryWriter(pending, Encoding.UTF8, true))
                engine.Serialize(writer);
            Tick(XSharp.Engine.Keys.NONE);
            Compare(2);
            pending.Position = 0;
            using (var reader = new BinaryReader(pending, Encoding.UTF8, true))
                engine.Deserialize(reader);
            Tick(XSharp.Engine.Keys.NONE);
            Compare(2);
            for (int slot = 2; slot <= 8; slot++)
                Require(engine.TryUnlockWeapon("zero-parts-fixture-" + slot), "Could not acquire native story-gate weapon.");
            Settle();
            Compare(0);
            manager.Context.ZeroParts = X2ZeroParts.All;
            Settle();
            Compare(7);
            using var complete = new MemoryStream();
            using (var writer = new BinaryWriter(complete, Encoding.UTF8, true))
                engine.Serialize(writer);
            manager.Context.ZeroParts = X2ZeroParts.None;
            Settle();
            Compare(0);
            complete.Position = 0;
            using (var reader = new BinaryReader(complete, Encoding.UTF8, true))
                engine.Deserialize(reader);
            typeof(BaseEngine).GetMethod("ResetDevice", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);
            Tick(XSharp.Engine.Keys.NONE);
            Compare(7);
            Require(!engine.PauseMenu.ZeroSelectionEnabled && engine.FrameCounter == frame && engine.RNG.Value == rng,
                "Zero-part inventory enabled character selection or advanced gameplay.");
            Console.WriteLine("Native X2 Zero parts: partial/complete story gates, live cache invalidation, pending NMI save/load, device reset, seven exact GPU projections and frozen simulation passed (muted).");
            return 0;
        }
        finally { File.Delete(capture); }
    }
    public static int RunBrightness(BaseEngine engine, Action<XSharp.Engine.Keys> input)
    {
        var dx = (DX9Engine) engine;
        const int width = 256, height = 224;
        uint[] colors = new uint[width * height];
        for (int i = 0; i < colors.Length; i++)
        {
            int r = i < 32768 ? ((i >> 10 & 31) * 8 + (i >> 12 & 7)) : i * 37 & 255;
            int g = i < 32768 ? ((i >> 5 & 31) * 8 + (i >> 7 & 7)) : i * 73 & 255;
            int b = i < 32768 ? ((i & 31) * 8 + (i >> 2 & 7)) : i * 19 & 255;
            colors[i] = 0xFF000000u | (uint) r << 16 | (uint) g << 8 | (uint) b;
        }
        using var texture = engine.CreateEmptyTexture(width, height, XSharp.Graphics.Format.A8R8G8B8);
        var rectangle = texture.LockRectangle();
        try
        {
            int[] row = new int[width];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                    row[x] = unchecked((int) colors[y * width + x]);
                Marshal.Copy(row, 0, IntPtr.Add(rectangle.DataPointer, y * rectangle.Pitch), width);
            }
        }
        finally { texture.UnlockRectangle(); }
        string capture = Path.GetTempFileName();
        long compared = 0;
        uint[] ReadBack()
        {
            using var surface = dx.Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
            using var image = new System.Drawing.Bitmap(capture);
            Require(image.Width % width == 0 && image.Height % height == 0, "Noninteger brightness probe viewport.");
            int sx = image.Width / width, sy = image.Height / height;
            var pixels = new uint[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    pixels[y * width + x] = unchecked((uint) image.GetPixel(x * sx + sx / 2, y * sy + sy / 2).ToArgb());
            return pixels;
        }
        void Compare(uint[] source, int brightness)
        {
            var expected = (uint[]) source.Clone();
            SnesMasterBrightness.Apply(expected, brightness);
            var actual = ReadBack();
            for (int i = 0; i < expected.Length; i++)
                Require(expected[i] == actual[i], $"GPU brightness {brightness} differed at {i}: {actual[i]:X8}/{expected[i]:X8}.");
            compared += expected.Length;
        }
        try
        {
            var draw = typeof(DX9Engine).GetMethod("TryDrawTextureWithSnesBrightness", BindingFlags.Instance | BindingFlags.NonPublic)!;
            for (int brightness = 0; brightness <= 15; brightness++)
            {
                dx.Device.BeginScene();
                try
                {
                    Require((bool) draw.Invoke(engine, [texture, brightness])!, "DX9 did not support native brightness.");
                }
                finally { dx.Device.EndScene(); }
                Compare(colors, brightness);
            }
            void Tick(XSharp.Engine.Keys keys)
            {
                input(keys);
                BaseEngine.RunSingleFrame();
            }
            Tick(XSharp.Engine.Keys.START); // Front video still shows the frozen stage at full brightness.
            uint[] frozen = ReadBack();
            var applied = typeof(BaseEngine).GetField("nativePauseStageBrightnessApplied", BindingFlags.Instance | BindingFlags.NonPublic)!;
            foreach (int brightness in new[] { 13, 11, 9, 7, 5, 3, 1, 0 })
            {
                Tick(XSharp.Engine.Keys.NONE);
                Require((bool) applied.GetValue(engine)!, "Native stage fade did not use the renderer postprocess.");
                Compare(frozen, brightness);
            }
            for (int i = 0; engine.NativePausePhase != NativePauseMenuPhase.Active && i < 96; i++)
                Tick(XSharp.Engine.Keys.NONE);
            Tick(XSharp.Engine.Keys.NONE);
            Tick(XSharp.Engine.Keys.START);
            int fadeIn = engine.PauseMenu.SourceGame switch
            {
                OriginalGame.X1 => 41,
                OriginalGame.X2 => 42,
                _ => 57
            };
            for (int relative = 1; relative < fadeIn + 8; relative++)
            {
                Tick(XSharp.Engine.Keys.NONE);
                if (relative > fadeIn)
                    Compare(frozen, 2 * (relative - fadeIn));
            }
            Console.WriteLine($"Native brightness: all 32768 SNES colors plus authored RGB at all 16 levels, opening/closing stage integration; {compared} exact GPU pixels passed (muted).");
            return 0;
        }
        finally { File.Delete(capture); }
    }
    public static int RunOpeningInput(BaseEngine engine, Action<XSharp.Engine.Keys> input, OriginalGame game)
    {
        engine.Player.Invincible = true;
        Require(engine.TryUnlockWeapon("native-menu-fixture"), "Missing fixture weapon.");
        void Tick(XSharp.Engine.Keys keys)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        using var initial = new MemoryStream();
        using (var writer = new BinaryWriter(initial, Encoding.UTF8, true))
            engine.Serialize(writer);
        int gate = game switch
        {
            OriginalGame.X1 => 25,
            OriginalGame.X2 => 32,
            _ => 37
        };
        int active = gate + 8;
        foreach (var action in new[] { XSharp.Engine.Keys.DOWN, XSharp.Engine.Keys.START })
            foreach (bool late in new[] { false, true })
            {
                initial.Position = 0;
                using (var reader = new BinaryReader(initial, Encoding.UTF8, true))
                    engine.Deserialize(reader);
                long frame = engine.FrameCounter;
                var rng = engine.RNG.Value;
                Tick(XSharp.Engine.Keys.START);
                for (int relative = 1; relative <= active; relative++)
                {
                    Tick(relative >= gate + (late ? 1 : 0) ? action : XSharp.Engine.Keys.NONE);
                    if (relative == gate + 2)
                    {
                        using var opening = new MemoryStream();
                        using (var writer = new BinaryWriter(opening, Encoding.UTF8, true))
                            engine.Serialize(writer);
                        Tick(XSharp.Engine.Keys.NONE);
                        opening.Position = 0;
                        using (var reader = new BinaryReader(opening, Encoding.UTF8, true))
                            engine.Deserialize(reader);
                    }
                }
                var controller = (INativePauseMenuController) typeof(BaseEngine).GetField("nativePauseController", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
                Require(controller.Cursor == 0 && engine.NativePausePhase == NativePauseMenuPhase.Active,
                    "Opening processed a menu command on the fade-return frame.");
                Tick(action);
                Require(action == XSharp.Engine.Keys.START ?
                    engine.NativePausePhase == (late ? NativePauseMenuPhase.Closing : NativePauseMenuPhase.Active) : controller.Cursor == (late ? 1 : 0),
                    "Opening input disagreed with the original loading/fade gate.");
                Require(engine.FrameCounter == frame && engine.RNG.Value == rng, "Opening advanced the stage.");
            }
        Console.WriteLine($"Native {game} opening input: early/late held Down and Start, fade-return admission, transition save/load and frozen simulation passed (muted).");
        return 0;
    }
    internal sealed class ExitCampaign : CampaignGameManager
    {
        public int ExitCalls
        {
            get; private set;
        }
        public bool LoadDestination
        {
            get; set;
        }
        public ExitCampaign(XSharp.Engine.Levels.LevelDefinition level) : base("native-exit-smoke", [level], level.Id)
            => StageSelectionLevelId = level.Id;
        public override void OnNativePauseMenuExit(BaseEngine engine)
        {
            ExitCalls++;
            if (LoadDestination)
                base.OnNativePauseMenuExit(engine);
        }
    }
    public static int RunStageExit(BaseEngine engine, Action<XSharp.Engine.Keys> input, OriginalGame game)
    {
        var manager = (ExitCampaign) engine.GameManager;
        engine.Player.Invincible = true;
        void Tick(XSharp.Engine.Keys keys)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        void Press(XSharp.Engine.Keys keys)
        {
            Tick(keys);
            Tick(XSharp.Engine.Keys.NONE);
        }
        Press(XSharp.Engine.Keys.START);
        for (int i = 0; engine.NativePausePhase != NativePauseMenuPhase.Active && i < 96; i++)
            Tick(XSharp.Engine.Keys.NONE);
        // With no reserves/weapons, Right reaches Escape in each native layout.
        Press(XSharp.Engine.Keys.RIGHT);
        Press(XSharp.Engine.Keys.START);
        Require(engine.NativePausePhase == NativePauseMenuPhase.Active && manager.ExitCalls == 0, "Incomplete stage escaped.");
        manager.CompleteStage(engine.CurrentLevelDefinition.Id);
        long frame = engine.FrameCounter;
        var rng = engine.RNG.Value;
        var position = engine.Player.Origin;
        Tick(XSharp.Engine.Keys.START);
        Require(engine.NativePausePhase == NativePauseMenuPhase.Exiting, "Escape used normal closing.");
        using var confirmation = new MemoryStream();
        using (var writer = new BinaryWriter(confirmation, Encoding.UTF8, true))
            engine.Serialize(writer);
        for (int i = 0; i < 70; i++)
            Tick(XSharp.Engine.Keys.NONE);
        confirmation.Position = 0;
        using (var reader = new BinaryReader(confirmation, Encoding.UTF8, true))
            engine.Deserialize(reader);
        var clock = (NativePauseMenuClock) typeof(BaseEngine).GetField("nativePauseClock", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        Require(clock.Snapshot.Frame == 0 && clock.Brightness == 15, "Confirmation save/load lost its initial state.");
        int readyAt = clock.Timing.ExitReadyAt;
        if (game == OriginalGame.X2 && engine.CurrentGame == game && engine.CurrentLevelPackage.Stage == 8 && engine.CurrentResourceState.ObjectTile == 0)
            Require(readyAt == 178, "Gator Escape ignored the independently captured resource workload.");
        for (int relative = 1; relative < readyAt; relative++)
        {
            Tick(XSharp.Engine.Keys.NONE);
            Require(manager.ExitCalls == 0 && engine.Paused && !engine.Player.Teleporting, "Escape dispatched early or started teleporting.");
            if (relative == 70)
            {
                using var fade = new MemoryStream();
                using (var writer = new BinaryWriter(fade, Encoding.UTF8, true))
                    engine.Serialize(writer);
                Tick(XSharp.Engine.Keys.NONE);
                fade.Position = 0;
                using (var reader = new BinaryReader(fade, Encoding.UTF8, true))
                    engine.Deserialize(reader);
                Require(clock.Snapshot.Frame == 70 && clock.Brightness == 10, "Fade save/load lost its cadence.");
            }
        }
        Tick(XSharp.Engine.Keys.NONE);
        Require(manager.ExitCalls == 1 && engine.NativePausePhase == NativePauseMenuPhase.ExitReady && clock.Brightness == 0,
            "Escape did not hand off on the native cleanup frame.");
        using var terminal = new MemoryStream();
        using (var writer = new BinaryWriter(terminal, Encoding.UTF8, true))
            engine.Serialize(writer);
        terminal.Position = 0;
        using (var reader = new BinaryReader(terminal, Encoding.UTF8, true))
            engine.Deserialize(reader);
        for (int i = 0; i < 10; i++)
            Tick(XSharp.Engine.Keys.NONE);
        Require(manager.ExitCalls == 1 && engine.FrameCounter == frame && engine.RNG.Value == rng && engine.Player.Origin == position,
            "Escape repeated its callback or advanced the frozen stage.");
        // Replaying the pending state now exercises a real host destination load, not a teleport.
        manager.LoadDestination = true;
        confirmation.Position = 0;
        using (var reader = new BinaryReader(confirmation, Encoding.UTF8, true))
            engine.Deserialize(reader);
        for (int i = 0; i < readyAt; i++)
            Tick(XSharp.Engine.Keys.NONE);
        Require(manager.ExitCalls == 2 && !engine.Paused && engine.NativePausePhase == NativePauseMenuPhase.Gameplay,
            "Destination load did not reset the native exit state.");
        Console.WriteLine($"Native {game} Escape: denial, confirmation, slow fade, frozen simulation, save/load, single callback and direct destination load passed (muted).");
        return 0;
    }
    public static void Configure(BaseEngine engine, OriginalGame game = OriginalGame.X2)
    {
        // Exercise the plain C# bundle default, rather than assigning its menu separately.
        engine.PlayerProfile = PlayerProfile.FromName(game.ToString());
        if (game == OriginalGame.X3)
        {
            engine.PauseMenu = engine.PauseMenu with
            {
                ExtensionPages = [new("fixture", "Host page fixture")]
            };
            engine.RegisterPauseMenuExtension("fixture", new FixturePausePage());
        }
        engine.CommonAudio = CommonAudioProfile.X1; // Exercise X2/X3 menu cues independently of common gameplay audio.
        engine.RegisterSpecialWeapon(new("native-menu-fixture", "Native menu fixture", 28, 1), _ => false);
        engine.BindNativePauseMenuWeapon(1, "native-menu-fixture");
    }
    public static int Run(BaseEngine engine, Action<XSharp.Engine.Keys> input, string? capture, OriginalGame game = OriginalGame.X2)
    {
        var manager = engine.GameManager;
        var player = engine.Player;
        var reserveCues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Action is "Health recovery tick" or "Native reserve health tick")
                reserveCues.Add(request);
        };
        player.Invincible = true;
        Require(engine.LevelAssetsPrecached && engine.TryUnlockWeapon("native-menu-fixture"), "Native equipment was not prepared.");
        Require(manager.TryCollect(PersistentItemKind.SubTank, "native-menu-tank"), "Failed to acquire a reserve.");
        manager.Context.SubTankEnergy["native-menu-tank"] = 14;
        manager.Context.Armor = ArmorParts.Helmet | ArmorParts.Legs;
        if (game == OriginalGame.X3)
            manager.Context.RideArmors = RideArmorModels.Chimera | RideArmorModels.Hawk;
        player.Health = engine.HealthCapacity - 4;
        void Tick(XSharp.Engine.Keys keys)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        void Press(XSharp.Engine.Keys keys)
        {
            Tick(keys);
            Tick(XSharp.Engine.Keys.NONE);
        }
        var controller = (INativePauseMenuController) typeof(BaseEngine).GetField("nativePauseController", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        long beforePauseFrame = engine.FrameCounter;
        var beforePauseRng = engine.RNG.Value;
        var beforePausePosition = player.Origin;
        Press(XSharp.Engine.Keys.START);
        Require(engine.Paused && controller.Cursor == 0, "Native menu failed to open.");
        // A Start edge during opening is consumed rather than closing the menu or leaking into gameplay.
        Press(XSharp.Engine.Keys.START);
        for (int tick = 0; engine.NativePausePhase != NativePauseMenuPhase.Active && tick < 96; tick++)
            Tick(XSharp.Engine.Keys.NONE);
        Require(engine.NativePausePhase == NativePauseMenuPhase.Active, "Native opening clock did not finish.");
        Require(engine.FrameCounter == beforePauseFrame && engine.RNG.Value == beforePauseRng && player.Origin == beforePausePosition,
            "Native pause entry advanced the stage simulation.");
        var menuLayout = engine.Stage.GetMenuLayout("pause.native");
        var menuEntities = menuLayout.Elements.OfType<NativeMenuPartHUD>().ToArray();
        Require(menuEntities.Length >= 19 && menuEntities.All(entity => entity.Alive && entity.FrameCounter == menuLayout.Frame),
            "Native menu components did not use the interface entity lifecycle.");
        long interfaceFrame = menuLayout.Frame;
        Tick(XSharp.Engine.Keys.NONE);
        Require(menuLayout.Frame == interfaceFrame + 1 && menuEntities.All(entity => entity.FrameCounter == menuLayout.Frame),
            "Menu entities did not advance exactly once during gameplay pause.");
        var pixelsField = typeof(BaseEngine).GetField("nativePausePixels", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var completePixels = ((uint[])pixelsField.GetValue(engine)!).ToArray();
        var lives = menuEntities.Single(entity => entity.Part == NativeMenuPart.Lives);
        lives.Visible = false;
        Tick(XSharp.Engine.Keys.NONE);
        Require(!completePixels.SequenceEqual((uint[])pixelsField.GetValue(engine)!), "Hiding the lives entity did not change the composed menu.");
        lives.Visible = true;
        Tick(XSharp.Engine.Keys.NONE);
        Require(completePixels.SequenceEqual((uint[])pixelsField.GetValue(engine)!), "Showing the lives entity did not restore native menu pixels.");

        long frame = engine.FrameCounter;
        var rng = engine.RNG.Value;
        var position = engine.Player.Origin;
        if (game == OriginalGame.X3)
        {
            Press(XSharp.Engine.Keys.RWS);
            Require(engine.PauseMenuPageTransitioning && engine.PauseMenuPageId == "equipment", "Extension page did not start its native slide.");
            using var slide = new MemoryStream();
            using (var writer = new BinaryWriter(slide, Encoding.UTF8, true))
                engine.Serialize(writer);
            for (int i = 0; i < 5; i++)
                Tick(XSharp.Engine.Keys.NONE);
            slide.Position = 0;
            using (var reader = new BinaryReader(slide, Encoding.UTF8, true))
                engine.Deserialize(reader);
            Require(engine.PauseMenuPageTransitioning, "Save/load lost the extension slide.");
            typeof(BaseEngine).GetMethod("ResetDevice", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);
            for (int i = 0; engine.PauseMenuPageTransitioning && i < 40; i++)
                Tick(XSharp.Engine.Keys.NONE);
            Require(engine.PauseMenuPageId == "fixture", "Extension slide did not reach its host page.");
            Press(XSharp.Engine.Keys.SHOT);
            using var page = new MemoryStream();
            using (var writer = new BinaryWriter(page, Encoding.UTF8, true))
                engine.Serialize(writer);
            Press(XSharp.Engine.Keys.SHOT);
            page.Position = 0;
            using (var reader = new BinaryReader(page, Encoding.UTF8, true))
                engine.Deserialize(reader);
            Tick(XSharp.Engine.Keys.NONE);
            var panePixels = (uint[]) typeof(BaseEngine).GetField("nativePausePixels", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
            Require(panePixels[16 * 256 + 9] == 0xFF113356u, "Host page state or raster was not restored.");
            Require(engine.FrameCounter == frame && engine.RNG.Value == rng && engine.Player.Origin == position, "Host page advanced gameplay.");
            Press(XSharp.Engine.Keys.LWS);
            for (int i = 0; engine.PauseMenuPageTransitioning && i < 40; i++)
                Tick(XSharp.Engine.Keys.NONE);
            Require(engine.PauseMenuPageId == "equipment" && !engine.PauseMenu.ZeroSelectionEnabled, "Host page return enabled character selection.");
        }
        Press(XSharp.Engine.Keys.DOWN);
        Require(controller.Cursor == 1 && engine.SelectedSpecialWeapon == null, "Cursor preview changed the equipped weapon before closing.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(writer);
        var enterTank = game == OriginalGame.X1 ? XSharp.Engine.Keys.DOWN : XSharp.Engine.Keys.RIGHT;
        int tankCursor = game == OriginalGame.X1 ? 10 : 11;
        Press(enterTank);
        Require(controller.Cursor == tankCursor, "Reserve navigation did not enter the native grid.");
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require(engine.Paused && controller.Cursor == 1, "Save/load lost the native cursor.");
        typeof(BaseEngine).GetMethod("ResetDevice", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);
        Tick(XSharp.Engine.Keys.NONE);
        Require(engine.Paused && controller.Cursor == 1, "Device recreation lost the native menu state.");
        Press(enterTank);
        Press(XSharp.Engine.Keys.SHOT);
        Require(game == OriginalGame.X1 ? manager.Context.NativeX1Reserves?.Bank.Selected >= 0 : manager.Context.ActiveSubTank?.Game == game,
            "Menu reserve cadence followed the stage instead of the selected menu profile.");
        if (game == OriginalGame.X1)
            Require(manager.Context.NativeX1Reserves?.Bank.Gain == 1,
            "X1 activation did not preserve the original HP-dependent reserve lookup.");
        using var transferSaved = new MemoryStream();
        using (var writer = new BinaryWriter(transferSaved, Encoding.UTF8, true))
            engine.Serialize(writer);
        Tick(XSharp.Engine.Keys.NONE);
        Tick(XSharp.Engine.Keys.NONE);
        Tick(XSharp.Engine.Keys.NONE);
        transferSaved.Position = 0;
        using (var reader = new BinaryReader(transferSaved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require(game == OriginalGame.X1 ? manager.Context.NativeX1Reserves?.Bank.Selected >= 0 && manager.Context.NativeX1Reserves.Bank.Gain == 1 : manager.Context.ActiveSubTank?.Game == game,
            "Save/load lost native reserve activation state.");
        reserveCues.Clear();
        for (int tick = 0; tick < 64; tick++)
            Tick(XSharp.Engine.Keys.NONE);
        Require(reserveCues.Count == (game == OriginalGame.X1 ? 14 : 28) && reserveCues.All(cue =>
            cue.Game == game && cue.Context == "Common" && cue.Command == (game == OriginalGame.X1 ? 0x0C : 0x15)),
            "Reserve cues followed the common audio profile instead of the native menu.");
        Require(engine.Player.Health == engine.HealthCapacity && manager.Context.ActiveSubTank == null && (game != OriginalGame.X1 || manager.Context.NativeX1Reserves.Bank.Selected == -1), "Native reserve transfer did not finish.");
        Require(engine.FrameCounter == frame && engine.RNG.Value == rng && engine.Player.Origin == position,
            "Menu input advanced the stage simulation.");
        if (capture != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capture)!);
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
            using var image = new System.Drawing.Bitmap(capture);
            var expected = (uint[]) typeof(BaseEngine).GetField("nativePausePixels", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
            Require(image.Width % 256 == 0 && image.Height % 224 == 0, "Expected integer-scale GPU capture.");
            int sx = image.Width / 256, sy = image.Height / 224, matches = 0;
            for (int y = 0; y < 224; y++)
                for (int x = 0; x < 256; x++)
                    if (unchecked((uint) image.GetPixel(x * sx + sx / 2, y * sy + sy / 2).ToArgb()) == expected[y * 256 + x])
                        matches++;
            Require(matches == expected.Length, $"GPU menu readback differed from CPU pixels: {matches}/{expected.Length}.");
        }
        if (game == OriginalGame.X1)
        {
            Require(controller.Cursor == 0 && controller.PreviewWeapon == 1, "X1 did not restore the equipped cursor while retaining the palette preview.");
            Press(XSharp.Engine.Keys.DOWN);
        }
        else
            Press(XSharp.Engine.Keys.LEFT);
        Require(controller.Cursor == 1, "Return from reserve lost the weapon cursor.");
        Press(XSharp.Engine.Keys.START);
        Require(engine.Paused && engine.NativePausePhase == NativePauseMenuPhase.Closing, "Native close bypassed its transition clock.");
        using var closingSaved = new MemoryStream();
        using (var writer = new BinaryWriter(closingSaved, Encoding.UTF8, true))
            engine.Serialize(writer);
        for (int tick = 0; tick < 8; tick++)
            Tick(XSharp.Engine.Keys.NONE);
        closingSaved.Position = 0;
        using (var reader = new BinaryReader(closingSaved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require(engine.NativePausePhase == NativePauseMenuPhase.Closing, "Save/load lost the closing clock.");
        for (int tick = 0; engine.Paused && tick < 96; tick++)
            Tick(XSharp.Engine.Keys.NONE);
        Require(!engine.Paused && engine.SelectedSpecialWeapon?.Id == "native-menu-fixture", "Closing did not commit the selected weapon.");
        int gate = game switch
        {
            OriginalGame.X1 => 41,
            OriginalGame.X2 => 42,
            _ => 57
        };
        foreach (bool late in new[] { false, true })
        {
            closingSaved.Position = 0;
            using (var reader = new BinaryReader(closingSaved, Encoding.UTF8, true))
                engine.Deserialize(reader);
            int firstHeld = gate + (late ? 1 : 0);
            // The saved clock is closing frame one; run the same physical input boundary as BizHawk.
            for (int relative = 2; engine.Paused && relative < 96; relative++)
                Tick(relative >= firstHeld ? XSharp.Engine.Keys.JUMP : XSharp.Engine.Keys.NONE);
            Require(!engine.Paused && engine.Player.PressedJump == late,
                "Unpause input history disagreed with the native sampling boundary.");
            Require(engine.FrameCounter == frame + 1, "Closing advanced more than one stage frame at resume.");
        }

        Console.WriteLine(JsonSerializer.Serialize(new
        {
            nativePause = game.ToString(),
            stage = engine.CurrentGame.ToString(),
            precached = true,
            openingClock = true,
            closingClock = true,
            transitionSaveLoad = true,
            unpauseHistory = true,
            extensionPages = game == OriginalGame.X3,
            saveLoad = true,
            transferSaveLoad = true,
            deviceReset = true,
            reserveUsesMenuProfile = true,
            simulationFrozen = true,
            selectionCommittedOnClose = true,
            gpuPixelsCompared = capture == null ? 0 : 256 * 224
        }));
        return 0;
    }
    public static int RunEmptyReserve(BaseEngine engine, Action<XSharp.Engine.Keys> input)
    {
        var manager = (CampaignGameManager) engine.GameManager;
        engine.Player.Invincible = true;
        Require(engine.TryUnlockWeapon("native-menu-fixture"), "Missing fixture weapon.");
        for (int slot = 0; slot < 3; slot++)
        {
            Require(manager.TryCollect(PersistentItemKind.SubTank, "empty-fixture-" + slot), "Could not acquire reserve.");
            manager.Context.SubTankEnergy["empty-fixture-" + slot] = slot == 2 ? 7 : 0;
        }
        engine.Player.Health = 10;
        void Tick(XSharp.Engine.Keys keys)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        void Press(XSharp.Engine.Keys keys)
        {
            Tick(keys);
            Tick(XSharp.Engine.Keys.NONE);
        }
        Press(XSharp.Engine.Keys.START);
        for (int i = 0; engine.NativePausePhase != NativePauseMenuPhase.Active && i < 96; i++)
            Tick(XSharp.Engine.Keys.NONE);
        long frame = engine.FrameCounter;
        var rng = engine.RNG.Value;
        var position = engine.Player.Origin;
        Press(XSharp.Engine.Keys.DOWN);
        Press(XSharp.Engine.Keys.DOWN); // Weapon one, then nonempty lower-left reserve.
        Press(XSharp.Engine.Keys.RIGHT);
        Press(XSharp.Engine.Keys.RIGHT); // Native asymmetric branches reach empty slot zero.
        var cursor = (INativePauseMenuController) typeof(BaseEngine).GetField("nativePauseController", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        Require(cursor.Cursor == 10, "Controller-only navigation did not reach the empty reserve.");
        Press(XSharp.Engine.Keys.SHOT);
        for (int i = 0; i < 3; i++)
            Tick(XSharp.Engine.Keys.NONE);
        Require(manager.Context.NativeX1Reserves.Bank.Selected == 0 && (manager.Context.NativeX1Reserves.Bank.Packed & 255) == 127 &&
            !manager.Context.SubTanks.Contains("empty-fixture-0") && engine.Player.Health == 11, "Empty reserve did not borrow through its ownership bit.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(writer);
        for (int i = 0; i < 9; i++)
            Tick(XSharp.Engine.Keys.NONE);
        typeof(BaseEngine).GetMethod("ResetNativePauseTransition", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);
        Require(manager.Context.NativeX1Reserves.Bank.Selected == -1, "Level transition did not cancel the native transfer.");
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require((manager.Context.NativeX1Reserves.Bank.Packed & 255) == 127, "Save/load lost underflow bytes.");
        for (int i = 0; manager.Context.NativeX1Reserves.Bank.Selected >= 0 && i < 80; i++)
            Tick(XSharp.Engine.Keys.NONE);
        for (int i = 0; i < 4; i++)
            Tick(XSharp.Engine.Keys.NONE);
        Require((manager.Context.NativeX1Reserves.Bank.Packed & 255) == 112 && engine.Player.Health == engine.HealthCapacity &&
            cursor.Cursor == 0 && engine.FrameCounter == frame && engine.RNG.Value == rng && engine.Player.Origin == position, "Underflow transfer or stage freeze diverged.");
        Press(XSharp.Engine.Keys.START);
        for (int i = 0; engine.Paused && i < 96; i++)
            Tick(XSharp.Engine.Keys.NONE);
        Press(XSharp.Engine.Keys.START);
        for (int i = 0; engine.NativePausePhase != NativePauseMenuPhase.Active && i < 96; i++)
            Tick(XSharp.Engine.Keys.NONE);
        var view = (X1PauseMenuView) typeof(BaseEngine).GetMethod("GetNativePauseView", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null)!;
        Require(view.DisplayedTankEnergy.All(value => value == -1) && view.TankEnergy[2] == 7, "Menu reopening did not respect the first ownership gap.");
        Console.WriteLine("Native X1 empty reserve: controller route, ownership underflow, transfer save/load, 16 decrements, retained tail, reopening and frozen stage passed (muted).");
        return 0;
    }
    private sealed class FixturePausePage : IPauseMenuExtension
    {
        private int value;
        public void Update(BaseEngine engine, XSharp.Engine.Keys held, XSharp.Engine.Keys pressed)
        {
            if (pressed.HasFlag(XSharp.Engine.Keys.SHOT))
                value++;
        }
        public void Render(Span<uint> pixels, int width, int height)
        {
            pixels.Fill(0xFF113355u + (uint) value);
        }

        public string CaptureState()
        {
            return value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        public void RestoreState(string state)
        {
            value = int.Parse(state, System.Globalization.CultureInfo.InvariantCulture);
        }
    }
    private static void Require(bool value, string message)
    {
        if (!value)
            throw new InvalidOperationException(message);
    }
}
