using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using Keys=XSharp.Engine.Keys;

internal static class TornadoFangSmoke
{
    internal static int Run(BaseEngine engine,Action<Keys> input,string? capturePath,Action<Action?> beforePresent)
    {
        static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
        void Tick(Keys keys=Keys.NONE)
        {
            input(engine.Demo.Mode==DemoMode.Playback?Keys.NONE:keys);BaseEngine.RunSingleFrame();beforePresent(null);
        }
        X3TornadoFangWeapon[] Shots()=>engine.Entities.OfType<X3TornadoFangWeapon>()
            .Where(w=>!w.MarkedToRemove&&(w.Alive||w.Spawning)).OrderBy(w=>w.Index).ToArray();
        int Cached(string name)=>((System.Collections.ICollection)typeof(BaseEngine)
            .GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(engine)!).Count;
        engine.PlayerGodMode=true;
        Require(engine.LevelAssetsPrecached&&engine.Player.Landed,"Expected a precached grounded startup.");
        Require(engine.TryUnlockWeapon("tornado_fang")&&engine.TrySelectWeapon("tornado_fang"),"Optional X3 weapon was not registered.");
        foreach(var enemy in engine.Entities.OfType<Enemy>().Where(e=>e.Alive).ToArray())enemy.Kill();
        var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        int sounds=Cached("precachedSounds"),sheets=Cached("spriteSheets");
        Tick(Keys.RIGHT);Tick();Tick(Keys.SHOT);
        Require(Shots() is [{Charged:false}],"Ordinary input did not create the first drill.");
        Require(engine.GetWeaponEnergy("tornado_fang")==6912,"First drill cost differs from one point.");
        Tick();Tick(Keys.SHOT);
        Require(Shots().Length==3&&Shots().Count(w=>w.SplitVolley)==2,"The next request did not create the opposite drill pair.");
        Require(engine.GetWeaponEnergy("tornado_fang")==6656,"Split volley was charged per child instead of per request.");
        Capture("volley");Tick();
        var target=engine.Entities.Create<SpinWheelSmoke.Target>(new{Origin=Shots()[0].Origin});target.Target.Spawn();
        for(int i=0;i<3;i++)Tick();
        Require(target.Target.Health<32,"The ordinary drill did not damage a touching receiver.");
        using var state=new MemoryStream();Save();var expected=Trace(40);Restore();
        Require(expected.SequenceEqual(Trace(40)),"Ordinary full-state continuation diverged.");
        Restore();string movie=Path.Combine(Path.GetTempPath(),"xsharp-fang-"+Guid.NewGuid().ToString("N")+".bk2");
        try
        {
            engine.Demo.StartRecording(movie);expected=Trace(40);engine.Demo.StopRecording();engine.Demo.StartPlayback(movie);
            Require(expected.SequenceEqual(Trace(40)),"Ordinary BK2 continuation diverged.");engine.Demo.StopPlayback();
        }
        finally{if(File.Exists(movie))File.Delete(movie);}
        foreach(var shot in Shots())shot.Kill();Tick();engine.TrySetWeaponEnergy("tornado_fang",7168);
        // Charge through actual player input, release to create the held drill,
        // then press Shot again to retain it as the original retention helper does.
        for(int i=0;i<210;i++)Tick(Keys.SHOT);
        int beforeRelease=engine.GetWeaponEnergy("tornado_fang");
        Tick();var charged=Shots().SingleOrDefault(w=>w.Charged);
        Require(charged!=null&&charged.ChargedState.Attached,"Charged release did not create an attached drill.");
        int initialEnergy=engine.GetWeaponEnergy("tornado_fang");
        Require(initialEnergy==beforeRelease-768,"Charged creation cost differs from base0100 plus extra0200.");
        for(int i=0;i<70;i++)Tick(Keys.SHOT);
        charged=Shots().Single(w=>w.Charged);
        Require(charged.ChargedState.Attached&&engine.Player.Shooting,"Held drill lost ownership of the gun pose.");
        Require(engine.GetWeaponEnergy("tornado_fang")==initialEnergy-768,"Held drill did not repeat the charged debit after64 updates.");
        target=engine.Entities.Create<SpinWheelSmoke.Target>(new{Origin=charged.Origin});target.Target.Spawn();Tick(Keys.SHOT);Tick(Keys.SHOT);
        Require(target.Target.Health<32,"The attached charged drill did not damage a touching receiver.");
        Capture("charged");Tick(Keys.SHOT);
        Save();expected=Trace(40,Keys.SHOT);Restore();
        Require(expected.SequenceEqual(Trace(40,Keys.SHOT)),"Held drill full-state continuation diverged.");
        Tick();charged=Shots().Single(w=>w.Charged);Require(!charged.ChargedState.Attached,"Releasing Shot did not detach the drill.");
        var origin=charged.Origin;Tick();Require(charged.Origin!=origin,"Detached drill did not move.");
        Require(cues.Any(c=>c.Game==XSharp.Engine.Content.OriginalGame.X3&&c.Command==0x44),"Native deployment cue was not requested.");
        Require(Cached("precachedSounds")==sounds&&Cached("spriteSheets")==sheets,"Weapon loaded an asset after level precache.");
        Console.WriteLine(JsonSerializer.Serialize(new{tornadoFang=true,ordinary=true,splitVolley=true,charged=true,
            sourceGraphicsPhases=4,saveUpdates=40,bk2Updates=40,noLateAssets=true,muted=true,originalSlots=engine.UseOriginalObjectSlots}));
        return 0;
        string[] Trace(int count,Keys keys=Keys.NONE)
        {
            var rows=new List<string>();
            for(int i=0;i<count;i++)
            {
                Tick(keys);rows.Add(JsonSerializer.Serialize(new{engine.FrameCounter,seed=engine.RNG.Value,
                    player=engine.Player.Origin.ToString(),energy=engine.GetWeaponEnergy("tornado_fang"),
                    shots=Shots().Select(w=>new{w.Index,w.Charged,w.SplitVolley,w.LowerDrill,w.OrdinaryState,w.ChargedState})}));
            }
            return rows.ToArray();
        }
        void Save(){state.SetLength(0);using var writer=new BinaryWriter(state,Encoding.UTF8,true);engine.Serialize(writer);}
        void Restore(){state.Position=0;using var reader=new BinaryReader(state,Encoding.UTF8,true);engine.Deserialize(reader);}
        void Capture(string suffix)
        {
            if(capturePath==null)return;
            string path=Path.Combine(Path.GetDirectoryName(capturePath)!,Path.GetFileNameWithoutExtension(capturePath)+"-"+suffix+".png");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            beforePresent(()=>{using var surface=((DX9Engine)engine).Device.GetRenderTarget(0);
                SharpDX.Direct3D9.Surface.ToFile(surface,path,SharpDX.Direct3D9.ImageFileFormat.Png);});
        }
    }
}
