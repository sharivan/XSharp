using XSharp.Graphics;
using Xunit;
namespace XSharp.Tests;

public sealed class VerticalScanlineScrollTests
{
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
