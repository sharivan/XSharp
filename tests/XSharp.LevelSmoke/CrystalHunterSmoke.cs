using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using Keys=XSharp.Engine.Keys;

internal static class CrystalHunterSmoke
{
    internal static int Run(BaseEngine engine,Action<Keys> input,string? capturePath,Action<Action?> beforePresent)
    {
        static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
        void Tick(Keys keys=Keys.NONE){input(engine.Demo.Mode==DemoMode.Playback?Keys.NONE:keys);BaseEngine.RunSingleFrame();beforePresent(null);}
        X2CrystalHunterWeapon[] Roots()=>engine.Entities.OfType<X2CrystalHunterWeapon>().Where(w=>!w.MarkedToRemove&&(w.Alive||w.Spawning)).ToArray();
        X2CrystalHunterTimeEffect[] Times()=>engine.Entities.OfType<X2CrystalHunterTimeEffect>().Where(w=>!w.MarkedToRemove&&(w.Alive||w.Spawning)).ToArray();
        int Cached(string name)=>((System.Collections.ICollection)typeof(BaseEngine).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(engine)!).Count;
        engine.PlayerGodMode=true;
        Require(engine.LevelAssetsPrecached&&engine.Player.Landed,"Crystal Hunter requires grounded precached startup.");
        Require(engine.TryUnlockWeapon("crystal_hunter")&&engine.TrySelectWeapon("crystal_hunter"),"Crystal Hunter was not registered.");
        VerticalScrollGpuSmoke.Verify(engine,beforePresent,()=>Tick());
        var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        int sounds=Cached("precachedSounds"),sheets=Cached("spriteSheets");
        Tick(Keys.RIGHT);Tick();Tick(Keys.SHOT);
        Require(Roots().Length==1,"Ordinary input did not emit a crystal projectile.");
        Require(engine.GetWeaponEnergy("crystal_hunter")==7168-256,"Ordinary shot did not pay one point.");
        var shot=Roots().Single();var target=engine.Entities.Create<FrozenVisualTarget>(new{Origin=shot.Origin+(12,0)});target.Target.Spawn();
        for(int i=0;i<8&&!target.Target.IsCrystallized;i++)Tick();
        Require(target.Target.IsCrystallized&&target.Target.Visible&&target.Target.Health==31,"Accepted hit did not retain the visible enemy and native one-HP capture debit.");
        string frozenAnimation=target.Target.CurrentAnimationName,frozenPalette=target.Target.PaletteName;
        int frozenImage=target.Target.CurrentAnimation.CurrentFrame;
        Require(frozenPalette=="spikyPalette"&&target.Target.DamageReactions==0,"Capture retained damage flashing or let a damage reaction replace the pose.");
        for(int i=0;i<60&&Roots().Single().OriginalState.Phase!=CrystalHunterPhase.Settled;i++)Tick();
        Require(Roots().Single().CollisionData==CollisionData.SOLID,"Formed crystal was not a solid platform.");
        Capture("frozen");
        long targetAge=target.Target.FrameCounter;for(int i=0;i<5;i++)Tick();
        Require(target.Target.FrameCounter==targetAge,"Frozen enemy kept executing its controller.");
        Require(target.Target.CurrentAnimationName==frozenAnimation&&target.Target.CurrentAnimation.CurrentFrame==frozenImage&&target.Target.PaletteName==frozenPalette&&target.Target.Visible,"Frozen actor lost its captured pose, color or visibility.");
        using var state=new MemoryStream();
        Save();var expected=Trace(40);Restore();Require(expected.SequenceEqual(Trace(40)),"Frozen crystal save-state continuation diverged.");
        Restore();string movie=Path.Combine(Path.GetTempPath(),"xsharp-crystal-"+Guid.NewGuid().ToString("N")+".bk2");
        try
        {
            engine.Demo.StartRecording(movie);expected=Trace(40);engine.Demo.StopRecording();engine.Demo.StartPlayback(movie);
            Require(expected.SequenceEqual(Trace(40)),"Frozen crystal BK2 continuation diverged.");engine.Demo.StopPlayback();
        }
        finally{if(File.Exists(movie))File.Delete(movie);}
        // Exercise the actual player/collision path: dash toward the crystal
        // from just outside its left face, on its landing floor.
        shot=Roots().Single();var center=shot.Origin;
        // Player origin is its center: standing feet are origin+13, while the
        // frozen crystal's bottom is origin+21. Keep both on the same floor.
        engine.Player.Origin=(center.X-40,center.Y+8);engine.Player.Velocity=default;
        var dashTrace=new List<object>();
        bool shattered=false;
        for(int i=0;i<24;i++)
        {
            Tick(Keys.RIGHT|Keys.DASH);
            shattered|=engine.Entities.OfType<X2CrystalHunterFragment>().Any(e=>e.Alive||e.Spawning);
            dashTrace.Add(new{engine.FrameCounter,engine.Player.State,origin=engine.Player.Origin.ToString(),velocity=engine.Player.Velocity.ToString(),
                crystal=Roots().Select(w=>new{w.Alive,w.Spawning,w.FrameCounter,canUpdate=typeof(BaseEngine).GetMethod("CanUpdateGameplayEntity",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(engine,[w]),w.OriginalState})});
        }
        Require(shattered&&!Roots().Any(),"Player dash did not shatter the solid crystal: "+JsonSerializer.Serialize(dashTrace));
        Require(cues.Any(c=>c.Command==0x20)&&cues.Any(c=>c.Command==0x43)&&cues.Any(c=>c.Command==0x2C),"Accepted-hit, formation or shatter native sounds were missing.");
        Tick();engine.TrySetWeaponEnergy("crystal_hunter",7168);
        for(int i=0;i<141;i++)Tick(Keys.SHOT);
        foreach(var ordinary in Roots())ordinary.Kill();Tick();
        Require(Times().Length==1,"Charged input did not start the time effect.");
        Require(engine.GetWeaponEnergy("crystal_hunter")==7168-256-512,"Charged cost differs from base0100 plus charge0100 after the initial shot.");
        var anchoredPlayer=engine.Player.Origin;var anchoredCamera=engine.Camera.Origin;
        for(int i=0;i<16;i++)Tick(Keys.RIGHT);
        Require(engine.Player.Origin==anchoredPlayer&&engine.Camera.Origin==anchoredCamera,"Distortion did not hold the native player/camera dispatchers.");
        Save();expected=Trace(40);Restore();Require(expected.SequenceEqual(Trace(40)),"Distortion buffers diverged after a full-state restore.");
        Restore();
        try
        {
            engine.Demo.StartRecording(movie);expected=Trace(40);engine.Demo.StopRecording();engine.Demo.StartPlayback(movie);
            Require(expected.SequenceEqual(Trace(40)),"Distortion buffers diverged during BK2 continuation.");engine.Demo.StopPlayback();
        }
        finally{if(File.Exists(movie))File.Delete(movie);}
        Capture("warp");
        for(int i=0;i<200&&Times().Single().OriginalState.TransitionRemaining>0;i++)Tick();
        Require(Times().Single().OriginalState.SlowUpdatesRemaining==240,"Charged transition duration differs.");
        long frame=engine.FrameCounter;for(int i=0;i<16;i++)Tick();
        Require(engine.FrameCounter==frame+8&&Times().Single().OriginalState.SlowUpdatesRemaining==232,"Slowdown did not gate complete gameplay updates at half rate.");
        Save();expected=Trace(40);Restore();Require(expected.SequenceEqual(Trace(40)),"Slowdown save-state gate continuation diverged.");
        Restore();
        try
        {
            engine.Demo.StartRecording(movie);expected=Trace(40);engine.Demo.StopRecording();engine.Demo.StartPlayback(movie);
            Require(expected.SequenceEqual(Trace(40)),"Slowdown BK2 opportunity-gate continuation diverged.");engine.Demo.StopPlayback();
        }
        finally{if(File.Exists(movie))File.Delete(movie);}
        for(int i=0;i<600&&Times().Length!=0;i++)Tick();Require(Times().Length==0,"Time effect did not terminate.");
        Require(sounds==Cached("precachedSounds")&&sheets==Cached("spriteSheets"),"Crystal Hunter loaded an asset during gameplay.");
        for(int i=0;i<8;i++)Require(engine.GetSoundChannelByIndex(i) is NAudioSoundChannel{Muted:true,OutputVolume:0},"Crystal smoke became audible.");
        Console.WriteLine(JsonSerializer.Serialize(new{crystalHunter=true,capture=true,solid=true,dashShatter=true,chargedSlowdown=true,
            crystalSaveUpdates=40,crystalBk2Updates=40,warpSaveUpdates=40,warpBk2Updates=40,warpPlayerCameraHold=true,verticalScrollGpuSamples=true,
            slowSaveOpportunities=40,slowBk2Opportunities=40,noLateAssets=true,muted=true,noRom=engine.ROMPath==null}));
        return 0;

        string[] Trace(int count)
        {
            var rows=new List<string>();bool frozen=Roots().Length!=0;var clocks=new HashSet<string>();
            for(int i=0;i<count;i++)
            {
                Tick();rows.Add(JsonSerializer.Serialize(new{engine.FrameCounter,seed=engine.RNG.Value,
                    roots=Roots().Select(w=>w.OriginalState),time=Times().Select(e=>new{e.OriginalState,e.Distortion.Parity,e.Distortion.Remaining,
                        first=e.Distortion.First.ToArray(),second=e.Distortion.Second.ToArray()}),
                    player=engine.Player.Origin.ToString(),velocity=engine.Player.Velocity.ToString()}));
                clocks.Add(JsonSerializer.Serialize(frozen?(object)Roots().Select(w=>w.OriginalState):Times().Select(t=>t.OriginalState)));
            }
            Require(clocks.Count>1,"Continuation compared an inactive controller instead of advancing its native clock.");
            return rows.ToArray();
        }
        void Save(){state.SetLength(0);using var writer=new BinaryWriter(state,Encoding.UTF8,true);engine.Serialize(writer);}
        void Restore(){state.Position=0;using var reader=new BinaryReader(state,Encoding.UTF8,true);engine.Deserialize(reader);}
        void Capture(string suffix)
        {
            if(capturePath==null)return;
            string path=Path.Combine(Path.GetDirectoryName(capturePath)!,Path.GetFileNameWithoutExtension(capturePath)+"-"+suffix+".png");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            beforePresent(()=>
            {
                if(engine is DX9Engine dx9)
                {
                    using var surface=dx9.Device.GetRenderTarget(0);
                    SharpDX.Direct3D9.Surface.ToFile(surface,path,SharpDX.Direct3D9.ImageFileFormat.Png);
                }
                else if(engine is SdlEngine sdl)
                {
                    int width=(int)engine.ClientSize.Width,height=(int)engine.ClientSize.Height;
                    var pixels=sdl.Device.ReadPixels(width,height);
                    using var image=new System.Drawing.Bitmap(width,height,System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    var data=image.LockBits(new System.Drawing.Rectangle(0,0,width,height),System.Drawing.Imaging.ImageLockMode.WriteOnly,image.PixelFormat);
                    try{for(int y=0;y<height;y++)System.Runtime.InteropServices.Marshal.Copy(pixels,y*width,IntPtr.Add(data.Scan0,y*data.Stride),width);}
                    finally{image.UnlockBits(data);}
                    image.Save(path,System.Drawing.Imaging.ImageFormat.Png);
                }
            });Tick();
        }
    }
    // Reuse graphics already precached by the Penguin map; the receiver's capture policy is explicitly authored.
    public sealed class FrozenVisualTarget : XSharp.Engine.Entities.Enemies.Enemy
    {
        public int DamageReactions { get;private set; }
        public override bool CanBeCrystallized=>true;
        public override XSharp.Engine.Content.OriginalGame SoundGame=>XSharp.Engine.Content.OriginalGame.X2;
        protected override void OnCreate()
        {
            base.OnCreate();SpriteSheetName="Spiky";PaletteName="spikyPalette";SetAnimationNames("Wheeling");InitialAnimationName="Wheeling";
        }
        protected override void OnSpawn()
        {
            base.OnSpawn();Health=32;ContactDamage=0;Visible=true;Animating=true;CurrentAnimation.CurrentFrame=1;
            CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;KillOnOffscreen=false;
        }
        protected override XSharp.Math.Fixed.Geometry.Box GetHitbox()=>new(XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR,(-8,-8),(8,8));
        protected override XSharp.Math.Fixed.Geometry.Box GetCollisionBox()=>GetHitbox();
        protected override void DoPhysics(){ }
        protected override void OnDamaged(XSharp.Engine.Entities.Sprite attacker,XSharp.Math.Fixed.FixedSingle damage)
        { DamageReactions++;CurrentAnimation.CurrentFrame=0;PaletteName="flashingPalette"; } // Must not replace a pose after capture.
    }
}
