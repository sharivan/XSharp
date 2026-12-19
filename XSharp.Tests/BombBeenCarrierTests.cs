using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.BombBeen;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 246, -25, -5)] // $8E:A798, wing omitted but face remains
    [InlineData(2, 250, -8, -9)]
    [InlineData(1, 264, -16, -10)]
    [InlineData(2, 245, -7, null)]
    public void BombBeenRightEdgeTestsNativePartsBeforeTheComposedCrop(int image, int x, int hiddenY, int? visibleY)
    {
        using var sheet = new MemorySheet();
        BombBeen.AddCarrierFrames(sheet);
        var pose = sheet.GetFrameSequence("Flying")[image];
        var pieces = pose.X1Pieces;
        Assert.NotNull(pieces);
        Assert.True(pieces.NeedsSplit(x, 256, false));
        bool Covers(int screenX, int originX, int y) => pieces.Parts.Any(part =>
            X1SpritePieces.Submitted(originX + part.X, 48 + part.Y, 256, 224) &&
            part.Frame.SourceBox.Mins.X <= screenX - originX && screenX - originX < part.Frame.SourceBox.Maxs.X &&
            part.Frame.SourceBox.Mins.Y <= y && y < part.Frame.SourceBox.Maxs.Y);
        Assert.False(Covers(255, x, hiddenY));
        Assert.True(Covers(254, x - 1, hiddenY));
        if (visibleY.HasValue)
            Assert.True(Covers(255, x, visibleY.Value));
    }

    [Fact]
    public void BombBeenOpenBayIncludesTheFullOuterWing()
    {
        using var sheet = new MemorySheet();
        BombBeen.AddCarrierFrames(sheet);
        var sequence = sheet.GetFrameSequence("DroppingBombs");
        Assert.Equal(21, sequence.Count);
        Assert.Equal(18, sequence.LoopFromFrame);
        Assert.Equal(21, sequence[20].SourceBox.Maxs.X.Floor());
        Assert.Equal(sequence[11].SourceBox.Maxs.X, sequence[20].SourceBox.Maxs.X);
        Assert.Same(sheet.GetFrameSequence("Flying")[2], sequence[8]);
        Assert.Same(sequence[11], sheet.GetFrameSequence("PostDroppingBombs")[8]);
    }

    private BombBeen PrepareBombCarrier(int x = 4528, int playerX = 4300)
    {
        PrepareEventSpawning();
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((x - 64, 112), false);
        Target().Origin = (playerX, 196);
        PrepareFacingSprite<BombBeen>("BombBeen", "Flying", 3);
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        foreach (var (name, count) in new[] { ("DroppingBombs", 21), ("PostDroppingBombs", 9) })
        {
            var sequence = sheet.AddFrameSquence(name);
            for (int i = 0; i < count; ++i)
                sequence.AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        }
        foreach (var name in new[] { "BombDropped", "BombPlanted", "BombIdle", "BombAboutToExplode" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var type = typeof(BombBeenBomb);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var bee = engine.Entities.Create<BombBeen>().Target;
        bee.SpawnOnCameraColumn = true;
        bee.Spawn();
        FinishSpawn(bee);
        bee.Origin = (x + 133.0 / 256, 96);
        bee.Direction = Direction.LEFT;
        return bee;
    }

    private static void TickCarrier(BombBeen bee, int ticks = 1)
    {
        for (int i = 0; i < ticks; i++)
        {
            bee.PreThink();
            bee.DoFrame();
            bee.PostThink();
            Assert.False(bee.MarkedToRemove);
        }
    }

    [Fact]
    public void BombBeenKeepsFlightSpeedWhileTheBombBayIsOpen()
    {
        var bee = PrepareBombCarrier();
        var flight = new Vector(-1.25, 0);
        var start = bee.Origin;
        TickCarrier(bee, 91);
        Assert.Equal(start + 90 * flight, bee.Origin);
        Assert.Equal(BombBeenState.DROPPING_BOMBS, bee.State);
        TickCarrier(bee);
        Assert.Equal(flight, bee.Velocity);
        Assert.Equal(start + 90 * flight, bee.Origin);
        Assert.Equal(4, bee.OriginalPhase);
        Assert.Equal(7, bee.OriginalRemaining);
        Assert.Equal(0x81, bee.OriginalHistory);
    }

    [Fact]
    public void BombBeenHidesBeforeItReleasesItsPlacement()
    {
        var bee = PrepareBombCarrier();
        TickCarrier(bee, 91);
        int x = bee.Origin.X.Floor();
        engine.Camera.SetOrigin((x + 32 + 128, 112), false);
        TickCarrier(bee);
        Assert.True(bee.Visible);
        engine.Camera.SetOrigin((x + 33 + 128, 112), false);
        TickCarrier(bee);
        Assert.False(bee.Visible);
    }

    [Fact]
    public void BombBeenCyclesWingImagesAndLocksAimForAllThreeChildren()
    {
        var bee = PrepareBombCarrier();
        TickCarrier(bee);
        Assert.Equal(0, bee.CurrentAnimation.CurrentFrame);
        TickCarrier(bee, 90);
        var stop = bee.Origin;
        Assert.Equal(0, bee.OriginalImage);
        TickCarrier(bee, 8);
        Assert.Equal(3, bee.OriginalImage);
        Assert.Equal(9, bee.CurrentAnimation.CurrentFrame);
        TickCarrier(bee, 8);
        Assert.Equal(6, bee.OriginalImage);
        Assert.Equal(18, bee.CurrentAnimation.CurrentFrame);
        TickCarrier(bee, 8);
        Assert.Equal(6, bee.OriginalPhase);
        Assert.Equal(8, bee.OriginalImage);
        Assert.True(bee.OriginalAimLeft);
        Assert.Empty(engine.Entities.OfType<BombBeenBomb>());
        engine.Player.Origin = stop + new Vector(32, 64);
        foreach (var (delay, vx) in new[] { (1, -0.5), (24, -1.5), (48, -3) })
        {
            TickCarrier(bee, delay);
            var child = Assert.Single(engine.Entities.OfType<BombBeenBomb>(), b => b.Spawning);
            FinishSpawn(child);
            Assert.Equal(new Vector(vx, 0), child.Velocity);
            Assert.Equal(stop, bee.Origin);
        }
        Assert.Equal(8, bee.OriginalPhase);
        TickCarrier(bee, 8);
        Assert.Equal(4, bee.OriginalImage);
        TickCarrier(bee, 8);
        Assert.Equal(1, bee.OriginalImage);
        Assert.Equal(2, bee.OriginalPhase);
        Assert.Equal(stop, bee.Origin);
        TickCarrier(bee);
        Assert.Equal(stop + new Vector(-1.25, 0), bee.Origin);
        engine.Camera.SetOrigin((bee.Origin.X - 64, 112), false);
        engine.RNG.UpdateSeed(1);
        TickCarrier(bee, 89);
        Assert.Equal(2, bee.OriginalPhase);
        Assert.Equal(1, bee.OriginalHistory);
    }

    [Fact]
    public void BombBeenClosesTheBayIfNoChildSlotIsAvailable()
    {
        var bee = PrepareBombCarrier();
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        for (int index = 0; index < 8; index++)
            Assert.True(pool.TryAllocate(5000 + index, out _));
        TickCarrier(bee, 116);
        Assert.Empty(engine.Entities.OfType<BombBeenBomb>());
        Assert.Equal(8, bee.OriginalPhase);
        Assert.Equal(8, bee.OriginalRemaining);
    }

    [Theory]
    [InlineData(0x0F81, 0x0F00, 10)]
    [InlineData(0x0F82, 0x0F00, 2)]
    [InlineData(0x12DF, 0x1300, 2)]
    [InlineData(0x12E0, 0x1300, 10)]
    public void BombBeenTurnsUpOutsideTheFlightCorridor(int x, int target, int phase)
    {
        var bee = PrepareBombCarrier(x, target);
        TickCarrier(bee, 2);
        Assert.Equal(phase, bee.OriginalPhase);
        if (phase == 10)
        {
            var turn = bee.Origin;
            TickCarrier(bee);
            Assert.Equal(turn + new Vector(0, -1), bee.Origin);
        }
    }
}
