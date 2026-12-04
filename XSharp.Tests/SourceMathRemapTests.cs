using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    private MathRemap Remap(float min, float max, float first = 0, float second = 100)
    {
        var remap = engine.Entities.Create<MathRemap>(new { MinInput = min, MaxInput = max, MinOutput = first, MaxOutput = second }).Target;
        remap.TargetName = "remap"; remap.Spawn(); remap.NotifySpawn(); remap.PostSpawn(); return remap;
    }

    [Theory]
    [InlineData(7f, 7f, 0f, 1f, .5f, 50f)]
    [InlineData(100f, 0f, 0f, 100f, 25f, 25f)]
    public void RemapNormalizesAuthoredEqualOrReversedInputRangesAfterSpawn(float min, float max, float expectedMin, float expectedMax, float input, float output)
    {
        var remap = Remap(min, max);
        Assert.Equal(expectedMin, remap.MinInput); Assert.Equal(expectedMax, remap.MaxInput);
        Assert.Equal(output, remap.InValue(input));
        remap.Spawn(); remap.NotifySpawn(); remap.PostSpawn();
        Assert.Equal(expectedMin, remap.MinInput); Assert.Equal(expectedMax, remap.MaxInput);
    }

    [Fact]
    public void RemapUsesTheSourceMultiplyBeforeDivideExpressionOrder()
    {
        var remap = Remap(0, 3);
        Assert.Equal(0x42055555, BitConverter.SingleToInt32Bits(remap.InValue(1)));
    }

    public static IEnumerable<object[]> RemapFlagCases()
    {
        float[] inputs = [-100, 0, 25, 100, 200];
        float[] ascending = [-20, 20, 30, 60, 100], descending = [100, 60, 50, 20, -20];
        foreach (bool reverse in new[] { false, true })
        foreach (bool ignore in new[] { false, true })
        foreach (bool clamp in new[] { false, true })
        for (int i = 0; i < inputs.Length; i++)
        {
            bool skipped = ignore && (i == 0 || i == 4);
            float expected = (reverse ? descending : ascending)[i];
            if (clamp) expected = reverse ? 20 : i == 0 ? 20 : i == 4 ? 60 : expected;
            yield return [reverse, ignore, clamp, inputs[i], skipped, expected];
        }
    }

    [Theory]
    [MemberData(nameof(RemapFlagCases))]
    public void RemapFlagsMatchSourceExtrapolationSuppressionAndClamp(bool reverse, bool ignore, bool clamp, float input, bool skipped, float expected)
    {
        var remap = Remap(0, 100, reverse ? 60 : 20, reverse ? 20 : 60);
        remap.IgnoreOutOfRange = ignore; remap.ClampOutputToRange = clamp;
        int count = 0; float emitted = float.NaN;
        remap.OutValue += (_, value) => { count++; emitted = value; };
        float returned = remap.InValue(input);
        Assert.Equal(skipped ? 0 : 1, count);
        Assert.Equal(skipped ? remap.MinOutput : expected, returned);
        if (!skipped) Assert.Equal(expected, emitted);
    }

    [Fact]
    public void RemapEnabledGateAndRepeatedOutputsPreserveTheIncomingActivator()
    {
        var remap = Remap(0, 100, 20, 60);
        var sink = OutputEntity<MathCounter>("sink"); var activator = OutputEntity<LogicalTimer>("activator");
        var cause = OutputEntity<EntityValueProbe>("cause");
        var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "remap", "OutValue", "sink", "SetValue"),
            new(Guid.NewGuid(), "remap", "OutValue", "cause", "Receive", "!activator")]); io.Bind();
        var context = new EntityIOContext(remap, activator, activator);
        io.FireTextInput(context, "remap", "InValue", "25"); io.Drain();
        Assert.Equal(30, sink.Value); Assert.Same(activator, cause.Received);
        Assert.Same(remap, cause.ReceivedContext.Caller);
        io.FireTextInput(context, "remap", "InValue", "25"); Assert.Equal(2, io.PendingCount); io.Drain();
        remap.Disable(); io.FireTextInput(context, "remap", "InValue", "100");
        Assert.Equal(0, io.PendingCount); Assert.Equal(30, sink.Value);
        remap.Enable(); io.FireTextInput(context, "remap", "InValue", "100"); io.Drain(); Assert.Equal(60, sink.Value);
        Assert.Equal(default, io.CurrentContext);
    }

    [Theory]
    [InlineData(float.NaN)] [InlineData(float.PositiveInfinity)] [InlineData(float.NegativeInfinity)]
    public void RemapInvalidInputsWarnOnceAndDoNotPoisonValidOutputs(float input)
    {
        var remap = Remap(0, 100, 20, 60); int count = 0;
        remap.OutValue += (_, _) => count++;
        for (int i = 0; i < 4; i++) Assert.Equal(20, remap.InValue(input));
        DrainLogs(); Assert.Equal(0, count);
        Assert.Single(engine.Console.Lines, l => l.Kind == XSharp.CommandConsole.ConsoleLineKind.Warning && l.Text.Contains("math_remap"));
        Assert.Equal(30, remap.InValue(25)); Assert.Equal(1, count);
    }

    [Fact]
    public void RemapRejectsOverflowAndInvalidBoundsWithoutEmittingNonfinitePayloads()
    {
        var remap = Remap(0, 100); int count = 0;
        remap.OutValue += (_, _) => count++;
        remap.MinInput = float.NaN; Assert.Equal(0, remap.InValue(25));
        remap.MinInput = 0; remap.MaxOutput = float.PositiveInfinity; Assert.Equal(0, remap.InValue(25));
        remap.MinOutput = -3e38f; remap.MaxOutput = 3e38f; Assert.Equal(-3e38f, remap.InValue(25));
        Assert.Equal(0, count); DrainLogs();
        Assert.Single(engine.Console.Lines, l => l.Kind == XSharp.CommandConsole.ConsoleLineKind.Warning && l.Text.Contains("math_remap"));
    }

    [Fact]
    public void RemapRuntimeEqualBoundsNormalizeLocallyWithoutMutatingTheConfiguration()
    {
        var remap = Remap(0, 100); remap.MinInput = remap.MaxInput = 7;
        Assert.Equal(50, remap.Interpolate(.5f));
        Assert.Equal(7, remap.MinInput); Assert.Equal(7, remap.MaxInput);
    }

    [Fact]
    public void RemapWarningSuppressionSurvivesBinaryEntityRestore()
    {
        var remap = Remap(0, 100); remap.InValue(float.NaN); DrainLogs();
        int id = remap.Index; using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes)) engine.Entities.Serialize(writer);
        using (var copy = new MemoryStream(bytes.ToArray()))
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        remap = Assert.IsType<MathRemap>(engine.Entities[id]); remap.InValue(float.NaN); DrainLogs();
        Assert.Single(engine.Console.Lines, l => l.Kind == XSharp.CommandConsole.ConsoleLineKind.Warning && l.Text.Contains("math_remap"));
    }
}
