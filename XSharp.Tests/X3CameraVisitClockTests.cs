using System.Buffers.Binary;
using System.Globalization;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CameraVisitClockTests
{
    private static readonly Dictionary<string, int> Words = new()
    {
        ["x"] = 0x09DD, ["y"] = 0x09E0, ["lastX"] = 0x09FA, ["lastY"] = 0x09FC, ["screenX"] = 0x1E5D,
        ["screenY"] = 0x1E60, ["gain"] = 0x1E62, ["speed"] = 0x1E64, ["left"] = 0x1E66,
        ["right"] = 0x1E68, ["top"] = 0x1E6A, ["bottom"] = 0x1E6C, ["wantL"] = 0x1E6E,
        ["wantR"] = 0x1E70, ["wantT"] = 0x1E78, ["wantB"] = 0x1E7E, ["nearY"] = 0x1E80,
        ["farY"] = 0x1E82, ["nearX"] = 0x1E84, ["farX"] = 0x1E86, ["backX"] = 0x1E9D,
        ["backY"] = 0x1EA0, ["dx"] = 0x1EA2, ["dy"] = 0x1EA4, ["gx"] = 0x1EA6, ["gy"] = 0x1EA8,
        ["oldPage"] = 0x1EB4, ["prevX"] = 0x1EBA, ["prevY"] = 0x1EBC,
    };
    private static readonly Dictionary<string, int> Bytes = new()
    {
        ["fg"] = 0x1E58, ["follow"] = 0x1E59, ["bg"] = 0x1E98, ["mode"] = 0x1E99, ["page"] = 0x1E9A,
        ["saved"] = 0x1E9B, ["reuse"] = 0x1EAA, ["busy"] = 0x1F3A, ["shake"] = 0x1E88,
        ["lengthX"] = 0x1E89, ["lengthY"] = 0x1E8A, ["rateX"] = 0x1E8E, ["rateY"] = 0x1E8F,
        ["timerX"] = 0x1E90, ["timerY"] = 0x1E91, ["addX"] = 0x1E92, ["addY"] = 0x1E93,
        ["signX"] = 0x1E94, ["signY"] = 0x1E95,
    };

    private static int Get(byte[] data, string key) => Bytes.TryGetValue(key, out int index)
        ? data[index] : BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(Words[key]));

    private static void Set(byte[] data, string key, int value)
    {
        if (Bytes.TryGetValue(key, out int index)) data[index] = (byte)value;
        else BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(Words[key]), unchecked((ushort)value));
    }

    private static byte[] Setup(string changes)
    {
        var data = new byte[8192];
        Set(data, "x", 640);
        Set(data, "y", 480);
        Set(data, "lastX", 639);
        Set(data, "lastY", 479);
        Set(data, "screenX", 511);
        Set(data, "screenY", 320);
        Set(data, "follow", 2);
        Set(data, "gain", 2);
        Set(data, "speed", 8);
        Set(data, "right", 768);
        Set(data, "bottom", 320);
        Set(data, "wantR", 768);
        Set(data, "wantB", 320);
        Set(data, "nearY", 96);
        Set(data, "farY", 128);
        Set(data, "nearX", 128);
        Set(data, "farX", 128);
        Set(data, "mode", 14);
        Set(data, "backX", 255);
        Set(data, "backY", 320);
        foreach (string item in changes.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] setting = item.Split('=');
            Set(data, setting[0], int.Parse(setting[1], CultureInfo.InvariantCulture));
        }
        return data;
    }

    [Fact]
    public void FollowClampAndBothStripBuildersMatchIndependentCameraCalls()
    {
        string file = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x3-camera-visits.csv");
        var inputs = File.ReadAllLines(file);
        var expected = inputs[0].Split(',');
        Assert.Equal(76, inputs.Length - 1);
        foreach (var row in inputs.Skip(1))
        {
            var values = row.Split(',');
            var data = Setup(values[0]);
            var result = X3CameraVisitClock.Advance(data);
            int Want(int field) => int.Parse(values[field], CultureInfo.InvariantCulture);
            Assert.Equal((values[0], Want(1), Want(2)),
                (values[0], result.CpuMasterCycles, result.Strips.QueueBytes));
            for (int i = 3; i < expected.Length; i++)
                Assert.Equal((values[0], expected[i], Want(i)), (values[0], expected[i], Get(data, expected[i])));
            for (int i = 0; i < 4; i++)
                Assert.Equal(Want(i + 4), BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(0xB5 + i * 2)));
            var written = X3CameraStripClock.FromOrdinaryScan(data);
            Assert.Equal(result.Strips.CpuMasterCycles, written.CpuMasterCycles);
            Assert.Equal(result.Strips.Payloads, written.Payloads);
        }
    }

    [Fact]
    public void TwoColumnsDoNotDetermineTheTimeToPublishThem()
    {
        var data = Setup("fg=1 bg=1");
        var work = X3CameraVisitClock.Advance(data);
        Assert.Equal((3842, 1510), (work.Primary, work.Secondary));
        Assert.Equal(66610, work.CpuMasterCycles);
        Assert.Equal(61258, X3CameraStripClock.FromOrdinaryScan(data).CpuMasterCycles);
        Assert.Equal(0x110, work.Strips.QueueBytes);
        Assert.Equal(new byte[] { 64, 64, 64, 64 }, work.Strips.Payloads);

        // Aligned vertical origins keep both sixteen-cell columns in one source page.
        data = Setup("fg=1 bg=1 x=656 screenX=527 backX=263 screenY=256 backY=256 bottom=256 wantB=256 y=416");
        var inside = X3CameraVisitClock.Advance(data);
        Assert.Equal(work.Strips.Payloads, inside.Strips.Payloads);
        Assert.Equal(64470, inside.CpuMasterCycles);
    }

    [Fact]
    public void TheCameraGateRetainsBothPositionsAndAnyPriorUpload()
    {
        var data = Setup("fg=1 bg=1 mode=8");
        data[0x1F2B] = 1;
        data[0xA6] = 0xA0;
        var original = data.ToArray();
        var work = X3CameraVisitClock.Advance(data);
        Assert.Equal(0, work.CpuMasterCycles);
        Assert.Empty(work.Strips.Payloads);
        Assert.Equal(original, data);
    }

    [Fact]
    public void TheLastPageStepRestoresTheModeAndClearsBothWordPairs()
    {
        var data = Setup("mode=6 page=2 busy=6 saved=14 oldPage=288");
        data[0x1F3B] = 0xA5;
        X3CameraVisitClock.Advance(data);
        Assert.Equal(6, Get(data, "mode"));
        Assert.Equal(14, Get(data, "saved"));
        Assert.Equal(0xA5, data[0x1F3B]);
        X3CameraVisitClock.Advance(data);
        Assert.Equal(14, Get(data, "mode"));
        Assert.Equal(0, Get(data, "page"));
        Assert.Equal(0, Get(data, "saved"));
        Assert.Equal(0, Get(data, "busy"));
        Assert.Equal(0, data[0x1F3B]);
    }

    [Theory]
    [InlineData("follow=6")]
    [InlineData("mode=8")]
    [InlineData("mode=6 page=4")]
    [InlineData("y=590")]
    public void UnsupportedDispatchAndDeathLeaveTheInputUntouched(string settings)
    {
        var data = Setup(settings);
        data[0x9FF] = 1;
        var original = data.ToArray();
        Assert.Throws<NotSupportedException>(() => X3CameraVisitClock.Advance(data));
        Assert.Equal(original, data);
    }
}
