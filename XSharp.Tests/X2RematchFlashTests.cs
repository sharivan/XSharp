using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(39)]
    [InlineData(40)]
    public void X2RematchPadHidesBeforeAllocatingAnIndependentFlash(int taken)
    {
        var marker = PrepareX2RematchMarker(4);
        using var source = typeof(CommonEnemyIntegrationTests).Assembly.GetManifestResourceStream("Objects/X2/RematchFlash.bin")
            ?? throw new InvalidDataException("Missing X2 pad flash resource.");
        using var reader = new BinaryReader(source);
        var colors = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(20 * 32);
        var poses = NativeObjectArt.ReadGroup(reader, "Original", 6, tiles, colors);
        Assert.All(poses.Frames, frame => Assert.Contains(frame.Pixels, pixel => pixel != 0));
        var script = reader.ReadBytes(42);
        Assert.Equal(source.Length, source.Position);
        X2RematchFlash.Bind(engine, script);
        PrepareFacingSprite<X2RematchFlash>(X2RematchFlash.Sheet, "Original", 6);
        var player = PrepareX2Captive();
        player.EnableVehicleCollisions();
        player.Visible = true;
        engine.Camera.Size = (256, 224);
        engine.Camera.SetOrigin(128, 128, false);
        engine.CameraConstraintsBox = new Box(0, 0, 512, 512);
        var clock = engine.Entities.Create<RocketClock>().Target;
        clock.Alive = true;
        VisitRematchActor(marker);
        var pad = Assert.Single(engine.Entities.OfType<X2RematchPad>());
        FinishSpawn(pad);
        player.Origin = pad.PixelOrigin + (1.5, 7.5);
        VisitRematchActor(pad);
        VisitRematchActor(pad);
        typeof(Player).GetField("solidContactSides", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, Direction.DOWN);
        VisitRematchActor(pad);
        Assert.True(player.IsEncounterHeldBy(pad));

        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < taken; i++) Assert.True(pool.TryAllocate(900 + i, out _));
        if (taken < 40)
        {
            Assert.True(pool.TryAllocate(990, out _));
            pool.Release(990, (197.25, 155.75));
        }
        for (byte visit = 1; visit <= 24; visit++)
        {
            clock.LogicCounter = visit;
            VisitRematchActor(pad);
            Assert.Equal(visit < 24, player.Visible);
            if (visit < 24) Assert.Equal(40 - taken, pool.FreeCount);
        }
        Assert.Equal(System.Math.Max(0, 39 - taken), pool.FreeCount);
        X2RematchFlash? flash = null;
        if (taken < 40)
        {
            flash = Assert.Single(engine.Entities.OfType<X2RematchFlash>());
            Assert.Equal(0x1818 + taken * 32, flash.CameraEventSlotAddress);
            FinishSpawn(flash);
            Assert.False(flash.Visible);
            Assert.Equal(new Vector(197.25, 155.75), flash.Origin);
        }
        else
            Assert.Empty(engine.Entities.OfType<X2RematchFlash>());
        ReadOnlySpan<int> images = [1, 1, 0, 2, 3, 3, 4, 0, 1, 1, 0, 2, 3, 3, 4, 5, 4];
        ReadOnlySpan<(int X, int Y)> edges =
            [(-33, 0), (-32, 0), (287, 0), (288, 0), (0, -17), (0, -16), (0, 239), (0, 240)];
        for (int age = 1; age <= 24; age++)
        {
            clock.LogicCounter = (byte)(24 + age);
            VisitRematchActor(pad);
            Assert.False(player.Visible);
            if (flash != null && age <= images.Length + 1)
            {
                var previous = flash.Origin;
                var camera = engine.Camera.Origin;
                // Move only the display window. The last occupied slot
                // must keep advancing on both sides of each culling edge.
                var (x, y) = edges[(age - 1) % edges.Length];
                if (taken == 39)
                    engine.Camera.SetOrigin(player.PixelOrigin + (128 - x, 128 - y), false);
                VisitRematchActor(flash);
                engine.Camera.SetOrigin(camera, false);
                if (age <= images.Length)
                {
                    Assert.Equal(taken != 39 || x is >= -32 and < 288 && y is >= -16 and < 240, flash.Visible);
                    Assert.Equal(player.PixelOrigin + (0.25, 0.75), flash.Origin);
                    Assert.Equal(images[age - 1], flash.CurrentAnimation.CurrentFrame);
                }
                else
                {
                    Assert.True(flash.MarkedToRemove);
                    Assert.Equal(previous, flash.Origin);
                }
            }
            Assert.Equal(40 - taken - (flash != null && age <= images.Length ? 1 : 0), pool.FreeCount);
            Assert.Equal(age == 24, Get<IRoomTransferSource>("pendingTransport") != null);
        }
    }
}
