using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Sound;
using XSharp.Enemies.X1;
using SeaAttacker = XSharp.Enemies.X1.SeaAttacker;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;

internal static class SeaAttackerSmoke
{
    internal static int Run(BaseEngine engine)
    {
        engine.Player.NoClip=true;engine.Player.MakeInvincible();engine.Camera.FocusOn=null!;
        // This isolated group fixture relocates the camera without traversing the
        // stage's camera-lock splitters. Do not clamp its no-clip probe back into
        // the initial checkpoint's camera limits while crossing the new boundary.
        engine.NoCameraConstraints=true;
        foreach(var actor in engine.Entities.OfType<Enemy>().ToArray()) { actor.SpawnOnNear=actor.Respawnable=false;actor.Kill(); }
        var emitters=engine.Entities.OfType<SeaAttackerSpawner>().OrderBy(e=>e.Origin.X.RawValue).ToArray();
        Require(emitters.Length==5,"The imported Octopus level must contain all five native emitters.");
        Require(emitters.Select(e=>e.ExtendedRise).SequenceEqual(new[]{true,true,false,true,true}),"Emitter placement meanings were not restored.");
        var emitter=emitters[2];var origin=emitter.Origin;
        Require(origin==new Vector(2143,704),"Native emitter position changed.");
        foreach(var other in emitters.Where(e=>e!=emitter)) { other.SpawnOnNear=other.Respawnable=false;other.Kill(); }
        // Enter the emitter column with the right edge before centering the probe.
        // A direct jump to the center skips that band in CameraEventScanner.
        int boundary = (origin.X.Floor() & ~31) - 256;
        engine.Player.Origin=origin+(-32,-32);
        engine.Camera.SetOrigin(new Vector(boundary - 1 + 128, origin.Y - 48),false);
        BaseEngine.RunSingleFrame();
        Require(!emitter.Alive && !emitter.Spawning,"Emitter activated before its column entered the camera.");
        engine.Camera.SetOrigin(new Vector(boundary + 128, origin.Y - 48),false);
        BaseEngine.RunSingleFrame();
        engine.Player.Origin=origin+(0,-32);engine.Camera.SetOrigin(origin+(0,-48),false);
        const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
        int prepared=((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count;
        var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        for(int i=0;i<50 && !engine.Entities.OfType<SeaAttacker>().Any(e=>e.Alive);i++)BaseEngine.RunSingleFrame();
        var initial=engine.Entities.OfType<SeaAttacker>().Where(e=>e.Alive).OrderBy(e=>e.RiseBand).ToArray();
        Require(initial.Length==3,"Proximity admission did not create the three-band group: "+JsonSerializer.Serialize(new{count=initial.Length,emitter.Alive,emitter.MarkedToRemove,emitter.SpawnOnNear,emitter.OriginalControl.Phase,emitter.OriginalControl.Wait,frame=engine.FrameCounter,playerX=engine.Player.Origin.X.RawValue,playerY=engine.Player.Origin.Y.RawValue,cameraX=engine.Camera.Left.RawValue,cameraY=engine.Camera.Top.RawValue}));
        Require(initial.Select(e=>e.RiseBand).SequenceEqual(new[]{SeaAttackerRiseBand.Low,SeaAttackerRiseBand.Middle,SeaAttackerRiseBand.High}),"Native group bands changed.");
        Require(initial.All(e=>e.CurrentAnimation.CurrentFrame==0 && e.CurrentAnimation.CurrentFrameBoundingBox.Width==24),"Body did not use the native initial OAM frame.");
        Require(engine.Entities.OfType<XSharp.Engine.Entities.Triggers.ChangeDynamicPropertyTrigger>().Any(t=>t.Origin==origin && t.Property==XSharp.Engine.Entities.Triggers.DynamicProperty.PALETTE && t.Forward==1 && t.Backward==0),"Admission did not create the native palette boundary.");
        emitter.SpawnOnNear=emitter.Respawnable=false;emitter.Kill();
        var input=engine.GetType().GetProperty("Input")!;
        engine.Player.Origin=origin+(-8,-32);input.SetValue(engine,XSharp.Engine.Keys.NONE);BaseEngine.RunSingleFrame();
        input.SetValue(engine,XSharp.Engine.Keys.RIGHT);
        for(int i=0;i<10;i++)BaseEngine.RunSingleFrame();
        Require(engine.Palette==1,"Crossing the emitted boundary to the right did not select palette1: "+JsonSerializer.Serialize(new{playerX=engine.Player.Origin.X.Floor(),playerY=engine.Player.Origin.Y.Floor(),lastX=engine.Player.LastOrigin.X.Floor(),engine.Player.InputLocked,engine.Player.CurrentStateID,palette=engine.Palette,triggers=engine.Entities.OfType<XSharp.Engine.Entities.Triggers.ChangeDynamicPropertyTrigger>().Where(t=>t.Origin==origin).Select(t=>new{t.Enabled,t.Alive,t.MarkedToRemove,t.Triggers,left=t.Hitbox.Left.Floor(),right=t.Hitbox.Right.Floor(),top=t.Hitbox.Top.Floor(),bottom=t.Hitbox.Bottom.Floor()}).ToArray()}));
        input.SetValue(engine,XSharp.Engine.Keys.LEFT);
        var returnRoute=new List<object>();
        // Input is sampled after this host update and a facing change consumes
        // one no-clip update, so allow both before requiring a return crossing.
        for(int i=0;i<12;i++)
        {
            BaseEngine.RunSingleFrame();
            returnRoute.Add(new{x=engine.Player.Origin.X.Floor(),y=engine.Player.Origin.Y.Floor(),palette=engine.Palette});
        }
        input.SetValue(engine,XSharp.Engine.Keys.NONE);
        Require(engine.Palette==0,"Crossing the emitted boundary back did not restore palette0: "+JsonSerializer.Serialize(returnRoute));
        using var saved=new MemoryStream();using(var writer=new BinaryWriter(saved,Encoding.UTF8,true))engine.Serialize(writer);
        var first=Observe();saved.Position=0;
        using(var reader=new BinaryReader(saved,Encoding.UTF8,true))engine.Deserialize(reader);
        var second=Observe();Require(first.SequenceEqual(second),"Grouped bodies diverged after save/resume.");
        var body=engine.Entities.OfType<SeaAttacker>().First(e=>e.Alive);
        Require((body.NativeSlot.Address!=0)==engine.UseOriginalObjectSlots,"Regular enemy slot policy was not applied.");
        var attacker=new DamageProbe();typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(attacker,true);attacker.Hurt(body,2);
        Require(body.Alive && !body.MarkedToRemove,"Fatal damage must wait for the body's next dispatch.");
        BaseEngine.RunSingleFrame();Require(body.MarkedToRemove || !body.Alive,"Native destruction did not retire the body.");
        Require(cues.Count(c=>c.Command==0x23)==1,"Native death must queue exactly one explosion.");
        Require(((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count==prepared,"Gameplay loaded an unprepared sound.");
        Console.WriteLine(JsonSerializer.Serialize(new{seaAttacker=true,emitters=5,group=3,nativeFrames=14,saveResumeFrames=80,explosionCues=1,paletteCrossing=true,preparedSounds=true,muted=true,originalSlots=engine.UseOriginalObjectSlots}));return 0;
        string[] Observe()
        {
            var result=new List<string>();
            for(int i=0;i<80;i++)
            {
                BaseEngine.RunSingleFrame();var bodies=engine.Entities.OfType<SeaAttacker>().Where(e=>e.Alive).OrderBy(e=>e.RiseBand).ToArray();
                Require(bodies.Length==3,"Group retired during its rise/transform/travel fixture.");
                result.Add(JsonSerializer.Serialize(new{seed=engine.RNG.Value,bodies=bodies.Select(e=>new{e.Index,e.RiseBand,
                    x=e.Origin.X.RawValue,y=e.Origin.Y.RawValue,vx=e.Velocity.X.RawValue,vy=e.Velocity.Y.RawValue,
                    e.OriginalControl.Phase,e.OriginalControl.Subphase,e.OriginalControl.Wait,e.OriginalControl.Spherical,
                    frame=e.CurrentAnimation.CurrentFrame,e.OriginalControl.Animation.Remaining,e.NativeSlot.Address}).ToArray()}));
            }
            return result.ToArray();
        }
    }
    private sealed class DamageProbe : Sprite { }
    private static void Require(bool value,string message) { if(!value)throw new InvalidOperationException(message); }
}
