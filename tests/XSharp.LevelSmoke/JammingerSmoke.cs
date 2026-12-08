using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;
internal static class JammingerSmoke
{
    internal static int Run(BaseEngine engine)
    {
        engine.Player.NoClip=true;engine.Player.MakeInvincible();engine.Camera.FocusOn=null!;
        foreach(var actor in engine.Entities.OfType<Enemy>().ToArray()) { actor.SpawnOnNear=actor.Respawnable=false;actor.Kill(); }
        BaseEngine.RunSingleFrame();
        var p=engine.CurrentCheckpoint.CharacterPos;var origin=new Vector(p.X.Floor()+64,p.Y.Floor());
        engine.Player.Origin=origin+(100,2);engine.Camera.SetOrigin(origin+(64,80),false);
        const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
        int prepared=((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count;
        Jamminger body=engine.Entities.Create<Jamminger>(new{Origin=origin,KillOnOffscreen=false});body.Spawn();
        BaseEngine.RunSingleFrame();Require(body.Origin==origin,"Spawn moved before native initialization.");
        Require(body.CurrentAnimation.CurrentFrame==1,"Initialization missed the root animation advance.");
        BaseEngine.RunSingleFrame();Require(body.Origin==origin+(3,0),"Pursuit did not use native quantized aim.");
        Require(body.CurrentAnimation.CurrentFrameBoundingBox.Width==31,"Runtime atlas has an incorrect native crop.");
        engine.Player.Origin=origin+(20,0);BaseEngine.RunSingleFrame();
        Require(body.OriginalControl.Phase==4,"Near pursuit did not enter deceleration.");
        typeof(Jamminger).GetMethod("OnHurt",hidden)!.Invoke(body,[engine.Player,(XSharp.Math.Fixed.FixedSingle)1]);
        using var saved=new MemoryStream();using(var writer=new BinaryWriter(saved,Encoding.UTF8,true))engine.Serialize(writer);
        var first=Observe();saved.Position=0;
        using(var reader=new BinaryReader(saved,Encoding.UTF8,true))engine.Deserialize(reader);
        var second=Observe();Require(first.SequenceEqual(second),"Pending contact or controller state diverged after resume.");
        Require(((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count==prepared,"Gameplay loaded an unprepared sound.");
        Console.WriteLine(JsonSerializer.Serialize(new{jamminger=true,saveResumeFrames=80,nativeWidth=31,preparedSounds=true,muted=true,originalSlots=engine.UseOriginalObjectSlots}));return 0;
        string[] Observe()
        {
            var result=new List<string>();
            for(int i=0;i<80;i++)
            {
                BaseEngine.RunSingleFrame();var actor=engine.Entities.OfType<Jamminger>().Single(e=>e.Alive);
                if(i==0)Require(actor.State==JammingerState.LAUGHING,"Saved successful-contact latch was not consumed.");
                result.Add(JsonSerializer.Serialize(new{seed=engine.RNG.Value,actor.Index,x=actor.Origin.X.RawValue,y=actor.Origin.Y.RawValue,
                    vx=actor.Velocity.X.RawValue,vy=actor.Velocity.Y.RawValue,actor.CurrentStateID,frame=actor.CurrentAnimation.CurrentFrame,
                    actor.OriginalControl.Phase,actor.OriginalControl.Subphase,actor.OriginalControl.Counter,actor.OriginalControl.Animation.Remaining}));
            }
            return result.ToArray();
        }
    }
    private static void Require(bool value,string message) { if(!value)throw new InvalidOperationException(message); }
}
