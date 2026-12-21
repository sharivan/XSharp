using System.Linq;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using Xunit;

namespace XSharp.Tests;

public class RideArmorStationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void MovieShakeKeepsStationClosedAcrossZeroDisplacement(int axis)
    {
        var shake = new XSharp.Engine.X3MovieShake();
        var ram = new byte[8192];
        ram[0x1E89 + axis] = 4;
        ram[0x1E92 + axis] = 3;
        ram[0x1E8E + axis] = ram[0x1E90 + axis] = 1;
        shake.Restore(axis, ram);
        Assert.True(shake.CameraShakeActive);
        shake.AdvancePulse();
        Assert.Equal(XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR, shake.CameraShakeOffset);
        Assert.True(shake.CameraShakeActive);
        shake.AdvancePulse();
        Assert.NotEqual(XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR, shake.CameraShakeOffset);
        ram[0x1E89 + axis] = 0;
        shake.Restore(axis, ram);
        Assert.False(shake.CameraShakeActive);
    }

    [Fact]
    public void SelectorAndBeamUseInclusiveWindowEdges()
    {
        const int deck = 140;
        Assert.Equal((-88, 112, 33, 1), RideArmorStation.Window(StationPhase.Opening, 52, -88, deck));
        Assert.Equal((-88, 61, 33, 103), RideArmorStation.Window(StationPhase.Opening, 1, -88, deck));
        Assert.Equal((56, 61, 33, 103), RideArmorStation.Window(StationPhase.Selecting, 0, 56, deck));
        Assert.Equal((56, 62, 33, 101), RideArmorStation.Window(StationPhase.Closing, 52, 56, deck));
        Assert.Equal(0, RideArmorStation.Window(StationPhase.Closing, 1, 56, deck).Height);
        Assert.Equal(0, RideArmorStation.Window(StationPhase.Beam, deck, 0, deck).Height);
        for (int y = deck - 2; y >= 0; y -= 2)
            Assert.Equal((-1, y, 3, deck - y), RideArmorStation.Window(StationPhase.Beam, y, 0, deck));

        for (int radius = 1; radius <= 31; radius++)
        {
            Assert.Equal((-radius, 0, radius * 2 + 1, deck + (radius == 1 ? 0 : 1)),
                RideArmorStation.Window(StationPhase.Clearing, 31 - radius, 0, deck));
            Assert.Equal((-radius, 0, radius * 2 + 1, deck + 1),
                RideArmorStation.Window(StationPhase.Releasing, radius, 0, deck));
        }
        Assert.Equal((0, 0, 1, deck + 1), RideArmorStation.Window(StationPhase.Releasing, 0, 0, deck));
        Assert.Equal(0, RideArmorStation.Window(StationPhase.WaitingForExit, 0, 0, deck).Width);
    }

    [Fact]
    public void BeamMatchesClippedFixedColorForEveryGreenPhase()
    {
        // $03:DB11 and $03:DB75, translated by the NMI writer at $08:80FF.
        var frame = new XSharp.Graphics.Snes.SnesWindowColorFrame();
        var window = new byte[448];
        for (int y = 0; y < 224; y++)
        {
            window[2 * y] = 97;
            window[2 * y + 1] = 159;
        }
        const int background = unchecked((int)0xFF38A0B8);
        for (byte tick = 0; tick < 16; tick++)
        {
            frame.Configure(0x13, 0x10, 0x22, 0, 0x22, 0, 0, 0x90, 0x7F,
                0x18, (byte)(0x18 + tick % 8), 0, window, new byte[448]);
            var pixels = Enumerable.Repeat(background, 256).ToArray();
            frame.Apply(pixels, 256, 1, XSharp.Graphics.Snes.SnesColorLayer.Bg1, false, 256, 224);
            var color = RideArmorStation.BeamColor(tick, true);
            Assert.Equal(background, pixels[96]);
            Assert.Equal(color.ToBgra(), pixels[97]);
            Assert.Equal(color.ToBgra(), pixels[159]);
            Assert.Equal(background, pixels[160]);
            Assert.Equal(RideArmorStation.BeamColor(0, true), RideArmorStation.BeamColor(tick, false));
        }
    }

    [Fact]
    public void NavigationSkipsMissingModulesAndStopsAtEdges()
    {
        for (int mask = 1; mask < 16; mask += 2)
        {
            var owned = (RideArmorModels)mask;
            var rows = new[] { RideArmorModels.Chimera, RideArmorModels.Kangaroo,
                RideArmorModels.Hawk, RideArmorModels.Frog }.Where(bit => (owned & bit) != 0).ToArray();
            for (int i = 0; i < rows.Length; i++)
            {
                Assert.Equal(rows[i == 0 ? i : i - 1], RideArmorStation.Navigate(rows[i], owned, false));
                Assert.Equal(rows[i + 1 == rows.Length ? i : i + 1], RideArmorStation.Navigate(rows[i], owned, true));
            }
        }
    }
}
