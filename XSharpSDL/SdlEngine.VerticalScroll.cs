using XSharp.Graphics;
using XSharp.Rendering;
namespace XSharp.Engine;

public abstract partial class SdlEngine
{
    private SdlVerticalScrollPass verticalScrollPass;
    protected override bool SupportsScanlineVerticalScroll=>true;
    protected override void PrepareScanlineVerticalScroll(int targetHeight)
        =>verticalScrollPass=new SdlVerticalScrollPass(Device,(int)StageSize.X,targetHeight);
    protected override void DrawTextureWithVerticalScroll(ITexture texture,ReadOnlySpan<short> offsets,float viewHeight)
        =>verticalScrollPass.Draw((SdlTexture)texture,offsets,viewHeight);
}
