using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
internal static class SpikySmoke
{
    private static (int Floor,int X) Fixture(BaseEngine engine)
    {
        var p=engine.CurrentCheckpoint.CharacterPos;return ((p.Y.Floor()+64)&~15,p.X.Floor()+96);
    }
    internal static void PrepareTerrain(BaseEngine engine)
    {
        var (floor,x)=Fixture(engine);
        for(int col=0;col<x+256;col+=16)
            for(int row=floor-128;row<=floor+32;row+=16)
                engine.World.ForegroundLayout.AddMap((col,row),row==floor?CollisionData.SOLID:CollisionData.NONE);
    }
    internal static int Run(BaseEngine engine)
    {
        engine.Player.NoClip=true;engine.Player.MakeInvincible();engine.Camera.FocusOn=null!;
        foreach(var actor in engine.Entities.OfType<Enemy>().ToArray()) { actor.SpawnOnNear=actor.Respawnable=false;actor.Kill(); }
        BaseEngine.RunSingleFrame();var (floor,x)=Fixture(engine);var origin=new Vector(x,floor-19);
        engine.Player.Origin=(x+100,floor-64);engine.Camera.SetOrigin(origin+(64,0),false);
        var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
        int prepared=((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count;
        Spiky body=engine.Entities.Create<Spiky>(new{Origin=origin,KillOnOffscreen=false});body.Spawn();BaseEngine.RunSingleFrame();
        Require(body.Origin==new Vector(x,floor-20),"Native initial terrain correction changed.");
        BaseEngine.RunSingleFrame();Require(body.Origin==new Vector(x+1.5,floor-20),"Native flat rolling speed changed.");
        Require(body.CurrentAnimation.CurrentFrameBoundingBox.Width==47,"The native OAM frame was cropped incorrectly.");
        // The damage dispatcher writes the field before OnDamaged; the public
        // Health setter deliberately requests Break immediately and is not that path.
        typeof(Sprite).GetField("health",hidden)!.SetValue(body,FixedSingle.ZERO);
        typeof(Spiky).GetMethod("OnDamaged",hidden)!.Invoke(body,[null,(FixedSingle)2]);
        Require(body.Health==1 && body.State==SpikyState.SKIDDING,"Depleted shell did not become the one-HP wheel.");
        BaseEngine.RunSingleFrame();BaseEngine.RunSingleFrame();
        using var saved=new MemoryStream();using(var writer=new BinaryWriter(saved,Encoding.UTF8,true))engine.Serialize(writer);
        var first=Observe();saved.Position=0;
        using(var reader=new BinaryReader(saved,Encoding.UTF8,true))engine.Deserialize(reader);
        var second=Observe();Require(first.SequenceEqual(second),"Exposed wheel diverged after save/load.");
        for(int i=0;i<5;i++)BaseEngine.RunSingleFrame();
        Require(!engine.Entities.OfType<Spiky>().Any(e=>e.Alive && !e.MarkedToRemove),"The terminal marker did not retire the wheel after its three-update delay.");
        Require(cues.Count(c=>c.Command==0x23)==1,"Native explosion cue was omitted or repeated.");
        Require(((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count==prepared,"Gameplay loaded an unprepared sound.");
        Console.WriteLine(JsonSerializer.Serialize(new{spiky=true,saveResumeFrames=40,nativeWidth=47,explosionCues=1,preparedSounds=true,muted=true,originalSlots=engine.UseOriginalObjectSlots}));return 0;
        string[] Observe()
        {
            var result=new List<string>();
            for(int i=0;i<40;i++)
            {
                BaseEngine.RunSingleFrame();var actor=engine.Entities.OfType<Spiky>().Single(e=>e.Alive && !e.MarkedToRemove);
                result.Add(JsonSerializer.Serialize(new{seed=engine.RNG.Value,actor.Index,x=actor.Origin.X.RawValue,y=actor.Origin.Y.RawValue,
                    vx=actor.Velocity.X.RawValue,vy=actor.Velocity.Y.RawValue,health=actor.Health.RawValue,actor.CurrentStateID,frame=actor.CurrentAnimation.CurrentFrame,
                    actor.OriginalControl.Phase,actor.OriginalControl.Subphase,actor.OriginalControl.DeathCounter,actor.OriginalControl.Animation.Remaining}));
            }
            return result.ToArray();
        }
    }
    private static void Require(bool value,string message) { if(!value)throw new InvalidOperationException(message); }
}
