using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Sound;
using Keys=XSharp.Engine.Keys;

internal static class SpeedBurnerSmoke
{
    internal static int Run(BaseEngine engine,Action<Keys> input,string? capturePath,Action<Action?> beforePresent)
    {
        static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
        void Tick(Keys keys=Keys.NONE){input(engine.Demo.Mode==DemoMode.Playback?Keys.NONE:keys);BaseEngine.RunSingleFrame();beforePresent(null);}
        X2SpeedBurnerWeapon[] Shots()=>engine.Entities.OfType<X2SpeedBurnerWeapon>().Where(w=>!w.MarkedToRemove&&(w.Alive||w.Spawning)).ToArray();
        int Cached(string name)=>((System.Collections.ICollection)typeof(BaseEngine).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(engine)!).Count;
        engine.PlayerGodMode=true;
        Require(engine.LevelAssetsPrecached&&engine.Player.Landed,"Speed Burner requires grounded precached startup.");
        Require(engine.TryUnlockWeapon("speed_burner")&&engine.TrySelectWeapon("speed_burner"),"Speed Burner package was not registered.");
        foreach(string id in new[]{"spin_wheel","strike_chain","speed_burner","crystal_hunter","bubble_splash"})
        {
            engine.TryUnlockWeapon(id);Require(engine.TrySelectWeapon(id),"Cannot select palette fixture weapon "+id);
            var definition=engine.SelectedSpecialWeapon!;
            Require(engine.Player.PaletteName==definition.PlayerPaletteName,"Selection retained the previous player palette: "+id);
            Require(ReferenceEquals(engine.Player.Palette,engine.GetPaletteByName(definition.PlayerPaletteName)),"Player did not bind the selected palette: "+id);
            engine.TrySetWeaponEnergy(id,definition.EnergyCapacity/2);Tick();
            var meter=engine.Entities.OfType<XSharp.Engine.Entities.HUD.WeaponEnergyHUD>().Single();
            Require(meter.Alive&&meter.Visible&&meter.Value==14&&meter.Capacity==28,"Weapon energy HUD missing or incorrect: "+id);
            Capture("palette-"+id);Tick();
        }
        engine.TrySelectWeapon(null!);Tick();
        Require(!engine.Entities.OfType<XSharp.Engine.Entities.HUD.WeaponEnergyHUD>().Single().Visible,"Buster retained a weapon meter.");
        engine.TrySelectWeapon("speed_burner");engine.TrySetWeaponEnergy("speed_burner",7168);Tick();
        var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        int sounds=Cached("precachedSounds"),sheets=Cached("spriteSheets");
        Tick(Keys.RIGHT);Tick();Tick(Keys.SHOT);
        Require(Shots() is [{Charged:false,GroundFlame:false}],"Ordinary shot input did not produce a fireball.");
        Require(engine.GetWeaponEnergy("speed_burner")==27*256,"Ordinary one-point energy debit differs.");
        var first=Shots().Single();var start=first.Origin;bool ground=false;
        for(int i=0;i<12;i++){if(i==8)Capture("ordinary");Tick();ground|=Shots().Any(w=>w.GroundFlame);}
        Require(first.Origin.X>start.X+40,"Native fireball did not travel at five pixels/update.");
        Require(ground,"Fireball did not emit ground flames over the actual level floor.");
        Require(engine.Entities.OfType<X2SpeedBurnerTrailEffect>().Any(w=>w.Alive&&!w.MarkedToRemove),
            "Ordinary fireball did not emit its native small06 trail.");
        using var trailState=new MemoryStream();
        using(var writer=new BinaryWriter(trailState,Encoding.UTF8,true))engine.Serialize(writer);
        var trailExpected=TrailTrace();RestoreTrails();
        Require(trailExpected.SequenceEqual(TrailTrace()),"Live trail full-state continuation diverged.");RestoreTrails();
        string trailMovie=Path.Combine(Path.GetTempPath(),"xsharp-burner-trails-"+Guid.NewGuid().ToString("N")+".bk2");
        try
        {
            engine.Demo.StartRecording(trailMovie);trailExpected=TrailTrace();engine.Demo.StopRecording();
            engine.Demo.StartPlayback(trailMovie);
            Require(trailExpected.SequenceEqual(TrailTrace()),"Live trail BK2 continuation diverged.");engine.Demo.StopPlayback();
        }
        finally{if(File.Exists(trailMovie))File.Delete(trailMovie);}
        RestoreTrails();first=Shots().Single(w=>!w.Charged&&!w.GroundFlame);
        SpinWheelSmoke.Target target=engine.Entities.Create<SpinWheelSmoke.Target>(new{Origin=first.Origin+(8,0)});target.Spawn();
        for(int i=0;i<8;i++)Tick();Require(target.Health<32,"Enemy collision did not receive ordinary fire damage.");target.Kill();Clear();Tick();
        engine.TrySetWeaponEnergy("speed_burner",7168);
        for(int i=0;i<141;i++)Tick(Keys.SHOT);Clear();
        using var state=new MemoryStream();using(var writer=new BinaryWriter(state,Encoding.UTF8,true))engine.Serialize(writer);
        var expected=Trace();Restore();Require(expected.SequenceEqual(Trace()),"Burning dash full-state continuation diverged.");Restore();
        string movie=Path.Combine(Path.GetTempPath(),"xsharp-speed-burner-"+Guid.NewGuid().ToString("N")+".bk2");
        try
        {
            engine.Demo.StartRecording(movie);expected=Trace();engine.Demo.StopRecording();engine.Demo.StartPlayback(movie);
            Require(expected.SequenceEqual(Trace()),"Burning dash BK2 continuation diverged.");engine.Demo.StopPlayback();
        }
        finally{if(File.Exists(movie))File.Delete(movie);}
        Clear();Tick();Tick();var stop=engine.Player.Origin;
        for(int i=0;i<20;i++)Tick();Require(engine.Player.Velocity.X==0,"Burner left an indefinite horizontal slide.");
        Require(cues.Any(c=>c.Command==0x38)&&cues.Any(c=>c.Command==0x3A),"Native fireball/dash cue missing.");
        // The dry dash can stop against a wall (X2/01). Start the independent
        // submerged scenario back on the clear approach, with the same terrain.
        RestoreTrails();
        SpeedBurnerWaterSmoke.Run(engine,Tick,Capture);
        Require(cues.Any(c=>c.Command==0x39),"Native submerged firing cue missing.");
        Require(sounds==Cached("precachedSounds")&&sheets==Cached("spriteSheets"),"Speed Burner loaded an asset during gameplay.");
        for(int i=0;i<8;i++)Require(engine.GetSoundChannelByIndex(i) is NAudioSoundChannel{Muted:true,OutputVolume:0},"Burner smoke became audible.");
        Console.WriteLine(JsonSerializer.Serialize(new{speedBurner=true,ordinaryContact=true,groundFlames=true,charged=true,
            dryTrails=true,trailSaveUpdates=20,trailBk2Updates=20,correctAuraSheet=true,finiteMovement=true,
            submergedPlumes=true,waterVapor=true,wetSaveUpdates=20,wetBk2Updates=20,
            failedAllocationPreservesRng=engine.UseOriginalObjectSlots?(bool?)true:null,
            saveUpdates=80,bk2Updates=80,noLateAssets=true,muted=true,noRom=engine.ROMPath==null}));return 0;

        string[] TrailTrace()
        {
            var rows=new List<string>();
            for(int i=0;i<20;i++)
            {
                Tick();rows.Add(JsonSerializer.Serialize(new{engine.FrameCounter,seed=engine.RNG.Value,
                    effects=engine.Entities.OfType<X2SpeedBurnerTrailEffect>().Where(e=>e.Alive&&!e.MarkedToRemove)
                        .Select(e=>new{e.Index,slot=e.NativeSlot.Address,x=e.Origin.X.RawValue,y=e.Origin.Y.RawValue,
                            vx=e.Velocity.X.RawValue,vy=e.Velocity.Y.RawValue,e.Visible,frame=e.CurrentAnimation?.CurrentFrame}),
                    fire=Shots().Select(w=>w.OrdinaryState)}));
            }
            return rows.ToArray();
        }
        void RestoreTrails(){trailState.Position=0;using var reader=new BinaryReader(trailState,Encoding.UTF8,true);engine.Deserialize(reader);}

        string[] Trace()
        {
            var rows=new List<string>();bool moved=false,animated=false;var initial=engine.Player.Origin;
            for(int i=0;i<80;i++)
            {
                Tick();if(i==0)
                {
                    var aura=Shots().Single(w=>w.Charged);
                    Require(aura.SpriteSheetName=="X2 Speed Burner Aura"&&aura.CurrentAnimation.SpriteSheet.Name==aura.SpriteSheetName,
                        "Charged image was bound to the ordinary fireball atlas.");
                }
                if(i==3)Capture("charged");moved|=engine.Player.Origin.X>initial.X+4;
                animated|=Shots().Any(w=>w.Burning)&&engine.Player.CurrentAnimation?.CurrentFrame>0;
                Require(engine.GetWeaponEnergy("speed_burner")==24*256,"Charged release must pay one base plus two additional points after the ordinary press.");
                rows.Add(JsonSerializer.Serialize(new{engine.FrameCounter,seed=engine.RNG.Value,x=engine.Player.Origin.X.RawValue,y=engine.Player.Origin.Y.RawValue,
                    vx=engine.Player.Velocity.X.RawValue,vy=engine.Player.Velocity.Y.RawValue,pose=engine.Player.State,
                    shots=Shots().Select(w=>new{w.Charged,w.GroundFlame,w.Burning,w.BurningTimer,w.BurningExit,w.OrdinaryState})}));
            }
            Require(moved&&animated&&!Shots().Any(w=>w.Charged),"Charged dash did not animate, move and terminate.");return rows.ToArray();
        }
        void Clear(){foreach(var shot in Shots())shot.Kill();}
        void Restore(){state.Position=0;using var reader=new BinaryReader(state,Encoding.UTF8,true);engine.Deserialize(reader);}
        void Capture(string suffix)
        {
            if(capturePath==null||engine.Demo.Mode!=DemoMode.Idle)return;
            string path=Path.Combine(Path.GetDirectoryName(capturePath)!,Path.GetFileNameWithoutExtension(capturePath)+"-"+suffix+".png");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            beforePresent(()=>{using var surface=((DX9Engine)engine).Device.GetRenderTarget(0);SharpDX.Direct3D9.Surface.ToFile(surface,path,SharpDX.Direct3D9.ImageFileFormat.Png);});
        }
    }
}
