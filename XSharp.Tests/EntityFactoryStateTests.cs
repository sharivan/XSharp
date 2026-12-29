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
    public sealed class ReferenceHolder : Entity
    {
        public EntityReference<Marker>? First;
        public EntityReference<Marker>? Second;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    public class OptionalBase : Entity
    {
        [Precache(PerLevel = true)]
        private static void Prepare() { }
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    public sealed class OptionalChild : OptionalBase { }

    public sealed class BrokenChild : Entity
    {
        [Precache]
        private static void Prepare() => throw new InvalidOperationException("Invalid asset descriptor");
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    [Fact]
    public void OptionalSpawnSkipsAnUnpreparedParentBeforeAllocationAndReportsOncePerLevel()
    {
        var engine = BaseEngine.Engine;
        engine.ConsoleAutoConfig = false;
        var entries = new List<EngineLogEntry>();
        engine.Logged += entries.Add;
        var closed = typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!;
        var drain = typeof(BaseEngine).GetMethod("DrainEngineLogs", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var banner = typeof(BaseEngine).GetField("infoMessage", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (int level = 1; level <= 2; level++)
        {
            closed.SetValue(engine, true);
            int count = factory.Count;
            for (int i = 0; i < 3; i++)
            {
                Assert.False(factory.TryCreate<OptionalChild>(out var missing));
                Assert.Null(missing);
            }

            Assert.Equal(count, factory.Count);
            drain.Invoke(engine, null);
            Assert.Equal(level, entries.Count);
            var warning = entries[^1];
            Assert.Equal(EngineLogSeverity.Warning, warning.Severity);
            Assert.Contains(nameof(OptionalChild), warning.Message);
            Assert.Contains(nameof(OptionalBase), warning.Message);
            Assert.Equal(warning.Message, banner.GetValue(engine));
            Assert.Contains(engine.Console.Lines, line => line.Kind == XSharp.CommandConsole.ConsoleLineKind.Warning &&
                line.Text.Contains(warning.Message));
            Assert.Throws<InvalidOperationException>(() => factory.Create<OptionalChild>());
            Assert.True(factory.TryCreate<Marker>(out var marker));
            Assert.Equal(count, marker.Target.Index);
            closed.SetValue(engine, false);
            engine.ResetLevelAssetPrecache();
        }

        engine.PrecacheEntityAssets<OptionalChild>();
        closed.SetValue(engine, true);
        Assert.True(factory.TryCreate<OptionalChild>(out var allowed));
        Assert.IsType<OptionalChild>(allowed.Target);
        drain.Invoke(engine, null);
        Assert.Equal(2, entries.Count);
    }

    [Fact]
    public void OptionalSpawnDoesNotSwallowAnInvalidPrecacheHandler()
    {
        var error = Assert.Throws<TargetInvocationException>(() => factory.TryCreate<BrokenChild>(out _));
        Assert.IsType<InvalidOperationException>(error.InnerException);
        Assert.Equal(0, factory.Count);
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

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void RestoredForwardReferencesShareTheFactoryHandleAndCannotRebindToAReusedSlot(bool sameType)
    {
        var engine = BaseEngine.Engine;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(ReferenceHolder).AssemblyQualifiedName!] = new(typeof(ReferenceHolder)) { Called = true };
        var holder = factory.Create<ReferenceHolder>(new { CheckTouchingEntities = false }).Target;
        var child = Create();
        holder.First = holder.Second = factory.GetReferenceTo(child);
        using var bytes = new MemoryStream();
        using var serializer = new EngineBinarySerializer(bytes);
        factory.Serialize(serializer); bytes.Position = 0; factory.Deserialize(serializer); serializer.Resolve();
        var restored = Assert.IsType<ReferenceHolder>(factory[holder.Index]);
        var restoredChild = Assert.IsType<Marker>(factory[child.Index]);
        Assert.Same(factory.GetReferenceTo(restoredChild), restored.First);
        Assert.Same(restored.First, restored.Second);
        factory.Remove(restoredChild);
        Entity replacement = sameType ? Create() : factory.Create<ReferenceHolder>(new { CheckTouchingEntities = false }).Target;
        Assert.Equal(child.Index, replacement.Index);
        Assert.Null(restored.First!.Target); Assert.Null(restored.Second!.Target);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void BaseTypeReferenceExpiresWithTheFactoryHandle(bool restore, bool readBeforeRemoval)
    {
        var original = Create();
        var proxy = factory.GetReferenceTo<Entity>(original);
        Assert.IsType<EntityProxyReference<Entity>>(proxy);
        if (readBeforeRemoval) Assert.Same(original, proxy.Target);

        int index = original.Index;
        if (restore)
        {
            using var stream = new MemoryStream();
            using var serializer = new EngineBinarySerializer(stream);
            factory.Serialize(serializer);
            stream.Position = 0;
            factory.Deserialize(serializer);
            serializer.Resolve();
        }
        else
        {
            factory.Remove(original);
            Assert.Equal(index, Create().Index);
        }

        Assert.Equal(-1, proxy.TargetIndex);
        Assert.Null(proxy.Target);
        Assert.Null(((EntityReference)proxy).Target);
        Assert.NotSame(original, factory[index]);
        Assert.Same(factory[index], factory.GetReferenceTo<Entity>(index).Target);
    }

    [Fact]
    public void OrdinaryCreationKeepsTheActualReferenceTypeAfterAnEmptySlotPlaceholder()
    {
        factory.GetOrCreateReferenceTo(0, typeof(Entity));
        var marker = Create();
        Assert.IsType<EntityReference<Marker>>(factory.GetReferenceTo(marker));
        Assert.Same(marker, factory.GetReferenceTo(marker).Target);
    }

    public void Dispose()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, null);
    }
}
