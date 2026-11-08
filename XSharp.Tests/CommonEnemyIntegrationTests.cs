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
    public static IEnumerable<object[]> Actors => XSharp.Enemies.X1.X1EnemyRoster.Definitions.Concat(XSharp.Enemies.X1.X1EnemyRoster.Variants)
        .Concat(XSharp.Enemies.X2.X2EnemyRoster.Definitions).Concat(XSharp.Enemies.X3.X3EnemyRoster.Definitions).Concat(XSharp.Enemies.X3.X3EnemyRoster.Variants)
        .Select(d => new object[] { d.ActorType });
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
        foreach (Type type in Actors.Select(a => (Type)a[0]).Append(typeof(Camera)).Append(typeof(EnemyShot)).Append(typeof(Player)))
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        Set("precacheActions", actions);
        Camera camera = engine.Entities.Create<Camera>(new { Width = (FixedSingle)256, Height = (FixedSingle)224 });
        Set("camera", engine.Entities.GetReferenceTo(camera));
    }
    private void Set(string name, object value) => typeof(BaseEngine).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(engine,value);
    private T Get<T>(string name) => (T)typeof(BaseEngine).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(engine)!;
    private EnemyDefinition Prepare(Type actorType)
    {
        var definition = (EnemyDefinition)actorType.GetProperty("Data")!.GetValue(null)!;
        var names=Get<Dictionary<string,int>>("spriteSheetsByName");
        if (!names.ContainsKey(definition.Key))
        {
            var sheet = new MemorySheet(); EnemyDefinition.AddSequences(sheet,definition);
            var sheets=Get<List<SpriteSheet>>("spriteSheets"); names[definition.Key]=sheets.Count; sheets.Add(sheet);
            Get<Dictionary<string,int>>("precachedPalettesByName")[definition.Key]=0;
        }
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
    private Player Target()
    {
        Player player=engine.Entities.Create<Player>(new { Origin=new Vector(150,100), CheckTouchingEntities=false });
        player.Alive=true; player.Health=32;
        Set("player",engine.Entities.GetReferenceTo(player)); return player;
    }
    public static IEnumerable<object[]> Shooters => Actors.Where(a=>((EnemyDefinition)((Type)a[0]).GetProperty("Data")!.GetValue(null)!).Profile.Attack!=EnemyAttack.None);
    [Theory, MemberData(nameof(Shooters))]
    public void AttackCreatesARealProjectileOrChildThroughTheEntityFactory(Type type)
    {
        var d=Prepare(type); if(d.Profile.ChildType is {} childType) Prepare(childType);
        Target(); var enemy=Spawn(type);
        for(int i=0;i<24;i++) {enemy.PreThink();enemy.DoFrame();}
        var emitted=engine.Entities.OfType<Sprite>().Where(e=>e!=enemy && e is not Player).ToArray();
        Assert.NotEmpty(emitted);
        foreach(var sprite in emitted)
        {
            Assert.True(sprite.Spawning); sprite.NotifySpawn();sprite.PostSpawn();
            Assert.NotNull(sprite.CurrentAnimation); Assert.True(sprite.Alive);
            if(sprite is EnemyShot shot) {Assert.NotEqual(Vector.NULL_VECTOR,shot.Velocity);Assert.Same(enemy,shot.Source.Target);}
            else Assert.Equal(d.Profile.ChildType,sprite.GetType());
        }
    }
    [Fact]
    public void HarmlessGrabbingArmCapturesAndDeathReleasesPlayerInput()
    {
        Prepare(typeof(XSharp.Enemies.X2.MechaArm)); var player=Target();var arm=Spawn(typeof(XSharp.Enemies.X2.MechaArm));
        typeof(ContentEnemy).GetMethod("OnTouching",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(arm,[player]);
        Assert.True(player.InputLocked);arm.Kill();Assert.False(player.InputLocked);
    }
    [Theory, MemberData(nameof(Actors))]
    public void DamageUsesTheEngineHealthAndReflectionProtocol(Type type)
    {
        var d=Prepare(type); var enemy=Spawn(type);
        if(d.Profile.Health<2) return;
        var before=enemy.Health;enemy.Hurt(enemy,1);
        Assert.Equal(before-(enemy.ReflectShots?0:1),enemy.Health);
    }

    [Theory]
    [InlineData(0x18,0x80,0,typeof(XSharp.Enemies.X3.HeadGunnerCustomer))]
    [InlineData(0x18,0,0,typeof(XSharp.Enemies.X3.HeadGunner))]
    [InlineData(0x1E,1,0,typeof(XSharp.Enemies.X3.VictoroidCustomer))]
    [InlineData(0x29,0,1,typeof(XSharp.Enemies.X3.IceDeVoux))]
    [InlineData(0x29,0,6,typeof(XSharp.Enemies.X3.IwanDeVoux))]
    public void X3ModuleSelectsOriginalSubtypeAndStageVariants(int id,int subtype,int level,Type expected)
    {
        Prepare(expected);Set("currentLevel",(ushort)level);
        engine.Content.RegisterModule(new XSharp.Enemies.X3.X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3,(ushort)id,engine,(ushort)subtype,(100,100),out var actor));
        Assert.Equal(expected,actor.GetType());
    }
    [Fact]
    public void X1ModuleNowProvidesThePreviouslyMissingGroundSineFaller()
    {
        Prepare(typeof(XSharp.Enemies.X1.GroundSineFaller));
        engine.Content.RegisterModule(new XSharp.Enemies.X1.X1EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X1,0x10,engine,1,(100,100),out var actor));
        Assert.IsType<XSharp.Enemies.X1.GroundSineFaller>(actor);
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
