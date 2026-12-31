using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3WallEffectOrderTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void WallEffectsStayBehindTheChargedDrillAndInFrontOfThePlayer(bool slots)
    {
        using var stage = new PackagedStage(slots);
        stage.LoadX3(5, 0, levelTest: true);
        var game = stage.Game;
        var charged = new X3TornadoFangWeapon { Charged = true };
        var dust = game.CreateX3SmallEffect<X3WallSlideDust>((1640, 1132));
        var flash = game.CreateX3SmallEffect<X3WallKickFlash>((1640, 1132));
        Assert.NotNull(dust);
        Assert.NotNull(flash);
        Assert.Equal((byte)0, charged.ReleasedQueue);
        foreach (Sprite effect in new Sprite[] { dust, flash })
        {
            Assert.Equal((byte)2, effect.ReleasedQueue);
            Assert.Equal(0, effect.GetSpawnPriority([charged]));
            Assert.Equal(-1, charged.GetSpawnPriority([effect]));
            Assert.Equal(-1, effect.GetSpawnPriority([game.Player]));
        }
        if (!slots) return;
        var pool = SnesObjectPoolController.GetOrCreate(game, 0x1818, 32, 40).Pool;
        Assert.True(pool.TryGetOwnedSlot(dust.Index, out var dustSlot));
        Assert.True(pool.TryGetOwnedSlot(flash.Index, out var flashSlot));
        Assert.Equal(dustSlot.Address, dust.CameraEventSlotAddress);
        Assert.Equal(flashSlot.Address, flash.CameraEventSlotAddress);
    }

    [Fact]
    public void ReusingTheLowerWallEffectSlotBeatsAnOlderFlashInTheSameQueue()
    {
        using var stage = new PackagedStage(true);
        stage.LoadX3(5, 0, levelTest: true);
        // Tornado Fang 871. The CPU appends these three addresses in
        // ascending slot order, while the renderer paints back to front.
        var first = new X3WallSlideDust { CameraEventSlotAddress = 0x1858 };
        var second = new X3WallSlideDust { CameraEventSlotAddress = 0x1878 };
        var flash = new X3WallKickFlash { CameraEventSlotAddress = 0x1898 };
        Assert.Equal(-1, first.GetSpawnPriority([flash, second]));
        Assert.Equal(1, second.GetSpawnPriority([flash, first]));
        Assert.Equal(0, flash.GetSpawnPriority([second, first]));
        flash.CameraEventSlotAddress = 0x1838;
        Assert.Equal(-1, flash.GetSpawnPriority([second, first]));
        Assert.Equal(0, first.GetSpawnPriority([flash]));
    }
}
