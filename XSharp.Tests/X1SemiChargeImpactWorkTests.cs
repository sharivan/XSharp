using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine.Timing;
using Xunit;

namespace XSharp.Tests;

public sealed class X1SemiChargeImpactWorkTests
{
    private static int Word(byte[] snapshot, int field) =>
        BinaryPrimitives.ReadUInt16LittleEndian(snapshot.AsSpan(field));

    [Theory]
    [InlineData("penguin-stage-ending", 3)]
    [InlineData("penguin-fight", 1)]
    public void X1SemiChargeImpactGraphicsMatchScriptAndAggregateTileDemand(string stage, int impacts)
    {
        using var stream = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", stage, "native", "scene.bin.gz")), CompressionMode.Decompress);
        var previous = new byte[8192];
        var current = new byte[8192];
        stream.ReadExactly(previous);
        int visits = 0;
        while (stream.Read(current, 0, 1) == 1)
        {
            stream.ReadExactly(current.AsSpan(1));
            if (previous[0xB9C] != current[0xB9C])
            {
                for (int slot = 0x1228; slot < 0x1428; slot += 64)
                {
                    if (current[slot] == 0 || current[slot + 10] != 1 || current[slot + 1] != 8 ||
                        current[slot + 2] is not (2 or 4) || current[slot + 0x30] != 2)
                        continue;

                    // Advance on admitted visits. The script and the transfer
                    // count below are independent observations, never inputs.
                    var load = X1StageGraphicsWork.SemiChargeImpactPose(10 - visits % 10);
                    int cursor = Word(current, slot + 20);
                    Assert.Equal(0x0E, current[slot + 22]);
                    Assert.Contains(cursor, new[] { 0xAB60, 0xAB63, 0xAB66, 0xAB69 });
                    int image = current[slot + 23] & 127;
                    Assert.Equal(cursor == 0xAB63 ? 1 : 0, image);
                    Assert.Equal(image == 0 ? 4 : 6, load.Parts);
                    Assert.Equal(image == 0 && current[slot + 19] == 2 ? 16 : 0, load.Tiles);
                    Assert.Equal(PlayerTiles(previous, current) + load.Tiles, current[0x1F25]);
                    visits++;
                }
            }
            (previous, current) = (current, previous);
        }
        Assert.Equal(10 * impacts, visits);
    }

    private static int PlayerTiles(byte[] previous, byte[] current)
    {
        // A fresh lemon reloads X's firing pose even when the image
        // and its timer keep advancing. The other shots here are lemons.
        bool reload = Word(previous, 0xBBC) != Word(current, 0xBBC) || previous[0xBBB] < current[0xBBB];
        for (int slot = 0x1228; slot < 0x1428; slot += 64)
            if (current[slot] != 0 && previous[slot] == 0 && current[slot + 10] is 0 or 6)
                reload = true;
        if (!reload)
            return 0;
        // $85:A597 for the player cells on these two routes.
        return (current[0xBBF] & 127) switch
        {
            0x0D => 24,
            0x17 or 0x1B or 0x1C or 0x1D or 0x22 or 0x23 or 0x24 or 0x25 or 0x26 or 0x36 => 32,
            _ => throw new InvalidDataException("Unreviewed player upload during a semi-charge impact.")
        };
    }
}
