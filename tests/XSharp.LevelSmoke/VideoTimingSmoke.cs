using System.Diagnostics;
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

internal static class VideoTimingSmoke
{
    private sealed class Metrics
    {
        internal long RenderTicks, PresentTicks, LogicTicks, DiscoveryTicks, DiscoveryCalls, DiscoveryMax;
        internal Metrics Copy() => (Metrics)MemberwiseClone();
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
        protected override IJoystickProvider CreateJoystickProvider() => new TimedControllers(base.CreateJoystickProvider(), Timing);
        protected override SoundChannel CreateSoundChannel(float volume) => new NAudioSoundChannel(volume) { Muted=true };
        protected override bool OnFrame()
        { long start=Stopwatch.GetTimestamp();try{return base.OnFrame();}finally{Timing.LogicTicks+=Stopwatch.GetTimestamp()-start;} }
        protected override void Present()
        { long start=Stopwatch.GetTimestamp();try{base.Present();}finally{Timing.PresentTicks+=Stopwatch.GetTimestamp()-start;} }
        public override void Render(IRenderTarget target)
        { long start=Stopwatch.GetTimestamp();try{base.Render(target);}finally{Timing.RenderTicks+=Stopwatch.GetTimestamp()-start;} }
    }
    private abstract class TimedSdl : SdlEngine, ITimed
    {
        public Metrics Timing { get; } = new();
        protected override IJoystickProvider CreateJoystickProvider() => new TimedControllers(base.CreateJoystickProvider(), Timing);
        protected override SoundChannel CreateSoundChannel(float volume) => new NAudioSoundChannel(volume) { Muted=true };
        protected override bool OnFrame()
        { long start=Stopwatch.GetTimestamp();try{return base.OnFrame();}finally{Timing.LogicTicks+=Stopwatch.GetTimestamp()-start;} }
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
        var devices=devicePreference==null?Array.Empty<GraphicsDeviceInfo>():XSharp.DesktopGraphicsDevices.Discover().ToArray();
        int frames=args.FirstOrDefault(a=>a.StartsWith("--timing-frames=")) is {} f?int.Parse(f[16..]):120;
        if(frames is <30 or >600)throw new ArgumentOutOfRangeException(nameof(frames));
        Environment.CurrentDirectory=Path.GetFullPath(args.Single(a=>a.StartsWith("--content-root="))[15..]);
        using var form=new Form{ClientSize=new System.Drawing.Size(768,672),ShowInTaskbar=false};
        dynamic init=new ExpandoObject();init.control=form;
        var level=LevelDefinition.FromResource("video-test",Assembly.Load("XSharpDemo"),"XSharp.Demo.Assets.Levels.Penguin.xlevel");
        void Initialize(string name, string? driverPreference = null, string? selectedDevice = null)
        {
        Type type=name switch{"direct3d9"=>typeof(D3D9),"direct3d11"=>typeof(D3D11),"opengl"=>typeof(GL),_=>throw new ArgumentException("Unknown video driver.")};
        BaseEngine.Initialize(type,(object)init,[new XSharp.Enemies.X1.X1EnemiesModule(),new XSharp.Objects.X1.X1ObjectsModule(),new XSharp.Bosses.X1.X1BossesModule()],
            new DemoGameManager("video-test",level),host=>
            {
                host.ConsoleAutoConfig=false;host.PlayerGodMode=true;host.ConfirmGraphicsRestart=_=>true;
                if(devicePreference!=null)host.ConfigureGraphicsPreferences(driverPreference ?? GraphicsDriverNames.Normalize(name),selectedDevice ?? devicePreference,devices);
                host.RegisterAssetAssembly(Assembly.Load("XSharp.Assets.X1"));
                XSharp.Demo.PenguinDemoConfiguration.ConfigurePlayer(host);
            });
        }
        Initialize(driver);
        var engine=BaseEngine.Engine;
        for(int i=0;i<420;i++)BaseEngine.RunSingleFrame();
        if(args.Contains("--graphics-restart"))return GraphicsRestartSmoke.Run((name, preference, device)=>Initialize(name switch{"dx9"=>"direct3d9","dx11"=>"direct3d11","gl"=>"opengl",_=>throw new ArgumentException(name)},preference,device));
        Probe probe=engine.Entities.Create<Probe>();probe.Spawn();BaseEngine.RunSingleFrame();
        var render=typeof(BaseEngine).GetMethod("Render",BindingFlags.Instance|BindingFlags.NonPublic,null,Type.EmptyTypes,null)!;
        var results=new List<object>();
        try
        {
            foreach(bool enabled in new[]{false,true,false})
            {
                long musicRevision=engine.GetSoundChannelByIndex(3).PlaybackRevision;
                engine.Console.Enqueue("r_vsync "+(enabled?"1":"0"));engine.Console.Flush();
                for(int i=0;i<10;i++)Step();
                if(engine.ActiveVerticalSync!=enabled)throw new InvalidOperationException("Presentation mode was not applied.");
                if(engine.GetSoundChannelByIndex(3).PlaybackRevision!=musicRevision)
                    throw new InvalidOperationException("Changing VSync restarted stage music.");
                var timing=((ITimed)engine).Timing;
                var timingStart=timing.Copy();
                var watch=Stopwatch.StartNew();
                long startFrame=engine.FrameCounter;
                int presentations=0;
                do { Step();presentations++; }
                while(presentations<frames || watch.Elapsed.TotalSeconds<2);
                watch.Stop();
                double fps=presentations/watch.Elapsed.TotalSeconds;
                long updates=engine.FrameCounter-startFrame;
                double simulationHz=updates/watch.Elapsed.TotalSeconds;
                double Ms(long ticks)=>ticks*1000.0/Stopwatch.Frequency/presentations;
                var costs=new{renderMs=Ms(timing.RenderTicks-timingStart.RenderTicks),presentMs=Ms(timing.PresentTicks-timingStart.PresentTicks),logicalMs=Ms(timing.LogicTicks-timingStart.LogicTicks),controllerDiscoveryMs=Ms(timing.DiscoveryTicks-timingStart.DiscoveryTicks),discoveryCalls=timing.DiscoveryCalls-timingStart.DiscoveryCalls,discoveryMaxMs=timing.DiscoveryMax*1000.0/Stopwatch.Frequency};
                results.Add(new{vsync=enabled,frames=presentations,seconds=watch.Elapsed.TotalSeconds,fps,completedUpdates=updates,simulationHz,costs});
                Console.WriteLine(JsonSerializer.Serialize(new{driver,vsync=enabled,fps,simulationHz,costs}));
                if(args.Contains("--require-timed-rate")&&!enabled&&(fps<57||fps>61))
                    throw new InvalidOperationException($"Unpaced or slow non-VSync rate: {fps:F3} FPS.");
                if(args.Contains("--require-timed-rate")&&(simulationHz<57||simulationHz>62))
                    throw new InvalidOperationException($"Simulation followed the display instead of 60 Hz: {simulationHz:F3}.");
            }
            var synthetic=new List<object>();
            engine.VerticalSync=false;Step();
            var scheduler=typeof(BaseEngine).GetField("simulationClock",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(engine)!;
            var scheduledRender=typeof(BaseEngine).GetMethod("RenderVideoFrame",BindingFlags.Instance|BindingFlags.NonPublic)!;
            foreach(int refresh in new[]{30,75,144,165})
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
                if(updates!=61 || probe.Completed-before!=updates)
                    throw new InvalidOperationException($"Refresh {refresh} changed simulation updates: {updates}.");
                synthetic.Add(new{refresh,updates,partialUpdates=0});
            }
            Console.WriteLine(JsonSerializer.Serialize(new{videoTiming=true,driver,device=engine.ActiveGraphicsDevice,defaultVSync=Consts.VSYNC,results,synthetic,muted=true,partialUpdates=0}));
            return 0;
        }
        finally{engine.Dispose();}
        void Step()
        {
            int before=probe.Completed;
            long beforeFrame=engine.FrameCounter;
            render.Invoke(engine,null);
            if(probe.Completed-before!=engine.FrameCounter-beforeFrame)
                throw new InvalidOperationException("A presentation update discarded or duplicated entity PostThink.");
        }
    }
}
