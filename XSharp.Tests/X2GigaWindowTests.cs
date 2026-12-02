using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GigaWindowTests
{
    [Theory]
    [InlineData("x2-giga-raster", 229)]
    [InlineData("x2-giga-window-boundaries", 824)]
    public void CompletedNativeWindowAndColorStatesMatchEveryOwnedBufferByte(string fixture, int expectedRows)
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
        byte[] bytes = File.ReadAllBytes(Path.Combine(root, fixture + ".csv"));
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, fixture + "-capture.json")));
        Assert.Equal(receipt.RootElement.GetProperty("traceSha256").GetString(), Convert.ToHexStringLower(SHA256.HashData(bytes)));
        var rows = System.Text.Encoding.UTF8.GetString(bytes).Split('\n').Skip(1).Where(line => line.Length > 0).Select(line => line.Split(',')).ToArray();
        int N(string[] row, int column) => int.Parse(row[column], CultureInfo.InvariantCulture);
        byte[] Hex(string[] row, int column) => Convert.FromHexString(row[column]);
        int[] starts = [0xB800, 0xC640, 0xC840, 0xCA40, 0xBA00, 0xCC40];
        int compared = 0;
        foreach (var group in rows.GroupBy(row => row[0].Contains(':') ? row[0].Split(':')[0] : "normal"))
        {
            var initial = group.First();
            var bank = new byte[65536];
            for (int i = 0; i < 6; i++)
                Hex(initial, 18 + i).CopyTo(bank, starts[i]);
            var model = new X2GigaWindowControl();
            model.Initialize(Hex(initial, 13), (byte) N(initial, 14), (byte) N(initial, 15), bank, Hex(initial, 16), Hex(initial, 17));
            foreach (var row in group)
            {
                void Same(ReadOnlySpan<byte> actual, ReadOnlySpan<byte> expected, string area)
                {
                    int mismatch = -1;
                    for (int i = 0; i < actual.Length; i++)
                        if (actual[i] != expected[i])
                        {
                            mismatch = i;
                            break;
                        }
                    Assert.True(mismatch < 0, $"phase {row[2]}, frame {row[1]}, {area}, byte {mismatch}: actual {(mismatch >= 0 ? actual[mismatch] : 0):X2}, expected {(mismatch >= 0 ? expected[mismatch] : 0):X2}");
                }
                var regs = Hex(row, 13);
                foreach (int index in new[] { 0, 1, 4, 5, 7, 8, 9, 10, 11, 12 })
                    Assert.Equal(regs[index], model.Registers[index]);
                Assert.Equal(N(row, 14), model.MainWindowMask);
                Assert.Equal(N(row, 15), model.ObjectWindowLogic);
                Same(model.Tables, Hex(row, 16), "tables");
                Same(model.Channels, Hex(row, 17), "channels");
                for (int i = 0; i < 6; i++)
                {
                    var expected = Hex(row, 18 + i);
                    Same(model.Memory(starts[i], expected.Length), expected, $"bank{starts[i]:X4}");
                }
                var player = new Vector(FixedSingle.FromSubpixels(N(row, 3)), FixedSingle.FromSubpixels(N(row, 4)));
                model.Step((byte) N(row, 2), player, N(row, 5), N(row, 6), (byte) N(row, 7), (byte) N(row, 8), (byte) N(row, 9), N(row, 11) is 7 or 8 || N(row, 12) == 0);
                compared++;
                if (compared is 50 or 130)
                {
                    using var state = new MemoryStream();
                    using var serializer = new BinarySerializer(state);
                    serializer.WriteObject(model);
                    state.Position = 0;
                    model = (X2GigaWindowControl) serializer.ReadObject();
                }
            }
        }
        Assert.Equal(expectedRows, compared);
    }
}
