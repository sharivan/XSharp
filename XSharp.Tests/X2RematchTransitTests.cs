using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void VisitRematchActor(Entity actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    private X2RematchMarker PrepareX2RematchMarker(byte selector)
    {
        PrepareX2CameraPool(true);
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        foreach (var type in new[] { typeof(X2RematchMarker), typeof(X2RematchPad), typeof(RocketClock) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
        var marker = engine.Entities.Create<X2RematchMarker>(new { Origin = new Vector(105, 147) }).Target;
        marker.Selector = selector;
        marker.Spawn();
        FinishSpawn(marker);
        return marker;
    }

    [Fact]
    public void X2RematchPadMaskUsesRoomBitsAndTheEntrancesCombinedMask()
    {
        byte[] expected = [0, 0x14, 1, 2, 4, 8, 16, 32, 64, 128, 0];
        for (byte selector = 0; selector < expected.Length; selector++)
        {
            Assert.Equal(expected[selector], X2RematchPad.Mask(selector));
            for (int mask = 0; mask < 256; mask++)
                Assert.Equal(expected[selector] != 0 && (mask & expected[selector]) == 0,
                    X2RematchPad.Enabled(selector, (byte)mask));
        }
    }

    [Theory]
    [InlineData(1, 4, 0, false)]
    [InlineData(1, 16, 0, false)]
    [InlineData(1, 2, 0, true)]
    [InlineData(2, 1, 0, false)]
    [InlineData(9, 128, 0, false)]
    [InlineData(4, 2, 15, true)]
    [InlineData(4, 0, 16, false)]
    public void X2RematchMarkerRetiresAfterOneStageSlotRequest(byte selector, byte mask, int taken, bool created)
    {
        var marker = PrepareX2RematchMarker(selector);
        engine.X2RematchMask = mask;
        var objects = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        for (int i = 0; i < taken; i++) Assert.True(objects.TryAllocate(300 + i, out _));
        if (taken < 16)
        {
            Assert.True(objects.TryAllocate(400, out _));
            objects.Release(400, (5.25, 5.5));
        }
        VisitRematchActor(marker);
        Assert.True(marker.MarkedToRemove);
        Assert.Equal(16 - taken - (created ? 1 : 0), objects.FreeCount);
        if (!created)
        {
            Assert.Empty(engine.Entities.OfType<X2RematchPad>());
            return;
        }
        var pad = Assert.Single(engine.Entities.OfType<X2RematchPad>());
        Assert.True(pad.Spawning);
        FinishSpawn(pad);
        Assert.Equal(0x1518 + taken * 48, pad.CameraEventSlotAddress);
        Assert.Equal(selector, pad.Selector);
        Assert.Equal(new Vector(105.25, 147.5), pad.Origin);
        pad.Kill();
        Assert.Equal(16 - taken, objects.FreeCount);
    }

    [Theory]
    [InlineData(1, false, true)]
    [InlineData(1, true, false)]
    [InlineData(2, false, false)]
    public void X2CompletedRematchPadClosesJustItsOwnIntactForegroundPanel(byte mask, bool edited, bool closed)
    {
        var marker = PrepareX2RematchMarker(2);
        X2EncounterTerrain("12", new Box(256, 512, 512, 256));
        engine.X2RematchMask = mask;
        marker.Origin = (344, 634);
        var layout = engine.World.ForegroundLayout;
        int[] original = [26, 27, 28, 29, 30, 31, 45, 46, 47, 61, 62, 63, 61, 62, 63, 77, 78, 79];
        int[] replacement = [26, 27, 28, 29, 75, 76, 90, 91, 92, 0, 0, 0, 0, 0, 0, 93, 94, 95];
        Vector Cell(int x, int i) => new(x + (i % 3 - 1) * 16, 634 + (i / 3 - 3) * 16);
        if (edited) layout.SetMapLocal(Cell(344, 17), engine.ResolveLevelMap("ForegroundTilemap", 0));
        VisitRematchActor(marker);
        Assert.True(marker.MarkedToRemove);
        Assert.Equal(mask == 2, engine.Entities.OfType<X2RematchPad>().Any());
        for (int i = 0; i < original.Length; i++)
        {
            int expected = edited && i == 17 ? 0 : closed ? replacement[i] : original[i];
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", expected), layout.GetMapFrom(Cell(344, i)));
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", original[i]), layout.GetMapFrom(Cell(680, i)));
        }
    }

    [Theory]
    [InlineData(1, 249)]
    [InlineData(4, 250)]
    [InlineData(8, 9)]
    public void X2RematchPadSeparatesContactLandingAndBothTimersAndReleasesFailedTransfer(byte selector, byte tick)
    {
        var marker = PrepareX2RematchMarker(selector);
        var player = PrepareX2Captive();
        player.EnableVehicleCollisions();
        player.Visible = true;
        var clock = engine.Entities.Create<RocketClock>().Target;
        clock.Alive = true;
        var before = new Box(0, 0, 512, 512);
        engine.CameraConstraintsBox = before;

        VisitRematchActor(marker);
        var pad = Assert.Single(engine.Entities.OfType<X2RematchPad>());
        FinishSpawn(pad);
        player.Origin = pad.PixelOrigin + (2.25, 8.5);
        var initial = player.Origin;
        VisitRematchActor(pad);
        Assert.False(player.InputLocked);
        engine.X2RematchMask = X2RematchPad.Mask(selector);
        VisitRematchActor(pad);
        Assert.False(player.InputLocked);
        engine.X2RematchMask = 0;
        player.InputLocked = true;
        VisitRematchActor(pad);
        Assert.Equal(initial, player.Origin);
        player.InputLocked = false;
        VisitRematchActor(pad);
        Assert.True(player.InputLocked);
        var snapped = pad.PixelOrigin + (0.25, 0.5);
        Assert.Equal(snapped, player.Origin);
        VisitRematchActor(pad);
        Assert.Equal(before, engine.CameraConstraintsBox);
        Assert.False(player.EncounterHeld);
        typeof(Player).GetField("solidContactSides", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, Direction.DOWN);
        VisitRematchActor(pad);
        Assert.True(player.IsEncounterHeldBy(pad));
        Assert.Equal(engine.Camera.Width, engine.CameraConstraintsBox.Width);

        var expected = snapped;
        for (int visit = 1; visit <= 48; visit++)
        {
            clock.LogicCounter = unchecked((byte)(tick + visit));
            VisitRematchActor(pad);
            if (visit is not (24 or 48))
            {
                int dx = System.Math.Min(visit, 24) * ((clock.LogicCounter & 1) == 0 ? 1 : -1);
                expected = snapped + (dx, 0);
            }
            Assert.Equal(expected, player.Origin);
            Assert.Equal(visit < 24, player.Visible);
            Assert.True(player.InputLocked);
            Assert.Equal(visit == 48, Get<IRoomTransferSource>("pendingTransport") == pad);
        }

        // This isolated fixture has no destination. Retry the same input
        // owner only after restoring its visibility and camera limits.
        pad.Complete();
        Assert.False(player.InputLocked);
        Assert.True(player.Visible);
        Assert.Equal(before, engine.CameraConstraintsBox);
    }
}
