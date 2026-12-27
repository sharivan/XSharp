using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(1, 79, 0, 0, 0, 0)]
    [InlineData(1, 79, 1, 2, 1, 2)]
    [InlineData(1, 315, 1, 0, 1, 0)]
    [InlineData(1, 79, 0x0101, 0x0102, 1, 2)]
    [InlineData(2, 79, 1, 2, 5, 5)]
    public void AmenhopperReadsTheLiveTideForTheBodyAndTheStationarySplash(
        ushort stage, long entryTick, int initialWord, int nextWord, byte onEntry, byte afterEntry)
    {
        Prepare(typeof(Amenhopper));
        string key = AmenhopperSplash.Data.Key;
        PrepareFacingSprite<AmenhopperSplash>(key, "Original", AmenhopperSplash.Data.Art.Frames.Length);
        Get<Dictionary<string, int>>("precachedPalettesByName")[key] = 0;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
        Floor();
        engine.Camera.LeftTop = (0, 304);
        for (int x = 96; x <= 176; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 416), CollisionData.WATER_SURFACE);

        var player = Target();
        var playerClock = typeof(Entity).GetProperty(nameof(Entity.FrameCounter))!;
        var engineClock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        playerClock.SetValue(player, entryTick - 1);
        var body = engine.Entities.Create<Amenhopper>(new { Origin = new Vector(136, 411) }).Target;
        body.WaterOffset = 5; // Room displacement when the stage has no tide controller.
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();

        // $82:ABB3 adds the live byte only to the body, retaining its fraction.
        playerClock.SetValue(player, entryTick);
        player.WaterReference = initialWord;
        AdvanceBody();
        Assert.Equal(2, body.Motion.Mode);
        Assert.Equal(4, body.Motion.Step);
        Assert.Equal(new Vector(136, 409.25 + onEntry), body.Origin);
        var splash = Assert.Single(engine.Entities.OfType<AmenhopperSplash>());
        splash.CreateResources();
        splash.NotifySpawn();
        splash.PostSpawn();
        CheckSplash(onEntry);

        // $81:F16F reads again before the body finishes its landing animation.
        playerClock.SetValue(player, entryTick + 1);
        player.WaterReference = nextWord;
        AdvanceBody();
        splash.PreThink();
        splash.DoFrame();
        splash.PostThink();
        CheckSplash(afterEntry);

        // $82:AC1E re-aligns the body as soon as water control runs.
        for (int i = 0; i < 40 && body.Motion.Mode != 4; i++)
            AdvanceBody();
        Assert.Equal(4, body.Motion.Mode);
        AdvanceBody();
        Assert.Equal(new Vector(136, 409.25 + afterEntry), body.Origin);
        Assert.Equal(5, body.WaterOffset);

        void AdvanceBody()
        {
            engineClock.SetValue(engine, engine.FrameCounter + 1);
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }

        void CheckSplash(byte offset)
        {
            Assert.True(splash.Visible);
            Assert.Equal(new Vector(136, 416), splash.Origin);
            Assert.Equal(offset, splash.Motion.Offset);
            Assert.Equal(416 + offset, splash.CurrentAnimation.DrawOrigin.Y.Floor());
        }
    }
}
