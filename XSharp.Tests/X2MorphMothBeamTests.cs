using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.IO;
using XSharp.Engine.Parity;
using XSharp.Graphics.Snes;
using Xunit;
using Phase = XSharp.Bosses.X2.MorphMothControl.Phase;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void SetMothState(MorphMothControl control, string property, object value) =>
        typeof(MorphMothControl).GetProperty(property)!.SetValue(control, value);

    private MorphMoth PrepareMothBeam(bool right)
    {
        var boss = SpawnMothInRoom();
        Set("customLevel", new JsonLevelLoader(PalettePackage("X2", 1)));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)1);
        engine.Camera.SetOrigin(0x1480, 0x780, false);
        boss.Visible = true;
        boss.Origin = (0x1480, 0x730);
        var c = boss.Control;
        SetMothState(c, nameof(c.Adult), true);
        SetMothState(c, nameof(c.Right), right);
        SetMothState(c, nameof(c.State), Phase.Aim);
        SetMothState(c, nameof(c.Health), (byte)32);
        SetMothState(c, nameof(c.X), 0x1480 << 8);
        SetMothState(c, nameof(c.Y), 0x730 << 8);
        return boss;
    }

    private static void BeamStep(MorphMoth boss, int dx, int dy, byte damage = 0, bool weakness = false)
    {
        var onSignal = typeof(MorphMoth).GetMethod("Handle", BindingFlags.NonPublic | BindingFlags.Instance)!
            .CreateDelegate<Action<MorphMothControl.Signal>>(boss);
        boss.Control.Advance(new()
        {
            Frame = 1, ScriptEnded = true, BeamBlocked = true,
            Damage = damage, Weakness = weakness,
            AimAngle = (ushort)(X2Cx4Geometry.Heading(dx, dy) & 511)
        }, onSignal);
    }

    [Theory]
    [InlineData(-80, 80, false, 193, 107, 76)]
    [InlineData(80, 80, true, 63, 135, 166)]
    [InlineData(80, 80, false, 128, 108, 108)]
    [InlineData(-80, 80, true, 128, 134, 134)]
    [InlineData(-100, 10, false, 224, 105, 33)]
    [InlineData(100, 10, true, 32, 136, 211)]
    [InlineData(-64, -5, false, 224, 105, 33)]
    [InlineData(64, -5, true, 128, 134, 134)]
    public void X2MorphMothBeamUsesTheDownwardNativeWindow(int dx, int dy, bool right, int angle, int first, int later)
    {
        using var graphics = PrepareRoomGraphics(false);
        var boss = PrepareMothBeam(right);
        Assert.False(engine.ConfigureX2WorldColor());
        BeamStep(boss, dx, dy);
        Assert.Equal(angle, boss.Control.Angle);
        Assert.True(engine.ConfigureX2WorldColor());
        var frame = Get<SnesWindowColorFrame>("snesColor");
        int black = unchecked((int)0xFF000000);
        foreach (var layer in new[] { SnesColorLayer.Bg1, SnesColorLayer.Bg2, SnesColorLayer.ObjectHigh,
            SnesColorLayer.ObjectLow, SnesColorLayer.Backdrop })
        {
            int[] pixels = Enumerable.Repeat(black, 256 * 224).ToArray();
            frame.Apply(pixels, 256, 224, layer);
            bool applies = layer is not (SnesColorLayer.ObjectLow or SnesColorLayer.Backdrop);
            // $29:8E9C + $29:8F19, checked by test_x2_moth_beam.py.
            foreach ((int y, int left) in new[] { (0, -16), (54, -16), (55, first), (86, later), (223, -16) })
                for (int x = 0; x < 256; x++)
                    Assert.Equal(applies && x >= left && x < left + 16 ? black | 255 : black, pixels[y * 256 + x]);
        }
    }

    [Fact]
    public void X2MorphMothBeamCyclesOneColorPerVisitAndResetsAfterTheFirstLatch()
    {
        using var graphics = PrepareRoomGraphics(false);
        var boss = PrepareMothBeam(false);
        for (int visit = 0; visit <= 16; visit++)
        {
            BeamStep(boss, visit == 0 ? -80 : 80, 80);
            Assert.Equal(16 - visit, boss.Control.Timer);
            Assert.Equal(visit < 16, engine.ConfigureX2WorldColor());
            if (visit == 16) break;
            var frame = Get<SnesWindowColorFrame>("snesColor");
            int bits = visit == 0 ? 1 : (visit - 1) % 7 + 1;
            Assert.Equal(193, boss.Control.Angle);
            Assert.Equal((0x20, 0x10, 0x17), ((int)frame.SelectObject, (int)frame.MathSelect, (int)frame.MathEnable));
            Assert.Equal((bits & 4) == 0 ? 0 : 31, frame.Red);
            Assert.Equal((bits & 2) == 0 ? 0 : 31, frame.Green);
            Assert.Equal((bits & 1) == 0 ? 0 : 31, frame.Blue);
        }
        SetMothState(boss.Control, nameof(boss.Control.State), Phase.Aim);
        BeamStep(boss, -80, 80);
        Assert.True(engine.ConfigureX2WorldColor());
        var next = Get<SnesWindowColorFrame>("snesColor");
        Assert.Equal((0, 31, 31), ((int)next.Red, (int)next.Green, (int)next.Blue));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2MorphMothBeamClearsOnDamageAndOnlyResumesInTheBeamState(bool weakness)
    {
        using var graphics = PrepareRoomGraphics(false);
        var boss = PrepareMothBeam(false);
        BeamStep(boss, -80, 80);
        Assert.True(engine.ConfigureX2WorldColor());
        BeamStep(boss, -80, 80, 1, weakness);
        Assert.False(engine.ConfigureX2WorldColor());
        BeamStep(boss, -80, 80);
        Assert.Equal(!weakness, engine.ConfigureX2WorldColor());
        boss.Kill();
        Assert.False(engine.ConfigureX2WorldColor());
    }
}
