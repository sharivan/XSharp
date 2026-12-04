using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    public sealed class PickerSpriteProbe : Sprite
    {
        protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-4, -4), (4, 4));
    }

    private Probe PreparePicker(bool left = false)
    {
        var player = PrepareNativeChargeHost(); player.Origin = (256, 256);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(11));
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        actions[typeof(PickerSpriteProbe).AssemblyQualifiedName!] = new(typeof(PickerSpriteProbe)) { Called = true };
        return player;
    }
    private PickerSpriteProbe PickerSprite(Vector centre, bool collidable = true)
    {
        var sprite = engine.Entities.Create<PickerSpriteProbe>(new { Origin = centre }).Target;
        sprite.Spawn(); sprite.CreateResources(); sprite.NotifySpawn(); sprite.PostSpawn();
        sprite.CheckTouchingEntities = collidable;
        return sprite;
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void PickerPrefersTheCollidableTraceAndUsesFacingFallbackWhenTerrainBlocksIt(bool left)
    {
        var player = PreparePicker(left); int sign = left ? -1 : 1;
        Vector eye = player.Hitbox.Center;
        var aligned = PickerSprite(eye + (sign * 20, 0), false);
        var traced = PickerSprite(eye + (sign * 60, 2));
        var selector = engine.EntityOutputs.Selector;
        Assert.Same(traced, selector.FindFirst("!picker"));
        int wallX = left ? 224 : 288;
        int wallY = (int)System.Math.Floor((double)eye.Y / 16) * 16;
        engine.World.ForegroundLayout.AddMap((wallX, wallY), CollisionData.SOLID);
        Assert.Same(aligned, selector.FindFirst("!picker"));
    }

    [Fact]
    public void PickerFallbackDeliberatelyAllowsWallsAndRanksAlignmentBeforeDistance()
    {
        var player = PreparePicker(); Vector eye = player.Hitbox.Center;
        var near = PickerSprite(eye + (24, 3), false);
        var aligned = PickerSprite(eye + (80, 0), false);
        engine.World.ForegroundLayout.AddMap((288, (int)System.Math.Floor((double)eye.Y / 16) * 16), CollisionData.SOLID);
        Assert.Same(aligned, engine.EntityOutputs.Selector.FindFirst("!picker"));
        aligned.Kill();
        Assert.Same(near, engine.EntityOutputs.Selector.FindFirst("!picker"));
    }

    [Fact]
    public void PickerFallbackUsesTheSourceConeAndStableEqualAlignmentOrder()
    {
        var player = PreparePicker(); Vector eye = player.Hitbox.Center;
        PickerSprite(eye + (-20, 0), false);
        PickerSprite(eye + (16, 6), false); // Dot below0.95.
        Assert.Null(engine.EntityOutputs.Selector.FindFirst("!picker"));
        var first = PickerSprite(eye + (64, 16), false);
        Assert.Same(first, engine.EntityOutputs.Selector.FindFirst("!picker"));
        var second = PickerSprite(eye + (128, 32), false);
        Assert.Same(first, engine.EntityOutputs.Selector.FindFirst("!picker"));
        first.Kill(); Assert.Same(second, engine.EntityOutputs.Selector.FindFirst("!picker"));
    }

    [Fact]
    public void PickerCanFindAnActiveHiddenOffscreenBodyWithoutChangingSimulation()
    {
        var player = PreparePicker(); var target = PickerSprite(player.Hitbox.Center + (700, 0));
        target.Visible = false;
        var before = (player.Origin, player.Velocity, player.FrameCounter, engine.FrameCounter, engine.RNG.Value);
        Assert.Same(target, engine.EntityOutputs.Selector.FindFirst("!picker"));
        Assert.Equal(before, (player.Origin, player.Velocity, player.FrameCounter, engine.FrameCounter, engine.RNG.Value));
        engine.Entities.Remove(target); Assert.Null(engine.EntityOutputs.Selector.FindFirst("!picker"));
    }

    [Fact]
    public void PickerDoesNotTraceSpatialSpritesFromAnotherLayoutsCoordinateSpace()
    {
        PrepareMenuHost(); var player = PreparePicker(); Vector eye = player.Hitbox.Center;
        var target = PickerSprite(eye + (60, 0));
        var interfaceSprite = PickerSprite(eye + (20, 0));
        engine.Stage.CreateLayout("picker-ui").Attach(interfaceSprite);
        Assert.Same(target, engine.EntityOutputs.Selector.FindFirst("!picker"));
    }

    [Fact]
    public void DelayedPickerResolvesTheCurrentTraceAndFallbackAtDelivery()
    {
        var player = PreparePicker(); Vector eye = player.Hitbox.Center;
        var fallback = PickerSprite(eye + (20, 0), false);
        var traced = PickerSprite(eye + (60, 2));
        var source = OutputEntity<LogicalTimer>("source"); var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "source", "OnUser1", "!picker", "Kill", Delay: 0.1)]); io.Bind();
        source.FireUser1();
        engine.World.ForegroundLayout.AddMap((288, (int)System.Math.Floor((double)eye.Y / 16) * 16), CollisionData.SOLID);
        OutputFrame(6); io.Drain();
        Assert.True(fallback.MarkedToRemove); Assert.False(traced.MarkedToRemove);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void SolidRayFindsWallsAtTheExactDistanceInEitherDirection(bool left)
    {
        Vector eye = (256, 248); int wallX = left ? 208 : 288;
        engine.World.ForegroundLayout.AddMap((wallX, 240), CollisionData.SOLID);
        Assert.Null(engine.World.FirstSolidOnHorizontalRay(eye, left, 31.5));
        Assert.Equal(32, engine.World.FirstSolidOnHorizontalRay(eye, left, 32));
        Assert.Equal(32, engine.World.FirstSolidOnHorizontalRay(eye, left, 100));
        Assert.Equal(0, engine.World.FirstSolidOnHorizontalRay((wallX + 4, 248), left, 0));
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void SolidRayDoesNotHitTheCellBehindAnExactGridEdge(bool left)
    {
        int wall = left ? 256 : 240;
        engine.World.ForegroundLayout.AddMap((wall, 240), CollisionData.SOLID);
        Assert.Null(engine.World.FirstSolidOnHorizontalRay((256, 248), left, 16));
        Assert.Equal(0, engine.World.FirstSolidOnHorizontalRay((256, 248), !left, 16));
    }

    [Theory]
    [InlineData(CollisionData.WATER)] [InlineData(CollisionData.WATER_SURFACE)]
    [InlineData(CollisionData.LADDER)] [InlineData(CollisionData.TOP_LADDER)]
    [InlineData(CollisionData.SEMI_SOLID)]
    public void SolidRayIgnoresNonSolidCollisionCells(CollisionData data)
    {
        engine.World.ForegroundLayout.AddMap((288, 240), data);
        Assert.Null(engine.World.FirstSolidOnHorizontalRay((256, 248), false, 100));
        engine.World.BackgroundLayout.AddMap((304, 240), CollisionData.SOLID);
        Assert.Null(engine.World.FirstSolidOnHorizontalRay((256, 248), false, 100));
    }

    [Fact]
    public void SolidRayUsesSlopeCrossSectionsRatherThanTheirBoundingRectangles()
    {
        engine.World.ForegroundLayout.AddMap((288, 240), CollisionData.SLOPE_16_8);
        Assert.Null(engine.World.FirstSolidOnHorizontalRay((256, 244), false, 80));
        Assert.Equal(48, engine.World.FirstSolidOnHorizontalRay((256, 248), false, 80));
        Assert.Equal(44, engine.World.FirstSolidOnHorizontalRay((256, 250), false, 80));
        Assert.Equal(16, engine.World.FirstSolidOnHorizontalRay((320, 250), true, 80));
    }

    [Theory]
    [InlineData(true, true, false, 16)] [InlineData(true, false, false, 16)]
    [InlineData(false, true, false, 24)] [InlineData(false, false, false, 24)]
    [InlineData(true, true, true, 24)] [InlineData(true, false, true, 24)]
    [InlineData(false, true, true, 16)] [InlineData(false, false, true, 16)]
    public void HorizontalRayHandlesEverySlopeOrientation(bool verticalLeft, bool horizontalTop, bool left, double expected)
    {
        var slope = new RightTriangle((16, 16), 16, 16, verticalLeft, horizontalTop);
        Assert.Equal(expected, HorizontalRay.IntersectionDistance((left ? 48 : 0, 24), left, slope));
        Assert.Equal(0, HorizontalRay.IntersectionDistance((verticalLeft ? 18 : 30, 24), left, slope));
        Assert.Null(HorizontalRay.IntersectionDistance((0, 33), left, slope));
    }

    [Fact]
    public void HorizontalRayKeepsFractionalPositionsAndRejectsDegenerateSlopes()
    {
        Assert.Equal(16.25, HorizontalRay.IntersectionDistance((0.25, 16), false, new Box(16.5, 8, 8, 16)));
        var slope = new RightTriangle((16, 16), 16, 16, true, true);
        Assert.Equal(20.5, HorizontalRay.IntersectionDistance((48, 20.5), true, slope));
        Assert.Null(HorizontalRay.IntersectionDistance((0, 0), false, RightTriangle.EMPTY));
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.World.FirstSolidOnHorizontalRay((0, 0), false, double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.World.FirstSolidOnHorizontalRay((0, 0), false, -1));
    }
}
