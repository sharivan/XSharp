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
        Require(engine.Entities.OfType<XSharp.Engine.Entities.Effects.X3DrillDebris>().Any(e => e.Alive && e.Visible),
            "The ordinary drill did not emit visible debris on contact.");
        Require(cues.Any(c => c.Command == 0x45 && c.Game == XSharp.Engine.Content.OriginalGame.X3),
            "Missing Tornado Fang drill contact sound.");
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
        // Remove the stationary receiver used for the previous collision.
        foreach (var receiver in engine.Entities.OfType<SpinWheelSmoke.Target>().Where(e => e.Alive).ToArray()) receiver.Kill();
        Tick();
        // Tornado Fang.bk2 643..847: fire immediately, hold through phase
        // eight, deploy on the next input, then bill on update 64.
        Tick(Keys.SHOT);
        int beforeDrill=engine.GetWeaponEnergy("tornado_fang");
        Require(beforeDrill==6912,"Initial ordinary shot should cost one point.");
        for(int i=1;i<=140;i++)Tick(Keys.SHOT);
        Require(!Shots().Any(w=>w.Charged),"Charged drill deployed before phase eight completed.");
        Tick(Keys.SHOT);
        var charged=Shots().SingleOrDefault(w=>w.Charged);
        Require(charged!=null&&charged.ChargedState.Attached,
            $"Holding Shot did not deploy the charged drill. Shots: {string.Join(",",Shots().Select(w=>w.OrdinaryState))}");
        Require(engine.GetWeaponEnergy("tornado_fang")==beforeDrill,"Charged drill was billed at creation.");
        for(int i=0;i<62;i++)Tick(Keys.SHOT);
        Require(engine.GetWeaponEnergy("tornado_fang")==beforeDrill,"Drill billed before update 64.");
        Tick(Keys.SHOT);
        Require(charged.ChargedState.Attached&&engine.Player.Shooting,"Held drill lost ownership of the gun pose.");
        Require(engine.GetWeaponEnergy("tornado_fang")==beforeDrill-768,"Missing first sustain debit.");
        target=engine.Entities.Create<SpinWheelSmoke.Target>(new{Origin=charged.Origin});target.Target.Spawn();Tick(Keys.SHOT);Tick(Keys.SHOT);
        Require(target.Target.Health<32,"The attached charged drill did not damage a touching receiver.");
        Capture("charged");Tick(Keys.SHOT);
        Save();expected=Trace(40,Keys.SHOT);Restore();
        Require(expected.SequenceEqual(Trace(40,Keys.SHOT)),"Held drill full-state continuation diverged.");
        Tick();
        CheckRetirement(Keys.NONE);
        Restore();
        engine.TrySetWeaponEnergy("tornado_fang",512);
        int remaining=128-Shots().Single(w=>w.Charged).ChargedState.Age;
        for(int i=0;i<remaining;i++)Tick(Keys.SHOT);
        Require(engine.GetWeaponEnergy("tornado_fang")==0 && Shots().Any(w=>w.Charged),"Final debit should clamp energy before removal.");
        Tick(Keys.SHOT);
        CheckRetirement(Keys.SHOT);
        Require(cues.Any(c=>c.Game==XSharp.Engine.Content.OriginalGame.X3&&c.Command==0x44),"Native deployment cue was not requested.");
        Require(Cached("precachedSounds")==sounds&&Cached("spriteSheets")==sheets,"Weapon loaded an asset after level precache.");
        Console.WriteLine(JsonSerializer.Serialize(new{tornadoFang=true,ordinary=true,splitVolley=true,charged=true,
            sourceGraphicsPhases=4,saveUpdates=40,bk2Updates=40,noLateAssets=true,muted=true,originalSlots=engine.UseOriginalObjectSlots}));
        return 0;
        void CheckRetirement(Keys keys)
        {
            var retiring = Shots().Single(w => w.Charged);
            Require(!retiring.ChargedState.Attached && !retiring.Visible && retiring.Damage == 0,
                "Routine 0A retained a visible or damaging drill.");
            Tick(keys);
            Require(!Shots().Any(w => w.Charged), "Drill did not release its slot on the following dispatch.");
        }
        string[] Trace(int count,Keys keys=Keys.NONE)
        {
            var rows=new List<string>();
            for(int i=0;i<count;i++)
            {
                Tick(keys);rows.Add(JsonSerializer.Serialize(new{engine.FrameCounter,seed=engine.RNG.Value,
                    player=engine.Player.Origin.ToString(),energy=engine.GetWeaponEnergy("tornado_fang"),
                    debris=engine.Entities.OfType<XSharp.Engine.Entities.Effects.X3DrillDebris>().Where(e=>e.Alive)
                        .Select(e=>new{e.Index,e.Visible,e.Direction,origin=e.Origin.ToString(),e.CurrentAnimation.CurrentFrame,e.NativeSlot.Address}),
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
