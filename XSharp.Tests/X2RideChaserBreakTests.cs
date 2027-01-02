using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(19)]
    [InlineData(22)]
    public void X2RideChaserBreakSeparatesSubtypeDrawsFromLateLaunchDraws(int available)
    {
        var (machine, _) = StartRoadRider();
        PrepareEnemyExplosion();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 3; i < 40 - available; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        machine.Origin += (.75, .25);
        var origin = machine.PixelOrigin;
        var direction = machine.Direction;
        var expected = new RNG(0x1A76);
        engine.RNG.UpdateSeed(0x1A76);
        machine.Break();
        var parts = engine.Entities.OfType<X2EnemyDebris>().OrderBy(e => e.NativeSlotAddress).ToArray();
        Assert.Equal(available, parts.Length);
        for (int i = 0; i < parts.Length; i++)
        {
            int type = i < 3 ? 0xA4 - i : i < 19 ? 0xA0 + (expected.NextValue() & 1) : 0xF9 - (i - 19);
            Assert.Equal(type, parts[i].FragmentSubtype);
            Assert.Equal(0x1818 + 32 * (40 - available + i), parts[i].NativeSlotAddress);
            Assert.Equal(origin, parts[i].Origin);
            Assert.True(parts[i].Spawning);
        }
        expected.NextValue(); // $02:A93A item roll, even when no debris slot is free.
        Assert.Equal(expected.Value, engine.RNG.Value);
        int[] horizontal = [-512, -256, 128, 384, -640, -384, 256, 512];
        int[] upward = [768, 1024, 1408, 640, 896, 1152, 1280, 512];
        foreach (var part in parts)
        {
            part.NotifySpawn();
            part.PostSpawn();
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(horizontal[expected.NextValue() >> 1 & 7]),
                FixedSingle.FromSubpixels(-upward[expected.NextValue() >> 1 & 7])), part.Velocity);
            Assert.Equal(expected.Value, engine.RNG.Value);
            bool pilot = part.FragmentSubtype >= 0xF7;
            Assert.Equal(pilot ? direction : Direction.RIGHT, part.Direction);
            Assert.Equal((byte?) (pilot ? 6 : 7), part.OriginalObjectPalette);
            int frame = pilot ? part.FragmentSubtype - 0xF7 + 2 : part.FragmentSubtype - 0xA0 + 9;
            Assert.Equal(frame, part.CurrentAnimation.CurrentFrame);
            Assert.Equal(pilot ? 0xDCB3 + 5 * (frame - 2) : 0xB48F + 5 * (frame - 9),
                part.OriginalState.AnimationScript);
        }
    }
}
