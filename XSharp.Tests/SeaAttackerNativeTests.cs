using System.Reflection;
using XSharp.Engine;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;
namespace XSharp.Tests;
public partial class CommonEnemyIntegrationTests
{
    private void TickSeaAttacker(SeaAttacker actor)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
        actor.PreThink();actor.DoFrame();actor.PostThink();
    }
    [Fact]
    public void SeaAttackerUsesItsOriginalTwoPixelRiseInsteadOfRemainingInGenericIdle()
    {
        Prepare(typeof(SeaAttacker));Target().NoClip=true;
        var actor=(SeaAttacker)Spawn(typeof(SeaAttacker));actor.KillOnOffscreen=false;
        TickSeaAttacker(actor);TickSeaAttacker(actor);
        Assert.Equal(new Vector(100,98),actor.Origin);
    }
    [Theory]
    [InlineData(false,3)] [InlineData(true,2)]
    public void SeaAttackerEmitterCreatesOnlyNativeBodiesWithSemanticRiseBands(bool extended,int expected)
    {
        Prepare(typeof(SeaAttacker));Target().NoClip=true;engine.Camera.SetOrigin((128,128),false);
        var actions=Get<Dictionary<string,XSharp.Engine.Graphics.PrecacheAction>>("precacheActions");
        actions[typeof(XSharp.Engine.Entities.Triggers.ChangeDynamicPropertyTrigger).AssemblyQualifiedName!]=new(typeof(XSharp.Engine.Entities.Triggers.ChangeDynamicPropertyTrigger)){Called=true};
        actions[typeof(SeaAttackerSpawner).AssemblyQualifiedName!]=new(typeof(SeaAttackerSpawner)){Called=true};
        SeaAttackerSpawner emitter=engine.Entities.Create<SeaAttackerSpawner>(new{Origin=new Vector(100,100),ExtendedRise=extended,KillOnOffscreen=false});
        emitter.Spawn();emitter.NotifySpawn();emitter.PostSpawn();
        for(int i=0;i<38;i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
            emitter.PreThink();emitter.DoFrame();emitter.PostThink();
        }
        var bodies=engine.Entities.OfType<SeaAttacker>().ToArray();Assert.Equal(expected,bodies.Length);
        Assert.Equal(Enumerable.Range(0,expected).Reverse().Select(i=>(XSharp.Gameplay.X1.SeaAttackerRiseBand)i),bodies.Select(b=>b.RiseBand));
        Assert.All(bodies,b=>{Assert.Equal(extended,b.ExtendedRise);Assert.Equal((ushort)0,b.Subtype);});
        Assert.Empty(engine.Entities.OfType<XSharp.Enemies.Common.EnemyShot>());
    }
    [Fact]
    public void SeaAttackerNamedFactoryIsOptionalAndRegisteredTransactionallyWithItsModule()
    {
        Prepare(typeof(SeaAttacker));
        Get<Dictionary<string,XSharp.Engine.Graphics.PrecacheAction>>("precacheActions")[typeof(SeaAttackerSpawner).AssemblyQualifiedName!]=new(typeof(SeaAttackerSpawner)){Called=true};
        var registry=new XSharp.Engine.Content.EnemyContentRegistry();
        Assert.False(registry.TryCreateEntity("logic_sea_attacker_spawner",engine,(100,200),out _));
        registry.RegisterModule(new X1EnemiesModule());
        Assert.True(registry.TryCreateEntity("logic_sea_attacker_spawner",engine,(100,200),out var entity));
        Assert.IsType<SeaAttackerSpawner>(entity);Assert.Equal(new Vector(100,200),entity.Origin);Assert.True(entity.SpawnOnNear);
        Assert.True(entity.Hitbox.Width>0 && entity.Hitbox.Height>0); // Logical placements must enter proximity queries.
        Assert.Throws<InvalidOperationException>(()=>registry.RegisterModule(new X1EnemiesModule()));
        Assert.True(registry.TryCreateEntity("logic_sea_attacker_spawner",engine,(200,100),out _));
    }
    private sealed class FailingSeaAttackerModule : XSharp.Engine.Content.IGameContentModule
    {
        public string Id=>"failing.sea-entity-registration";
        public void Register(XSharp.Engine.Content.EnemyContentRegistry registry)
        {
            registry.RegisterEntityFactory("discarded_entity",(_,_)=>throw new Exception("Must not be published"));
            throw new InvalidOperationException("Intentional staged registration failure");
        }
    }
    [Fact]
    public void FailedModuleDoesNotPublishItsNamedEntityFactories()
    {
        var registry=new XSharp.Engine.Content.EnemyContentRegistry();
        Assert.Throws<InvalidOperationException>(()=>registry.RegisterModule(new FailingSeaAttackerModule()));
        Assert.False(registry.TryCreateEntity("discarded_entity",engine,(100,100),out _));
        Assert.Empty(registry.Modules);
    }
    [Fact]
    public void SeaAttackerEmitterHonorsTheFifteenSlotPoolAndPreservesRecycledFractions()
    {
        Prepare(typeof(SeaAttacker));Target().NoClip=true;engine.Camera.SetOrigin((128,128),false);engine.UseOriginalObjectSlots=true;
        var actions=Get<Dictionary<string,XSharp.Engine.Graphics.PrecacheAction>>("precacheActions");
        actions[typeof(XSharp.Engine.Entities.Triggers.ChangeDynamicPropertyTrigger).AssemblyQualifiedName!]=new(typeof(XSharp.Engine.Entities.Triggers.ChangeDynamicPropertyTrigger)){Called=true};
        foreach(var type in new[]{typeof(SeaAttackerSpawner),typeof(XSharp.Engine.Entities.SnesObjectPoolController)})actions[type.AssemblyQualifiedName!]=new(type){Called=true};
        var pool=XSharp.Engine.Entities.SnesObjectPoolController.GetOrCreate(engine,0x0E68,64,15).Pool;
        for(int i=0;i<15;i++)Assert.True(pool.TryAllocate(10000+i,out _));
        SeaAttackerSpawner emitter=engine.Entities.Create<SeaAttackerSpawner>(new{Origin=new Vector(100,100),KillOnOffscreen=false});
        emitter.Spawn();emitter.NotifySpawn();emitter.PostSpawn();
        void Step()
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
            emitter.PreThink();emitter.DoFrame();emitter.PostThink();
        }
        Step();ushort afterAdmission=engine.RNG.Value;
        for(int i=1;i<38;i++)Step();
        Assert.Empty(engine.Entities.OfType<SeaAttacker>());Assert.Equal(afterAdmission,engine.RNG.Value);Assert.Equal(60,emitter.OriginalControl.Wait);
        pool.Release(10000,(.5,.75));emitter.Kill();
        emitter=engine.Entities.Create<SeaAttackerSpawner>(new{Origin=new Vector(100,100),KillOnOffscreen=false});
        emitter.Spawn();emitter.NotifySpawn();emitter.PostSpawn();
        for(int i=0;i<38;i++)Step();
        var body=Assert.Single(engine.Entities.OfType<SeaAttacker>());body.NotifySpawn();body.PostSpawn();
        Assert.Equal(XSharp.Gameplay.X1.SeaAttackerRiseBand.High,body.RiseBand);
        Assert.Equal(new Vector(100.5,100.75),body.Origin);Assert.Equal((ushort)0x0E68,body.NativeSlot.Address);
        Assert.Equal(60,emitter.OriginalControl.Wait);
    }
}
