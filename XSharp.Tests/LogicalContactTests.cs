using System.Linq;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    public sealed class ContactTimerProbe : LogicalTimer
    {
        public int Queries { get; set; }
        protected override Box GetHitbox() => new(0, 0, 16, 16);
        protected override Box GetTouchingBox() { Queries++; return base.GetTouchingBox(); }
    }

    [Fact]
    public void LogicalContactsDefaultOffBeforeSpawnAndAfterRespawn()
    {
        var timer = OutputEntity<ContactTimerProbe>("clock");
        Assert.False(timer.CheckTouchingEntities);
        timer.CheckTouchingEntities = true;
        timer.SpawnEvent += _ => Assert.False(timer.CheckTouchingEntities);
        RespawnController(timer);
        timer.DoFrame();
        Assert.Equal(0, timer.Queries);
        Assert.Equal(1, timer.FrameCounter);
        Assert.False(OutputEntity<LogicalRelay>("relay").CheckTouchingEntities);
        Assert.False(OutputEntity<MathCounter>("counter").CheckTouchingEntities);
    }

    [Fact]
    public void LogicalContactsHonorExplicitSpawnListeners()
    {
        var marker = engine.Entities.Create<TeleportDestination>().Target;
        marker.SpawnEvent += _ =>
        {
            Assert.False(marker.CheckTouchingEntities);
            marker.CheckTouchingEntities = true;
        };
        marker.Spawn();
        marker.NotifySpawn();
        marker.PostSpawn();
        Assert.True(marker.CheckTouchingEntities);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LogicalContactsRestoreDormantPlacementsOnlyForCameraTouch(bool column)
    {
        PrepareMenuHost();
        ContactTimerProbe timer = engine.Entities.Create<ContactTimerProbe>(new
        {
            Origin = new Vector(180, 360),
            SpawnOnCameraColumn = column
        });
        timer.Place();
        if (column)
            Assert.False(Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).CheckTouchingEntities);
        var remove = typeof(BaseEngine).GetMethod("RemoveEntity", BindingFlags.NonPublic | BindingFlags.Instance)!
            .CreateDelegate<System.Action<Entity, bool>>(engine);
        var hits = new EntitySet<Entity>();
        for (int i = 0; i < 2; i++)
        {
            timer.Spawn();
            timer.NotifySpawn();
            timer.PostSpawn();
            hits.Clear();
            engine.partition.Query(hits, timer.Origin + new Vector(2, 2), aliveOnly: false);
            Assert.False(hits.Contains(timer));
            timer.Kill();
            remove(timer, false);
            hits.Clear();
            engine.partition.Query(hits, timer.Origin + new Vector(2, 2), aliveOnly: false);
            Assert.Equal(!column, hits.Contains(timer));
        }
    }

    [Fact]
    public void LogicalContactsSkipPassiveControllersAndReadActiveBoundsOnce()
    {
        PrepareMenuHost();
        var layout = engine.Stage.CreateLayout("clocks");
        var timers = Enumerable.Range(0, 32).Select(_ => layout.Add<ContactTimerProbe>()).ToArray();
        var sensor = layout.Add<ContactTimerProbe>(new { CheckTouchingEntities = true });
        var actor = layout.Add<LayoutActorProbe>();
        layout.Add<LayoutActorProbe>();
        var global = layout.Add<EnvironmentGlobal>(new { GlobalState = "clock" });
        var marker = layout.Add<ItemTracerTarget>();
        layout.Active = true;
        layout.Advance(Keys.NONE);
        Assert.Equal(0, timers.Sum(t => t.Queries));
        Assert.False(global.CheckTouchingEntities);
        Assert.False(marker.CheckTouchingEntities);
        Assert.Equal(1, sensor.Queries);
        Assert.True(sensor.IsTouching(actor));
        Assert.All(timers, timer => Assert.Equal(1, timer.FrameCounter));
    }

    [Fact]
    public void LogicalContactsIgnoreDisabledMenuActorsAndReportExit()
    {
        PrepareMenuHost();
        var layout = engine.Stage.CreateLayout("contacts");
        var actor = layout.Add<LayoutActorProbe>(new { CheckTouchingEntities = false });
        var area = layout.Add<Trigger>(new { Hitbox = new Box(0, 0, 16, 16) });
        layout.Active = true;
        layout.Advance(Keys.NONE);
        Assert.False(area.IsTouching(actor));
        actor.CheckTouchingEntities = true;
        layout.Advance(Keys.NONE);
        Assert.True(area.IsTouching(actor));
        actor.CheckTouchingEntities = false;
        layout.Advance(Keys.NONE);
        Assert.False(area.IsTouching(actor));
    }

    [Fact]
    public void LogicalContactsSeeActorsTransferredDuringTheSameTick()
    {
        PrepareMenuHost();
        var actor = OutputEntity<LayoutActorProbe>("visitor");
        var layout = engine.Stage.CreateLayout("arrival");
        var mover = layout.Add<LayoutActorProbe>();
        mover.Thinking = _ => layout.Attach(actor);
        var area = layout.Add<Trigger>(new { Hitbox = new Box(0, 0, 16, 16) });
        layout.Active = true;
        layout.Advance(Keys.NONE);
        Assert.True(area.IsTouching(actor));
        Assert.Equal(0, actor.Thinks);
    }
}
