using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Body=XSharp.Enemies.X1.Hotarion;
using Trail=XSharp.Enemies.X1.HotarionTrail;
using Mask=XSharp.Enemies.X1.HotarionLightMask;
using Keys=XSharp.Engine.Keys;

internal static class HotarionSmoke
{
    internal static int Run(BaseEngine engine,Action<Keys> input,Func<int[]>? readPixels=null,Action<Action?>? beforePresent=null)
    {
        engine.Camera.FocusOn=null!;engine.NoCameraConstraints=true;
        foreach(var e in engine.Entities.OfType<Enemy>().ToArray()){e.Respawnable=e.SpawnOnNear=false;e.Kill();}
        foreach(var e in engine.Entities.OfType<XSharp.Enemies.X1.SeaAttackerSpawner>().ToArray()){e.Respawnable=e.SpawnOnNear=false;e.Kill();}
        input(Keys.NONE);engine.Player.NoClip=true;engine.Player.GodMode=true;
        engine.Player.Origin=(3720,700);engine.Player.Velocity=Vector.NULL_VECTOR;
        engine.Camera.SetOrigin((3520,560),false);Tick();
        const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
        int Sounds()=>((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count;
        int prepared=Sounds();var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        Body body=engine.Entities.Create<Body>(new{Origin=new Vector(3620,640),KillOnOffscreen=false});body.Spawn();
        for(int i=0;i<3;i++)Tick();
        Require(body.OriginalControl.LightingActive,"Native light did not reach its active phase.");
        Require(cues.Count(c=>c.Command==0x33)==1,"Light entry did not request common33 once.");
        Require(engine.Entities.OfType<Mask>().Count(e=>e.Alive && !e.MarkedToRemove)==1,"Missing shared scene mask.");
        var start=body.Origin;int flightDraws=0;
        engine.RNG.Advanced+=CountFlight;
        for(int i=0;i<9;i++)Tick();
        Require(body.Origin==start+(54,0) && body.Velocity==new Vector(6,0),"Native flight lost its six-pixel step.");
        engine.RNG.Advanced-=CountFlight;
        Require(flightDraws==9,"Flight/trails consumed RNG beyond the once-per-update engine step: "+flightDraws);
        Require(engine.Entities.OfType<Trail>().Any(t=>t.Alive && t.CurrentAnimation.CurrentFrame is >=3 and <=7),"Cosmetic native trail images were not used.");
        Require(!engine.Entities.OfType<XSharp.Enemies.Common.EnemyShot>().Any(e=>e.Alive || e.Spawning),"Firefly emitted a hostile generic projectile.");
        using var saved=new MemoryStream();using(var w=new BinaryWriter(saved,Encoding.UTF8,true))engine.Serialize(w);
        string[] first=Observe(20);saved.Position=0;using(var r=new BinaryReader(saved,Encoding.UTF8,true))engine.Deserialize(r);
        string[] second=Observe(20);Require(first.SequenceEqual(second),"Body/window/trail/slot/RNG continuation changed across save/resume.");
        body=Live();int changedPixels=0;
        if(readPixels!=null && beforePresent!=null)
        {
            body.ShadowOpacity=0;int[]? clear=null;beforePresent(()=>clear=readPixels());Tick();beforePresent(null);
            body.ShadowOpacity=255;int[]? shaded=null;beforePresent(()=>shaded=readPixels());Tick();beforePresent(null);
            Require(clear!=null && shaded!=null,"Backend did not present both scene-mask samples.");
            changedPixels=clear!.Zip(shaded!, (a,b)=>a!=b?1:0).Sum();
            Require(changedPixels>2000,"Prepared scene mask did not affect the rendered world.");
            for(int y=48*3;y<92*3;y++)for(int x=10*3;x<21*3;x++)
                Require(clear[y*768+x]==shaded![y*768+x],"World mask covered the gameplay health HUD.");
        }
        body=Live();var probe=new BusterProbe();typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe,true);
        int draws=0;engine.RNG.Advanced+=(_,_)=>draws++;
        probe.Hurt(body,1);
        Require(body.Health==0 && body.OriginalControl.Closing,"One normal native buster did not select row1 lethal damage.");
        Require(draws==1 && cues.Count(c=>c.Command==0x23)==1,"Weapon death did not emit exactly one common explosion/drop draw.");
        int collapse=0;while(body.Alive && !body.MarkedToRemove && collapse<24){Tick();collapse++;}
        Require(collapse==18,"Light collapse did not retain its eighteen source updates: "+collapse);
        for(int i=0;i<3;i++)Tick();
        Require(!engine.Entities.OfType<Mask>().Any(e=>e.Alive && !e.MarkedToRemove),"Removed firefly left a stale scene mask.");
        Require(draws==1+collapse+3 && Sounds()==prepared,"Collapse drew extra drop RNG or loaded a late sound.");
        Console.WriteLine(JsonSerializer.Serialize(new{hotarion=true,bodyFrames=3,trailFrames=5,saveResumeFrames=20,collapseUpdates=collapse,
            flightRngDraws=flightDraws-9,deathRngDraws=draws-collapse-3,lightCues=cues.Count(c=>c.Command==0x33),explosionCues=cues.Count(c=>c.Command==0x23),
            changedPixels,preparedSounds=true,muted=true,originalSlots=engine.UseOriginalObjectSlots}));return 0;

        void Tick()=>BaseEngine.RunSingleFrame();
        void CountFlight(ushort previous,ushort next)=>flightDraws++;
        Body Live()=>engine.Entities.OfType<Body>().Single(e=>e.Alive && !e.MarkedToRemove);
        string[] Observe(int count)
        {
            var rows=new List<string>();
            for(int i=0;i<count;i++)
            {
                Tick();var b=Live();var c=b.OriginalControl;
                rows.Add(JsonSerializer.Serialize(new{rng=engine.RNG.Value,x=b.Origin.X.RawValue,y=b.Origin.Y.RawValue,
                    vx=b.Velocity.X.RawValue,vy=b.Velocity.Y.RawValue,b.Visible,c.LightPhase,c.Closing,c.Animation.Frame,c.Animation.Remaining,
                    left=Convert.ToBase64String(c.Left),right=Convert.ToBase64String(c.RightEdge),
                    firstFree=engine.FindFreeX1SmallEffectSlot(engine.UseOriginalObjectSlots?31:Consts.MAX_ENTITIES),
                    trails=engine.Entities.OfType<Trail>().Where(t=>t.Alive && !t.MarkedToRemove).OrderBy(t=>t.NativeSlot)
                        .Select(t=>new{t.NativeSlot,x=t.Origin.X.RawValue,y=t.Origin.Y.RawValue,vx=t.Velocity.X.RawValue,vy=t.Velocity.Y.RawValue,
                            t.Visible,t.Facing,t.Direction,frame=t.CurrentAnimation.CurrentFrame}).ToArray()}));
            }
            return rows.ToArray();
        }
    }
    private sealed class BusterProbe:Sprite,INativeWeaponAttack
    {
        public OriginalGame WeaponGame=>OriginalGame.X1;
        public byte NativeWeaponIndex=>0;
    }
    private static void Require(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
}
