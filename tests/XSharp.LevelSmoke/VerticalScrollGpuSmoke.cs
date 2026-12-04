using System.Reflection;
using System.Runtime.InteropServices;
using SharpDX.Direct3D9;
using XSharp.Engine;
using XSharp.Gameplay.X2;
using XSharp.Graphics;

internal static class VerticalScrollGpuSmoke
{
    private delegate void DrawScroll(ITexture texture,ReadOnlySpan<short> offsets,float viewHeight);
    internal static void Verify(BaseEngine engine,Action<Action?> beforePresent,Action tick)
    {
        if(engine is DX9Engine dx9)VerifyDx9(dx9,beforePresent,tick);
        else if(engine is SdlEngine sdl)VerifySdl(sdl,beforePresent,tick);
        else throw new NotSupportedException("This smoke requires a native graphics backend.");
    }
    private static void VerifyDx9(DX9Engine engine,Action<Action?> beforePresent,Action tick)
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
                Array.Fill(pixels,RampColor(y),y*width,width);
                Marshal.Copy(pixels,y*width,IntPtr.Add(locked.DataPointer,y*locked.Pitch),width);
            }
        }
        finally{source.UnlockRectangle();}
        var draw=typeof(DX9Engine).GetMethod("DrawTextureWithVerticalScroll",BindingFlags.NonPublic|BindingFlags.Instance)!.CreateDelegate<DrawScroll>(engine);
        short[] offsets=new short[224];var warp=new X2CrystalHunterWarpControl();warp.Begin(784);
        for(int i=0;i<64;i++)warp.Step(784);
        for(int phase=0;phase<3;phase++)
        {
            if(phase!=0)warp.CopyOffsets(offsets);
            int viewHeight=phase==2?280:224;
            beforePresent(()=>
            {
                using var previous=engine.Device.GetRenderTarget(0);var viewport=engine.Device.Viewport;
                engine.Device.BeginScene();
                try
                {
                    using var surface=target.GetSurfaceLevel(0);engine.Device.SetRenderTarget(0,surface);
                    engine.Device.Clear(ClearFlags.Target,new SharpDX.ColorBGRA(0,0,0,0),1,0);
                    draw(source,offsets,viewHeight);
                }
                finally{engine.Device.EndScene();engine.Device.SetRenderTarget(0,previous);engine.Device.Viewport=viewport;}
                using(var surface=target.GetSurfaceLevel(0))engine.Device.GetRenderTargetData(surface,readback);
                var data=readback.LockRectangle(LockFlags.ReadOnly);
                try
                {
                    for(int y=0;y<height;y++)Marshal.Copy(IntPtr.Add(data.DataPointer,y*data.Pitch),pixels,y*width,width);
                }
                finally{readback.UnlockRectangle();}
                ValidateRows(pixels,width,height,offsets,viewHeight,phase);
            });
            tick();beforePresent(null);
        }
    }
    private static void VerifySdl(SdlEngine engine,Action<Action?> beforePresent,Action tick)
    {
        int width=engine.StageSize.X.Floor(),height=engine.StageSize.Y.Floor();
        using var source=engine.CreateEmptyTexture(width,height,XSharp.Graphics.Format.A8R8G8B8);
        using var target=engine.Device.CreateTexture(width,height,target:true);
        int[] pixels=new int[width*height];var data=source.LockRectangle();
        try
        {
            for(int y=0;y<height;y++)
            {
                Array.Fill(pixels,RampColor(y),y*width,width);
                Marshal.Copy(pixels,y*width,IntPtr.Add(data.DataPointer,y*data.Pitch),width);
            }
        }
        finally{source.UnlockRectangle();}
        var draw=typeof(SdlEngine).GetMethod("DrawTextureWithVerticalScroll",BindingFlags.NonPublic|BindingFlags.Instance)!.CreateDelegate<DrawScroll>(engine);
        short[] offsets=new short[224];var warp=new X2CrystalHunterWarpControl();warp.Begin(784);
        for(int i=0;i<64;i++)warp.Step(784);
        for(int phase=0;phase<3;phase++)
        {
            if(phase!=0)warp.CopyOffsets(offsets);int viewHeight=phase==2?280:224;
            beforePresent(()=>
            {
                var previous=SDL2.SDL.SDL_GetRenderTarget(engine.Device.Renderer);
                SDL2.SDL.SDL_RenderGetScale(engine.Device.Renderer,out float scaleX,out float scaleY);
                try
                {
                    engine.Device.SetTarget(target);
                    SDL2.SDL.SDL_RenderSetScale(engine.Device.Renderer,1,1);
                    engine.Device.Clear(XSharp.Graphics.Color.Transparent);
                    draw(source,offsets,viewHeight);pixels=engine.Device.ReadPixels(width,height);
                }
                finally
                {
                    SDL2.SDL.SDL_SetRenderTarget(engine.Device.Renderer,previous);
                    SDL2.SDL.SDL_RenderSetScale(engine.Device.Renderer,scaleX,scaleY);
                }
                ValidateRows(pixels,width,height,offsets,viewHeight,phase);
            });
            tick();beforePresent(null);
        }
    }
    private static void ValidateRows(int[] pixels,int width,int height,ReadOnlySpan<short> offsets,int viewHeight,int phase)
    {
        for(int y=0;y<height;y++)
        {
            double logical=(y+0.5)*viewHeight/height;
            int nativeRow=(int)System.Math.Floor(logical+(224-viewHeight)*0.5);
            int offset=nativeRow is >=0 and <224?offsets[nativeRow]:0;
            int expectedRow=System.Math.Clamp((int)System.Math.Floor((logical+offset)*height/viewHeight),0,height-1);
            if(pixels[y*width+width/2]!=RampColor(expectedRow))
                throw new InvalidOperationException($"Vertical-scroll GPU sample phase{phase} row{y}: expected{RampColor(expectedRow):X8}, got{pixels[y*width+width/2]:X8}.");
        }
    }
    private static int RampColor(int row)=>unchecked((int)0xFF000023)|((row&255)<<16)|((row>>8)<<8);
}
