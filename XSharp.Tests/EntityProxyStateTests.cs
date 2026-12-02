using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void EntityProxyReferenceRoundTripsThroughTheGenericObjectSerializerWithoutUsingItsReadonlySetter()
    {
        Prepare(typeof(XSharp.Enemies.X3.Crablaster));
        var owner = Spawn(typeof(XSharp.Enemies.X3.Crablaster));
        EntityReference<ContentEnemy> reference = engine.Entities.GetReferenceTo<ContentEnemy>(owner);
        Assert.IsType<EntityProxyReference<ContentEnemy>>(reference);
        using var data = new MemoryStream();
        using var serializer = new EngineBinarySerializer(data);
        serializer.WriteObject(reference);
        data.Position = 0;
        var restored = Assert.IsAssignableFrom<EntityReference<ContentEnemy>>(serializer.ReadObject());
        Assert.Equal(owner.Index, restored.TargetIndex);
        Assert.Same(owner, restored.Target);
        Assert.Throws<InvalidOperationException>(() => restored.TargetIndex = 0);
    }

    [Fact]
    public void UnsetEntityProxyReferenceRestoresAsUnset()
    {
        var reference = new EntityProxyReference<ContentEnemy>(null!);
        using var data = new MemoryStream();
        using var serializer = new EngineBinarySerializer(data);
        serializer.WriteObject(reference);
        data.Position = 0;
        var restored = Assert.IsAssignableFrom<EntityReference<ContentEnemy>>(serializer.ReadObject());
        Assert.Equal(-1, restored.TargetIndex);
        Assert.Null(restored.Target);
    }
}
