using System.Diagnostics;
using System.Configuration;
using System.Globalization;
using System.Dynamic;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Sound;
using XSharp.Engine.Graphics;
using XSharp.Engine.Input;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Color = XSharp.Graphics.Color;

internal static class VideoTimingSmoke
{
    private sealed class Metrics
    {
        internal long RenderTicks, PresentTicks, LogicTicks, DiscoveryTicks, DiscoveryCalls, DiscoveryMax;
        internal long StopTicks, InitTicks, PlayTicks, PlayCalls, TargetTicks;
        internal long SceneVertices, MeshTicks, SceneDrawTicks;

        internal void SampleScenes(BaseEngine engine)
        {
            if (engine is not SdlEngine sdl) return;
            SceneVertices = sdl.Device.SceneVertices;
            MeshTicks = sdl.Device.SceneMeshTicks;
            SceneDrawTicks = sdl.Device.SceneDrawTicks;
        }

        internal object SceneCosts(Metrics start, int frames)
        {
            double Ms(long ticks) => ticks * 1000.0 / Stopwatch.Frequency / frames;
            return new
            {
                sceneVertices = (SceneVertices - start.SceneVertices) / frames,
                meshMs = Ms(MeshTicks - start.MeshTicks),
                sceneDrawMs = Ms(SceneDrawTicks - start.SceneDrawTicks),
                targetMs = Ms(TargetTicks - start.TargetTicks)
            };
        }
        internal long AudioTicks => StopTicks + InitTicks + PlayTicks;
        internal bool Traverse;
        private int inputIndex;

        internal XSharp.Engine.Keys Input(XSharp.Engine.Keys polled)
        {
            if (!Traverse) return polled;
            int step = inputIndex++ % 96;
            var keys = XSharp.Engine.Keys.RIGHT;
            if (step < 30) keys |= XSharp.Engine.Keys.DASH;
            if (step is >= 8 and < 38) keys |= XSharp.Engine.Keys.JUMP;
            if (step % 16 == 0) keys |= XSharp.Engine.Keys.SHOT;
            return keys;
        }

        internal Metrics Copy() => (Metrics)MemberwiseClone();
    }
    private sealed class TimedChannel(float volume, Metrics timing) : NAudioSoundChannel(volume)
    {
        public override void StopPlayer()
        {
            long start = Stopwatch.GetTimestamp();
            try { base.StopPlayer(); }
            finally { timing.StopTicks += Stopwatch.GetTimestamp() - start; }
        }

        protected override void Init(ISoundStream stream)
        {
            long start = Stopwatch.GetTimestamp();
            try { base.Init(stream); }
            finally { timing.InitTicks += Stopwatch.GetTimestamp() - start; }
        }

        protected override void Play()
        {
            long start = Stopwatch.GetTimestamp();
            timing.PlayCalls++;
            try { base.Play(); }
            finally { timing.PlayTicks += Stopwatch.GetTimestamp() - start; }
        }
    }

    private sealed class TimedControllers(IJoystickProvider source, Metrics timing) : IJoystickProvider
    {
        public IReadOnlyList<JoystickDevice> GetDevices()
        {
            long start = Stopwatch.GetTimestamp();
            try { return source.GetDevices(); }
            finally
            {
                long elapsed = Stopwatch.GetTimestamp() - start;
                timing.DiscoveryTicks += elapsed; timing.DiscoveryCalls++;
                timing.DiscoveryMax = System.Math.Max(timing.DiscoveryMax, elapsed);
            }
        }
        public IJoystick Open(JoystickDevice device) => source.Open(device);
    }
    private interface ITimed { Metrics Timing { get; } }
    private sealed class D3D9 : DX9Engine, ITimed
    {
        public Metrics Timing { get; } = new();
        protected override XSharp.Engine.Keys ReadFrameInput(out bool nextFrame)
            => Timing.Input(base.ReadFrameInput(out nextFrame));
        protected override IJoystickProvider CreateJoystickProvider() => new TimedControllers(base.CreateJoystickProvider(), Timing);
        protected override SoundChannel CreateSoundChannel(float volume) => new TimedChannel(volume, Timing) { Muted=true };
        protected override bool OnFrame()
        { long start=Stopwatch.GetTimestamp();try{return base.OnFrame();}finally{Timing.LogicTicks+=Stopwatch.GetTimestamp()-start;} }
        protected override void SetRenderTarget(int level, IRenderTarget target)
        { long start=Stopwatch.GetTimestamp();try{base.SetRenderTarget(level,target);}finally{Timing.TargetTicks+=Stopwatch.GetTimestamp()-start;} }
        protected override void Present()
        { long start=Stopwatch.GetTimestamp();try{base.Present();}finally{Timing.PresentTicks+=Stopwatch.GetTimestamp()-start;} }
        public override void Render(IRenderTarget target)
        { long start=Stopwatch.GetTimestamp();try{base.Render(target);}finally{Timing.RenderTicks+=Stopwatch.GetTimestamp()-start;} }
    }
    private abstract class TimedSdl : SdlEngine, ITimed
    {
        public Metrics Timing { get; } = new();
        protected override XSharp.Engine.Keys ReadFrameInput(out bool nextFrame)
            => Timing.Input(base.ReadFrameInput(out nextFrame));
        protected override IJoystickProvider CreateJoystickProvider() => new TimedControllers(base.CreateJoystickProvider(), Timing);
        protected override SoundChannel CreateSoundChannel(float volume) => new TimedChannel(volume, Timing) { Muted=true };
        protected override bool OnFrame()
        { long start=Stopwatch.GetTimestamp();try{return base.OnFrame();}finally{Timing.LogicTicks+=Stopwatch.GetTimestamp()-start;} }
        protected override void SetRenderTarget(int level, IRenderTarget target)
        { long start=Stopwatch.GetTimestamp();try{base.SetRenderTarget(level,target);}finally{Timing.TargetTicks+=Stopwatch.GetTimestamp()-start;} }
        protected override void Present()
        { long start=Stopwatch.GetTimestamp();try{base.Present();}finally{Timing.PresentTicks+=Stopwatch.GetTimestamp()-start;} }
        public override void Render(IRenderTarget target)
        { long start=Stopwatch.GetTimestamp();try{base.Render(target);}finally{Timing.RenderTicks+=Stopwatch.GetTimestamp()-start;} }
    }
    private sealed class D3D11 : TimedSdl { protected override string RendererDriver => "direct3d11"; }
    private sealed class GL : TimedSdl { protected override string RendererDriver => "opengl"; }
    private sealed class Probe : Entity
    {
        public Probe() { }
        internal int Completed;
        protected override Box GetHitbox()=>Box.EMPTY_BOX;
        protected override void OnCreate(){base.OnCreate();CheckTouchingEntities=false;}
        protected override void OnPostThink(){base.OnPostThink();Completed++;}
    }
    internal static int Run(string[] args)
    {
        string driver=args.Single(a=>a.StartsWith("--video-timing="))[15..];
        if(args.Contains("--discover-gpus"))
        {
            var routes=XSharp.DesktopGraphicsDevices.Discover();
            Console.WriteLine(JsonSerializer.Serialize(new{devices=routes,automatic=GraphicsSelectionPolicy.Select("auto","auto",routes)}));
            return 0;
        }
        string? devicePreference=args.FirstOrDefault(a=>a.StartsWith("--graphics-device="))?[18..];
        string? deviceSnapshot=args.FirstOrDefault(a=>a.StartsWith("--timing-devices="))?[17..];
        var devices=devicePreference==null?Array.Empty<GraphicsDeviceInfo>():deviceSnapshot==null?XSharp.DesktopGraphicsDevices.Discover().ToArray():
            JsonSerializer.Deserialize<GraphicsDeviceInfo[]>(JsonDocument.Parse(File.ReadAllText(deviceSnapshot)).RootElement.GetProperty("devices").GetRawText())!;
        int frames=args.FirstOrDefault(a=>a.StartsWith("--timing-frames=")) is {} f?int.Parse(f[16..]):120;
        if(frames is <30 or >600)throw new ArgumentOutOfRangeException(nameof(frames));
        Environment.CurrentDirectory=Path.GetFullPath(args.Single(a=>a.StartsWith("--content-root="))[15..]);
        string? timingLevel=args.FirstOrDefault(a=>a.StartsWith("--timing-level="))?[15..];
        string? hostConfig=args.FirstOrDefault(a=>a.StartsWith("--timing-host-config="))?[21..];
        ushort checkpoint=ushort.Parse(args.FirstOrDefault(a=>a.StartsWith("--timing-checkpoint="))?[20..]??"0");
        using var form=new SharpDX.Windows.RenderForm{ClientSize=timingLevel==null && !args.Contains("--timing-demo-size") ? new System.Drawing.Size(768,672) : new System.Drawing.Size((int)Consts.DEFAULT_CLIENT_WIDTH, (int)Consts.DEFAULT_CLIENT_HEIGHT),ShowInTaskbar=false};
        dynamic init=new ExpandoObject();init.control=form;
        var level=timingLevel==null?LevelDefinition.FromResource("video-test",Assembly.Load("XSharpDemo"),"XSharp.Demo.Assets.Levels.Penguin.xlevel"):LevelDefinition.FromFile(Path.GetFullPath(timingLevel));
        void Initialize(string name, string? driverPreference = null, string? selectedDevice = null)
        {
        Type type=name switch{"direct3d9"=>typeof(D3D9),"direct3d11"=>typeof(D3D11),"opengl"=>typeof(GL),_=>throw new ArgumentException("Unknown video driver.")};
        var modules=new List<XSharp.Engine.Content.IGameContentModule>{new XSharp.Enemies.X1.X1EnemiesModule(),new XSharp.Objects.X1.X1ObjectsModule(),new XSharp.Bosses.X1.X1BossesModule()};
        if (timingLevel != null)
            modules = XSharp.LevelSandbox.SandboxContent.CreateModules().ToList();
        BaseEngine.Initialize(type,(object)init,modules,
            timingLevel==null?(GameManager)new DemoGameManager("video-test",level):new LevelTestGameManager(level){InitialCheckpoint=checkpoint},host=>
            {
                host.ConsoleAutoConfig=false;host.PlayerGodMode=true;host.ConfirmGraphicsRestart=_=>true;
                if(devicePreference!=null)host.ConfigureGraphicsPreferences(driverPreference ?? GraphicsDriverNames.Normalize(name),selectedDevice ?? devicePreference,devices);
                host.RegisterAssetAssembly(Assembly.Load("XSharp.Assets.X1"));
                if(timingLevel==null)XSharp.Demo.PenguinDemoConfiguration.ConfigurePlayer(host);
                else
                {
                    foreach (string game in new[] { "X2", "X3" })
                    {
                        string path = Path.Combine(Environment.CurrentDirectory, $"XSharp.Assets.{game}.dll");
                        if (File.Exists(path))
                            host.RegisterAssetAssembly(Assembly.LoadFrom(path));
                    }
                }
            });
        }
        Initialize(driver);
        var engine=BaseEngine.Engine;
        bool window=args.Contains("--timing-window");
        if(window)form.Show();
        if(hostConfig!=null)
        {
            var config=ConfigurationManager.OpenMappedExeConfiguration(new ExeConfigurationFileMap{ExeConfigFilename=Path.GetFullPath(hostConfig)},ConfigurationUserLevel.None);
            var adapter=engine is SdlEngine?typeof(SdlEngine):typeof(DX9Engine);
            adapter.GetMethod("LoadConfig",BindingFlags.Instance|BindingFlags.NonPublic,null,[typeof(Configuration)],null)!.Invoke(engine,[config]);
        }
        for(int i=0;i<420;i++)BaseEngine.RunSingleFrame();
        if(args.FirstOrDefault(a=>a.StartsWith("--timing-position=")) is {} position)
        {
            var parts=position[18..].Split(',').Select(v=>double.Parse(v,CultureInfo.InvariantCulture)).ToArray();
            engine.Player.Origin=new Vector(parts[0],parts[1]);
            for(int i=0;i<60;i++)BaseEngine.RunSingleFrame();
        }
        if(args.Contains("--graphics-restart"))return GraphicsRestartSmoke.Run((name, preference, device)=>Initialize(name switch{"dx9"=>"direct3d9","dx11"=>"direct3d11","gl"=>"opengl",_=>throw new ArgumentException(name)},preference,device));
        Probe probe=engine.Entities.Create<Probe>();probe.Spawn();BaseEngine.RunSingleFrame();
        var render=typeof(BaseEngine).GetMethod("Render",BindingFlags.Instance|BindingFlags.NonPublic,null,Type.EmptyTypes,null)!;
        var results=new List<object>();
        var timing = ((ITimed)engine).Timing;
        timing.Traverse = args.Contains("--timing-traverse");
        bool fadeStress=args.Contains("--timing-fades");
        int fadeTick=0;
        var exceptions=new System.Collections.Concurrent.ConcurrentDictionary<string,int>();
        EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> onException=(_,e)=>exceptions.AddOrUpdate(e.Exception.GetType().FullName!,1,(_,n)=>n+1);
        AppDomain.CurrentDomain.FirstChanceException+=onException;
        try
        {
            foreach(bool enabled in new[]{false,true,false})
            {
                if(args.Contains("--timing-notification"))
                {
                    engine.ShowInfoMessage("Camera constraints deactivated.", 100000, 50000);
                    typeof(BaseEngine).GetField("infoMessageStartTime",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(engine,DateTimeOffset.Now.ToUnixTimeMilliseconds()-60000);
                }
                long musicRevision=engine.GetSoundChannelByIndex(3).PlaybackRevision;
                engine.Console.Enqueue("r_vsync "+(enabled?"1":"0"));engine.Console.Flush();
                for(int i=0;i<10;i++)Step();
                if(engine.ActiveVerticalSync!=enabled)throw new InvalidOperationException("Presentation mode was not applied.");
                if(engine.GetSoundChannelByIndex(3).PlaybackRevision!=musicRevision)
                    throw new InvalidOperationException("Changing VSync restarted stage music.");
                var startX = engine.Player.Origin.X.RawValue;
                if (engine is SdlEngine sdl) sdl.Device.MeasureScenes = true;
                timing.SampleScenes(engine);
                var timingStart=timing.Copy();
                var watch=Stopwatch.StartNew();
                long startFrame=engine.FrameCounter;
                int presentations=0;
                var samples=new List<double>();
                var slowFrames=new List<object>();
                double maxAudioMs=0, maxStopMs=0, maxInitMs=0, maxPlayMs=0;
                long allocated=GC.GetTotalAllocatedBytes();
                do
                {
                    var previousTiming=timing.Copy();
                    long pixels=(engine as SdlEngine)?.Device.PixelConversionCount??0;
                    long textures=(engine as SdlEngine)?.Device.TextureCreationCount??0;
                    var pause=GC.GetTotalPauseDuration();
                    int gen0=GC.CollectionCount(0),gen1=GC.CollectionCount(1),gen2=GC.CollectionCount(2);
                    long stamp=Stopwatch.GetTimestamp();Step();double elapsed=(Stopwatch.GetTimestamp()-stamp)*1000.0/Stopwatch.Frequency;
                    timing.SampleScenes(engine);
                    samples.Add(elapsed);presentations++;
                    double stopMs=(timing.StopTicks-previousTiming.StopTicks)*1000.0/Stopwatch.Frequency;
                    double initMs=(timing.InitTicks-previousTiming.InitTicks)*1000.0/Stopwatch.Frequency;
                    double playMs=(timing.PlayTicks-previousTiming.PlayTicks)*1000.0/Stopwatch.Frequency;
                    maxStopMs=System.Math.Max(maxStopMs,stopMs);
                    maxInitMs=System.Math.Max(maxInitMs,initMs);
                    maxPlayMs=System.Math.Max(maxPlayMs,playMs);
                    maxAudioMs=System.Math.Max(maxAudioMs,stopMs+initMs+playMs);
                    if(elapsed>40 && slowFrames.Count<32)
                        slowFrames.Add(new{frame=engine.FrameCounter,ms=elapsed,scenes=timing.SceneCosts(previousTiming, 1),
                            renderMs=(timing.RenderTicks-previousTiming.RenderTicks)*1000.0/Stopwatch.Frequency,
                            logicMs=(timing.LogicTicks-previousTiming.LogicTicks)*1000.0/Stopwatch.Frequency,
                            presentMs=(timing.PresentTicks-previousTiming.PresentTicks)*1000.0/Stopwatch.Frequency,
                            audioMs=stopMs+initMs+playMs,stopMs,initMs,playMs,
                            convertedPixels=((engine as SdlEngine)?.Device.PixelConversionCount??0)-pixels,
                            createdTextures=((engine as SdlEngine)?.Device.TextureCreationCount??0)-textures,
                            gcPauseMs=(GC.GetTotalPauseDuration()-pause).TotalMilliseconds,
                            gc0=GC.CollectionCount(0)-gen0,gc1=GC.CollectionCount(1)-gen1,gc2=GC.CollectionCount(2)-gen2});
                }
                while(presentations<frames || watch.Elapsed.TotalSeconds<2);
                watch.Stop();
                double fps=presentations/watch.Elapsed.TotalSeconds;
                long updates=engine.FrameCounter-startFrame;
                double simulationHz=updates/watch.Elapsed.TotalSeconds;
                double Ms(long ticks)=>ticks*1000.0/Stopwatch.Frequency/presentations;
                for (int channel = 0; engine.GetSoundChannelByIndex(channel) is NAudioSoundChannel output; channel++)
                    if (output.LastPlaybackException is { } failure)
                        throw new InvalidOperationException($"Audio channel {channel} failed during video timing.", failure);
                var costs=new{scenes=timing.SceneCosts(timingStart, presentations),playCalls=timing.PlayCalls-timingStart.PlayCalls,audioMs=Ms(timing.AudioTicks-timingStart.AudioTicks),renderMs=Ms(timing.RenderTicks-timingStart.RenderTicks),presentMs=Ms(timing.PresentTicks-timingStart.PresentTicks),logicalMs=Ms(timing.LogicTicks-timingStart.LogicTicks),controllerDiscoveryMs=Ms(timing.DiscoveryTicks-timingStart.DiscoveryTicks),discoveryCalls=timing.DiscoveryCalls-timingStart.DiscoveryCalls,discoveryMaxMs=timing.DiscoveryMax*1000.0/Stopwatch.Frequency};
                samples.Sort();
                var latency=new{maxAudioMs,maxStopMs,maxInitMs,maxPlayMs,maxMs=samples[^1],p95Ms=samples[(int)((samples.Count-1)*0.95)],allocatedBytesPerFrame=(GC.GetTotalAllocatedBytes()-allocated)/presentations,slowFrames};
                results.Add(new{vsync=enabled,startX,endX=engine.Player.Origin.X.RawValue,frames=presentations,seconds=watch.Elapsed.TotalSeconds,fps,completedUpdates=updates,simulationHz,costs,latency});
                Console.WriteLine(JsonSerializer.Serialize(new{driver,vsync=enabled,fps,simulationHz,costs,latency}));
                if (!enabled && updates != presentations)
                    throw new InvalidOperationException($"Software pacing lost updates: {updates} updates for {presentations} frames.");
                if(args.Contains("--require-timed-rate")&&!enabled&&(fps<57||fps>61))
                    throw new InvalidOperationException($"Unpaced or slow non-VSync rate: {fps:F3} FPS.");
                if(args.Contains("--require-timed-rate")&&(simulationHz<57||simulationHz>62))
                    throw new InvalidOperationException($"Simulation followed the display instead of 60 Hz: {simulationHz:F3}.");
            }
            var synthetic=new List<object>();
            timing.Traverse = false;
            engine.VerticalSync=false;Step();
            var scheduler=typeof(BaseEngine).GetField("simulationClock",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(engine)!;
            var scheduledRender=typeof(BaseEngine).GetMethod("RenderVideoFrame",BindingFlags.Instance|BindingFlags.NonPublic)!;
            foreach(int refresh in args.Contains("--timing-skip-synthetic")?Array.Empty<int>():new[]{30,75,144,165})
            {
                scheduler.GetType().GetMethod("Reset")!.Invoke(scheduler,null);
                long beforeFrame=engine.FrameCounter;
                int before=probe.Completed;
                for(int i=0;i<=refresh;i++)
                {
                    long frame=engine.FrameCounter;ushort rng=engine.RNG.Value;
                    scheduledRender.Invoke(engine,[(long)i*Stopwatch.Frequency/refresh]);
                    if(engine.FrameCounter==frame && engine.RNG.Value!=rng)
                        throw new InvalidOperationException("A repeated presentation advanced RNG.");
                }
                long updates=engine.FrameCounter-beforeFrame;
                if(updates!=System.Math.Min(60,refresh)+1 || probe.Completed-before!=updates)
                    throw new InvalidOperationException($"Refresh {refresh} changed simulation updates: {updates}.");
                synthetic.Add(new{refresh,updates,partialUpdates=0});
            }
            var gpu=(engine as SdlEngine)?.Device;
            if(fadeStress && !args.Contains("--timing-allow-cpu-fades") && gpu!=null && (!gpu.SupportsColorLookup || gpu.RenderTargetReadbackCount!=0 || gpu.ColorLookupDrawCount<30))
                throw new InvalidOperationException("Scene fades bypassed GPU composition or read the scene back to the CPU.");
            Console.WriteLine(JsonSerializer.Serialize(new{videoTiming=true,driver,device=engine.ActiveGraphicsDevice,defaultVSync=Consts.VSYNC,results,synthetic,exceptions,focused=engine.IsFocused(),debugger=Debugger.IsAttached,window,muted=true,partialUpdates=0,
                fadeStress,gpuColorLookup=gpu?.SupportsColorLookup,sceneReadbacks=gpu?.RenderTargetReadbackCount,lookupDraws=gpu?.ColorLookupDrawCount,
                processBits=IntPtr.Size*8,configuration=typeof(VideoTimingSmoke).Assembly.GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration}));
            return 0;
        }
        finally{AppDomain.CurrentDomain.FirstChanceException-=onException;engine.Dispose();}
        void Step()
        {
            if(fadeStress)
            {
                engine.FadingControl.Reset();
                int step=fadeTick++ % 96;
                float amount=(step % 32)/31f;
                engine.FadingControl.FadingColor=step<32?Color.Black:Color.White;
                engine.FadingControl.FadingLevel=step<64?new XSharp.Math.Geometry.Vector4(amount,amount,amount,0):XSharp.Math.Geometry.Vector4.Zero;
                engine.SceneBrightness=step<64?15:step%16;
            }
            int before=probe.Completed;
            long beforeFrame=engine.FrameCounter;
            if(window){Application.DoEvents();SDL2.SDL.SDL_PumpEvents();}
            render.Invoke(engine,null);
            if(engine.FrameCounter-beforeFrame>1 || probe.Completed-before!=engine.FrameCounter-beforeFrame)
                throw new InvalidOperationException("A presentation update discarded or duplicated entity PostThink.");
        }
    }
}
