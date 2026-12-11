using System.Dynamic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Menus;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using XSharp.Rendering;
using Color = XSharp.Graphics.Color;
using GameKeys = XSharp.Engine.Keys;

internal static class SdlNativePauseMenuSmoke
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    public static int Run(string[] args)
    {
        string driver = args.Single(arg => arg.StartsWith("--native-sdl="))[13..];
        if (driver is not ("direct3d11" or "opengl"))
            throw new ArgumentException("Expected direct3d11 or opengl.");
        OriginalGame game = args.Contains("--native-pause-x1") ? OriginalGame.X1 : args.Contains("--native-pause-x3") ? OriginalGame.X3 : OriginalGame.X2;
        Environment.CurrentDirectory = Path.GetFullPath(args.Single(arg => arg.StartsWith("--content-root="))[15..]);
        using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
        dynamic init = new ExpandoObject();
        init.control = form;
        init.rendererDriver = driver;
        LevelDefinition level = LevelDefinition.FromResource("X1/Penguin", Assembly.Load("XSharpDemo"), "XSharp.Demo.Assets.Levels.Penguin.xlevel");
        if(args.Contains("--hotarion")) level = new HotarionLevel(level);
        if(args.Contains("--missile")) level=LevelDefinition.FromFile(Path.Combine(Environment.CurrentDirectory,"Assets/Levels/X1/05.xlevel"));
        if(args.Contains("--level-animation")) level=LevelDefinition.FromFile(Path.Combine(Environment.CurrentDirectory,"Assets/Levels/X2/08.xlevel"));
        if(args.Contains("--stage07-palette")) level=LevelDefinition.FromFile(Path.Combine(Environment.CurrentDirectory,"Assets/Levels/X2/07.xlevel"));
        BaseEngine.Initialize(typeof(ProbeEngine), (object) init,
            new IGameContentModule[] { new XSharp.Enemies.X1.X1EnemiesModule(), new XSharp.Objects.X1.X1ObjectsModule(), new XSharp.Bosses.X1.X1BossesModule(),
                new XSharp.Enemies.X2.X2EnemiesModule { EnableAclanda = args.Contains("--stage07-palette") }, new XSharp.Objects.X2.X2ObjectsModule() },
            new CampaignGameManager("native-sdl-smoke", [level], level.Id), engine =>
            {
                ((ProbeEngine)engine).Driver = driver;
                engine.ConsoleAutoConfig = false;
                foreach (string arg in args.Where(arg => arg.StartsWith("--asset-package=")))
                    engine.RegisterAssetAssembly(Assembly.LoadFrom(Path.GetFullPath(arg[16..])));
                if(args.Contains("--hotarion") || args.Contains("--missile"))
                {
                    engine.PlayerProfile=XSharp.Engine.Players.PlayerProfile.X1;
                    engine.PlayerBuster=XSharp.Engine.Players.BusterProfile.X1;
                    engine.UseOriginalObjectSlots=args.Contains("--original-object-slots");
                }
                else if(args.Contains("--crystal-hunter"))
                {
                    engine.PlayerProfile=XSharp.Engine.Players.PlayerProfile.X2;
                    engine.EquipArmor(ArmorParts.Arms,new(OriginalGame.X2));
                    engine.UseOriginalObjectSlots=args.Contains("--original-object-slots");
                }
                else
                {
                    NativePauseMenuSmoke.Configure(engine, game);
                    // The general X3 fixture adds a host extension pane. This
                    // regression targets the normal settings page instead.
                    if(args.Contains("--settings-reset"))engine.PauseMenu=engine.PauseMenu with{ExtensionPages=[]};
                }
            });
        var engine = (ProbeEngine) BaseEngine.Engine;
        void Tick(GameKeys keys)
        {
            engine.Input = keys;
            BaseEngine.RunSingleFrame();
        }
        for (int tick = 0; tick < 420; tick++)
            Tick(GameKeys.NONE);
        Require(engine.Device.Driver == driver && engine.Player.Alive, "Wrong driver or failed level startup.");
        engine.Player.Invincible = true;
        if(args.Contains("--missile")) return MissileSmoke.Run(engine,keys=>engine.Input=keys);
        if(args.Contains("--level-animation")) return LevelAnimationSmoke.Run(engine);
        if(args.Contains("--stage07-palette")) return X2Stage07PaletteSmoke.Run(engine);
        if(args.Contains("--hotarion"))
            return HotarionSmoke.Run(engine,keys=>engine.Input=keys,
                ()=>engine.Device.ReadPixels(768,672),callback=>engine.BeforePresent=callback);
        if(args.Contains("--settings-reset"))
        {
            var settingCues = new List<XSharp.Engine.Sound.NativeSoundRequest>();
            engine.NativeSoundRequested += cue => { if(cue.Source == nameof(XSharp.Engine.Entities.HUD.PauseSettingsHUD)) settingCues.Add(cue); };
            int CachedSounds() => ((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",Hidden)!.GetValue(engine)!).Count;
            int soundsBefore = CachedSounds();
            Tick(GameKeys.START);
            for(int i=0;i<240 && engine.NativePausePhase!=NativePauseMenuPhase.Active;i++)Tick(GameKeys.NONE);
            Tick(GameKeys.RWS);
            for(int i=0;i<40;i++)Tick(GameKeys.NONE);
            Tick(GameKeys.DOWN);Tick(GameKeys.NONE);Tick(GameKeys.SHOT);Tick(GameKeys.NONE);
            Require(settingCues.Count==2 && settingCues.All(c=>c.Game==game && c.Context=="Common" && !c.Loop && !c.Deduplicate),"Settings cues did not follow the menu profile or were repeated.");
            Require(settingCues[0].Command==(game==OriginalGame.X1?0x2C:0x1C) && settingCues[1].Command==(game==OriginalGame.X1?0x2D:0x1D),"Wrong settings cursor/arm-raise cue.");
            Require(engine.HasNativeSoundAssets(game),"Settings common audio was not precached.");
            Require(soundsBefore==CachedSounds(),"Settings interaction loaded audio after precache.");
            var hud=engine.Stage.GetMenuLayout("pause.settings").Elements.OfType<XSharp.Engine.Entities.HUD.PauseSettingsHUD>().Single();
            Require(hud.Open && hud.Section==2,"Graphics settings were not open before device reset.");
            int slide=hud.Slide,selection=hud.Selection;
            Require(typeof(BaseEngine).GetField("nativeSettingsFrame",Hidden)!.GetValue(engine)!=null,"Missing initial native settings skin.");
            typeof(BaseEngine).GetMethod("ResetDevice",Hidden)!.Invoke(engine,null);
            Require(typeof(BaseEngine).GetField("nativeSettingsFrame",Hidden)!.GetValue(engine)!=null,"Device reset lost the native settings frame and fell back to the generic menu.");
            Require(typeof(BaseEngine).GetField("nativeSettingsGlyphs",Hidden)!.GetValue(engine)!=null,"Device reset lost the native settings font.");
            Tick(GameKeys.NONE);
            Require(hud.Open && hud.Section==2 && hud.Slide==slide && hud.Selection==selection,"Device reset changed settings navigation.");
            Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{nativeSettingsReset=true,driver,game=game.ToString(),skinRetained=true,navigationRetained=true,muted=true,settingsSoundCues=settingCues.Select(c=>(int)c.Command).ToArray(),lateSoundPrecache=0}));
            engine.Dispose();return 0;
        }
        if(args.Contains("--crystal-hunter"))
        {
            string? capture=args.FirstOrDefault(a=>a.StartsWith("--capture="))?[10..];
            return CrystalHunterSmoke.Run(engine,keys=>engine.Input=keys,capture,callback=>engine.BeforePresent=callback);
        }
        if (args.Contains("--x2-giga-crush"))
            return X2GigaCrushSmoke.Run(engine, keys => engine.Input = keys, null);

        // Independent exhaustive five-bit RGB coverage, plus authored low bits.
        // Fill the prepared scene target; subsequent gameplay redraws it normally.
        var stage = (SdlTexture) typeof(BaseEngine).GetField("stageTexture", Hidden)!.GetValue(engine)!;
        uint[] colors = new uint[256 * 224];
        for (int i = 0; i < colors.Length; i++)
        {
            int r = i < 32768 ? (i >> 10 & 31) * 8 + (i >> 12 & 7) : i * 37 & 255;
            int g = i < 32768 ? (i >> 5 & 31) * 8 + (i >> 7 & 7) : i * 73 & 255;
            int b = i < 32768 ? (i & 31) * 8 + (i >> 2 & 7) : i * 19 & 255;
            colors[i] = 0xFF000000u | (uint) r << 16 | (uint) g << 8 | (uint) b;
        }
        var rectangle = stage.LockRectangle(discard: true);
        try
        {
            int[] row = new int[stage.Width];
            for (int y = 0; y < stage.Height; y++)
            {
                for (int x = 0; x < stage.Width; x++)
                    row[x] = unchecked((int) colors[y * 224 / stage.Height * 256 + x * 256 / stage.Width]);
                Marshal.Copy(row, 0, IntPtr.Add(rectangle.DataPointer, y * rectangle.Pitch), row.Length);
            }
        }
        finally { stage.UnlockRectangle(); }
        long brightnessPixels = 0, menuPixels = 0;
        var expected = new uint[colors.Length];
        for (int brightness = 0; brightness <= 15; brightness++)
        {
            engine.DrawIntensity(stage, brightness);
            var actual = engine.Device.ReadPixels(768, 672);
            colors.CopyTo(expected, 0);
            SnesMasterBrightness.Apply(expected, brightness);
            for (int y = 0; y < 224; y++)
                for (int x = 0; x < 256; x++)
                {
                    uint pixel = unchecked((uint) actual[(y * 3 + 1) * 768 + x * 3 + 1]);
                    Require(pixel == expected[y * 256 + x], $"{driver} brightness {brightness} mismatch at {x},{y}: {pixel:X8}/{expected[y * 256 + x]:X8}.");
                    brightnessPixels++;
                }
        }
        Tick(GameKeys.NONE);
        Tick(GameKeys.START);
        for (int tick = 0; engine.NativePausePhase != NativePauseMenuPhase.Active && tick < 96; tick++)
            Tick(GameKeys.NONE);
        Require(engine.Paused, "Native equipment failed to open.");
        long frame = engine.FrameCounter;
        var rng = engine.RNG.Value;
        var position = engine.Player.Origin;
        foreach (var size in new[] { new System.Drawing.Size(1280, 720), new System.Drawing.Size(600, 900), new System.Drawing.Size(768, 672) })
        {
            form.ClientSize = size;
            Tick(GameKeys.NONE);
            Tick(GameKeys.NONE);
            int[]? actual = null;
            engine.BeforePresent = () => actual = engine.Device.ReadPixels(size.Width, size.Height);
            Tick(GameKeys.NONE);
            engine.BeforePresent = null;
            var viewport = (uint[]?) typeof(BaseEngine).GetField("nativePauseViewportPixels", Hidden)!.GetValue(engine);
            int width = viewport == null ? 256 : (int) typeof(BaseEngine).GetField("nativePauseViewportWidth", Hidden)!.GetValue(engine)!;
            int height = viewport == null ? 224 : (int) typeof(BaseEngine).GetField("nativePauseViewportHeight", Hidden)!.GetValue(engine)!;
            viewport ??= (uint[]) typeof(BaseEngine).GetField("nativePausePixels", Hidden)!.GetValue(engine)!;
            Require(actual != null, "Missing pre-Present scene capture.");
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    int sx = (int) ((x + 0.5) * size.Width / width), sy = (int) ((y + 0.5) * size.Height / height);
                    uint pixel = unchecked((uint) actual![sy * size.Width + sx]);
                    Require(pixel == viewport[y * width + x], $"{driver}/{game} {size.Width}x{size.Height} texel {x},{y}: {pixel:X8}/{viewport[y * width + x]:X8}.");
                    menuPixels++;
                }
            Require(engine.FrameCounter == frame && engine.RNG.Value == rng && engine.Player.Origin == position, "Resize advanced paused simulation.");
        }
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(writer);
        Tick(GameKeys.DOWN);
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Tick(GameKeys.NONE);
        Tick(GameKeys.START);
        bool faded = false;
        for (int tick = 0; engine.Paused && tick < 128; tick++)
        {
            Tick(GameKeys.NONE);
            faded |= (bool) typeof(BaseEngine).GetField("nativePauseStageBrightnessApplied", Hidden)!.GetValue(engine)!;
        }
        Require(!engine.Paused && faded && engine.FrameCounter == frame + 1, "Native return missed its exact postprocess or advanced gameplay early.");
        Console.WriteLine($"{driver}/{game}: {brightnessPixels} exact intensity pixels, {menuPixels} exact responsive menu texels, live resize/device reload, saved menu, frozen simulation and native scene fade passed (muted).");
        return 0;
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private sealed class HotarionLevel(LevelDefinition inner) : LevelDefinition(inner.Id,inner.OpenPackage)
    {
        public override void OnLoaded(BaseEngine engine)
        {
            inner.OnLoaded(engine);engine.PrecacheEntityAssets<XSharp.Enemies.X1.Hotarion>();
        }
    }

    private sealed class ProbeEngine : SdlEngine
    {
        internal string Driver { get; set; } = "direct3d11";
        protected override string RendererDriver => Driver;
        public GameKeys Input
        {
            get; set;
        }
        public Action? BeforePresent
        {
            get; set;
        }
        protected override void Initialize(dynamic initializers)
        {
            Driver = initializers.rendererDriver;
            base.Initialize((object) initializers);
        }
        protected override GameKeys ReadFrameInput(out bool nextFrame)
        {
            nextFrame = true;
            return Input;
        }
        protected override XSharp.Engine.Sound.SoundChannel CreateSoundChannel(float volume = 1)
        {
            return new XSharp.Engine.Sound.NAudioSoundChannel(volume) { Muted = true };
        }

        protected override void Present()
        {
            BeforePresent?.Invoke();
            base.Present();
        }
        public void DrawIntensity(ITexture texture, int brightness)
        {
            SetRenderTarget(0, null!);
            Clear(Color.Black);
            TryDrawTextureWithSnesBrightness(texture, brightness);
        }
    }
}
