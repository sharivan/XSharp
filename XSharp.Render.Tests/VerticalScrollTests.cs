using System.Runtime.InteropServices;
using XSharp.Gameplay.X2;
using XSharp.Graphics;
using XSharp.Rendering;
using Xunit;
using Color=XSharp.Graphics.Color;
namespace XSharp.Render.Tests;

public partial class RenderTests
{
    [Theory]
    [InlineData("direct3d11",224,224)] [InlineData("direct3d11",325,224)] [InlineData("direct3d11",672,224)]
    [InlineData("direct3d11",224,280)] [InlineData("direct3d11",325,280)] [InlineData("direct3d11",672,280)]
    [InlineData("opengl",224,224)] [InlineData("opengl",325,224)] [InlineData("opengl",672,224)]
    [InlineData("opengl",224,280)] [InlineData("opengl",325,280)] [InlineData("opengl",672,280)]
    public void NativeVerticalScrollMatchesEveryPixelAtIntegerAndFractionalScales(string driver,int height,int viewHeight)
    {
        WithDevice(driver,device=>
        {
            const int width=32;
            using var source=device.CreateTexture(width,height,target:true);
            using var target=device.CreateTexture(width,height,target:true);
            var data=source.LockRectangle(discard:true);int[] row=new int[width];
            try
            {
                for(int y=0;y<height;y++)
                {
                    for(int x=0;x<width;x++)row[x]=ScanlineColor(x,y);
                    Marshal.Copy(row,0,IntPtr.Add(data.DataPointer,y*data.Pitch),width);
                }
            }
            finally{source.UnlockRectangle();}
            var pass=new SdlVerticalScrollPass(device,width,height);
            var warp=new X2CrystalHunterWarpControl();warp.Begin(784);
            short[] offsets=new short[224];int age=0;
            foreach(int step in new[]{0,16,32,64,179})
            {
                while(age<step){warp.Step(784);age++;}
                warp.CopyOffsets(offsets);
                device.SetTarget(target);device.Clear(Color.Black);pass.Draw(source,offsets,viewHeight);
                int[] actual=device.ReadPixels(width,height);
                for(int y=0;y<height;y++)
                {
                    double logical=(y+0.5)*viewHeight/height;
                    int native=(int)System.Math.Floor(logical+(224-viewHeight)*0.5);
                    int offset=native is >=0 and <224?offsets[native]:0;
                    int expectedRow=System.Math.Clamp((int)System.Math.Floor((logical+offset)*height/viewHeight),0,height-1);
                    for(int x=0;x<width;x++)Assert.Equal(ScanlineColor(x,expectedRow),actual[y*width+x]);
                }
            }
            // Composition must leave the native input target intact.
            device.SetTarget(source);var unchanged=device.ReadPixels(width,height);
            for(int y=0;y<height;y++)for(int x=0;x<width;x++)Assert.Equal(ScanlineColor(x,y),unchanged[y*width+x]);
            device.SetTarget(null);
        });
    }
    private static int ScanlineColor(int x,int y)=>unchecked((int)0xFF000000)|((y&255)<<16)|((y>>8)<<8)|x;
}
