using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine.Timing;
using Xunit;

namespace XSharp.Tests;

public sealed class X1VehicleMainWorkTests
{
    [Fact]
    public void RejectedHitOverlayDoesNotChargeTheVehicleForAnotherSprite()
    {
        var stage = new X1JammingerMainWork();
        var work = new X1VehicleMainWork();
        // An odd cooldown skips the body submission. Filling the effect
        // pool can deny $83:CD18 without changing the damage timer.
        work.Armor(12, 128, 128, 119);
        Assert.Equal(34000, work.ExtraClocks(stage, 0));
        work.DamageFlash(35, 128, true);
        Assert.Equal(34000 + 1500 + 1800 + 6 * 1640, work.ExtraClocks(stage, 0));
    }

    [Theory]
    [InlineData("penguin-stage-post-capsule", 71, new int[0])]
    [InlineData("penguin-stage-ride-armor", 104, new[] { 145, 151, 156, 177, 188 })]
    public void VacantVehiclePassUsesTheCurrentControllersAndPreviousUpload(string stage, int scans, int[] waits)
    {
        using var scene = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", stage, "native", "scene.bin.gz")), CompressionMode.Decompress);
        var previous = new byte[8192];
        var current = new byte[8192];
        int frame = 0, checkedCount = 0;
        var expected = new List<int>();
        bool scanned = false, pending = false;
        scene.ReadExactly(previous);
        while (scene.Read(current, 0, 1) == 1)
        {
            scene.ReadExactly(current.AsSpan(1));
            frame++;
            bool held = previous[0xB9C] == current[0xB9C];
            if (scanned)
                Assert.Equal((frame, held), (frame, pending));
            if (pending)
            {
                expected.Add(frame);
                Assert.Equal(0, previous[0x40] | previous[0x90] | previous[0xF4] | previous[0xA0]);
                Assert.Equal(3, previous[0x30]);
                Assert.Equal(2, current[0x30]);
                Assert.Equal(0xFF, previous[0xB9D]);
                Assert.Equal(unchecked((byte)(previous[0xB9E] + 1)), current[0xB9E]);
                Assert.True(previous.AsSpan(0xBA8, 0x1D08 - 0xBA8).SequenceEqual(current.AsSpan(0xBA8, 0x1D08 - 0xBA8)));
            }
            scanned = pending = false;
            if (!held && current[0xE18] != 0 && (current[0xE22] & 64) == 0)
            {
                var stageWork = new X1JammingerMainWork();
                var armor = ReadControllers(previous, current, ref stageWork);
                if (armor.HasVacantArmor)
                {
                    scanned = true;
                    checkedCount++;
                    int changes = X1HighwayWork.ChangedColumns(Word(previous, 0x1E4D), Word(current, 0x1E4D)) +
                        X1HighwayWork.ChangedColumns(Word(previous, 0x1E50), Word(current, 0x1E50));
                    pending = armor.Overruns(stageWork, changes, PlayerParts(current[0xBBF] & 127), previous[0x1F25]);
                }
            }
            (previous, current) = (current, previous);
        }
        Assert.Equal(scans, checkedCount);
        Assert.Equal(waits, expected);
    }

    private static int Word(byte[] row, int address) => BinaryPrimitives.ReadUInt16LittleEndian(row.AsSpan(address));

    private static int PlayerParts(int image)
    {
        ReadOnlySpan<byte> counts =
        [
            8, 9, 9, 5, 5, 6, 9, 7, 5, 9, 10, 9, 10, 5, 7, 8,
            6, 8, 7, 10, 7, 6, 8, 7, 8, 10, 8, 10, 11, 8, 9, 9,
            7, 9, 11, 9, 12, 12, 8, 11, 12, 8, 13, 8, 11, 11, 8, 13,
            8, 7, 7, 9, 9, 6, 5, 4, 1, 6, 6, 1
        ];
        return counts[image];
    }

    private static X1VehicleMainWork ReadControllers(byte[] previous, byte[] row, ref X1JammingerMainWork stage)
    {
        var work = new X1VehicleMainWork();
        int left = Word(row, 0x1E4D), top = Word(row, 0x1E50);
        work.Armor(row[0xE2F] & 127, Word(row, 0xE1D) - left, Word(row, 0xE20) - top, row[0xE3E]);
        if (row[0xC78] != 0 && row[0xC8E] == 0x5F)
            work.AirLegs(row[0xC8F] & 127, Word(row, 0xBAD) - left);
        for (int p = 0xE68; p < 0x1428; p += 64)
        {
            if (row[p] == 0 || row[p + 1] == 0) continue;
            int x = Word(row, p + 5) - left, image = row[p + 23] & 127;
            bool visible = (row[p + 14] & 128) != 0;
            int id = row[p + 10];
            if (p >= 0x1228)
            {
                if (id == 0)
                    stage.Shot(1, x, visible);
            }
            else if (id == 4)
                stage.Flammingle(image, x, visible);
            else if (id == 0x3A)
                work.Tombot(row[p + 1], image, x, visible);
            else if (id == 0x57)
                work.Igloo(x, Word(row, p + 5) - Word(previous, 0x1E4D), Word(row, p + 8) - Word(previous, 0x1E50));
        }
        for (int p = 0x1928; p < 0x1D08; p += 32)
        {
            if (row[p] == 0 || row[p + 1] == 0) continue;
            int x = Word(row, p + 5) - left, image = row[p + 23] & 127;
            bool visible = (row[p + 14] & 128) != 0;
            if (row[p + 10] == 0x31)
                work.TakeoffDust(image, x, visible);
            else if (row[p + 10] == 0x30)
                work.TombotLoad(image, x, visible);
            else if (row[p + 10] == 0x2C && row[p + 11] == 13 && Word(row, p + 12) == 0x0E18 &&
                (Word(row, p + 20) != 0xC3ED || row[p + 19] != 2))
                work.DamageFlash(image, x, visible);
        }
        return work;
    }
}
