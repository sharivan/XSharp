using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Enemies.Common;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public class CommonEnemyIntegrationTests : IDisposable
{
    private readonly BaseEngine engine = new Mock<BaseEngine>().Object;
    public static IEnumerable<object[]> Actors => XSharp.Enemies.X1.X1EnemyRoster.Definitions.Select(d => new object[] { d.ActorType });
    public CommonEnemyIntegrationTests()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        typeof(BaseEngine).GetProperty("Entities")!.SetValue(engine, new EntityFactory());
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(4, 4));
        Set("precachedPalettesByName", new Dictionary<string,int>());
        Set("precachedPalettes", new List<Palette> { null! });
        Set("spriteSheetsByName", new Dictionary<string,int>());
        Set("spriteSheets", new List<SpriteSheet>());
        Set("spawnedEntities", new EntitySet<Entity>()); Set("removedEntities", new EntitySet<Entity>());
        Set("partition", new Partition<Entity>(new Box(0,0,1024,1024),4,4));
        var actions = new Dictionary<string,PrecacheAction>();
        foreach (Type type in Actors.Select(a => (Type)a[0]).Append(typeof(Camera)).Append(typeof(EnemyShot)))
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        Set("precacheActions", actions);
        Camera camera = engine.Entities.Create<Camera>(new { Width = (FixedSingle)256, Height = (FixedSingle)224 });
        Set("camera", engine.Entities.GetReferenceTo(camera));
    }
    private void Set(string name, object value) => typeof(BaseEngine).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(engine,value);
    private EnemyDefinition Prepare(Type actorType)
    {
        var definition = (EnemyDefinition)actorType.GetProperty("Data")!.GetValue(null)!;
        var sheet = new MemorySheet(); EnemyDefinition.AddSequences(sheet,definition);
        Set("spriteSheetsByName", new Dictionary<string,int> { [definition.Key] = 0 });
        Set("spriteSheets", new List<SpriteSheet> { sheet });
        Set("precachedPalettesByName", new Dictionary<string,int> { [definition.Key] = 0 });
        return definition;
    }
    private ContentEnemy Spawn(Type type)
    {
        var enemy = (ContentEnemy)engine.Entities.Create(type, new { Origin = new Vector(100,100) }).Target;
        enemy.Spawn(); enemy.CreateResources(); enemy.NotifySpawn(); enemy.PostSpawn();
        return enemy;
    }
    [Theory, MemberData(nameof(Actors))]
    public void EveryActorUsesRealResourcesAndRunsItsLifecycle(Type type)
    {
        var definition = Prepare(type);
        Assert.Contains(type.Assembly.GetManifestResourceNames(), n => n.EndsWith($"Assets.Enemies.{type.Name}.png",StringComparison.Ordinal));
        var enemy = Spawn(type);
        Assert.Equal(definition.Profile.Health,(int)enemy.Health);
        Assert.Equal(definition.Profile.Damage,(int)enemy.ContactDamage);
        Assert.Equal(definition.Key,enemy.SpriteSheetName);
        Assert.NotNull(enemy.CurrentAnimation);
        for(int i=0;i<8;i++) { enemy.PreThink(); enemy.DoFrame(); enemy.PostThink(); }
        Assert.Equal(8,enemy.ControllerAge);
        Assert.False(enemy.MarkedToRemove);
        enemy.Kill(); Assert.True(enemy.MarkedToRemove);
    }
    [Theory, MemberData(nameof(Actors))]
    public void EveryFactoryPreservesPlacementSubtypeAndOriginalGame(Type type)
    {
        var d = Prepare(type); var registry = engine.Content;
        ContentEnemyRegistration.Register(registry, Enum.Parse<OriginalGame>(d.Art.Game,true),new[] { d });
        Assert.True(registry.TryCreate(Enum.Parse<OriginalGame>(d.Art.Game,true),(ushort)d.Art.EventId,engine,0x40,(120,130),out var result));
        var enemy=Assert.IsAssignableFrom<ContentEnemy>(result);
        Assert.Equal(type,enemy.GetType()); Assert.Equal((ushort)0x40,enemy.Subtype);
        Assert.Equal(new Vector(120,130),enemy.Origin); Assert.True(enemy.SpawnOnNear);
    }
    [Fact]
    public void ProjectileKeepsItsLaunchVelocityAfterSpriteSpawnReset()
    {
        Prepare(typeof(XSharp.Enemies.X1.Planty)); var owner=Spawn(typeof(XSharp.Enemies.X1.Planty));
        EnemyShot shot=engine.Entities.Create<EnemyShot>(new { Origin=new Vector(110,100),LaunchVelocity=new Vector(3,-2),Source=engine.Entities.GetReferenceTo(owner) });
        shot.Configure(owner); shot.Spawn(); shot.CreateResources(); shot.NotifySpawn(); shot.PostSpawn();
        Assert.Equal(new Vector(3,-2),shot.Velocity);
        Assert.False(shot.CheckCollisionWithWorld); Assert.NotNull(shot.CurrentAnimation);
        for(int i=0;i<180;i++) { shot.PreThink(); shot.DoFrame(); shot.PostThink(); }
        Assert.True(shot.MarkedToRemove);
    }
    public void Dispose() => typeof(BaseEngine).GetProperty("Engine")!.SetValue(null,null);
    private sealed class MemorySheet : SpriteSheet
    {
        public override Frame AddFrame(Box box,Box hitbox)
        {
            var frame=CreateFrame(frames.Count,box,hitbox,null!,true);frames.Add(frame);return frame;
        }
    }
}
