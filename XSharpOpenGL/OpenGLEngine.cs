namespace XSharp.Engine;

/// <summary>Renders through SDL's native OpenGL driver.</summary>
public sealed class OpenGLEngine : SdlEngine
{
    protected override string RendererDriver => "opengl";
}
