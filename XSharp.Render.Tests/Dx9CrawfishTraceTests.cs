#nullable enable
using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Tests;
using Xunit;
using Xunit.Abstractions;
using static XSharp.Render.Tests.StageRenderProbe;

namespace XSharp.Render.Tests;

public sealed class Dx9CrawfishTraceTests(ITestOutputHelper output)
{
    private const string Destination = "XSHARP_TEST_CRAWFISH_TRACE";

    private sealed class TraceTheoryAttribute : TheoryAttribute
    {
        public TraceTheoryAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")) ||
                string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(Destination)))
                Skip = "Provide the graphics host and a trace directory to measure the submarine scene.";
        }
    }

    [TraceTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void ProfileTheWholeSubmarineExplosion(bool readback)
    {
        string folder = Path.GetFullPath(Environment.GetEnvironmentVariable(Destination)!);
        Directory.CreateDirectory(folder);
        string mode = readback ? "readback" : "shader";
        string path = Path.Combine(folder, $"crawfish-{mode}-{Guid.NewGuid():N}.csv");
        CheckStage("dx9", "X3", "06", PlayerProfile.X2, (engine, probe) =>
        {
            var dx = Assert.IsType<DxProbe>(probe);
            Assert.Equal(1024, engine.StageSize.X.Floor());
            Assert.Equal(896, engine.StageSize.Y.Floor());
            Assert.False(engine.ActiveVerticalSync);
            dx.ForceReadback = readback;
            var frames = CrawfishExplosionTrace.Measure(engine, BaseEngine.RunSingleFrame,
                () => new(dx.Presents, dx.PresentTicks, dx.FlashDraws, dx.PassReads));

            using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
            using (var writer = new StreamWriter(stream))
                CrawfishExplosionTrace.Write(writer, frames);
            output.WriteLine(path);
            output.WriteLine(mode + " baseline " + CrawfishExplosionTrace.Summary(frames[..CrawfishExplosionTrace.Baseline]));
            output.WriteLine(mode + " sequence " + CrawfishExplosionTrace.Summary(frames[CrawfishExplosionTrace.Baseline..]));
            var flash = frames.Where(f => f.Level.HasValue).ToArray();
            output.WriteLine(mode + " flash " + CrawfishExplosionTrace.Summary(flash));
            CrawfishExplosionTrace.CheckPasses(frames, readback);
        }, fullScene: true);
    }
}
