using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

internal static class FlammingleSmoke
{
    internal static int Run(BaseEngine engine)
    {
        engine.Player.NoClip=true;engine.Player.MakeInvincible();engine.Camera.FocusOn=null!;
        foreach(var actor in engine.Entities.OfType<Enemy>().ToArray()) { actor.SpawnOnNear=actor.Respawnable=false;actor.Kill(); }
        BaseEngine.RunSingleFrame();
        var p=engine.CurrentCheckpoint.CharacterPos;var origin=new Vector(p.X.Floor()+96,p.Y.Floor());
        engine.Player.Origin=origin+(-80,0);engine.Camera.SetOrigin(origin+(0,0),false);
        const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
        int prepared=((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count;
        var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        Flammingle body=engine.Entities.Create<Flammingle>(new{Origin=origin,KillOnOffscreen=false});body.Spawn();
        BaseEngine.RunSingleFrame();Require(body.CurrentAnimation.CurrentFrame==3,"Initialization did not select the native idle image.");
        for(int i=0;i<120;i++) { BaseEngine.RunSingleFrame();Require(body.State==FlammingleState.IDLE,"Attack began before the native wait elapsed."); }
        for(int i=0;i<39;i++)BaseEngine.RunSingleFrame();
        Require(!engine.Entities.OfType<FlammingleShot>().Any(e=>e.Alive),"Emission preceded the native animation marker.");
        using var saved=new MemoryStream();using(var writer=new BinaryWriter(saved,Encoding.UTF8,true))engine.Serialize(writer);
        var first=Observe();saved.Position=0;
        using(var reader=new BinaryReader(saved,Encoding.UTF8,true))engine.Deserialize(reader);
        var second=Observe();Require(first.SequenceEqual(second),"Body/projectile clocks, fractions or RNG diverged after resume.");
        body=engine.Entities.OfType<Flammingle>().Single(e=>e.Alive);
        var shot=engine.Entities.OfType<FlammingleShot>().Single(e=>e.Alive && !e.MarkedToRemove);
        Require(shot.Health==4 && !shot.Invincible && shot.AcceptShots,"The native flame must be vulnerable with four HP.");
        Require((shot.NativeSlot.Address!=0)==engine.UseOriginalObjectSlots,"Projectile did not use the selected slot policy.");
        var attacker=new DamageProbe();typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(attacker,true);
        attacker.Hurt(shot,4);
        Require(body.OriginalControl.PendingFeedback==1,"Destroyed flame did not notify the parent.");
        BaseEngine.RunSingleFrame();Require(shot.MarkedToRemove || !shot.Alive,"Fatal flame did not retire on the next update.");
        Require(cues.Count(c=>c.Command==0x23)==1,"Flame explosion cue was omitted or duplicated.");
        body.NothingDropOdd=10000;body.SmallHealthDropOdd=body.BigHealthDropOdd=body.SmallAmmoDropOdd=body.BigAmmoDropOdd=body.LifeUpDropOdd=0;
        attacker.Hurt(body,8);
        BaseEngine.RunSingleFrame();Require(body.MarkedToRemove || !body.Alive,"Body destruction was not dispatched.");
        Require(cues.Count(c=>c.Command==0x23)==2,"Body must add exactly one audible explosion.");
        Require(((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count==prepared,"Gameplay loaded an unprepared sound.");
        Require(X1FlammingleArtData.Frames.Length==23,"The complete native atlas must be prepared.");
        Console.WriteLine(JsonSerializer.Serialize(new{flammingle=true,saveResumeFrames=60,nativeFrames=23,explosionCues=2,preparedSounds=true,muted=true,originalSlots=engine.UseOriginalObjectSlots}));return 0;
        string[] Observe()
        {
            var result=new List<string>();
            for(int i=0;i<60;i++)
            {
                BaseEngine.RunSingleFrame();var actor=engine.Entities.OfType<Flammingle>().Single(e=>e.Alive);
                var flames=engine.Entities.OfType<FlammingleShot>().Where(e=>e.Alive && !e.MarkedToRemove).ToArray();
                Require(flames.Length==1,"The attack marker must emit exactly one flame.");
                var flame=flames[0];
                result.Add(JsonSerializer.Serialize(new{seed=engine.RNG.Value,actor.Index,x=actor.Origin.X.RawValue,y=actor.Origin.Y.RawValue,
                    actor.CurrentStateID,frame=actor.CurrentAnimation.CurrentFrame,actor.OriginalControl.Phase,actor.OriginalControl.Subphase,
                    actor.OriginalControl.Counter,actor.OriginalControl.Animation.Remaining,
                    shot=new{flame.Index,x=flame.Origin.X.RawValue,y=flame.Origin.Y.RawValue,vx=flame.Velocity.X.RawValue,vy=flame.Velocity.Y.RawValue,
                        flame.OriginalControl.Phase,flame.OriginalControl.Subphase,flame.OriginalControl.Angle,flame.NativeSlot.Address,
                        frame=flame.CurrentAnimation.CurrentFrame,flame.OriginalControl.Animation.Remaining}}));
            }
            return result.ToArray();
        }
    }
    private sealed class DamageProbe : Sprite { }
    private static void Require(bool value,string message) { if(!value)throw new InvalidOperationException(message); }
}
