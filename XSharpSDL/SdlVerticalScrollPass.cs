using XSharp.Graphics;
using static SDL2.SDL;
using Color=XSharp.Graphics.Color;
namespace XSharp.Rendering;

/// <summary>GPU scanline composition for SDL2 drivers without a custom-shader
/// hook. All row indices and triangle storage are prepared with the device.
/// The source render target stays on the GPU; only geometry changes per frame.</summary>
internal sealed class SdlVerticalScrollPass
{
    private readonly SdlRenderDevice device;
    private readonly int width,height;
    private readonly int[] sourceRows;
    private readonly SDL_Vertex[] vertices;

    internal SdlVerticalScrollPass(SdlRenderDevice device,int width,int height)
    {
        ArgumentNullException.ThrowIfNull(device);
        if(width<=0||height<=0)throw new ArgumentOutOfRangeException(nameof(width));
        this.device=device;this.width=width;this.height=height;
        sourceRows=new int[height];vertices=new SDL_Vertex[checked(height*6)];
    }

    internal void Draw(SdlTexture source,ReadOnlySpan<short> offsets,float viewHeight)
    {
        VerticalScanlineScroll.MapSourceRows(offsets,sourceRows,source.Height,viewHeight);
        for(int y=0;y<height;y++)
        {
            float top=sourceRows[y]/(float)source.Height,bottom=(sourceRows[y]+1)/(float)source.Height;
            int at=y*6;
            vertices[at]=SdlRenderDevice.Vertex(0,y,0,top,Color.White);
            vertices[at+1]=SdlRenderDevice.Vertex(width,y,1,top,Color.White);
            vertices[at+2]=SdlRenderDevice.Vertex(width,y+1,1,bottom,Color.White);
            vertices[at+3]=vertices[at];vertices[at+4]=vertices[at+2];
            vertices[at+5]=SdlRenderDevice.Vertex(0,y+1,0,bottom,Color.White);
        }
        device.Draw(source,vertices);
    }
}
