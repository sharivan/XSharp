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
        var first=Observe();saved.Position=0;
        using(var reader=new BinaryReader(saved,Encoding.UTF8,true))engine.Deserialize(reader);
        var second=Observe();Require(first.SequenceEqual(second),"Igloo/Tombot continuation diverged after restore.");
        Require(Prepared()==prepared,"Igloo/Tombot loaded sound assets during gameplay.");
        Require(engine.Entities.OfType<Igloo>().Single(e=>e.Alive).OriginalSpawner.Phase==4,"Unexpected generator phase after continuation.");
        Console.WriteLine(JsonSerializer.Serialize(new{igloo=true,firstAttempt=156,saveResumeFrames=100,preparedAssets=true,muted=true}));
        return 0;
        string[] Observe()
        {
            var result=new List<string>();
            for(int i=0;i<100;i++)
            {
                BaseEngine.RunSingleFrame();
                var generator=engine.Entities.OfType<Igloo>().Single(e=>e.Alive).OriginalSpawner;
                result.Add($"{engine.RNG.Value}:{generator.Phase}:{generator.Remaining}:{generator.SpawnCounter}:"+
                    string.Join(';',engine.Entities.Where(e=>e.Alive && !e.MarkedToRemove && e is Tombot or TombotLoad)
                        .OrderBy(e=>e.Index).Select(e=>JsonSerializer.Serialize(new{e.Index,type=e.GetType().Name,
                            x=e.Origin.X.RawValue,y=e.Origin.Y.RawValue,e.CurrentStateID,
                            vx=((Sprite)e).Velocity.X.RawValue,vy=((Sprite)e).Velocity.Y.RawValue,
                            frame=((Sprite)e).CurrentAnimation?.CurrentFrame}))));
            }
            return result.ToArray();
        }
    }
    private static void Require(bool condition,string message)
    { if(!condition)throw new InvalidOperationException(message); }
}
