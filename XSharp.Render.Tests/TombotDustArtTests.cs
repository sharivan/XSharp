using System.Drawing;
using XSharp.Gameplay.X1;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class TombotDustArtTests
{
    [Fact]
    public void AllSixExtractedSmokeImagesMatchTheRetainedCommonShapesAndColors()
    {
        using var native=new Bitmap(Path.Combine(AppContext.BaseDirectory,"Fixtures","TombotDust.png"));
        using var common=new Bitmap(Path.Combine(AppContext.BaseDirectory,"Fixtures","CommonEffects.png"));
        (int X,int Y,int W,int H)[] reference=[(0,228,8,8),(12,227,10,11),(29,226,13,13),
            (49,226,14,14),(70,226,14,14),(90,226,14,14)];
        Assert.Equal(6,X1TombotDustArtData.Frames.Length);
        for(int i=0;i<reference.Length;i++)
        {
            var frame=X1TombotDustArtData.Frames[i];var expected=reference[i];
            var actual=Ink(native,frame.Left,frame.Top,frame.Width,frame.Height);
            Assert.NotEmpty(actual);Assert.Equal(Ink(common,expected.X,expected.Y,expected.W,expected.H),actual);
            Assert.Equal(i==0?4:8,frame.OriginX);Assert.Equal(i==0?4:8,frame.OriginY);
        }
    }
    private static string[] Ink(Bitmap bitmap,int left,int top,int width,int height)
    {
        var points=new List<(int X,int Y,int Color)>();
        for(int y=0;y<height;y++)for(int x=0;x<width;x++)
        {
            var color=bitmap.GetPixel(left+x,top+y);
            if(color.A!=0)points.Add((x,y,color.ToArgb()));
        }
        int minimumX=points.Min(p=>p.X),minimumY=points.Min(p=>p.Y);
        return points.Select(p=>$"{p.X-minimumX},{p.Y-minimumY},{p.Color}").ToArray();
    }
}
