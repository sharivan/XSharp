using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LiftMotorCopiesPixelsAndRetainsItsOwnSlotThroughRetirement(bool descending)
    {
        var lift = PrepareLiftImport(true);
        PrepareFacingSprite<VerticalLiftMotor>(nameof(VerticalLiftMotor), "Original", 5);
        engine.RestoreX3Terrain(LiftRam());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.True(pool.TryAllocate(777, out _));
        pool.Release(777, (100.5, 128.25));
        lift.Origin = (100.125, 128.9375);
        VerticalLiftMotor.Start(lift, descending);
        var motor = Assert.Single(engine.Entities.OfType<VerticalLiftMotor>());
        FinishSpawn(motor);
        Assert.False(motor.Visible);
        for (int i = 0; i < 19; i++)
        {
            Assert.Equal(new Vector(100.5, 128.25 + i), motor.Origin);
            Assert.Equal(descending ? 7 + i / 3 % 2 : 4 + i / 3 % 3, motor.Image);
            Assert.Equal(3 - i % 3, motor.Remaining);
            Assert.Equal(motor.Image - 4, motor.CurrentAnimation.CurrentFrame);
            lift.Origin += (0, 1);
            motor.PreThink();
            motor.DoFrame();
            Assert.True(motor.Visible);
        }
        lift.Kill();
        motor.PreThink();
        motor.DoFrame();
        Assert.False(motor.MarkedToRemove || motor.Visible);
        Assert.Equal(39, pool.FreeCount);
        motor.PreThink();
        motor.DoFrame();
        Assert.True(motor.MarkedToRemove);
        Assert.Equal(40, pool.FreeCount);
    }

    [Fact]
    public void LiftMotorFullPoolDoesNotStopLiftOrAllocateAnOrphan()
    {
        var lift = PrepareLiftImport(true);
        engine.RestoreX3Terrain(LiftRam());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(1000 + i, out _));
        VerticalLiftMotor.Start(lift, true);
        Assert.Empty(engine.Entities.OfType<VerticalLiftMotor>());
        lift.PreThink();
        lift.DoFrame();
        Assert.Equal(new Vector(1224, 2737.875), lift.Origin);
        Assert.True(lift.InTransit);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LiftMotorResumesCatfishImagesAndOwnerFromRecordedSlots(bool bounded)
    {
        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X3_OPENING") is not { Length: > 0 } folder) return;
        var scene = File.ReadAllBytes(Path.Combine(folder, "scene-memory.bin"));
        var lift = PrepareLiftImport(bounded);
        PrepareFacingSprite<VerticalLiftMotor>(nameof(VerticalLiftMotor), "Original", 5);
        for (int i = 540; i <= 604; i++)
        {
            var ram = scene.AsSpan(i * 8192, 8192);
            engine.RestoreX3Terrain(ram);
            engine.RestoreX3SmallEffects(ram);
            var motors = engine.Entities.OfType<VerticalLiftMotor>();
            if (i is 540 or 604)
            {
                Assert.Empty(motors);
                continue;
            }

            var motor = Assert.Single(motors);
            Assert.Equal(bounded ? 0x1858 : 0, motor.CameraEventSlotAddress);
            Assert.Equal(ram[0x186F] & 127, motor.Image);
            Assert.Equal(ram[0x186B], motor.Remaining);
            Assert.Equal(ram[0x1866] != 0, motor.Visible);
            if (i < 603) Assert.Equal(lift.PixelOrigin, motor.Origin);
            if (i == 603)
            {
                motor.PreThink();
                motor.DoFrame();
                Assert.True(motor.MarkedToRemove);
            }
        }
    }
}
