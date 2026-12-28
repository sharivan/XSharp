using Moq;
using Moq.Protected;
using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private HammaHamma PrepareThrow(int free)
    {
        Prepare(typeof(HammaHamma));
        engine.Camera.SetOrigin((128, 112), false);
        Target().Origin = (200, 74);
        EnableX3ProjectileSlots(free);
        var body = (HammaHamma) Spawn(typeof(HammaHamma));
        AdvanceHammaHamma(body, 107);
        return body;
    }

    private HammaHammaLink[] HammaLinks() => engine.Entities.OfType<HammaHammaLink>().OrderBy(s => s.Index).ToArray();

    [Fact]
    public void HammaHammaRetriesTheWindupThenTheSecondLaunchOnlyWhenThereIsSpace()
    {
        var body = PrepareThrow(0);
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        var sounds = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        AdvanceHammaHamma(body, 1);
        Assert.Empty(engine.Entities.OfType<HammaHammaMace>());
        Assert.Empty(sounds);
        Assert.Equal(30, body.CurrentAnimation.CurrentFrame);
        pool.Release(2000, (0.25, 0.75));
        AdvanceHammaHamma(body, 7);
        Assert.Equal(9, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(sounds);
        AdvanceHammaHamma(body, 1);
        Assert.Equal(0x30, Assert.Single(sounds).Command);
        CompleteSpawns();
        var first = Assert.Single(engine.Entities.OfType<HammaHammaMace>());
        Assert.Equal(-100, first.ControllerPriority);
        Assert.Equal(new Vector(99.25, 74.75), first.Origin);
        AdvanceHammaHamma(first, 26);
        Assert.True(first.Extended);
        AdvanceHammaHamma(body, 51);
        Assert.Single(engine.Entities.OfType<HammaHammaMace>());
        Assert.Single(sounds);
        Assert.Equal(12, body.CurrentAnimation.CurrentFrame);
        pool.Release(2001, (0.875, 0.125));
        AdvanceHammaHamma(body, 1);
        CompleteSpawns();
        var second = Assert.Single(engine.Entities.OfType<HammaHammaMace>(), m => m.RearArm);
        Assert.Equal(-99, second.ControllerPriority);
        Assert.Equal(new Vector(119.875, 74.125), second.Origin);
        Assert.Equal(23, second.CurrentAnimation.CurrentFrame);
        Assert.Equal(2, sounds.Count);
        Assert.False(pool.HasFree);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void HammaHammaRequestsFourLinksInOrderAndStopsOnTheFirstRejection(int available)
    {
        var body = PrepareThrow(1);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40 - available; i++) Assert.True(effects.TryAllocate(1000 + i, out _));
        AdvanceHammaHamma(body, 1);
        CompleteSpawns();
        var mace = Assert.Single(engine.Entities.OfType<HammaHammaMace>());
        AdvanceHammaHamma(mace, 1);
        Assert.False(mace.Visible);
        Assert.False(mace.CheckTouchingEntities);
        Assert.Equal(Vector.NULL_VECTOR, mace.Velocity);
        Assert.Empty(HammaLinks());
        AdvanceHammaHamma(mace, 1);
        Assert.True(mace.Visible);
        Assert.Equal(new Vector(4, 0), mace.Velocity);
        Assert.Equal(available < 4, mace.Extended);
        Assert.False(effects.HasFree);
        var links = HammaLinks();
        Assert.Equal(available, links.Length);
        CompleteSpawns();
        // $01:F9E7 discards partial chains on seeing a mace already in hold.
        if (available < 4)
        {
            Assert.All(links, link => Assert.True(link.MarkedToRemove));
            Assert.Equal(available, effects.FreeCount);
        }
        else
            Assert.All(links, link => Assert.False(link.MarkedToRemove));
        int[] speeds = [3, 2, 1, 0];
        for (int i = 0; i < links.Length; i++)
        {
            var link = links[i];
            if (link.MarkedToRemove) continue;
            Assert.Equal(24, link.CurrentAnimation.CurrentFrame);
            Assert.Equal(new Vector(99, 74), link.Origin);
            Assert.Equal(new Vector(speeds[i], 0), link.Velocity);
            Assert.False(link.CheckTouchingEntities);
        }
        AdvanceHammaHamma(mace, 24);
        Assert.Equal(new Vector(available == 4 ? 195.25 : 99.25, 74.75), mace.Origin);
        Assert.True(mace.Extended);
        body.Kill();
        AdvanceHammaHamma(mace, 1);
        Assert.False(mace.Visible);
        Assert.False(mace.MarkedToRemove);
        AdvanceHammaHamma(mace, 1);
        Assert.True(mace.MarkedToRemove);
        Assert.Equal(1, SnesObjectPoolController.X3EnemyProjectiles(engine).Pool.FreeCount);
    }

    [Fact]
    public void HammaHammaReportsReturnToTheOwnerBeforeFreeingTheFirstMace()
    {
        var body = PrepareThrow(2);
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        AdvanceHammaHamma(body, 1);
        CompleteSpawns();
        var first = Assert.Single(engine.Entities.OfType<HammaHammaMace>());
        AdvanceHammaHamma(first, 26);
        AdvanceHammaHamma(body, 51);
        CompleteSpawns();
        var second = Assert.Single(engine.Entities.OfType<HammaHammaMace>(), m => m.RearArm);
        AdvanceHammaHamma(second, 2);
        CompleteSpawns();
        AdvanceHammaHamma(second, 24);
        Assert.Equal(4, HammaLinks().Count(s => s.CurrentAnimation.CurrentFrame == 25));
        AdvanceHammaHamma(body, 51);
        AdvanceHammaHamma(first, 48);
        Assert.False(first.MarkedToRemove);
        Assert.Equal(new Vector(101.25, 74.75), first.Origin);
        AdvanceHammaHamma(body, 1);
        Assert.Equal(16, body.CurrentAnimation.CurrentFrame);
        AdvanceHammaHamma(second, 1);
        Assert.Equal(new Vector(-2, 0), second.Velocity);
        Assert.False(pool.HasFree);
        AdvanceHammaHamma(first, 1);
        Assert.True(first.MarkedToRemove);
        Assert.Equal(1, pool.FreeCount);
    }

    [Fact]
    public void HammaHammaDefeatDropsTheMaceEvenAfterTheOwnerReferenceIsGone()
    {
        var body = PrepareThrow(1);
        PrepareEnemyExplosion();
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = 0;
        body.NothingDropOdd = 100;
        AdvanceHammaHamma(body, 1);
        CompleteSpawns();
        var mace = Assert.Single(engine.Entities.OfType<HammaHammaMace>());
        AdvanceHammaHamma(mace, 3);
        body.Break();
        mace.Owner = null;
        var start = mace.Origin;
        AdvanceHammaHamma(mace, 1);
        Assert.False(mace.MarkedToRemove);
        Assert.Equal(new Vector(4, 0.25), mace.Velocity);
        Assert.Equal(start + mace.Velocity, mace.Origin);
        Assert.False(mace.CheckTouchingEntities);
        mace.Origin = (288, 100);
        AdvanceHammaHamma(mace, 1);
        Assert.False(mace.Visible);
        Assert.False(mace.MarkedToRemove);
        Assert.Equal(new Vector(288, 100), mace.Origin);
        AdvanceHammaHamma(mace, 1);
        Assert.True(mace.MarkedToRemove);
    }

    [Theory]
    [InlineData(1, 541, 361, 180, -271, -181, -90)]
    [InlineData(-1, -542, -361, -181, 271, 180, 90)]
    public void HammaHammaLinksUseSignedShiftsAndReleaseOnThePassAfterReturn(int sign,
        int outer, int middle, int inner, int backOuter, int backMiddle, int backInner)
    {
        Prepare(typeof(HammaHamma));
        engine.Camera.SetOrigin((128, 112), false);
        Target().Origin = (100 + sign * 49, 24);
        EnableX3ProjectileSlots(2);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 4; i++) Assert.True(effects.TryAllocate(1000 + i, out _));
        for (int i = 0; i < 4; i++) effects.Release(1000 + i, (0.125, 0.875));
        var body = (HammaHamma) Spawn(typeof(HammaHamma));
        AdvanceHammaHamma(body, 108);
        CompleteSpawns();
        var mace = Assert.Single(engine.Entities.OfType<HammaHammaMace>());
        AdvanceHammaHamma(mace, 2);
        CompleteSpawns();
        var links = HammaLinks();
        Assert.Equal(4, links.Length);
        int[] dx = [outer, middle, inner, 0], dy = [-541, -361, -180, 0];
        int[] rx = [backOuter, backMiddle, backInner, 0], ry = [271, 181, 90, 0];
        var pivot = new Vector(100 - sign + 0.125, 74.875);
        for (int i = 0; i < 4; i++)
        {
            Assert.Equal(pivot, links[i].Origin);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(dx[i]), FixedSingle.FromSubpixels(dy[i])), links[i].Velocity);
            Assert.Equal(body.Direction, links[i].Direction);
        }
        void TickChain()
        {
            AdvanceHammaHamma(mace, 1);
            foreach (var link in links) AdvanceHammaHamma(link, 1);
        }
        for (int t = 0; t < 25; t++) TickChain();
        for (int i = 0; i < 4; i++)
            Assert.Equal(pivot + links[i].Velocity * 24, links[i].Origin);
        AdvanceHammaHamma(body, 51);
        CompleteSpawns();
        var rear = Assert.Single(engine.Entities.OfType<HammaHammaMace>(), m => m.RearArm);
        AdvanceHammaHamma(rear, 2);
        CompleteSpawns();
        AdvanceHammaHamma(rear, 24);
        AdvanceHammaHamma(body, 51);
        var ends = links.Select(s => s.Origin).ToArray();
        TickChain();
        for (int i = 0; i < 4; i++)
        {
            Assert.Equal(ends[i], links[i].Origin);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(rx[i]), FixedSingle.FromSubpixels(ry[i])), links[i].Velocity);
        }
        TickChain();
        for (int i = 0; i < 4; i++) Assert.Equal(ends[i] + links[i].Velocity, links[i].Origin);
        for (int t = 0; t < 50 && links[0].Visible; t++) TickChain();
        Assert.All(links, s => Assert.False(s.Visible));
        Assert.Equal(32, effects.FreeCount);
        TickChain();
        Assert.All(links, s => Assert.True(s.MarkedToRemove));
        Assert.Equal(36, effects.FreeCount);
    }

    [Theory]
    [InlineData(255.75, 0, false)]
    [InlineData(256, 0, true)]
    [InlineData(-255, 0, false)]
    [InlineData(-255.25, 0, true)]
    [InlineData(0, 255.75, false)]
    [InlineData(0, 256, true)]
    [InlineData(0, -255, false)]
    [InlineData(0, -255.25, true)]
    public void HammaHammaOrdinaryGuardRetiresAt256IntegerPixelsFromPlayer(double dx, double dy, bool retire)
    {
        var body = PrepareThrow(1);
        engine.Player.Origin = body.Origin + new Vector(dx, dy);
        AdvanceHammaHamma(body, 1);
        Assert.Equal(retire, body.MarkedToRemove);
        Assert.Equal(retire, body.KilledOnOffscreen);
        Assert.Equal(retire ? 0 : 1, engine.Entities.OfType<HammaHammaMace>().Count());
    }

    [Fact]
    public void HammaHammaWaitsForTheNextCounterWrapIfTheSecondMaceIsStillExtending()
    {
        var body = PrepareThrow(2);
        AdvanceHammaHamma(body, 1);
        CompleteSpawns();
        var first = Assert.Single(engine.Entities.OfType<HammaHammaMace>());
        AdvanceHammaHamma(first, 2);
        CompleteSpawns();
        AdvanceHammaHamma(first, 24);
        AdvanceHammaHamma(body, 51);
        CompleteSpawns();
        var second = Assert.Single(engine.Entities.OfType<HammaHammaMace>(), m => m.RearArm);
        AdvanceHammaHamma(second, 2);
        CompleteSpawns();
        AdvanceHammaHamma(second, 23);
        AdvanceHammaHamma(body, 51);
        Assert.False(second.Extended);
        AdvanceHammaHamma(second, 1);
        Assert.True(second.Extended);
        AdvanceHammaHamma(body, 255);
        AdvanceHammaHamma(first, 1);
        Assert.True(first.Extended);
        AdvanceHammaHamma(body, 1);
        AdvanceHammaHamma(first, 1);
        Assert.Equal(new Vector(-2, 0), first.Velocity);
    }

    private static void AdvanceHammaHamma(Sprite actor, int updates)
    {
        for (int i = 0; i < updates; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void HammaHammaWakesWithin112AndWaitsForTheStrict176AttackGate(int sign)
    {
        Prepare(typeof(HammaHamma));
        var player = Target();
        player.Origin = (100 + sign * 112, 100);
        var body = (HammaHamma) Spawn(typeof(HammaHamma));
        Assert.False(body.UsesGenericController);
        Assert.Equal(sign > 0 ? Direction.RIGHT : Direction.LEFT, body.Direction);
        AdvanceHammaHamma(body, 60);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        player.Origin = (100 + sign * 111, 100);
        AdvanceHammaHamma(body, 2);
        Assert.Equal(1, body.CurrentAnimation.CurrentFrame);
        AdvanceHammaHamma(body, 51);
        Assert.Equal(9, body.CurrentAnimation.CurrentFrame);
        player.Origin = (100 + sign * 176, 100);
        AdvanceHammaHamma(body, 48);
        Assert.Equal(9, body.CurrentAnimation.CurrentFrame);
        player.Origin = (100 + sign * 175, 100);
        AdvanceHammaHamma(body, 1);
        Assert.Equal(30, body.CurrentAnimation.CurrentFrame);
        AdvanceHammaHamma(body, 6);
        Assert.Equal(9, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<HammaHammaMace>());
        AdvanceHammaHamma(body, 1);
        var mace = Assert.Single(engine.Entities.OfType<HammaHammaMace>());
        Assert.Equal(new Vector(100 - sign, 74), mace.Origin);
        Assert.Equal(10, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
    }

    [Fact]
    public void HammaHammaWaitsForEachMaceAndRecallsThemInLaunchOrder()
    {
        Prepare(typeof(HammaHamma));
        var player = Target();
        player.Origin = (200, 74);
        var body = (HammaHamma) Spawn(typeof(HammaHamma));
        AdvanceHammaHamma(body, 107);
        Assert.Empty(engine.Entities.OfType<HammaHammaMace>());
        AdvanceHammaHamma(body, 1);
        CompleteSpawns();
        var first = Assert.Single(engine.Entities.OfType<HammaHammaMace>());
        Assert.Equal(22, first.CurrentAnimation.CurrentFrame);
        Assert.Equal(2, (int) first.ContactDamage);
        AdvanceHammaHamma(first, 1);
        Assert.Equal(new Vector(99, 74), first.Origin);
        Assert.Equal(new Vector(4, 0), first.Velocity);
        AdvanceHammaHamma(first, 23);
        Assert.False(first.Extended);
        AdvanceHammaHamma(first, 1);
        Assert.True(first.Extended);
        Assert.Equal(new Vector(195, 74), first.Origin);
        AdvanceHammaHamma(first, 2);
        Assert.Equal(new Vector(195, 74), first.Origin);
        Assert.Equal(new Vector(4, 0), first.Velocity);

        AdvanceHammaHamma(body, 50);
        Assert.Single(engine.Entities.OfType<HammaHammaMace>());
        AdvanceHammaHamma(body, 1);
        CompleteSpawns();
        var second = Assert.Single(engine.Entities.OfType<HammaHammaMace>(), m => m != first);
        Assert.Equal(new Vector(119, 74), second.Origin);
        Assert.Equal(23, second.CurrentAnimation.CurrentFrame);
        AdvanceHammaHamma(second, 25);
        AdvanceHammaHamma(body, 50);
        AdvanceHammaHamma(first, 1);
        Assert.True(first.Extended);
        AdvanceHammaHamma(body, 1);
        AdvanceHammaHamma(first, 1);
        Assert.False(first.Extended);
        Assert.Equal(new Vector(195, 74), first.Origin);
        Assert.Equal(new Vector(-2, 0), first.Velocity);
        AdvanceHammaHamma(first, 46);
        AdvanceHammaHamma(body, 1);
        Assert.False(first.MarkedToRemove);
        Assert.True(second.Extended);
        AdvanceHammaHamma(first, 1);
        Assert.True(first.MarkedToRemove);
        AdvanceHammaHamma(body, 1);
        AdvanceHammaHamma(second, 1);
        Assert.Equal(new Vector(-2, 0), second.Velocity);
        Assert.Equal(16, body.CurrentAnimation.CurrentFrame);
        AdvanceHammaHamma(second, 47);
        Assert.True(second.MarkedToRemove);
        AdvanceHammaHamma(body, 4);
        Assert.Equal(19, body.CurrentAnimation.CurrentFrame);
        AdvanceHammaHamma(body, 4);
        Assert.Equal(9, body.CurrentAnimation.CurrentFrame);
        AdvanceHammaHamma(body, 111);
        Assert.Equal(9, body.CurrentAnimation.CurrentFrame);
        AdvanceHammaHamma(body, 1);
        Assert.Equal(30, body.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void HammaHammaDoesNotTurnAndUsesShortReachBehindItsBack()
    {
        Prepare(typeof(HammaHamma));
        var player = Target();
        player.Origin = (10, 74);
        var body = (HammaHamma) Spawn(typeof(HammaHamma));
        AdvanceHammaHamma(body, 108);
        CompleteSpawns();
        var mace = Assert.Single(engine.Entities.OfType<HammaHammaMace>());
        player.Origin = (200, 74);
        AdvanceHammaHamma(mace, 14);
        Assert.False(mace.Extended);
        AdvanceHammaHamma(mace, 1);
        Assert.True(mace.Extended);
        Assert.Equal(new Vector(45, 74), mace.Origin);
        Assert.Equal(new Vector(-4, 0), mace.Velocity);
        Assert.Equal(Direction.LEFT, body.Direction);
        body.Kill();
        AdvanceHammaHamma(mace, 1);
        Assert.True(mace.MarkedToRemove);
    }

    [Fact]
    public void HammaHammaDiagonalVelocityIsLatchedAndSecondLaunchWaitsForExtension()
    {
        Prepare(typeof(HammaHamma));
        var player = Target();
        player.Origin = (149, 24);
        var body = (HammaHamma) Spawn(typeof(HammaHamma));
        AdvanceHammaHamma(body, 108);
        CompleteSpawns();
        var first = Assert.Single(engine.Entities.OfType<HammaHammaMace>());
        AdvanceHammaHamma(first, 1);
        var diagonal = new Vector(FixedSingle.FromSubpixels(722), FixedSingle.FromSubpixels(-722));
        Assert.Equal(diagonal, first.Velocity);
        player.Origin = (90, 100);
        AdvanceHammaHamma(first, 23);
        Assert.Equal(diagonal, first.Velocity);
        AdvanceHammaHamma(body, 51);
        Assert.Single(engine.Entities.OfType<HammaHammaMace>());
        AdvanceHammaHamma(first, 1);
        AdvanceHammaHamma(body, 1);
        Assert.Equal(2, engine.Entities.OfType<HammaHammaMace>().Count());
    }

    private (HammaHamma Body, Player Player) PrepareHammaHammaEntrance(bool reuseHelit = false, System.Action<Player> beforeSpawn = null)
    {
        PrepareEventSpawning();
        // X3/06 native event 28. Use the stage's actual map indices with a small,
        // in-memory layout so this fixture needs neither a ROM nor graphics files.
        var rom = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(rom, (byte) 2);
        Set("mmx", rom);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort) 6);
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(8, 8));
        Set("partition", new Partition<Entity>(new Box(0, 0, 2048, 2048), 8, 8));
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((1408, 880), false);
        var layout = engine.World.ForegroundLayout;
        for (int id = 0; id <= 0x100; id++)
            layout.AddMap(id switch
            {
                0 => CollisionData.NONE,
                0xB7 or 0xC7 => CollisionData.BREAKABLE,
                _ => CollisionData.SOLID
            });
        foreach (int y in new[] { 944, 1200, 1424 })
        {
            for (int x = 1312; x <= 1472; x += 16)
            {
                bool edge = x == 1312 || x == 1472;
                layout.SetMap((x, y), layout.GetMapByID(edge ? 0xF0 : 0xB7));
                layout.SetMap((x, y + 16), layout.GetMapByID(edge ? 0x100 : 0xC7));
            }
        }
        layout.SetMap((1440, 1712), layout.GetMapByID(0x52));
        layout.SetMap((1504, 944), layout.GetMapByID(0xB7));
        var player = Target();
        player.Origin = (1311, 928);
        var definition = Prepare(typeof(HammaHamma));
        ContentEnemyRegistration.Register(engine.Content, OriginalGame.X3, [definition]);
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x2D, engine, 1, (1440, 928), out var actor));
        var body = Assert.IsType<HammaHamma>(actor);
        Assert.True(body.ScriptedEntrance);
        Assert.Equal((ushort) 0, body.Subtype);
        if (reuseHelit)
        {
            EnableX3ProjectileSlots();
            Prepare(typeof(Helit));
            var previous = engine.Entities.Create<Helit>(new
            {
                Origin = new Vector(832, 782),
                SpawnOnCameraColumn = true
            }).Target;
            var slots = CameraEventSpawner.X3EnemySlots;
            Assert.True(slots.TryReserveUntilDeath(previous, out var slot));
            previous.CameraEventSlotAddress = slot.Address;
            previous.Spawn();
            previous.CreateResources();
            previous.NotifySpawn();
            previous.PostSpawn();
            previous.Origin = (832, 802.125);
            previous.Kill();
            FinishRemoval(previous);
            body.SpawnOnCameraColumn = true;
            Assert.True(CameraEventSpawner.TryReserveX3Enemy(body));
            Assert.Equal(slot.Address, body.CameraEventSlotAddress);
        }
        PrepareFacingSprite<XSharp.Engine.Entities.Effects.X3CrawfishFloorFragment>(
            "X3CrawfishFloorFragment", "Original", 4);
        beforeSpawn?.Invoke(player);
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        PrepareEnemyExplosion();
        return (body, player);
    }

    [Fact]
    public void HammaHammaEntranceCountsOnlyUpdatesBeyondThePlayerGate()
    {
        var (body, player) = PrepareHammaHammaEntrance();
        Assert.False(body.UsesGenericController);
        Assert.False(body.Visible);
        Assert.True(body.Invincible);
        AdvanceHammaHamma(body, 143);
        player.Origin = (1310.75, 928);
        AdvanceHammaHamma(body, 5);
        Assert.Equal(new Vector(1440, 928), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        Assert.False(body.Visible);
        player.Origin = (1311, 928);
        AdvanceHammaHamma(body, 1);
        Assert.True(body.Visible);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(1440, 800), body.Origin);
        Assert.Equal(new Vector(0, 5.5), body.Velocity);
        AdvanceHammaHamma(body, 1);
        Assert.Equal(new Vector(1440, 805.5), body.Origin);
        Assert.Empty(engine.Entities.OfType<HammaHammaMace>());
    }

    [Fact]
    public void HammaHammaEntranceBreaksThreeFloorsThenResumesTheGuard()
    {
        var (body, player) = PrepareHammaHammaEntrance();
        var layout = engine.World.ForegroundLayout;
        player.Origin = (1360, 928);
        AdvanceHammaHamma(body, 144);
        foreach (var (floor, steps, beforeImpact, y) in new[]
        {
            (944, 23, 921.0, 927.5),
            (1200, 46, 1175.0, 1183.5),
            (1424, 41, 1403.5, 1407.0)
        })
        {
            AdvanceHammaHamma(body, steps - 1);
            // At Y=1403.5 the integer probe reaches 1423, still one pixel above
            // the third floor. A world-space lookup with raw SNES Y lands early.
            Assert.Equal(new Vector(1440, beforeImpact), body.Origin);
            Assert.Equal(new Vector(0, 5.5), body.Velocity);
            AdvanceHammaHamma(body, 1);
            Assert.Equal(new Vector(1440, y), body.Origin);
            Assert.True(body.Invincible);
            Assert.Equal(0xB7, layout.GetMapFrom((1440, floor)).ID);
            AdvanceHammaHamma(body, 1);
            Assert.Equal(new Vector(1440, y), body.Origin);
            Assert.Equal(new Vector(0, 5.5), body.Velocity);
            for (int row = 0; row < 2; row++)
            {
                int offset = 16 * row;
                Assert.Equal(0xB5 + offset, layout.GetMapFrom((1312, floor + offset)).ID);
                Assert.Equal(0xB6 + offset, layout.GetMapFrom((1472, floor + offset)).ID);
                for (int x = 1328; x <= 1456; x += 16)
                    Assert.Equal(0, layout.GetMapFrom((x, floor + offset)).ID);
            }
        }
        Assert.Equal(0xB7, layout.GetMapFrom((1504, 944)).ID);
        AdvanceHammaHamma(body, 51);
        Assert.Equal(new Vector(1440, 1687.5), body.Origin);
        Assert.True(body.Invincible);
        AdvanceHammaHamma(body, 1);
        Assert.False(body.Invincible);
        Assert.True(body.CheckTouchingEntities);
        Assert.Equal(new Vector(1440, 1695), body.Origin);
        Assert.Equal(0x52, layout.GetMapFrom((1440, 1712)).ID);
        AdvanceHammaHamma(body, 2);
        Assert.Equal(1, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(1440, 1695), body.Origin);
        AdvanceHammaHamma(body, 106);
        Assert.Single(engine.Entities.OfType<HammaHammaMace>());
    }

    [Fact]
    public void HammaHammaEntranceRetiresAtTheCameraTop()
    {
        var (body, _) = PrepareHammaHammaEntrance();
        engine.Camera.LeftTop = (1280, 927);
        AdvanceHammaHamma(body, 1);
        Assert.False(body.MarkedToRemove);
        engine.Camera.LeftTop = (1280, 928);
        AdvanceHammaHamma(body, 1);
        Assert.True(body.MarkedToRemove);
    }
}
