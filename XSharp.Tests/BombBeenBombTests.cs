using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.BombBeen;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareBombBeenChildren(bool withBlast)
    {
        PrepareEventSpawning();
        PrepareEnemyExplosion();
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        PrepareFacingSprite<BombBeen>("BombBeen", "Flying", 3);
        var sheet = Get<List<SpriteSheet>>("spriteSheets")[Get<Dictionary<string, int>>("spriteSheetsByName")["BombBeen"]];
        foreach (var (name, count) in new[] { ("BombDropped", 1), ("BombPlanted", 32), ("BombIdle", 1), ("BombAboutToExplode", 34) })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8), count);
        if (withBlast)
        {
            var source = new MemorySheet();
            var blast = XSharp.Enemies.X1.SkyClawBlast.Data;
            Assert.Equal(BombBeen.BlastSheet, blast.Key);
            XSharp.Enemies.Common.EnemyDefinition.AddSequences(source, blast);
            BombBeen.AddBlastFrames(sheet, source);
            for (int i = 0; i < 10; i++)
                Assert.Same(source.GetFrameSequence("Original")[i], sheet.GetFrameSequence("BombBlast")[i]);
        }
        var type = typeof(BombBeenBomb);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        for (int x = 112; x <= 192; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 160), CollisionData.SOLID);

        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
    }

    private BombBeenBomb PrepareHighwayBomb(int speed, byte subY, bool withBlast = false)
    {
        PrepareBombBeenChildren(withBlast);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        var ram = new byte[8192];
        ram[0x1428 + 4] = 0xA8;
        ram[0x1428 + 7] = subY;
        ram[0x1428 + 26] = ram[0x1428 + 28] = 0xB8;
        ram[0x1428 + 27] = ram[0x1428 + 29] = 0xF4;
        pool.RestoreVacantRecords(ram);
        var bee = engine.Entities.Create<BombBeen>().Target;
        bee.Origin = (120.25, 96.5);
        typeof(BombBeen).GetMethod("DropBomb", BindingFlags.NonPublic | BindingFlags.Instance)!
            .Invoke(bee, [FixedSingle.FromSubpixels(speed)]);
        return Assert.Single(engine.Entities.OfType<BombBeenBomb>());
    }

    private static void TickBomb(BombBeenBomb bomb)
    {
        bomb.PreThink();
        bomb.DoFrame();
        bomb.PostThink();
    }

    [Fact]
    public void BombBeenBombExposesThePreviousChildVelocityOnlyUntilInitialization()
    {
        var bomb = PrepareHighwayBomb(128, 0x18);
        Assert.Equal(0, bomb.OriginalPhase);
        Assert.Equal(new Vector(-11.28125, 11.28125), bomb.Velocity);
        FinishSpawn(bomb);
        TickBomb(bomb);
        Assert.Equal(2, bomb.OriginalPhase);
        Assert.Equal(9, bomb.OriginalImage);
        Assert.Equal(new Vector(0.5, 0), bomb.Velocity);
    }

    [Theory]
    [InlineData(128, 0x18, 130, 0x98)]
    [InlineData(384, 0xD8, 149, 0x58)]
    public void BombBeenBombRetainsLastFlightVelocityWithoutMovingWhenPlanted(int speed, byte startY, int x, byte endY)
    {
        var bomb = PrepareHighwayBomb(speed, startY);
        FinishSpawn(bomb);
        for (int i = 0; i < 20; ++i)
            TickBomb(bomb);
        var expected = new Vector(FixedSingle.FromPixelsAndSubPixels(x, 0x28), FixedSingle.FromPixelsAndSubPixels(153, endY));
        Assert.Equal(expected, bomb.Origin);
        Assert.Equal(BombBeenBombState.PLANTED, bomb.State);
        var velocity = new Vector(FixedSingle.FromSubpixels(speed), 4.75);
        Assert.Equal(velocity, bomb.Velocity);
        for (int i = 0; i < 121; ++i)
        {
            TickBomb(bomb);
            Assert.Equal(expected, bomb.Origin);
            Assert.Equal(velocity, bomb.Velocity);
        }
        Assert.Equal(BombBeenBombState.EXPLODING, bomb.State);
        Assert.False(bomb.MarkedToRemove);
        TickBomb(bomb);
        Assert.True(bomb.MarkedToRemove);
        var retained = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool.VacantRecord(0);
        Assert.Equal(speed, BitConverter.ToInt16(retained[26..]));
        Assert.Equal(-1216, BitConverter.ToInt16(retained[28..]));
    }

    [Fact]
    public void BombBeenBombCullsWithoutReleasingTheSlotOnTheLeftCameraFringe()
    {
        var bomb = PrepareHighwayBomb(128, 0x18, withBlast: true);
        FinishSpawn(bomb);
        for (int i = 0; i < 20; ++i)
            TickBomb(bomb);
        engine.Camera.SetOrigin((290, 112), false);
        TickBomb(bomb);
        Assert.True(bomb.Visible);
        engine.Camera.SetOrigin((291, 112), false);
        for (int age = 2; age <= 85; age++)
        {
            TickBomb(bomb);
            Assert.False(bomb.Visible);
            Assert.False(bomb.MarkedToRemove);
        }
        engine.Camera.SetOrigin((290, 112), false);
        TickBomb(bomb);
        Assert.True(bomb.Visible);
        Assert.Equal(2, bomb.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void BombBeenBombLosingItsSupportPreservesTheUnspentFuseThroughoutTheBlast()
    {
        // The ground sample runs before DEC +$38. In Penguin begin the
        // probe under two planted bombs leaves the slope on the next tick.
        var bomb = PrepareHighwayBomb(128, 0x18, withBlast: true);
        FinishSpawn(bomb);
        for (int i = 0; i < 20; ++i)
            TickBomb(bomb);
        Assert.Equal(BombBeenBombState.PLANTED, bomb.State);
        bomb.Origin = (80, bomb.Origin.Y);
        for (int tick = 0; tick < 42; ++tick)
        {
            TickBomb(bomb);
            Assert.Equal(BombBeenBombState.EXPLODING, bomb.State);
            Assert.Equal(0, bomb.OriginalFuseStage);
            Assert.Equal(40, bomb.OriginalFuseRemaining);
            Assert.False(bomb.MarkedToRemove);
        }
        TickBomb(bomb);
        Assert.True(bomb.MarkedToRemove);
    }

    [Fact]
    public void BombBeenBombRunsTheFourBlinkStagesAndAllTenSharedBlastFrames()
    {
        var bomb = PrepareHighwayBomb(128, 0x18, withBlast: true);
        FinishSpawn(bomb);
        for (int i = 0; i < 20; ++i)
            TickBomb(bomb);
        // Clip 2, child +$17 & $7F, one sample per dispatch (829 is a hold).
        string[] stages = ["AAAAAAAABBBBBBBBAAAAAAAABBBBBBBBAAAAAAAA", "AAABBBBAAAABBBBAAAAB", "ABBAABBAAB", "BABABABABA"];
        for (int stage = 0; stage < stages.Length; stage++)
        {
            for (int age = 0; age < stages[stage].Length; ++age)
            {
                int image = stages[stage][age] - 'A';
                Assert.Equal(BombBeenBombState.PLANTED, bomb.State);
                Assert.Equal(4, bomb.OriginalPhase);
                Assert.Equal(stage, bomb.OriginalFuseStage);
                Assert.Equal(stages[stage].Length - age, bomb.OriginalFuseRemaining);
                Assert.Equal(10 + image, bomb.OriginalImage);
                Assert.Equal(8 * image, bomb.CurrentAnimation.CurrentFrame);
                TickBomb(bomb);
            }
        }
        foreach (char image in "001122223333334444445555556666777788889999")
        {
            Assert.True(bomb.Visible);
            Assert.Equal(8, bomb.OriginalPhase);
            Assert.Equal(4, bomb.OriginalFuseStage);
            Assert.Equal(0, bomb.OriginalFuseRemaining);
            Assert.Equal(image - '0', bomb.OriginalImage);
            Assert.Equal("BombBlast", bomb.CurrentAnimationName);
            Assert.Equal(BombBeen.BlastSheet, bomb.PaletteName);
            Assert.Equal(image - '0', bomb.CurrentAnimation.CurrentFrame);
            TickBomb(bomb);
        }
        Assert.True(bomb.MarkedToRemove);
    }
}
