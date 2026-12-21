using XSharp.Engine;
using XSharp.Engine.Collision;
using Xunit;

namespace XSharp.Tests;

public sealed class SnesSlopeSurfaceTests
{
    private sealed class X3SourceFactAttribute : FactAttribute
    {
        public X3SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 image.";
        }
    }

    [X3SourceFact]
    public void X3RoofUsesCenterProbeBeforeSideSupportAndOneBasedHalfSlopes()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        void Check(int address, params byte[] expected)
        {
            for (int i = 0; i < expected.Length; i++)
                Assert.Equal((int)expected[i], rom.Number(address + i, 1));
        }

        // Grounded reach, water override, airborne suppression and center flag.
        Check(0x04C17D, 0xA0, 4, 0, 0xAD, 0x2E, 0x1F, 0xF0, 3, 0xA0, 6, 0,
            0xB5, 0x2F, 0xF0, 3, 0xA0, 0, 0, 0x98, 0x09, 0x80, 0x85, 8);
        Check(0x04C1AB, 0x20, 0xF7, 0xC4, 0xD0, 0x32, 0xA5, 8, 0x29, 0x7F, 0x85, 8);
        Check(0x04BE95, 0xA5, 0, 0x29, 15, 0x1A, 0x85, 0x0C, 0xA5, 2, 0x29, 15, 0x1A, 0x85, 0x0E);

        // Both halves reject side samples, then shift the one-based column.
        foreach (int material in new[] { 1, 2 })
        {
            int handler = 0x040000 | rom.Number(0x04C553 + 2 * material, 2);
            Check(handler, 0xA5, 8, 0x30, 3, 0x4C, 0x16, 0xC7, 0xA5, 0x0C, 0x4A);
            if (material == 2)
                Check(handler + 10, 0x18, 0x69, 8);
            Check(handler + (material == 1 ? 10 : 13), 0x85, 0, 0xA9, 16, 0x38, 0xE5, 0, 0xC5, 0x0E, 0x90);
            for (int x = 0; x < 16; x++)
            {
                Assert.True(SnesSlopeSurface.TryGetHeight((CollisionData)material, x, out int height));
                Assert.Equal((material == 1 ? 16 : 8) - ((x + 1) >> 1), height);
            }
        }
    }

    [Theory]
    [InlineData(1,16,15,14,12,8)] [InlineData(2,8,7,6,4,0)]
    [InlineData(3,8,9,10,12,16)] [InlineData(4,0,1,2,4,8)]
    [InlineData(5,16,16,15,14,12)] [InlineData(6,12,12,11,10,8)]
    [InlineData(7,8,8,7,6,4)] [InlineData(8,4,4,3,2,0)]
    [InlineData(9,12,12,13,14,16)] [InlineData(10,8,8,9,10,12)]
    [InlineData(11,4,4,5,6,8)] [InlineData(12,0,0,1,2,4)]
    public void SurfaceSamplesKeepTheNativeOneBasedRoundingAndInclusiveRightPixel(int material,int first,int second,int third,int fourth,int last)
    {
        int[] x=[0,2,3,7,15],expected=[first,second,third,fourth,last];
        for(int i=0;i<x.Length;i++)
        {
            Assert.True(SnesSlopeSurface.TryGetHeight((CollisionData)material,x[i],out int height));
            Assert.Equal(expected[i],height);
        }
    }

    [Fact]
    public void MaterialAttributesDoNotChangeGeometryAndOrdinaryBlocksHaveNoSlopeHeight()
    {
        foreach(int x in new[]{0,3,15})
        {
            Assert.True(SnesSlopeSurface.TryGetHeight(CollisionData.SLOPE_16_12,x,out int expected));
            foreach(var material in new[]{CollisionData.SLIPPERY_SLOPE_16_12,CollisionData.LEFT_CONVEYOR_SLOPE_16_12})
            {
                Assert.True(SnesSlopeSurface.TryGetHeight(material,x,out int height));
                Assert.Equal(expected,height);
            }
        }
        Assert.False(SnesSlopeSurface.TryGetHeight(CollisionData.SOLID,0,out _));
        Assert.False(SnesSlopeSurface.TryGetHeight(CollisionData.UP_SLOPE_BASE,0,out _));
        Assert.Throws<ArgumentOutOfRangeException>(()=>SnesSlopeSurface.TryGetHeight(CollisionData.SLOPE_16_12,-1,out _));
        Assert.Throws<ArgumentOutOfRangeException>(()=>SnesSlopeSurface.TryGetHeight(CollisionData.SLOPE_16_12,16,out _));
    }

    [Fact]
    public void CenterFootSlopeContactIsTheDefaultForCommonAndGameProfiles()
    {
        Assert.True(PlayerPhysicsProfile.MegaManXStrict.UseOriginalSlopeContact);
        foreach(var profile in new[]{PlayerPhysicsProfile.Common,PlayerPhysicsProfile.Legacy,PlayerPhysicsProfile.MegaManX,PlayerPhysicsProfile.MegaManX2,PlayerPhysicsProfile.MegaManX3})
            Assert.True(profile.UseOriginalSlopeContact);
    }
}
