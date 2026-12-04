using XSharp.Graphics;
using Xunit;
namespace XSharp.Tests;

public sealed class VerticalScanlineScrollTests
{
    [Fact]
    public void SourceRowsUsePixelCentersClampEdgesAndPreserveUncoveredViewportRows()
    {
        int[] result=new int[8];
        VerticalScanlineScroll.MapSourceRows([1,-1,2,-2],result,8,4);
        Assert.Equal(new[]{2,3,0,1,7,7,2,3},result);
        VerticalScanlineScroll.MapSourceRows([],result,5,4);
        Assert.Equal(new[]{0,0,1,2,2,3,4,4},result);
        result=new int[6];VerticalScanlineScroll.MapSourceRows([2,-2],result,6,6);
        Assert.Equal(new[]{0,1,4,1,4,5},result);
    }
    [Theory]
    [InlineData(224)] [InlineData(448)] [InlineData(672)]
    public void TargetScalingPreservesEverySignedOffset(int height)
    {
        short[] rows=Enumerable.Range(0,224).Select(i=>(short)(i<112?9:-9)).ToArray();
        int[] packed=new int[height];VerticalScanlineScroll.EncodeRows(rows,packed,224);
        for(int i=0;i<height;i++)Assert.Equal(i<height/2?9:-9,Decode(packed[i]));
    }
    [Fact]
    public void TallerViewportsCenterTheFieldAndLeaveTheExtraAreaUnmodified()
    {
        short[] rows=Enumerable.Repeat((short)-5,224).ToArray();int[] packed=new int[280];
        VerticalScanlineScroll.EncodeRows(rows,packed,280);
        for(int i=0;i<280;i++)Assert.Equal(i is >=28 and <252?-5:0,Decode(packed[i]));
    }
    [Fact]
    public void TheEncodingKeepsTheEntireSignedWordRange()
    {
        short[] rows=[short.MinValue,-1,0,1,short.MaxValue];int[] packed=new int[5];
        VerticalScanlineScroll.EncodeRows(rows,packed,5);
        Assert.Equal(rows.Select(i=>(int)i),packed.Select(Decode));
    }
    private static int Decode(int pixel)=>((pixel>>16)&255)+((pixel>>8)&255)*256-32768;
}
