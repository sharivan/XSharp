using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.RayBit;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class RayBitSmoke
{
    internal static int Run(BaseEngine engine)
    {
        engine.Player.NoClip=true;engine.Player.MakeInvincible();engine.Camera.FocusOn=null!;
        foreach(var actor in engine.Entities.OfType<Enemy>().ToArray()) { actor.SpawnOnNear=actor.Respawnable=false;actor.Kill(); }
        BaseEngine.RunSingleFrame();
        var p=engine.CurrentCheckpoint.CharacterPos;
        var origin=new Vector(p.X.Floor()+64,p.Y.Floor());
        engine.Player.Origin=origin+(96,0);engine.Camera.SetOrigin(origin+(64,80),false);
        var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
        int prepared=((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count;
        RayBit body=engine.Entities.Create<RayBit>(new{Origin=origin,KillOnOffscreen=false});body.Spawn();
        BaseEngine.RunSingleFrame();
        body.State=RayBitState.SHOOTING;
        int ticks=0;
        while(!cues.Any(c=>c.Command==0x33) && ticks++<40)BaseEngine.RunSingleFrame();
        Require(ticks==12,$"Native initial firing delay changed: {ticks}");
        var shot=engine.Entities.OfType<RayBitShot>().Single(e=>e.Alive);
        Require(shot.OriginalControl.Velocity==new Vector(2.25,0),"Projectile lost its emitted velocity.");
        Require(shot.Hitbox.Center.Y==origin.Y-20,"Projectile collision center differs from nativeD402.");
        Require(shot.CurrentAnimation.CurrentFrameBoundingBox.Width==16,"Projectile reused a body frame.");
        Require(shot.NativeSlot.Address==(engine.UseOriginalObjectSlots?0x1428:0),"Wrong projectile pool slot.");
        for(int i=0;i<3;i++)BaseEngine.RunSingleFrame();
        using var saved=new MemoryStream();
        using(var writer=new BinaryWriter(saved,Encoding.UTF8,true))engine.Serialize(writer);
        var first=Observe();saved.Position=0;
        using(var reader=new BinaryReader(saved,Encoding.UTF8,true))engine.Deserialize(reader);
        var second=Observe();Require(first.SequenceEqual(second),"Body/projectile/native-slot state diverged after resume.");
        Require(cues.Count(c=>c.Command==0x33)==1,"Projectile initialization replayed its launch cue.");
        Require(((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count==prepared,"Gameplay loaded an unprepared sound.");
        Console.WriteLine(JsonSerializer.Serialize(new{rayBit=true,firstShot=ticks,projectileFrame=10,projectileWidth=16,saveResumeFrames=40,
            originalSlots=engine.UseOriginalObjectSlots,launchCues=1,preparedSounds=true,muted=true}));return 0;
        string[] Observe()
        {
            var result=new List<string>();
            for(int i=0;i<40;i++)
            {
                BaseEngine.RunSingleFrame();
                result.Add(engine.RNG.Value+":"+string.Join(';',engine.Entities.Where(e=>e.Alive && !e.MarkedToRemove && e is RayBit or RayBitShot)
                    .OrderBy(e=>e.Index).Select(e=>e is RayBit b?JsonSerializer.Serialize(new{b.Index,x=b.Origin.X.RawValue,y=b.Origin.Y.RawValue,b.CurrentStateID,renderFrame=b.CurrentAnimation.CurrentFrame,b.OriginalControl.Phase,b.OriginalControl.Counter,
                        b.OriginalControl.Right,b.OriginalControl.Animation.Frame,b.OriginalControl.Animation.Remaining}):
                        JsonSerializer.Serialize(new{e.Index,x=e.Origin.X.RawValue,y=e.Origin.Y.RawValue,renderFrame=((RayBitShot)e).CurrentAnimation.CurrentFrame,((RayBitShot)e).OriginalControl.Remaining,
                            vx=((RayBitShot)e).OriginalControl.Velocity.X.RawValue,vy=((RayBitShot)e).OriginalControl.Velocity.Y.RawValue,
                            ((RayBitShot)e).NativeSlot}))));
            }
            return result.ToArray();
        }
    }
    private static void Require(bool value,string message) { if(!value)throw new InvalidOperationException(message); }
}
