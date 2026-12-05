using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using Keys = XSharp.Engine.Keys;

internal static class StrikeChainSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, string? capturePath, Action<Action?> beforePresent)
    {
        static void Require(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
        void Tick(Keys keys = Keys.NONE) { input(engine.Demo.Mode == DemoMode.Playback ? Keys.NONE : keys); BaseEngine.RunSingleFrame(); beforePresent(null); }
        X2StrikeChainWeapon[] Roots() => engine.Entities.OfType<X2StrikeChainWeapon>().Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).ToArray();
        int Links() => engine.Entities.OfType<X2StrikeChainSegment>().Count(w => !w.MarkedToRemove && (w.Alive || w.Spawning));
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!).Count;
        engine.PlayerGodMode = true;
        Require(engine.LevelAssetsPrecached && engine.Player.Landed, "Strike Chain requires grounded precached startup.");
        Require(engine.TryUnlockWeapon("strike_chain") && engine.TrySelectWeapon("strike_chain"), "Strike Chain asset package was not registered.");
        var cues = new List<NativeSoundRequest>(); engine.NativeSoundRequested += cues.Add;
        int sounds = Cached("precachedSounds"), sheets = Cached("spriteSheets");
        Tick(Keys.RIGHT); Tick(); Tick(Keys.SHOT);
        Require(Roots() is [{ Charged: false }], "Ordinary input did not emit one chain.");
        Require(engine.GetWeaponEnergy("strike_chain") == 7168-128, "Ordinary initial half-point debit differs.");
        bool rope = false, moved = false; var start = Roots()[0].Origin;
        for (int i = 0; i < 60; i++)
        {
            if (i == 8) Capture("ordinary");
            Tick(i < 20 ? Keys.SHOT : Keys.NONE);
            rope |= Links() == 9;
            moved |= Roots().Any(w => w.Origin.X > start.X+12);
        }
        Require(rope && moved && Roots().Length == 0 && Links() == 0, "Ordinary hook/rope did not extend and cleanly return: " +
            JsonSerializer.Serialize(new {rope,moved,links=Links(),roots=Roots().Select(w=>w.Control.Snapshot)}));
        engine.TrySetWeaponEnergy("strike_chain",7168); Tick(Keys.SHOT);
        for (int i = 0; i < 5; i++) Tick(Keys.SHOT);
        var root = Roots().Single();
        var target = engine.Entities.Create<SpinWheelSmoke.Target>(new { Origin = root.Origin+(6,0) }); target.Target.Spawn();
        for (int i = 0; i < 12; i++) Tick(Keys.SHOT);
        Require(target.Target.Health == 30, "Actual enemy contact did not receive ordinary chain damage.");
        Require(engine.GetWeaponEnergy("strike_chain") == 7168-256, "Ordinary contact omitted its extra half-point debit.");
        target.Target.Kill(); Clear(); Tick();
        engine.TrySetWeaponEnergy("strike_chain",7168); Tick(Keys.SHOT);
        for (int i=0; i<5; i++) Tick(Keys.SHOT);
        // Spawn a falling drop in the hook's actual next sweep, rather than
        // dropping it a launch-animation interval before the hook arrives.
        SmallHealthRecover pickup = engine.Entities.Create<SmallHealthRecover>(new { Origin = Roots().Single().Origin+(8,0), DurationFrames=600 }); pickup.Spawn();
        bool carried = false, attachedBox = false;
        for (int i = 0; i < 60; i++)
        {
            Tick(i < 20 ? Keys.SHOT : Keys.NONE); carried |= Roots().Any(w => w.Control.Snapshot.Carrying);
            attachedBox |= pickup.Alive && pickup.Hitbox.Width==32 && pickup.Hitbox.Height==12;
        }
        Require(carried && attachedBox && pickup.Collected, "Chain did not retrieve a real health drop: "+
            JsonSerializer.Serialize(new{carried,attachedBox,pickup.Collected,pickup.Alive,x=pickup.Origin.X.RawValue,y=pickup.Origin.Y.RawValue}));
        Clear(); Tick(); engine.TrySetWeaponEnergy("strike_chain",7168);
        for (int i = 0; i < 141; i++) Tick(Keys.SHOT);
        Clear();
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state,Encoding.UTF8,true)) engine.Serialize(writer);
        string[] expected=Trace();
        Restore(); Require(expected.SequenceEqual(Trace()),"Full chain/rope save-state continuation diverged.");
        Restore(); string movie=Path.Combine(Path.GetTempPath(),"xsharp-strike-chain-"+Guid.NewGuid().ToString("N")+".bk2");
        try
        {
            engine.Demo.StartRecording(movie); expected=Trace(); engine.Demo.StopRecording(); engine.Demo.StartPlayback(movie);
            Require(expected.SequenceEqual(Trace()),"Chain BK2 continuation diverged."); engine.Demo.StopPlayback();
        }
        finally { if(File.Exists(movie)) File.Delete(movie); }
        Require(cues.Any(c=>c.Command==0x46),"Native ordinary chain launch cue was missing.");
        Require(sounds==Cached("precachedSounds") && sheets==Cached("spriteSheets"),"Strike Chain loaded assets during gameplay.");
        for(int i=0;i<8;i++) Require(engine.GetSoundChannelByIndex(i) is NAudioSoundChannel { Muted:true,OutputVolume:0 },"Chain smoke became audible.");
        Console.WriteLine(JsonSerializer.Serialize(new {strikeChain=true,ropeLinks=9,ordinaryContact=true,itemRetrieval=true,
            charged=true,saveUpdates=40,bk2Updates=40,noLateAssets=true,muted=true,noRom=engine.ROMPath==null})); return 0;

        string[] Trace()
        {
            var rows=new List<string>(); bool chargedRope=false;
            for(int i=0;i<40;i++)
            {
                Tick(); if(i==0) Require(Roots() is [{Charged:true}],"Full release did not create a charged chain.");
                if(Roots().Any(w=>w.Control.Alive))Require(engine.Player.Shooting,"Player lowered the gun before the charged chain returned.");
                Require(engine.GetWeaponEnergy("strike_chain")==7168-256,"Charged chain waived its base cost or charged more than its zero additional cost.");
                chargedRope |= Links()==9;
                if(i==18) Capture("charged");
                rows.Add(JsonSerializer.Serialize(new {engine.FrameCounter,seed=engine.RNG.Value,energy=engine.GetWeaponEnergy("strike_chain"),
                    roots=Roots().Select(w=>w.Control.Snapshot),links=engine.Entities.OfType<X2StrikeChainSegment>()
                        .Where(w=>w.Alive&&!w.MarkedToRemove).Select(w=>new{w.SegmentIndex,x=w.Origin.X.RawValue,y=w.Origin.Y.RawValue,frame=w.CurrentAnimation?.CurrentFrame})}));
            }
            Require(chargedRope,"Charged chain did not allocate its rope."); return rows.ToArray();
        }
        void Clear() { foreach(var chain in Roots()) chain.Kill(); foreach(var link in engine.Entities.OfType<X2StrikeChainSegment>().ToArray()) link.Kill(); }
        void Restore() { state.Position=0; using var reader=new BinaryReader(state,Encoding.UTF8,true); engine.Deserialize(reader); }
        void Capture(string suffix)
        {
            if(capturePath==null || engine.Demo.Mode!=DemoMode.Idle) return;
            string path=Path.Combine(Path.GetDirectoryName(capturePath)!,Path.GetFileNameWithoutExtension(capturePath)+"-"+suffix+".png");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            beforePresent(()=>{using var surface=((DX9Engine)engine).Device.GetRenderTarget(0);
                SharpDX.Direct3D9.Surface.ToFile(surface,path,SharpDX.Direct3D9.ImageFileFormat.Png);});
        }
    }
}
