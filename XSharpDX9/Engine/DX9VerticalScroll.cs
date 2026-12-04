using SharpDX.Direct3D9;
using System.IO;
using System.Runtime.InteropServices;
using XSharp.Graphics;
namespace XSharp.Engine;

public partial class DX9Engine
{
    private PixelShader verticalScrollShader;
    private ShaderBytecode verticalScrollBytecode;
    private EffectHandle inverseViewHeightHandle;
    private EffectHandle sampleCenterOffsetHandle;
    private DX9Texture verticalScrollRows;
    private int[] verticalScrollPixels;
    protected override bool SupportsScanlineVerticalScroll=>true;
    private void InitializeVerticalScrollShader()
    {
        using var reader=new StreamReader(typeof(DX9Engine).Assembly.GetManifestResourceStream("XSharpDX9.VerticalScrollShader.hlsl")!);
        verticalScrollBytecode=ShaderBytecode.Compile(reader.ReadToEnd(),"main","ps_2_0",ShaderFlags.None);
        verticalScrollShader=new PixelShader(Device,verticalScrollBytecode);
        inverseViewHeightHandle=verticalScrollShader.Function.ConstantTable.GetConstantByName(null,"inverseViewHeight");
        sampleCenterOffsetHandle=verticalScrollShader.Function.ConstantTable.GetConstantByName(null,"sampleCenterOffset");
    }
    protected override void PrepareScanlineVerticalScroll(int targetHeight)
    {
        verticalScrollRows=new DX9Texture(Device,1,targetHeight,1,Usage.None,XSharp.Graphics.Format.A8R8G8B8,Pool.Managed);
        verticalScrollPixels=new int[targetHeight];
    }
    private void DisposeVerticalScrollResources()
    {
        DisposeResource(verticalScrollRows);verticalScrollRows=null;verticalScrollPixels=null;
        DisposeResource(verticalScrollShader);DisposeResource(verticalScrollBytecode);
    }
    protected override void DrawTextureWithVerticalScroll(ITexture texture,ReadOnlySpan<short> offsets,float viewHeight)
    {
        VerticalScanlineScroll.EncodeRows(offsets,verticalScrollPixels,viewHeight);
        var locked=verticalScrollRows.LockRectangle();
        try
        {
            for(int y=0;y<verticalScrollPixels.Length;y++)Marshal.WriteInt32(locked.DataPointer,y*locked.Pitch,verticalScrollPixels[y]);
        }
        finally{verticalScrollRows.UnlockRectangle();}
        verticalScrollShader.Function.ConstantTable.SetValue(Device,inverseViewHeightHandle,1f/viewHeight);
        // D3D9 raster centers are integral. Align this pass to texel centers,
        // including fractional logical-pixel scales shared with SDL's drivers.
        verticalScrollShader.Function.ConstantTable.SetValue(Device,sampleCenterOffsetHandle,
            new SharpDX.Vector4(0.5f/texture.Width,0.5f/texture.Height,0,0));
        Device.SetTexture(1,verticalScrollRows);
        Device.SetSamplerState(1,SamplerState.MinFilter,TextureFilter.Point);
        Device.SetSamplerState(1,SamplerState.MagFilter,TextureFilter.Point);
        Device.SetSamplerState(1,SamplerState.MipFilter,TextureFilter.None);
        Device.SetSamplerState(1,SamplerState.AddressU,TextureAddress.Clamp);
        Device.SetSamplerState(1,SamplerState.AddressV,TextureAddress.Clamp);
        DrawTextureCore((0,0,StageSize.X,StageSize.Y),texture,null,false,verticalScrollShader);
    }
}
