using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities;
using XSharp.Gameplay.X1;
using XSharp.Objects.X1;

using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void ArmorLandingDustKeepsBothRetainedFractionsAfterSpawn()
    {
        var armor = PrepareIntroArmorTarget();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        ram[0x1968 + 4] = ram[0x1988 + 4] = 176;
        ram[0x1968 + 7] = 9;
        ram[0x1988 + 7] = 139;
        pool.RestoreVacantRecords(ram);
        Assert.True(pool.TryAllocate(5000, out _));
        Assert.True(pool.TryAllocate(5001, out _));
        RideArmorDust.EmitPair(armor);
        var puffs = engine.Entities.OfType<RideArmorDust>().OrderBy(d => d.NativeSlot).ToArray();
        Assert.Equal(2, puffs.Length);
        for (int i = 0; i < puffs.Length; i++)
        {
            var puff = puffs[i];
            engine.spawnedEntities.Remove(puff);
            FinishSpawn(puff);
            Assert.Equal(i + 2, puff.NativeSlot);
            Assert.Equal(176, puff.Origin.X.RawValue >> 8 & 255);
            Assert.Equal(i == 0 ? 9 : 139, puff.Origin.Y.RawValue >> 8 & 255);
            Assert.Equal(3, puff.Image);
            Assert.Equal(0, puff.CurrentAnimation.CurrentFrame);
        }
    }
}

public sealed class X1TrafficPresentationTests
{
    [Fact]
    public void SmokeMatchesTheSharedExpansionScriptIncludingTheRepeatedFinalImage()
    {
        var animation = new NativeSpriteAnimation();
        animation.Set(X1TombotData.DustAnimationTable, 0, X1TombotData.Read);
        for (int age = 0; age < 32; age++)
        {
            animation.Advance(0xAF0000, X1TombotData.Read);
            var actual = new X1SmokeFrame(age);
            Assert.Equal((int)animation.Frame, actual.Image);
            Assert.Equal((int)animation.Remaining, actual.Remaining);
            Assert.Equal((int)animation.ScriptAddress, actual.Cursor);
            Assert.Equal((int)animation.Flags, actual.Flags);
            Assert.Equal(animation.Frame == 31 ? 5 : animation.Frame - 3, actual.Cell);
            Assert.InRange(actual.Cell, 0, X1TombotDustArtData.Frames.Length - 1);
            if (age <= 24)
                Assert.Equal(age == 24, actual.DustFinished);
        }
    }

    [Theory]
    [InlineData(11, 0xC3D1, 29, 33, 21)]
    [InlineData(12, 0xC3E5, 34, 34, 3)]
    public void ArrivalUsesTheSharedArmorScriptsAndExistingCells(int selector, int start, int first, int last, int updates)
    {
        var data = ArmorSoldier.Data.Art.OriginalAnimation;
        var animation = new NativeSpriteAnimation();
        animation.Set(data.Table, selector, data.Read);
        Assert.Equal(start, (int)animation.ScriptAddress);
        Assert.Equal(first, (int)animation.Frame);
        for (int tick = 1; tick < updates; tick++)
        {
            Assert.Equal(0, animation.Flags & 128);
            animation.Advance(data.Table & 0xFF0000, data.Read);
            Assert.InRange((int)animation.Frame, first, last);
            Assert.True(RideArmor.Data.Art.Frames[animation.Frame].Width > 0);
        }
        Assert.Equal(128, animation.Flags & 128);
        Assert.Equal(last, (int)animation.Frame);
    }
}
