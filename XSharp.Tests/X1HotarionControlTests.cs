using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X1HotarionControlTests
{
    [Fact]
    public void WindowBytesMatchIsolatedExecutionOfTheOriginalRasterizer()
    {
        using var fixture = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Hotarion/windows.json")));
        var hidden = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        foreach (var row in fixture.RootElement.GetProperty("cases").EnumerateArray())
        {
            var control = new X1HotarionControl(); control.Prepare((100, 100));
            var state = row.GetProperty("state");
            void Field(string name, int key, bool word = false)
            {
                int v = state.GetProperty(key.ToString()).GetInt32();
                typeof(X1HotarionControl).GetField(name, hidden)!.SetValue(control, word ? (object)unchecked((short)v) : (byte)v);
            }
            Field("vertex", 0x34, true); Field("top", 0x36, true); Field("clippedRows", 0x38);
            Field("above", 0x39); Field("contourHeight", 0x3B); Field("curveRadius", 0x3E); Field("shutter", 0x1F);
            typeof(X1HotarionControl).GetProperty(nameof(X1HotarionControl.Closing))!.SetValue(control, row.GetProperty("closing").GetBoolean());
            typeof(X1HotarionControl).GetProperty(nameof(X1HotarionControl.Right))!.SetValue(control, row.GetProperty("rightFacing").GetBoolean());
            typeof(X1HotarionControl).GetMethod("Rasterize", hidden)!.Invoke(control, null);
            foreach (var pair in new[] { ("left", control.Left), ("right", control.RightEdge) })
            {
                var expected = Convert.FromBase64String(row.GetProperty(pair.Item1).GetString()!);
                int mismatch = Enumerable.Range(0, expected.Length).FirstOrDefault(i => expected[i] != pair.Item2[i], -1);
                Assert.True(mismatch < 0, $"{pair.Item1} at{mismatch}; right={row.GetProperty("rightFacing")},top={row.GetProperty("top")},closing={row.GetProperty("closing")}; expected{(mismatch >= 0 ? expected[mismatch] : 0)},actual{(mismatch >= 0 ? pair.Item2[mismatch] : 0)}");
            }
            Assert.Equal(row.GetProperty("radius").GetByte(), typeof(X1HotarionControl).GetField("curveRadius", hidden)!.GetValue(control));
            Assert.Equal(row.GetProperty("clipped").GetByte(), typeof(X1HotarionControl).GetField("clippedRows", hidden)!.GetValue(control));
        }
    }
    [Theory]
    [InlineData(200, 6)]
    [InlineData(0, -6)]
    public void InitialFacingIsChosenOnceAndFlightEmitsCosmeticTrailsEveryThirdMotionUpdate(int playerX, int dx)
    {
        var c = new X1HotarionControl(); c.Prepare((100, 100));
        Assert.True(c.Advance(playerX, 0, 0, 0, false).LampSound);
        Assert.Equal(new Vector(100, 100), c.Origin);
        for (int i = 1; i <= 60; i++)
        {
            var step = c.Advance(100 - playerX, c.Origin.X.Floor() - 100, 0, 0, false);
            Assert.Equal(new Vector(100 + i * dx, 100), c.Origin);
            Assert.Equal(i % 3 == 0, step.Trail);
            Assert.Equal(dx > 0, c.Right);
            Assert.InRange(c.Animation.Frame, 0, 2);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(25)]
    public void WaitingOutsideTheEntryGateQueuesTheSourceLampCommandOnEveryAttempt(int cx)
    {
        var c = new X1HotarionControl(); c.Prepare((0, 100));
        int count = c.Advance(100, cx, 0, 0, false).LampSound ? 1 : 0;
        count += c.Advance(100, cx, 0, 0, false).LampSound ? 1 : 0;
        // At cx0, x-32 is still outside on both attempts. At cx25 likewise.
        Assert.Equal(2, count);
        Assert.Equal(0, c.LightPhase);
    }

    [Theory]
    [InlineData(-100)] [InlineData(-24)] [InlineData(0)] [InlineData(80)] [InlineData(224)] [InlineData(300)]
    public void WindowScanPreservesByteGeometryAndTerminatesForClippedRows(int bodyY)
    {
        var c = new X1HotarionControl(); c.Prepare((100, bodyY));
        for (int i = 0; i < 25; i++) c.Advance(200, c.Origin.X.Floor() - 100, 0, 0, false);
        Assert.True(c.LightingActive);
        Assert.Equal(234, c.Left.Length); Assert.Equal(234, c.RightEdge.Length);
        Assert.Equal(49, c.ContourHeight);
    }

    [Fact]
    public void NativeLightStartsInTwoStepsAndCollapseShrinksThenClosesWithoutStoppingFlight()
    {
        var c = new X1HotarionControl(); c.Prepare((100, 100));
        c.Advance(200, 0, 0, 0, false); Assert.Equal(2, c.LightPhase); Assert.False(c.LightingActive);
        c.Advance(200, 0, 0, 0, false); Assert.Equal(4, c.LightPhase); Assert.True(c.LightingActive);
        c.Advance(200, 0, 0, 0, false); c.BeginCollapse();
        int updates = 0; int previousX = c.Origin.X.Floor();
        while (c.Alive && updates < 30)
        {
            c.Advance(200, c.Origin.X.Floor() - 100, 0, 0, false); updates++;
            Assert.Equal(previousX + 6, c.Origin.X.Floor()); previousX += 6;
        }
        Assert.False(c.Alive); Assert.Equal(18, updates); Assert.Equal(240, c.ClosingInset);
    }

    [Fact]
    public void BothDirectionsAndWindowScratchResumeExactlyFromSerializedControllerState()
    {
        foreach (int playerX in new[] { 0, 200 })
        {
            var c = new X1HotarionControl(); c.Prepare((100, 4));
            for (int i = 0; i < 11; i++) c.Advance(playerX, c.Origin.X.Floor() - 100, i / 3, i % 3 == 0 ? 1 : 0, false);
            using var stream = new MemoryStream(); using var serializer = new BinarySerializer(stream);
            serializer.WriteObject(c); stream.Position = 0;
            var restored = (X1HotarionControl)serializer.ReadObject();
            for (int i = 0; i < 35; i++)
            {
                var a = c.Advance(playerX, c.Origin.X.Floor() - 100, 3, 0, false);
                var b = restored.Advance(playerX, restored.Origin.X.Floor() - 100, 3, 0, false);
                Assert.Equal(a, b); Assert.Equal(c.Origin, restored.Origin); Assert.Equal(c.Velocity, restored.Velocity);
                Assert.Equal(c.Left, restored.Left); Assert.Equal(c.RightEdge, restored.RightEdge);
                Assert.Equal(c.Animation.ScriptAddress, restored.Animation.ScriptAddress);
            }
        }
    }

    [Fact]
    public void SmallThirtyTrailAcceleratesBeforeMotionAndHasNoContactOrBodyFrames()
    {
        var c = new X1HotarionTrailControl(); c.Initialize((100, 100));
        c.Advance(0, 0); Assert.False(c.Visible);
        Assert.Equal(new Vector(100, 99.0625), c.Origin);
        Assert.Equal(new Vector(0, -0.9375), c.Velocity);
        c.Advance(0, 0); Assert.True(c.Visible);
        for (int i = 2; i < 29; i++) { c.Advance(0, 0); Assert.InRange(c.Animation.Frame, 3, 7); }
        Assert.True(c.Alive); c.Advance(0, 0); Assert.False(c.Alive); Assert.False(c.Visible);
    }
}
