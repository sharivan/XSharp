using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class SplitterTriggerTests : IDisposable
{
    private readonly BaseEngine engine = new Mock<BaseEngine>().Object;
    public sealed class Probe : SplitterTrigger
    {
        public void Enter(Entity target) => OnStartTrigger(target);
        public void Pulse(Entity target) => OnTrigger(target);
        public void Leave(Entity target) => OnStopTrigger(target);
    }

    public SplitterTriggerTests()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        typeof(BaseEngine).GetProperty("Entities")!.SetValue(engine, new EntityFactory());
        typeof(BaseEngine).GetField("partition", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine,
            new XSharp.Engine.Partition<Entity>(new Box(0, 0, 768, 768), 3, 3));
        typeof(BaseEngine).GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine,
            new Dictionary<string, PrecacheAction> { [typeof(Probe).AssemblyQualifiedName!] = new PrecacheAction(typeof(Probe)) { Called = true } });
    }

    [Theory]
    [InlineData(SplitterTriggerOrientation.VERTICAL)]
    [InlineData(SplitterTriggerOrientation.HORIZONTAL)]
    public void RemembersTheLastObservedSideAcrossMultiplePositionWritesAndTreatsEqualityAsForward(SplitterTriggerOrientation orientation)
    {
        Probe trigger = engine.Entities.Create<Probe>(new { CheckTouchingEntities = false });
        Probe player = engine.Entities.Create<Probe>(new { CheckTouchingEntities = false });
        trigger.Orientation = orientation;
        trigger.Origin = (100, 100);
        Vector Point(int coordinate) => orientation == SplitterTriggerOrientation.VERTICAL ? (coordinate, 100) : (100, coordinate);
        var events = new List<SplitterTriggerDirection>();
        trigger.SplitterTriggerEvent += (_, _, direction) => events.Add(direction);
        player.Origin = Point(99);
        trigger.Enter(player);
        Assert.Empty(events);
        player.Origin = Point(100);
        player.Origin = Point(101); // A collision correction has replaced LastOrigin.
        trigger.Pulse(player);
        Assert.Equal(new[] { SplitterTriggerDirection.FORWARD }, events);
        trigger.Pulse(player);
        Assert.Single(events);
        player.Origin = Point(100);
        trigger.Pulse(player); // Equality remains on the forward side.
        Assert.Single(events);
        player.Origin = Point(99);
        player.Origin = Point(98);
        trigger.Pulse(player);
        Assert.Equal(new[] { SplitterTriggerDirection.FORWARD, SplitterTriggerDirection.BACKWARD }, events);
        trigger.Leave(player);
        player.Origin = Point(101);
        trigger.Enter(player); // A newly observed target establishes a baseline.
        trigger.Pulse(player);
        Assert.Equal(2, events.Count);
    }

    [Fact]
    public void IndependentActivatorsDoNotReplaceEachOthersObservedSide()
    {
        Probe trigger = engine.Entities.Create<Probe>(new { CheckTouchingEntities = false });
        Probe left = engine.Entities.Create<Probe>(new { CheckTouchingEntities = false });
        Probe right = engine.Entities.Create<Probe>(new { CheckTouchingEntities = false });
        trigger.Origin = (100, 100);
        left.Origin = (99, 100); right.Origin = (101, 100);
        var events = new List<(int, SplitterTriggerDirection)>();
        trigger.SplitterTriggerEvent += (_, target, direction) => events.Add((target.Index, direction));
        trigger.Enter(left); trigger.Enter(right);
        left.Origin = (100, 100); left.Origin = (101, 100); trigger.Pulse(left);
        right.Origin = (99, 100); right.Origin = (98, 100); trigger.Pulse(right);
        Assert.Equal(new[] { (left.Index, SplitterTriggerDirection.FORWARD),
                             (right.Index, SplitterTriggerDirection.BACKWARD) }, events);
    }

    public void Dispose()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, null);
        engine.Dispose();
    }
}
