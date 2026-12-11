using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Enemies.X1.Missile;
using Keys = XSharp.Engine.Keys;

internal static class MissileSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        Require(engine.CurrentStage==5,"Missile check requires imported X1 stage05.");
        var body=engine.Entities.OfType<Body>().FirstOrDefault(e=>e.DestructionStrips==7)
            ?? throw new InvalidOperationException("Native upper receiver was not imported.");
        foreach(var e in engine.Entities.OfType<Enemy>().Where(e=>e!=body).ToArray())
        { e.Respawnable=e.SpawnOnNear=false; e.Kill(); }
        body.SpawnOnNear=body.Respawnable=false;
        if(!body.Alive && !body.Spawning)body.Spawn();
        engine.Camera.FocusOn=null!;engine.NoCameraConstraints=true;
        engine.Player.GodMode=true;engine.Player.NoClip=true;input(Keys.NONE);
        for(int i=0;i<3;i++)Tick();
        Require(body.Alive && body.Health==32 && !body.Visible && body.ContactDamage==0,"Wrong invisible map receiver initialization.");
        var center=body.Origin;
        int strips=body.DestructionStrips;
        engine.Camera.SetOrigin(center,false);
        engine.Player.Origin=center+(-100,16);engine.Player.Velocity=Vector.NULL_VECTOR;
        engine.Player.Direction=Direction.RIGHT;
        const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
        int Sounds()=>((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count;
        int prepared=Sounds();
        input(Keys.SHOT);Tick();input(Keys.NONE);
        for(int i=0;i<30 && body.Health==32;i++)Tick();
        Require(body.Health==31,"A real normal X1 buster did not hit the invisible receiver for one HP.");
        var probe=new NormalBusterProbe();typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe,true);
        while(body.Health>0){probe.Hurt(body,1);Tick();}
        Require(!body.MarkedToRemove && body.OriginalControl.Phase is 2 or 4,"Lethal hit bypassed the delayed strip controller.");
        for(int i=0;i<10 && body.OriginalControl.RemovedStrips==0;i++)Tick();
        Require(body.OriginalControl.RemovedStrips==1,"First native strip was not removed.");
        using var saved=new MemoryStream();using(var writer=new BinaryWriter(saved,Encoding.UTF8,true))engine.Serialize(writer);
        var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        int draws=0;engine.RNG.Advanced+=CountDraw;
        string[] a=Observe(20);saved.Position=0;using(var reader=new BinaryReader(saved,Encoding.UTF8,true))engine.Deserialize(reader);
        string[] b=Observe(20);Require(a.SequenceEqual(b),"Receiver/tiles/tremor/explosion slots/RNG diverged after save/load.");
        body=Live();
        for(int i=0;i<60 && body.Alive && !body.MarkedToRemove;i++)Tick();
        Require(!body.Alive && !body.Spawning && !body.Respawnable,"Destroyed target rearmed its proximity placement: "+
            JsonSerializer.Serialize(new{body.Alive,body.Spawning,body.MarkedToRemove,body.Respawnable,body.OriginalControl.RemovedStrips}));
        for(int i=0;i<7;i++)Tick();
        Require(!engine.Entities.Any(e=>e.Alive && !e.MarkedToRemove && e is ICameraShakeSource),"Last strip left an endless tremor.");
        Require(Sounds()==prepared,"Destruction loaded unprepared sound assets.");
        engine.RNG.Advanced-=CountDraw;
        Console.WriteLine(JsonSerializer.Serialize(new{missile=true,nativePlacement=true,realBusterHit=true,invisibleReceiver=true,
            health=32,strips,snapshotFrames=20,mapWrites=true,pairedCues=true,rngSchedule=true,tremorCleanup=true,
            preparedSounds=true,muted=true,originalSlots=engine.UseOriginalObjectSlots}));return 0;

        void Tick()=>BaseEngine.RunSingleFrame();
        void CountDraw(ushort _,ushort __)=>draws++;
        Body Live()=>engine.Entities.OfType<Body>().Single(e=>e.Alive && !e.MarkedToRemove);
        string[] Observe(int count)
        {
            var rows=new List<string>();
            for(int i=0;i<count;i++)
            {
                body=Live();int before=body.OriginalControl.RemovedStrips;draws=0;cues.Clear();Tick();body=Live();
                int removed=body.OriginalControl.RemovedStrips-before;
                Require(draws==1+removed*4,"Strip RNG changed beyond the ordinary frame step: "+draws);
                Require(cues.Count(c=>c.Command==0x23 && c.Source==typeof(Body).FullName)==removed*2,"Wrong paired explosion cues.");
                var p=center+body.DestructionOffset;
                var maps=Enumerable.Range(0,strips).SelectMany(x=>Enumerable.Range(0,4).Select(y=>
                    engine.World.ForegroundLayout.GetMapFrom(p+(x*16,y*16)+Consts.WORLD_OFFSET)?.ID??-1)).ToArray();
                rows.Add(JsonSerializer.Serialize(new{engine.FrameCounter,rng=engine.RNG.Value,x=body.Origin.X.RawValue,y=body.Origin.Y.RawValue,
                    body.OriginalControl.Phase,body.OriginalControl.RemovedStrips,maps,offsets=engine.Entities.Where(e=>e.Alive && !e.MarkedToRemove && e is ICameraShakeSource)
                        .Select(e=>new{e.Index,x=((ICameraShakeSource)e).CameraShakeOffset.X.RawValue}).ToArray(),
                    effects=engine.Entities.OfType<Sprite>().Where(e=>e.Alive && !e.MarkedToRemove && e is IX1SmallPoolEffect)
                        .OrderBy(e=>e.Index).Select(e=>new{e.Index,x=e.Origin.X.RawValue,y=e.Origin.Y.RawValue,slot=((IX1SmallPoolEffect)e).NativeSlot,
                            frame=e.CurrentAnimation.CurrentFrame}).ToArray()}));
            }
            return rows.ToArray();
        }
    }
    private sealed class NormalBusterProbe:Sprite,INativeWeaponAttack
    {
        public OriginalGame WeaponGame=>OriginalGame.X1;
        public byte NativeWeaponIndex=>0;
    }
    private static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
}
