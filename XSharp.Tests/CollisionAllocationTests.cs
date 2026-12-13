using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class CollisionAllocationTests
{
    [Fact]
    public void RepeatedOverlapAndPointQueriesDoNotBoxFlags()
    {
        var box = new Box(0, 0, 16, 16);
        var other = new Box(8, 8, 16, 16);
        var point = new Vector(8, 8);
        Assert.True(box.IsOverlaping(other) && box.Contains(point));
        long start = GC.GetAllocatedBytesForCurrentThread();
        int hits = 0;
        for (int i = 0; i < 1024; i++)
            if (box.IsOverlaping(other) && box.Contains(point))
                hits++;
        long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
        Assert.Equal(1024, hits);
        Assert.Equal(0L, allocated);
    }
}
