using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class ChainOrderObserver : Entity
    {
        internal int Priority;
        public override int ControllerPriority => Priority;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    [Theory]
    [InlineData(true, false, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(true, true, true)]
    [InlineData(false, false, false)]
    [InlineData(false, false, true)]
    [InlineData(false, true, false)]
    [InlineData(false, true, true)]
    public void X2ChainAndWheelUseDifferentPassesAroundTheSameReceivers(bool chain, bool charged, bool limited)
    {
        var player = PrepareX2Departure(chain ? BaseEngine.StrikeChainWeaponId : BaseEngine.SpinWheelWeaponId);
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        engine.UseOriginalObjectSlots = limited;
        Weapon shot = chain ? FireX2DepartureAttack<X2StrikeChainWeapon>(player, charged)
            : FireX2DepartureAttack<X2SpinWheelWeapon>(player, charged);
        var events = new List<string>();
        var alive = new EntitySet<Entity>();
        var precache = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        var type = typeof(ChainOrderObserver);
        precache[type.AssemblyQualifiedName!] = new(type) { Called = true };

        // Each observer records how many weapon visits had finished at that point.
        void Add(string id, int priority, ushort slot = 0)
        {
            var observer = engine.Entities.Create<ChainOrderObserver>().Target;
            observer.CameraEventSlotAddress = slot;
            observer.Alive = true;
            observer.Priority = priority;
            observer.ThinkEvent += _ => events.Add(id + shot.FrameCounter);
            alive.Add(observer);
        }

        alive.Add(shot);
        shot.PostThinkEvent += _ => events.Add("weapon");
        Add("last", 123);
        Add("first", 100);
        Add("item", -16);
        Add("shot", -100);
        Add("effect", 201);
        Add("body", 0);
        Add("trigger", 0, 0x1D18);
        Set("aliveEntities", alive);
        Set("spawnedEntities", new EntitySet<Entity>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        engine.HoldPlayerForCurrentUpdate();
        foreach (var actor in alive) actor.PreThink();
        engine.AdvanceEntityControllers(false);
        foreach (var actor in alive) engine.CompleteEntityPostThink(actor);

        if (chain)
            Assert.Equal(["shot0", "item0", "body0", "first0", "last0", "weapon", "effect1", "trigger1"], events);
        else
            Assert.Equal(["weapon", "shot1", "item1", "body1", "first1", "last1", "effect1", "trigger1"], events);
    }

    [Fact]
    public void X2LatePassUsesRecycledWeaponSlotsThenUpdatesTheRopeFromTheMovedTip()
    {
        var player = PrepareX2Departure(BaseEngine.StrikeChainWeaponId);
        engine.AllowSimultaneousWeaponFamilies = true;
        var slots = engine.X2WeaponPool();
        Assert.True(slots.Pool.TryAllocate(8000, out _));
        var hook = FireX2DepartureAttack<X2StrikeChainWeapon>(player, true);
        Assert.Equal(0x1118, hook.OriginalSlotAddress);
        for (int i = 0; i < 16 && !hook.Control.RopeActive; i++) AdvanceSpecialSlot(hook);
        Assert.True(hook.Control.RopeActive);
        var link = engine.Entities.OfType<X2StrikeChainSegment>().Single(s => s.SegmentIndex == 8);
        link.NotifySpawn();
        link.PostSpawn();

        // Reuse the earlier slot with a later entity. Only the order of
        // existing actors matters here. Allow both families in the sandbox.
        slots.Pool.Release(8000, default);
        var wheel = engine.Entities.Create<X2SpinWheelWeapon>(new
        {
            PlayerOwner = player, Origin = player.SpecialWeaponGunOrigin, InitialDirection = player.Direction
        }).Target;
        wheel.SpawnInSlot(slots);
        wheel.NotifySpawn();
        wheel.PostSpawn();
        Assert.True(slots.Pool.TryGetOwnedSlot(wheel.Index, out var first));
        Assert.Equal(0x10D8, first.Address);
        var events = new List<string>();
        hook.PostThinkEvent += _ => events.Add("hook");
        wheel.PostThinkEvent += _ => events.Add("wheel");
        var alive = new EntitySet<Entity> { link, hook, wheel };
        Set("aliveEntities", alive);
        Set("spawnedEntities", new EntitySet<Entity>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        engine.HoldPlayerForCurrentUpdate();
        var previous = hook.Origin;
        typeof(BaseEngine).GetProperty(nameof(engine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        foreach (var actor in alive) actor.PreThink();
        engine.AdvanceEntityControllers(false);
        foreach (var actor in alive) engine.CompleteEntityPostThink(actor);
        Assert.Equal(["wheel", "hook"], events);
        Assert.Equal(previous.X + 6, hook.Origin.X);
        Assert.Equal(hook.PixelOrigin, link.PixelOrigin);
    }
}
