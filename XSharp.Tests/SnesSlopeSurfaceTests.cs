using XSharp.Engine;
using XSharp.Engine.Collision;
using Xunit;

namespace XSharp.Tests;

public sealed class SnesSlopeSurfaceTests
{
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
