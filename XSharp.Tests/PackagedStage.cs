using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Sound;
using XSharp.Graphics;
using XSharp.LevelEditing;
using XSharp.LevelSandbox;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Tests;

/// <summary>Runs the two logical passes around presentation, with memory textures
/// and no device, audio decoder or output. Call from the engine singleton collection.</summary>
internal sealed class PackagedStage : IDisposable
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly PropertyInfo Singleton = typeof(BaseEngine).GetProperty(nameof(BaseEngine.Engine))!;
    private readonly List<LevelReaderTests.MemoryTexture> textures = [];
    private readonly BaseEngine? previous = BaseEngine.Engine;
    private readonly Func<bool> update;
    private readonly Action<bool> finish;
    private delegate Keys ReadPad(out bool next);
    private Keys buttons;
    private bool initialized;

    public BaseEngine Game { get; }
    public Engine.Players.PlayerProfile? ProfileOverride { get; init; }

    public PackagedStage(bool originalSlots, bool keepFrames = false, bool nativeCameraBounds = false)
    {
        var mock = new Mock<BaseEngine> { CallBase = true };
        Game = mock.Object;
        Singleton.SetValue(null, Game);
        try
        {
            LevelReaderTests.PrepareMemoryGraphics(mock, textures);
            if (keepFrames)
            {
                var target = Mock.Of<IRenderTarget>();
                var surface = Mock.Of<ITexture>(t => t.RenderTarget == target && t.Width == 256 && t.Height == 224);
                // ResetDevice is stubbed below. Supply only its stage surface.
                typeof(BaseEngine).GetField("stageTexture", Instance)!.SetValue(Game, surface);
                mock.Protected().Setup<bool>("BeginScene").Returns(true);
                mock.Protected().Setup<IRenderTarget>("GetRenderTarget", 0).Returns(target);
            }
            mock.Protected().Setup("ResetDevice");
            mock.Protected().Setup<IFont>("CreateFont", ItExpr.IsAny<FontDescription>()).Returns(() => Mock.Of<IFont>());
            mock.Protected().Setup("LoadInitialLevel");
            mock.Protected().Setup<Keys>("ReadFrameInput", ItExpr.Ref<bool>.IsAny).Returns(new ReadPad(Read));
            mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
                .Returns((bool dispose, bool precache) => new Sheet(dispose, precache) { KeepFrames = keepFrames });
            mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<ITexture>(), ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
                .Returns((ITexture texture, bool dispose, bool precache) => new Sheet(texture, dispose, precache) { KeepFrames = keepFrames });
            mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<string>(), ItExpr.IsAny<bool>())
                .Returns((string path, bool precache) => new Sheet(path, precache) { KeepFrames = keepFrames });
            mock.Setup(g => g.CreateImageTextureFromStream(It.IsAny<Stream>(), It.IsAny<bool>()))
                .Returns((Stream source, bool _) => ReadImage(source));
            mock.Protected().Setup<SoundChannel>("CreateSoundChannel", ItExpr.IsAny<float>()).Returns(() => new MutedChannel());
            var decoder = new Mock<WaveStreamFactory>();
            decoder.Setup(w => w.FromStream(It.IsAny<Stream>())).Returns(SilentStream);
            decoder.Setup(w => w.FromFile(It.IsAny<string>())).Returns(SilentStream);
            decoder.Setup(w => w.TimeToBytePosition(It.IsAny<IWaveStream>(), It.IsAny<double>()))
                .Returns((IWaveStream stream, double time) => (long)(stream.SampleRate * time) * stream.BlockAlign);
            mock.Protected().Setup<WaveStreamFactory>("CreateWaveStreamUtil").Returns(decoder.Object);

            typeof(BaseEngine).GetMethod("Initialize", Instance)!.Invoke(Game, [null]);
            initialized = true;
            update = typeof(BaseEngine).GetMethod("OnFrame", Instance)!.CreateDelegate<Func<bool>>(Game);
            finish = typeof(BaseEngine).GetMethod("CompleteLogicalFrame", Instance)!.CreateDelegate<Action<bool>>(Game);
            Game.UseOriginalObjectSlots = originalSlots;
            foreach (var module in SandboxContent.CreateModules(nativeCameraBounds: nativeCameraBounds, nativeDust: originalSlots))
                Game.Content.RegisterModule(module);
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    public void LoadX1(int stage, ushort checkpoint, bool levelTest = false, StageVariant variant = StageVariant.Automatic) =>
        Load(OriginalGame.X1, stage, checkpoint, levelTest, variant: variant);
    public void LoadX2(int stage, ushort checkpoint, bool levelTest = false, StageVariant variant = StageVariant.Automatic) =>
        Load(OriginalGame.X2, stage, checkpoint, levelTest, variant: variant);

    public void LoadX3(int stage, ushort checkpoint, bool levelTest = false, StageVariant variant = StageVariant.Automatic) =>
        Load(OriginalGame.X3, stage, checkpoint, levelTest, variant: variant);

    public void LoadMovie(BizHawkStart start) =>
        Load(start.Game, start.Stage, checked((ushort)MovieSceneTrace.StartupCheckpoint(start)), true, start);

    private readonly HashSet<OriginalGame> mountedGames = [];
    internal Func<string, bool>? IncludeStageObject { get; init; }
    internal bool IncludePlayerBanks { get; init; }

    // Exercise the real schema-3 lookup and command dispatch without audio
    // assets. PackagedStage supplies the silent decoder and muted channels.
    internal void MountX3Music(params byte[] commands) =>
        MountAudio("Sounds/Native/X3/Music/", "x3-music", null, commands);

    internal void MountCommonEffects(OriginalGame game, params byte[] commands) =>
        MountAudio($"Sounds/Native/{game}/Sfx/Common/", "effect", "canonical-apu-v1", commands);

    private void MountAudio(string root, string prefix, string? captureProfile, byte[] commands)
    {
        var assembly = new Mock<Assembly>();
        assembly.Setup(a => a.GetName()).Returns(new AssemblyName($"Packaged-{prefix}-Test"));
        var names = new List<string>();
        void Add(string file, byte[] bytes)
        {
            names.Add(root + file);
            assembly.Setup(a => a.GetManifestResourceStream(root + file)).Returns(() => new MemoryStream(bytes));
        }
        var entries = commands.Select(id =>
        {
            string file = $"{prefix}-{id:X2}.flac";
            byte[] stub = [id];
            Add(file, stub);
            return new
            {
                id, file, sampleRate = 32000, audioFrames = 180 * 32000, lossless = false,
                sha256 = Convert.ToHexString(SHA256.HashData(stub)), pcmSha256 = ""
            };
        }).ToArray();
        Add("manifest.json", JsonSerializer.SerializeToUtf8Bytes(new { schema = 3, captureProfile, entries }));
        assembly.Setup(a => a.GetManifestResourceNames()).Returns(names.ToArray());
        Game.RegisterAssetAssembly(assembly.Object);
    }

    internal void MountData(OriginalGame game)
    {
        if (mountedGames.Contains(game)) return;
        // Use the data files under the same logical names as the optional
        // package. A silent stream satisfies the legacy shot sound lookup.
        var data = new Mock<Assembly>();
        data.Setup(a => a.GetName()).Returns(new AssemblyName("StageData"));
        const string shot = "Sounds/X2/X Semi Charged Shot.wav";
        var names = new List<string>();
        if (mountedGames.Count == 0)
        {
            names.Add(shot);
            data.Setup(a => a.GetManifestResourceStream(shot)).Returns(() => Stream.Null);
        }
        string root = NativeLevelAnimationTests.Root;
        string[] folders = game == OriginalGame.X1
            ? ["Capsules", "HUD", "Menus", "Profiles", "Techniques", "Weapons"]
            : ["Capsules", "HUD", "Menus", "Objects", "Profiles", "Techniques", "Weapons"];
        foreach (var folder in folders)
        foreach (var path in Directory.EnumerateFiles(Path.Combine(root, $"XSharp.Assets.{game}", folder)))
        {
            string name = $"{folder}/{game}/{Path.GetFileName(path)}";
            names.Add(name);
            data.Setup(a => a.GetManifestResourceStream(name)).Returns(() => File.OpenRead(path));
        }
        // The asset projects also mount the generated stage banks at build time.
        foreach (string resource in GetType().Assembly.GetManifestResourceNames())
        {
            bool stageObject = resource.StartsWith($"Objects/{game}/", StringComparison.Ordinal);
            if (stageObject && IncludeStageObject?.Invoke(resource) == false) continue;
            bool weaponBank = resource.StartsWith($"Weapons/{game}/", StringComparison.Ordinal)
                && resource.EndsWith(".bin", StringComparison.Ordinal);
            bool playerBank = IncludePlayerBanks && resource.StartsWith($"Players/{game}/", StringComparison.Ordinal)
                && resource.EndsWith(".bin", StringComparison.Ordinal);
            if ((!stageObject && !weaponBank && !playerBank) || names.Contains(resource)) continue;
            names.Add(resource);
            data.Setup(a => a.GetManifestResourceStream(resource)).Returns(() => GetType().Assembly.GetManifestResourceStream(resource)!);
        }
        data.Setup(a => a.GetManifestResourceNames()).Returns(names.ToArray());
        Game.RegisterAssetAssembly(data.Object);
        mountedGames.Add(game);
    }

    private void Load(OriginalGame game, int stage, ushort checkpoint, bool levelTest = false, BizHawkStart? movie = null,
        StageVariant variant = StageVariant.Automatic)
    {
        string root = NativeLevelAnimationTests.Root;
        MountData(game);
        if (ProfileOverride?.SourceGame is { } pilot && pilot != game)
            MountData(pilot);
        Game.PlayerProfile = ProfileOverride ?? game switch
        {
            OriginalGame.X1 => Engine.Players.PlayerProfile.X1Strict,
            OriginalGame.X3 => Engine.Players.PlayerProfile.X3,
            _ => Engine.Players.PlayerProfile.X2
        };
        if (movie != null && game is OriginalGame.X2 or OriginalGame.X3)
            Game.PlayerPhysics = Game.PlayerPhysics with { AllowHeldDashGroundJumps = false };

        var file = NativeStageFiles.Resolve(Path.Combine(root, "XSharp.LevelSandbox", "Assets", "Levels", game.ToString(), $"{stage:00}.xlevel"));
        var level = LevelDefinition.FromFile(file, variant);
        // Partial playback can import the movie inventory in an isolated
        // level. A real campaign keeps ownership of its progression.
        GameManager manager = levelTest
            ? new LevelTestGameManager(level)
            {
                InitialCheckpoint = checkpoint,
                ShowX1IntroPassword = movie != null && MovieSceneTrace.SupportsX1IntroPassword(movie)
            }
            : new CampaignGameManager(game.ToString(), [level], level.Id) { SourceGame = game };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(Game, manager);
        Game.LoadLevel(level, checkpoint);
    }

    private Keys Read(out bool next)
    {
        next = true;
        return buttons;
    }

    public void Tick(Keys input = Keys.NONE)
    {
        buttons = input;
        finish(update());
    }

    // Run the same logical frame with the world and HUD passes included.
    // Requires keepFrames so the sprite textures survive sheet creation.
    public void TickAndRender(Keys input)
    {
        buttons = input;
        Mock.Get(Game).Invocations.Clear();
        Game.Render(Game);
    }

    private ITexture ReadImage(Stream source)
    {
        using var png = new MemoryStream();
        source.CopyTo(png);
        var (width, height, pixels) = ProjectPng.Decode(png.ToArray());
        var texture = (LevelReaderTests.MemoryTexture)Game.CreateEmptyTexture(width, height, Format.A8R8G8B8);
        int stride = width * sizeof(uint);
        for (int y = 0; y < height; y++)
            Buffer.BlockCopy(pixels, y * stride, texture.Bytes, y * texture.Pitch, stride);
        return texture;
    }

    internal sealed class Sheet : SpriteSheet
    {
        internal bool KeepFrames { get; init; }
        internal Sheet(bool dispose, bool precache) : base(dispose, precache) { }
        internal Sheet(ITexture texture, bool dispose, bool precache) : base(texture, dispose, precache) { }
        internal Sheet(string path, bool precache) : base(path, precache) { }

        public override Frame AddFrame(Box box, Box hitbox)
        {
            var texture = KeepFrames ? Crop(box) : null;
            var frame = CreateFrame(frames.Count, KeepFrames ? box - box.Origin : box, hitbox, texture!, true);
            frames.Add(frame);
            return frame;
        }

        private ITexture Crop(Box box)
        {
            // Mirror the indexed frame crop, including padded rows. Some
            // sheets release their atlas as soon as the last frame is built.
            var source = (LevelReaderTests.MemoryTexture)CurrentTexture;
            int width = (int)box.Width, height = (int)box.Height;
            int left = (int)box.Left, top = (int)box.Top;
            var format = CurrentPalette == null ? source.Format : Format.L8;
            var texture = (LevelReaderTests.MemoryTexture)BaseEngine.Engine.CreateEmptyTexture(width, height, format);
            int stride = source.Format == Format.L8 ? 1 : 4;
            Dictionary<int, byte>? colors = null;
            if (stride == 4 && CurrentPalette != null)
            {
                colors = [];
                for (int i = 0; i < CurrentPalette.Count; i++)
                    colors.TryAdd(CurrentPalette.GetColor(i).ToBgra(), (byte)i);
            }
            for (int y = 0; y < height; y++)
            {
                int offset = (top + y) * source.Pitch + left * stride;
                if (colors == null)
                    Buffer.BlockCopy(source.Bytes, offset, texture.Bytes, y * texture.Pitch, width * stride);
                else
                    for (int x = 0; x < width; x++)
                        texture.Bytes[y * texture.Pitch + x] =
                            colors.GetValueOrDefault(BitConverter.ToInt32(source.Bytes, offset + x * stride));
            }
            return texture;
        }
    }

    // The fallback charge cue loops at 1.585 s and stops at 3.350 s.
    // Give the silent channel enough aligned frames to validate both points.
    // The X1 loader validates loop points even with output and decoding disabled.
    private static IWaveStream SilentStream() =>
        Mock.Of<IWaveStream>(w => w.SampleRate == 32000 && w.BlockAlign == 4 && w.Length == 180 * 32000 * 4);

    private sealed class MutedChannel : SoundChannel
    {
        public override float Volume { get; set; }
        protected override ISoundStream CreateSoundStream() => new SoundStreamHelper();
        protected override void Init(ISoundStream stream) { }
        protected override void Play() { }
        public override void StopPlayer() { }
    }

    public void Dispose()
    {
        try
        {
            if (initialized) typeof(BaseEngine).GetMethod("Unload", Instance)!.Invoke(Game, null);
        }
        finally
        {
            foreach (var texture in textures) texture.Dispose();
            Singleton.SetValue(null, previous);
        }
    }
}
