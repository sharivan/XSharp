using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SpriteEffect[] DeVouxEffects(DeVoux body) => engine.Entities.OfType<SpriteEffect>()
        .Where(p => p.SpriteSheetName == body.SpriteSheetName && !p.MarkedToRemove).ToArray();

    private void StepDeVouxEffects(SpriteEffect[] effects)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        foreach (var piece in effects) TickIceDeVoux(piece);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DeVouxHangingPiecesShakeThenFallFromRestAndRetire(bool iwan)
    {
        if (!iwan) Floor();
        DeVoux body = iwan ? PlaceIwanDeVoux(0) : SpawnIceDeVoux();
        var player = engine.Player ?? Target();
        player.Origin = body.Origin + (129, 0);
        CompleteSpawns();
        var pieces = DeVouxEffects(body);
        Assert.Equal(4, pieces.Length);
        Assert.Equal(new[] { 5, 5, 6, 6 }, pieces.Select(p => p.CurrentAnimation.CurrentFrame));
        var origin = body.PixelOrigin;
        Vector[] positions = [origin + (-7, 8), origin + (7, 8), origin + (-10, 0), origin + (10, 0)];
        Assert.Equal(positions, pieces.Select(p => p.Origin));
        Assert.All(pieces, p => Assert.False(p.Visible));
        TickIceDeVoux(body);
        StepDeVouxEffects(pieces);
        Assert.All(pieces, p => Assert.True(p.Visible));
        Assert.Equal(positions, pieces.Select(p => p.Origin));
        player.Origin = origin + (45, 0);
        for (int tick = 0; tick < 30; tick++)
        {
            TickIceDeVoux(body);
            StepDeVouxEffects(pieces);
            Assert.Equal(DeVouxState.Shaking, body.State);
            for (int i = 0; i < pieces.Length; i++)
                Assert.Equal(positions[i] + (0, tick % 2 == 0 ? 2 : 0), pieces[i].Origin);
        }
        TickIceDeVoux(body);
        StepDeVouxEffects(pieces);
        Assert.Equal(DeVouxState.Falling, body.State);
        Assert.Equal(positions, pieces.Select(p => p.Origin));
        Assert.All(pieces, p => Assert.True(p.Visible));
        for (int tick = 1; tick < 30; tick++)
        {
            StepDeVouxEffects(pieces);
            for (int i = 0; i < pieces.Length; i++)
            {
                var p = pieces[i];
                int dx = (i % 2 == 0 ? -1 : 1) * (i < 2 ? 8 : 16);
                Assert.Equal(positions[i] + (FixedSingle.FromSubpixels(dx * tick * (tick + 1) / 2),
                    FixedSingle.FromSubpixels(32 * tick * (tick + 1))), p.Origin);
                Assert.Equal((tick & 1) == 0, p.Visible);
            }
        }
        StepDeVouxEffects(pieces);
        Assert.All(pieces, p => Assert.False(p.Visible || p.MarkedToRemove));
        StepDeVouxEffects(pieces);
        Assert.All(pieces, p => Assert.True(p.MarkedToRemove));
    }

    [Fact]
    public void DeVouxHangingEffectsReleaseOneUpdateAfterOwnerLoss()
    {
        Floor();
        EnableX3ProjectileSlots(1);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 38; i++) Assert.True(pool.TryAllocate(5000 + i, out _));
        var body = SpawnIceDeVoux();
        CompleteSpawns();
        var pieces = DeVouxEffects(body);
        Assert.Equal(2, pieces.Length);
        Assert.Equal(0, pool.FreeCount);
        StepDeVouxEffects(pieces);
        Assert.All(pieces, p => Assert.True(p.Visible));
        body.Kill();
        StepDeVouxEffects(pieces);
        Assert.All(pieces, p => Assert.False(p.Visible || p.MarkedToRemove));
        Assert.Equal(0, pool.FreeCount);
        StepDeVouxEffects(pieces);
        Assert.Equal(2, pool.FreeCount);
        Assert.All(pieces, p => Assert.True(p.MarkedToRemove));
    }

    [Fact]
    public void DeVouxSpikesSkipImpactPiecesAndTheirRandomDraws()
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((96, 160), CollisionData.LETHAL_SPIKE);
        var body = SpawnIceDeVoux(0x80);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        for (int i = 0; i < 30 && body.State == DeVouxState.Falling; i++) TickIceDeVoux(body);
        Assert.Equal(DeVouxState.OnSpikes, body.State);
        Assert.Empty(DeVouxEffects(body));
        Assert.Equal(0, draws);
    }

    [Fact]
    public void DeVouxEachReboundEmitsAnotherPairAndPreservesTheBodyPosition()
    {
        var body = PlaceIwanDeVoux(0x80);
        for (int i = 0; i < 30 && body.State == DeVouxState.Falling; i++) TickIceDeVoux(body);
        Assert.Equal((FixedSingle) 175.125, body.Origin.Y);
        Assert.Equal(2, DeVouxEffects(body).Length);
        TickIceDeVoux(body);
        foreach (int count in new[] { 4, 6 })
        {
            for (int t = 0; t < 80 && DeVouxEffects(body).Length < count; t++)
                TickIceDeVoux(body);
            Assert.Equal(DeVouxState.Bouncing, body.State);
            // The floor corrects only the integer word. The first bounce adds $20.
            Assert.Equal((FixedSingle) 175.25, body.Origin.Y);
            Assert.Equal(count, DeVouxEffects(body).Length);
        }
    }

    [Fact]
    public void DeVouxFloorProbeChangesAfterTheFirstLanding()
    {
        Floor();
        var body = SpawnIceDeVoux(0x80);
        body.Origin = (100, 171.375);
        TickIceDeVoux(body);
        Assert.Equal(DeVouxState.Falling, body.State);
        Assert.Equal((FixedSingle) 175.5, body.Origin.Y);
        Assert.Empty(DeVouxEffects(body));
        TickIceDeVoux(body);
        Assert.Equal(DeVouxState.ChoosingDirection, body.State);
        Assert.Equal((FixedSingle) 175.5, body.Origin.Y);
        Assert.Equal(2, DeVouxEffects(body).Length);
        TickIceDeVoux(body);
        body.Origin = (100, 172.375);
        TickIceDeVoux(body);
        Assert.Equal((FixedSingle) 175.5, body.Origin.Y);
        Assert.Equal((FixedSingle) (-3.5), body.Velocity.Y);
        Assert.Equal(4, DeVouxEffects(body).Length);
    }

    [Fact]
    public void DeVouxWallReflectsHorizontalSpeedAndStillAdvancesTheVerticalAxis()
    {
        Floor();
        var player = Target();
        player.Origin = (200, 175);
        var body = SpawnIceDeVoux(0x80);
        for (int i = 0; i < 30 && body.State == DeVouxState.Falling; i++) TickIceDeVoux(body);
        TickIceDeVoux(body, 2);
        Assert.Equal(new Vector(0.5, -3.5), body.Velocity);
        var beforeWall = DeVouxEffects(body);
        Assert.Equal(4, beforeWall.Length); // First landing and the launch from the floor.
        engine.World.ForegroundLayout.AddMap((128, 144), CollisionData.SOLID);
        body.Origin = (114.75, 150);
        TickIceDeVoux(body);
        Assert.Equal(new Vector(114.25, 146.625), body.Origin);
        Assert.Equal(new Vector(-0.5, -3.375), body.Velocity);
        Assert.Equal(beforeWall, DeVouxEffects(body));
    }

    [Fact]
    public void DeVouxImpactWrapsOnlyTheLowYByteAndUsesSignedLaunchWords()
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((96, 256), CollisionData.SOLID);
        var body = SpawnIceDeVoux(0x80);
        body.Origin = (100, 236);
        engine.RNG.UpdateSeed(0x7777);
        TickIceDeVoux(body);
        Assert.Equal(new Vector(100, 239.125), body.Origin);
        CompleteSpawns();
        var pieces = DeVouxEffects(body);
        Assert.Equal(2, pieces.Length);
        Assert.All(pieces, p => Assert.Equal(new Vector(100, 5), p.Origin));
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-17), FixedSingle.FromSubpixels(-928)), pieces[0].Velocity);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-1), FixedSingle.FromSubpixels(-640)), pieces[1].Velocity);
        Assert.Equal(35215, engine.RNG.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void DeVouxImpactUsesCallerVelocityEvenWhenSmallSlotsRunOut(int available)
    {
        Floor();
        EnableX3ProjectileSlots(1);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40 - available; i++) Assert.True(pool.TryAllocate(5000 + i, out _));
        var body = SpawnIceDeVoux(0x80);
        CompleteSpawns();
        Assert.Empty(DeVouxEffects(body));
        engine.RNG.UpdateSeed(0x0D37);
        for (int i = 0; i < 30 && body.State == DeVouxState.Falling; i++) TickIceDeVoux(body);
        Assert.Equal(DeVouxState.ChoosingDirection, body.State);
        Assert.Equal(37242, engine.RNG.Value);
        CompleteSpawns();
        var pieces = DeVouxEffects(body);
        Assert.Equal(available, pieces.Length);
        Assert.Equal(0, pool.FreeCount);
        Assert.Equal(37242, engine.RNG.Value);
        var starts = pieces.Select(p => p.Origin).ToArray();
        for (int i = 0; i < available; i++)
        {
            Assert.Equal(body.PixelOrigin + (0, 22), pieces[i].PixelOrigin);
            Assert.Equal(7, pieces[i].CurrentAnimation.CurrentFrame);
            Assert.False(pieces[i].Visible);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(i == 0 ? 208 : 224),
                FixedSingle.FromSubpixels(i == 0 ? -48 : 881)), pieces[i].Velocity);
        }
        for (int tick = 1; tick <= 2; tick++)
        {
            StepDeVouxEffects(pieces);
            for (int i = 0; i < available; i++)
            {
                var p = pieces[i];
                Assert.Equal(starts[i] + (FixedSingle.FromSubpixels((i == 0 ? 208 : 224) * tick),
                    FixedSingle.FromSubpixels((i == 0 ? -48 : 881) * tick + 16 * tick * (tick + 1))), p.Origin);
                Assert.Equal(((tick + available - i) & 1) != 0, p.Visible);
            }
        }
        foreach (var p in pieces) p.Origin = engine.WorldCameraLeftTop + (-65, 80);
        StepDeVouxEffects(pieces);
        Assert.All(pieces, p => Assert.True(p.MarkedToRemove));
        Assert.Equal(available, pool.FreeCount);
    }
}
