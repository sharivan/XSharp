using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // The former bodies had no instance fields of their own. Their animation
    // factory contained only Idle, Move and Attack, even on sheets with other art.
    private sealed class FormerX3Body : ContentEnemy
    {
        internal static EnemyDefinition Sheet { get; set; } = null!;
        public override EnemyDefinition Definition => Sheet;
    }

    private sealed class FormerX3Reader(Stream stream, Type target) : EngineBinarySerializer(stream)
    {
        public override Type ResolveTypeName(string name) =>
            name == typeof(FormerX3Body).AssemblyQualifiedName ? target : base.ResolveTypeName(name);
    }

    private ContentEnemy LoadFormerX3Body(Type type, ushort source, bool active)
    {
        Floor();
        FormerX3Body.Sheet = Prepare(type);
        var oldType = typeof(FormerX3Body);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[oldType.AssemblyQualifiedName!] =
            new PrecacheAction(oldType) { Called = true };
        FormerX3Body old = engine.Entities.Create<FormerX3Body>(new { Origin = new Vector(100, 100), Subtype = source });
        if (active)
        {
            old.Spawn();
            old.NotifySpawn();
            old.PostSpawn();
            old.Health = 3;
            old.Origin = (120, 90);
        }
        else
            old.Place();
        Assert.Null(old.Animations["Original"]);
        int index = old.Index;
        using var stream = new MemoryStream();
        using var writer = new EngineBinarySerializer(stream);
        writer.WriteSnapshotHeader();
        engine.Entities.Serialize(writer);
        writer.WriteInt(0x72543168);
        stream.Position = 0;
        using var reader = new FormerX3Reader(stream, type);
        Assert.True(reader.ReadSnapshotHeader());
        engine.Entities.Deserialize(reader);
        reader.Resolve();
        Assert.Equal(0x72543168, reader.ReadInt());
        Assert.Equal(stream.Length, stream.Position);
        return Assert.IsAssignableFrom<ContentEnemy>(engine.Entities[index]);
    }

    [Theory]
    [InlineData(typeof(Caterkiller))]
    [InlineData(typeof(Helit))]
    [InlineData(typeof(Hotareeca))]
    [InlineData(typeof(Victoroid))]
    [InlineData(typeof(VictoroidCustomer))]
    [InlineData(typeof(SnowRider))]
    [InlineData(typeof(SnowRiderPilot))]
    [InlineData(typeof(WildTank))]
    public void X3LegacyActiveBodyBindsItsControllerWithoutSpawningAgain(Type type)
    {
        var body = LoadFormerX3Body(type, 0, true);
        int spawned = 0;
        body.SpawnEvent += _ => spawned++;
        body.PreThink();
        body.DoFrame();
        body.PostThink();
        Assert.Equal(0, spawned);
        Assert.Equal(3, body.Health.Floor());
        Assert.Equal(1, body.ControllerAge);
        Assert.Equal("Original", body.CurrentAnimationName);
        Assert.NotNull(body.CurrentAnimation);
        if (body is VictoroidCustomer customer)
            Assert.Equal(15, customer.Script);
        if (body is Caterkiller caterkiller)
        {
            Assert.NotNull(caterkiller.Animations["Original1"]);
            Assert.Equal(31, caterkiller.RemainingTicks);
        }
        if (body is WildTank tank)
        {
            Assert.True(tank.StartsBuried);
            Assert.Equal(3, tank.RoundsRemaining);
        }
        if (body is Hotareeca)
            Assert.Equal(new Vector(120, 90), body.Origin);
    }

    [Theory]
    [InlineData(typeof(Caterkiller))]
    [InlineData(typeof(Helit))]
    [InlineData(typeof(Hotareeca))]
    [InlineData(typeof(VictoroidCustomer))]
    [InlineData(typeof(SnowRider))]
    [InlineData(typeof(SnowRiderPilot))]
    [InlineData(typeof(WildTank))]
    public void X3LegacyDormantPlacementInitializesOnlyOnActivation(Type type)
    {
        var body = LoadFormerX3Body(type, 0x80, false);
        Assert.False(body.Alive);
        body.Spawn();
        body.NotifySpawn();
        body.PostSpawn();
        Assert.Equal(0, body.ControllerAge);
        Assert.Equal("Original", body.CurrentAnimationName);
        if (body is Caterkiller caterkiller)
            Assert.True(caterkiller.WallOnLeft);
        if (body is Helit helit)
            Assert.True(helit.HorizontalApproach);
        if (body is WildTank tank)
            Assert.False(tank.StartsBuried);
    }

    [Fact]
    public void X3LegacyRecoveryDoesNotRestartAnExistingController()
    {
        Prepare(typeof(Caterkiller));
        Floor();
        var body = (Caterkiller) Spawn(typeof(Caterkiller));
        for (int i = 0; i < 7; i++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
        int index = body.Index;
        using var stream = new MemoryStream();
        using var writer = new EngineBinarySerializer(stream);
        writer.WriteSnapshotHeader();
        engine.Entities.Serialize(writer);
        stream.Position = 0;
        using var reader = new EngineBinarySerializer(stream);
        Assert.True(reader.ReadSnapshotHeader());
        engine.Entities.Deserialize(reader);
        reader.Resolve();
        var restored = Assert.IsType<Caterkiller>(engine.Entities[index]);
        restored.PreThink();
        restored.DoFrame();
        restored.PostThink();
        Assert.Equal(8, restored.ControllerAge);
        Assert.Equal(24, restored.RemainingTicks);
        Assert.Equal(2, restored.Animations.Count);
    }
}
