using System.Diagnostics;
using System.Dynamic;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class VideoTimingSmoke
{
    private sealed class D3D9 : DX9Engine
    { protected override SoundChannel CreateSoundChannel(float volume) => new NAudioSoundChannel(volume) { Muted=true }; }
    private sealed class D3D11 : SdlEngine
    {
        protected override string RendererDriver => "direct3d11";
        protected override SoundChannel CreateSoundChannel(float volume) => new NAudioSoundChannel(volume) { Muted=true };
    }
    private sealed class GL : SdlEngine
    {
        protected override string RendererDriver => "opengl";
        protected override SoundChannel CreateSoundChannel(float volume) => new NAudioSoundChannel(volume) { Muted=true };
    }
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
        int frames=args.FirstOrDefault(a=>a.StartsWith("--timing-frames=")) is {} f?int.Parse(f[16..]):120;
        if(frames is <30 or >600)throw new ArgumentOutOfRangeException(nameof(frames));
        Environment.CurrentDirectory=Path.GetFullPath(args.Single(a=>a.StartsWith("--content-root="))[15..]);
        using var form=new Form{ClientSize=new System.Drawing.Size(768,672),ShowInTaskbar=false};
        dynamic init=new ExpandoObject();init.control=form;
        var level=LevelDefinition.FromResource("video-test",Assembly.Load("XSharpDemo"),"XSharp.Demo.Assets.Levels.Penguin.xlevel");
        Type type=driver switch{"direct3d9"=>typeof(D3D9),"direct3d11"=>typeof(D3D11),"opengl"=>typeof(GL),_=>throw new ArgumentException("Unknown video driver.")};
        BaseEngine.Initialize(type,(object)init,[new XSharp.Enemies.X1.X1EnemiesModule(),new XSharp.Objects.X1.X1ObjectsModule(),new XSharp.Bosses.X1.X1BossesModule()],
            new DemoGameManager("video-test",level),host=>
            {
                host.ConsoleAutoConfig=false;host.PlayerGodMode=true;
                host.RegisterAssetAssembly(Assembly.Load("XSharp.Assets.X1"));
                XSharp.Demo.PenguinDemoConfiguration.ConfigurePlayer(host);
            });
        var engine=BaseEngine.Engine;
        for(int i=0;i<420;i++)BaseEngine.RunSingleFrame();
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
                var watch=Stopwatch.StartNew();
                long startFrame=engine.FrameCounter;
                int presentations=0;
                do { Step();presentations++; }
                while(presentations<frames || watch.Elapsed.TotalSeconds<2);
                watch.Stop();
                double fps=presentations/watch.Elapsed.TotalSeconds;
                long updates=engine.FrameCounter-startFrame;
                double simulationHz=updates/watch.Elapsed.TotalSeconds;
                results.Add(new{vsync=enabled,frames=presentations,seconds=watch.Elapsed.TotalSeconds,fps,completedUpdates=updates,simulationHz});
                Console.WriteLine(JsonSerializer.Serialize(new{driver,vsync=enabled,fps,simulationHz}));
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
            Console.WriteLine(JsonSerializer.Serialize(new{videoTiming=true,driver,defaultVSync=Consts.VSYNC,results,synthetic,muted=true,partialUpdates=0}));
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
