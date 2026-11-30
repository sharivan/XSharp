using Moq;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class EntityFactoryStateTests : IDisposable
{
    public sealed class Marker : Entity
    {
        protected override Box GetHitbox()
        {
            return Box.EMPTY_BOX;
        }
    }

    private readonly EntityFactory factory;

    public EntityFactoryStateTests()
    {
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        factory = new EntityFactory();
        typeof(BaseEngine).GetProperty("Entities")!.SetValue(engine, factory);
        typeof(BaseEngine).GetField("partition", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine,
            new Partition<Entity>(new Box(0, 0, 768, 768), 3, 3));
        typeof(BaseEngine).GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine,
            new Dictionary<string, PrecacheAction>
            {
                [typeof(Marker).AssemblyQualifiedName!] = new PrecacheAction(typeof(Marker)) { Called = true }
            });
    }

    [Theory]
    [InlineData(false, null)]
    [InlineData(true, null)]
    [InlineData(false, "group")]
    [InlineData(true, "group")]
    public void RestoreRebuildsOccupiedAndFreeSlotsAndTargetNameMembership(bool removeSavedEntity, string? target)
    {
        Marker first = Create("a", target);
        Create("b", target);
        byte[] state;
        using (var bytes = new MemoryStream())
        {
            using var writer = new EngineBinarySerializer(bytes);
            factory.Serialize(writer);
            state = bytes.ToArray();
        }
        Marker third = Create("c");
        Marker fourth = Create("d");
        int[] expected = { third.Index, fourth.Index };
        if (removeSavedEntity)
            factory.Remove(first);

        // Repeat the rewind, so the regression also covers future allocation maps left by an earlier restore.
        for (int replay = 0; replay < 2; replay++)
        {
            using var bytes = new MemoryStream(state);
            using var reader = new EngineBinarySerializer(bytes);
            factory.Deserialize(reader);
            Assert.Equal(2, factory.Count);
            if (target != null)
                Assert.Equal(2, factory.GetEntitiesByTargetName(target).Count());
            Marker restoredFirst = (Marker) factory[0];
            Marker next = Create();
            Marker following = Create();
            Assert.Equal(expected, new[] { next.Index, following.Index });
            Assert.Same(restoredFirst, factory[0]);
        }
    }

    private Marker Create(string? name = null, string? target = null)
    {
        object init = name == null ? new
        {
            CheckTouchingEntities = false
        } : target == null
            ? new
            {
                Name = name,
                CheckTouchingEntities = false
            }
            : new
            {
                Name = name,
                TargetName = target,
                CheckTouchingEntities = false
            };
        return factory.Create<Marker>(init);
    }

    [Fact]
    public void TargetGroupsKeepEntityFieldsAndMembershipInSyncWhenSharedRenamedAndCleared()
    {
        var first = Create("a", "group");
        var second = Create("b", "group");
        Assert.Equal("group", first.TargetName);
        Assert.Equal(2, factory.GetEntitiesByTargetName("group").Count());
        first.TargetName = "next";
        Assert.Same(second, Assert.Single(factory.GetEntitiesByTargetName("group")));
        Assert.Same(first, Assert.Single(factory.GetEntitiesByTargetName("next")));
        first.TargetName = null!;
        Assert.Null(first.TargetName);
        Assert.Null(factory.GetEntitiesByTargetName("next"));
        factory.Remove(second);
        Assert.Null(factory.GetEntitiesByTargetName("group"));
    }

    [Fact]
    public void ClearingLevelMakesEveryPreviousSlotAvailableInOrder()
    {
        Create("a", "group");
        Create("b", "group");
        Create("c");
        factory.Clear();
        Assert.Equal(0, factory.Count);
        Assert.Null(factory.GetEntitiesByTargetName("group"));
        Assert.Equal(new[] { 0, 1, 2, 3 }, Enumerable.Range(0, 4).Select(_ => Create().Index));
    }

    public void Dispose()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, null);
    }
}
