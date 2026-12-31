using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Tests;

// Exercise the engine's real layer dispatch and CPU color math without a
// display device. The test supplies only readback pixels and consumes uploads.
internal sealed class SnesPassCapture : IDisposable
{
    private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
    private static readonly FieldInfo Stage = typeof(BaseEngine).GetField("stageTexture", Private)!;
    private readonly BaseEngine game;
    private readonly object? original;

    public IRenderTarget StageTarget => ((ITexture)Stage.GetValue(game)!).RenderTarget;
    public Action<ITexture, int[]>? Read { get; set; }
    public Action<ITexture>? Upload { get; set; }

    public SnesPassCapture(BaseEngine game, int width, int height, bool logicalTarget = false)
    {
        this.game = game;
        original = Stage.GetValue(game);
        var mock = Mock.Get(game).Protected();
        static ITexture Surface(int w, int h)
        {
            var target = Mock.Of<IRenderTarget>();
            return Mock.Of<ITexture>(t => t.Width == w && t.Height == h && t.RenderTarget == target);
        }

        Stage.SetValue(game, Surface(width, height));
        mock.SetupGet<bool>("SupportsSnesColorComposition").Returns(true);
        mock.Setup<ITexture>("CreateStageTexture").Returns(() => Surface(width, height));
        if (logicalTarget)
            mock.Setup<ITexture>("CreateBlendTarget", 256, 224).Returns(() => Surface(256, 224));
        mock.Setup("ReadSnesColorPixels", ItExpr.IsAny<ITexture>(), ItExpr.IsAny<int[]>())
            .Callback<ITexture, int[]>((texture, pixels) =>
            {
                Array.Clear(pixels);
                Read?.Invoke(texture, pixels);
            });
        mock.Setup("DrawSnesComposedTexture", ItExpr.IsAny<ITexture>())
            .Callback<ITexture>(texture => Upload?.Invoke(texture));
        Call("PrepareSnesColorComposition");
    }

    public object? Call(string method, params object[] args) =>
        typeof(BaseEngine).GetMethod(method, Private)!.Invoke(game, args);

    public void Dispose()
    {
        try { Call("DisposeSnesColorComposition"); }
        finally { Stage.SetValue(game, original); }
    }
}
