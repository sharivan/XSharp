using XSharp.Engine;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class PresentationAvailabilityTests
{
    private sealed class UnavailableFrame : SdlEngine
    {
        protected override string RendererDriver => "direct3d11";
        internal int Updates;
        protected override bool BeginScene() => false;
        protected override bool OnFrame() { Updates++; return true; }
    }
    [Fact]
    public void AnUnavailableRenderTargetDoesNotAdvanceAnUnshownSimulationFrame()
    {
        var engine = new UnavailableFrame();
        engine.Render(null);
        Assert.Equal(0,engine.Updates);
    }
}
