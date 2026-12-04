using System.Reflection;
using System.Runtime.InteropServices;
using SharpDX.Direct3D9;
using XSharp.Engine;
using XSharp.Gameplay.X2;
using XSharp.Graphics;

internal static class VerticalScrollGpuSmoke
{
    private delegate void DrawScroll(ITexture texture,ReadOnlySpan<short> offsets,float viewHeight);
    internal static void Verify(DX9Engine engine,Action<Action?> beforePresent,Action tick)
    {
        int width=engine.StageSize.X.Floor(),height=engine.StageSize.Y.Floor();
        using var source=engine.CreateEmptyTexture(width,height,XSharp.Graphics.Format.A8R8G8B8);
        using var target=engine.CreateEmptyTexture(width,height,Usage.RenderTarget,XSharp.Graphics.Format.A8R8G8B8,Pool.Default);
        using var readback=Surface.CreateOffscreenPlain(engine.Device,width,height,SharpDX.Direct3D9.Format.A8R8G8B8,Pool.SystemMemory);
        int[] pixels=new int[width*height];
        var locked=source.LockRectangle();
        try
        {
            for(int y=0;y<height;y++)
            {
                Array.Fill(pixels,Color(y),y*width,width);
                Marshal.Copy(pixels,y*width,IntPtr.Add(locked.DataPointer,y*locked.Pitch),width);
            }
        }
        finally{source.UnlockRectangle();}
        var draw=typeof(DX9Engine).GetMethod("DrawTextureWithVerticalScroll",BindingFlags.NonPublic|BindingFlags.Instance)!.CreateDelegate<DrawScroll>(engine);
        short[] offsets=new short[224];var warp=new X2CrystalHunterWarpControl();warp.Begin(784);
        for(int i=0;i<64;i++)warp.Step(784);
        for(int phase=0;phase<2;phase++)
        {
            if(phase!=0)warp.CopyOffsets(offsets);
            beforePresent(()=>
            {
                using var previous=engine.Device.GetRenderTarget(0);var viewport=engine.Device.Viewport;
                engine.Device.BeginScene();
                try
                {
                    using var surface=target.GetSurfaceLevel(0);engine.Device.SetRenderTarget(0,surface);
                    engine.Device.Clear(ClearFlags.Target,new SharpDX.ColorBGRA(0,0,0,0),1,0);
                    draw(source,offsets,224);
                }
                finally{engine.Device.EndScene();engine.Device.SetRenderTarget(0,previous);engine.Device.Viewport=viewport;}
                using(var surface=target.GetSurfaceLevel(0))engine.Device.GetRenderTargetData(surface,readback);
                var data=readback.LockRectangle(LockFlags.ReadOnly);
                try
                {
                    for(int y=0;y<height;y++)Marshal.Copy(IntPtr.Add(data.DataPointer,y*data.Pitch),pixels,y*width,width);
                }
                finally{readback.UnlockRectangle();}
                for(int y=0;y<height;y++)
                {
                    int nativeRow=System.Math.Clamp((int)((y+0.5)*224/height),0,223);
                    int expectedRow=System.Math.Clamp(y+offsets[nativeRow]*height/224,0,height-1);
                    if(pixels[y*width+width/2]!=Color(expectedRow))
                        throw new InvalidOperationException($"Vertical-scroll GPU sample phase{phase} row{y}: expected{Color(expectedRow):X8}, got{pixels[y*width+width/2]:X8}.");
                }
            });
            tick();beforePresent(null);
        }
        static int Color(int row)=>unchecked((int)0xFF000023)|((row&255)<<16)|((row>>8)<<8);
    }
}
