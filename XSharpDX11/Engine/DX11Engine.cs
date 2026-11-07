namespace XSharp.Engine;

/// <summary>Renders through SDL's native Direct3D 11 driver.</summary>
public sealed class DX11Engine : SdlEngine
{
    protected override string RendererDriver => "direct3d11";
}
