#nullable enable
using XSharp.Engine;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Tests;
using Xunit;
using Xunit.Abstractions;
using static XSharp.Render.Tests.StageRenderProbe;

namespace XSharp.Render.Tests;

public sealed class Dx9CentipedeTraceTests(ITestOutputHelper output)
{
    private const string Destination = "XSHARP_TEST_CENTIPEDE_TRACE";

    private sealed class TraceTheoryAttribute : TheoryAttribute
    {
        public TraceTheoryAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")) ||
                string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(Destination)))
                Skip = "Provide a graphics host and a trace directory to measure the X2 spotlight.";
        }
    }

    [TraceTheory]
    [InlineData(StageVariant.Original, false)]
    [InlineData(StageVariant.Original, true)]
    [InlineData(StageVariant.X2Final, false)]
    [InlineData(StageVariant.X2Final, true)]
    public void ProfileTheSweepAndACompleteAlarmRamp(StageVariant route, bool readback)
    {
        string folder = Path.GetFullPath(Environment.GetEnvironmentVariable(Destination)!);
        Directory.CreateDirectory(folder);
        string mode = readback ? "readback" : "shader";
        string name = route == StageVariant.X2Final ? "final" : "centipede";
        string path = Path.Combine(folder, $"{name}-{mode}-{Guid.NewGuid():N}.csv");
        CheckStage("dx9", "X2", "05", PlayerProfile.X2, (engine, probe) =>
        {
            var dx = Assert.IsType<DxProbe>(probe);
            Assert.Equal(1024, engine.StageSize.X.Floor());
            Assert.Equal(896, engine.StageSize.Y.Floor());
            Assert.False(engine.ActiveVerticalSync);
            dx.ForceReadback = readback;
            var frames = CentipedeAlarmTrace.Measure(engine, route, BaseEngine.RunSingleFrame,
                () => new(dx.Presents, dx.PresentTicks, dx.AlarmDraws, dx.PassReads));
            using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
            using (var writer = new StreamWriter(stream))
                CentipedeAlarmTrace.Write(writer, frames);
            output.WriteLine(path);
            output.WriteLine(mode + " baseline " + StagePassTrace.Summary(frames[..CentipedeAlarmTrace.Baseline]));
            output.WriteLine(mode + " alarm " + StagePassTrace.Summary(frames.Where(f => f.Level is > 0).ToArray()));
            CentipedeAlarmTrace.CheckPasses(frames, readback);
        }, fullScene: true, variant: route);
    }
}
