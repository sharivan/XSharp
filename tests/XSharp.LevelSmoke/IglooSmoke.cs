using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Tombot;
using XSharp.Math.Fixed.Geometry;

internal static class IglooSmoke
{
    internal static int Run(BaseEngine engine)
    {
        engine.Player.NoClip=true;engine.Player.MakeInvincible();engine.Camera.FocusOn=null!;
        foreach(var enemy in engine.Entities.OfType<Enemy>().ToArray())
        { enemy.SpawnOnNear=enemy.Respawnable=false;enemy.Kill(); }
        BaseEngine.RunSingleFrame();
        var p=engine.CurrentCheckpoint.CharacterPos;
        var origin=new Vector(p.X.Floor()+64,p.Y.Floor());
        engine.Player.Origin=origin+(160,0);engine.Camera.SetOrigin(origin+(64,80),false);
        const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
        int Prepared()=>((System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",hidden)!.GetValue(engine)!).Count;
        int prepared=Prepared();
        Igloo igloo=engine.Entities.Create<Igloo>(new{Origin=origin,KillOnOffscreen=false});igloo.Spawn();
        BaseEngine.RunSingleFrame();
        for(int i=0;i<155;i++)BaseEngine.RunSingleFrame();
        Require(!engine.Entities.OfType<Tombot>().Any(e=>e.Alive||e.Spawning),"Igloo emitted before its native initial wait.");
        BaseEngine.RunSingleFrame();
        Require(engine.Entities.OfType<Tombot>().Count(e=>e.Alive||e.Spawning)==1,"Igloo did not emit on admitted update156.");
        for(int i=0;i<3;i++)BaseEngine.RunSingleFrame();
        using var saved=new MemoryStream();
        using(var writer=new BinaryWriter(saved,Encoding.UTF8,true))engine.Serialize(writer);
        int maxFragments=0,maxDust=0;
        var first=Observe();saved.Position=0;
        using(var reader=new BinaryReader(saved,Encoding.UTF8,true))engine.Deserialize(reader);
        var second=Observe();Require(first.SequenceEqual(second),"Igloo/Tombot continuation diverged after restore.");
        Require(maxFragments>=2 && maxDust>=1,"Native Tombot body did not emit its detached effects in the complete host.");
        Require(Prepared()==prepared,"Igloo/Tombot loaded sound assets during gameplay.");
        Require(engine.Entities.OfType<Igloo>().Single(e=>e.Alive).OriginalSpawner.Phase==4,"Unexpected generator phase after continuation.");
        Console.WriteLine(JsonSerializer.Serialize(new{igloo=true,firstAttempt=156,saveResumeFrames=100,nativeBodyAndEffects=true,originalSlots=engine.UseOriginalObjectSlots,preparedAssets=true,muted=true}));
        return 0;
        string[] Observe()
        {
            var result=new List<string>();int turningUpdates=0;
            for(int i=0;i<100;i++)
            {
                if(i==0)engine.Player.Origin=origin+(-80,0); // Force the first, already right-facing bird to turn.
                BaseEngine.RunSingleFrame();
                foreach(var bird in engine.Entities.OfType<Tombot>().Where(e=>e.Alive && !e.MarkedToRemove))
                {
                    Require(bird.CurrentAnimation!=null,"Native Tombot lost its render animation.");
                    Require(bird.CurrentAnimation.CurrentFrame==bird.OriginalControl.Animation.Frame,"Native Tombot render image diverged from its script.");
                    if(bird.State==TombotState.TURNING)turningUpdates++;
                }
                maxFragments=System.Math.Max(maxFragments,engine.Entities.OfType<TombotLoad>().Count(e=>e.Alive));
                maxDust=System.Math.Max(maxDust,engine.Entities.OfType<TombotTakeoffDust>().Count(e=>e.Alive));
                var generator=engine.Entities.OfType<Igloo>().Single(e=>e.Alive).OriginalSpawner;
                result.Add($"{engine.RNG.Value}:{generator.Phase}:{generator.Remaining}:{generator.SpawnCounter}:"+
                    string.Join(';',engine.Entities.Where(e=>e.Alive && !e.MarkedToRemove && e is Tombot or TombotLoad or TombotTakeoffDust)
                        .OrderBy(e=>e.Index).Select(e=>JsonSerializer.Serialize(new{e.Index,type=e.GetType().Name,
                            x=e.Origin.X.RawValue,y=e.Origin.Y.RawValue,e.CurrentStateID,
                            vx=((Sprite)e).Velocity.X.RawValue,vy=((Sprite)e).Velocity.Y.RawValue,
                            frame=((Sprite)e).CurrentAnimation?.CurrentFrame,
                            nativePhase=e is Tombot body?body.OriginalControl.Phase:0,
                            nativeCounter=e is Tombot bird?bird.OriginalControl.Counter:0,
                            nativeScript=e switch { Tombot t=>t.OriginalControl.Animation.ScriptAddress,TombotLoad t=>t.OriginalControl.Animation.ScriptAddress,TombotTakeoffDust t=>t.OriginalControl.Animation.ScriptAddress,_=>0 },
                            nativeRemaining=e switch { Tombot t=>t.OriginalControl.Animation.Remaining,TombotLoad t=>t.OriginalControl.Animation.Remaining,TombotTakeoffDust t=>t.OriginalControl.Animation.Remaining,_=>0 }}))));
            }
            Require(turningUpdates>=15,"Complete-host replay did not traverse the native marker-driven turn.");
            return result.ToArray();
        }
    }
    private static void Require(bool condition,string message)
    { if(!condition)throw new InvalidOperationException(message); }
}
