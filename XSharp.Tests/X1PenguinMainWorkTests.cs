using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using XSharp.Engine.Timing;
using Xunit;

namespace XSharp.Tests;

public sealed class X1PenguinMainWorkTests
{
    [Fact]
    public void PostCapsuleWaitsForTheMainPassWithoutADecode()
    {
        using var scene = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", "penguin-stage-post-capsule", "native", "scene.bin.gz")), CompressionMode.Decompress);
        CheckDispatches(scene, 192, 197);
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X1_CAPTURES")]
    [InlineData("Penguin Stage (non stop ostrich)",
        "2010B10710B1801060F0D02B5CA9B3521214D5E723DFE4A4AAB20D5D3193E9CB", 246, 198)]
    [InlineData("Kuwanger Stage (elevator)",
        "10BB4D73DFA3539F75BA3BFA8640952FCE1CD13D4FBF3ECD361A597190807ADE", 437, 0)]
    public void AlternateJammingerPasses(string name, string hash, int scans, int wait) =>
        CheckCapture("XSHARP_TEST_X1_CAPTURES", name, hash, scans, wait);

    [BizHawkCaptureTheory("XSHARP_TEST_X1_INTRO_CAPTURES")]
    [InlineData("3", "047F3ABAA79453C34B47CD2C1E09980D8D99CDC8E368FBE549C49A815028B1F3", 138)]
    [InlineData("4", "D63522F20FFC95D50FB3F56DF5A3223A59F6CF039E717976E5969784D2080EA1", 221)]
    public void IntroJammingerPassesStayWithinTheBudget(string name, string hash, int scans) =>
        CheckCapture("XSHARP_TEST_X1_INTRO_CAPTURES", name, hash, scans, 0);

    private static void CheckCapture(string variable, string name, string hash, int scans, int wait)
    {
        using var scene = File.OpenRead(Path.Combine(Environment.GetEnvironmentVariable(variable)!, name, "scene.bin"));
        Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(scene)));
        scene.Position = 0;
        CheckDispatches(scene, scans, wait);
    }

    private static void CheckDispatches(Stream scene, int expectedScans, int expectedWait)
    {
        var previous = new byte[8192];
        var current = new byte[8192];
        int frame = 0, scans = 0, wait = 0;
        bool scanned = false, predicted = false;
        scene.ReadExactly(previous);
        while (scene.Read(current, 0, 1) == 1)
        {
            scene.ReadExactly(current.AsSpan(1));
            frame++;
            bool held = previous[0xB9C] == current[0xB9C];
            if (scanned)
                Assert.Equal(predicted, held);
            if (predicted)
            {
                Assert.Equal(0, wait);
                wait = frame;
                Assert.Equal(unchecked((byte)(previous[0xB9E] + 1)), current[0xB9E]);
                Assert.Equal(255, previous[0xB9D]);
                Assert.Equal(0, previous[0xA0]);
                Assert.Equal(3, previous[0x30]);
                Assert.Equal(2, current[0x30]);
                Assert.Equal(0, previous[0x40]);
                Assert.Equal(0, previous[0x90]);
                Assert.Equal(0, previous[0xF4]);
                Assert.True(previous.AsSpan(0xBA8, 0x1D08 - 0xBA8).SequenceEqual(current.AsSpan(0xBA8, 0x1D08 - 0xBA8)));
                Assert.True(current[0xE3] > previous[0xE3]);
            }

            scanned = predicted = false;
            if (!held)
            {
                var work = ReadWork(current);
                if (work.HasJamminger)
                {
                    // Only the workload and the prior DMA demand are inputs.
                    // Check $30, $0B9D and the resulting clocks on the next row.
                    scanned = true;
                    scans++;
                    int columns = X1HighwayWork.ChangedColumns(Word(previous, 0x1E4D), Word(current, 0x1E4D)) +
                        X1HighwayWork.ChangedColumns(Word(previous, 0x1E50), Word(current, 0x1E50));
                    predicted = work.Overruns(columns, PlayerParts(current[0xBBF] & 127), previous[0x1F25]);
                }
            }
            (previous, current) = (current, previous);
        }
        Assert.False(predicted);
        Assert.Equal(expectedScans, scans);
        Assert.Equal(expectedWait, wait);
    }

    private static int Word(byte[] row, int offset) => BinaryPrimitives.ReadUInt16LittleEndian(row.AsSpan(offset));

    private static int PlayerParts(int image)
    {
        // $8D:8210. Use the native assembly independently of the player clock.
        ReadOnlySpan<byte> counts =
        [
            8, 9, 9, 5, 5, 6, 9, 7, 5, 9, 10, 9, 10, 5, 7, 8,
            6, 8, 7, 10, 7, 6, 8, 7, 8, 10, 8, 10, 11, 8, 9, 9,
            7, 9, 11, 9, 12, 12, 8, 11, 12, 8, 13, 8, 11, 11, 8, 13,
            8, 7, 7, 9, 9, 6, 5, 4, 1, 6, 6, 1
        ];
        return image == 0x51 ? 9 : counts[image];
    }

    private static X1JammingerMainWork ReadWork(byte[] row)
    {
        var work = new X1JammingerMainWork();
        int left = Word(row, 0x1E4D);
        for (int p = 0xE68; p < 0x1428; p += 64)
        {
            if (row[p] == 0 || row[p + 1] == 0) continue;
            int x = Word(row, p + 5) - left, image = row[p + 23] & 127;
            bool visible = (row[p + 14] & 128) != 0;
            int id = row[p + 10];
            if (p < 0x1228)
            {
                if (id == 0x36)
                    work.Jamminger(row[p + 1], image, x, visible);
                else if (id == 0x04)
                    work.Flammingle(image, x, visible);
            }
            else if (id is 0 or 1 or 3 or 6)
            {
                int parts = id switch { 1 => 8, 3 => image is 2 or 3 ? 4 : 6, _ => 1 };
                work.Shot(parts, x, visible);
            }
        }
        for (int p = 0x1928; p < 0x1D08; p += 32)
        {
            if (row[p] == 0 || row[p + 1] == 0) continue;
            int x = Word(row, p + 5) - left, image = row[p + 23] & 127;
            bool visible = (row[p + 14] & 128) != 0;
            if (row[p + 10] == 0x31)
                work.DashDust(image, x, visible);
            else if (row[p + 10] == 2)
            {
                ReadOnlySpan<byte> endAges = [1, 3, 6, 9, 12, 15, 18, 20, 22];
                int cell = (Word(row, p + 20) - 0xA85D) / 3;
                if ((uint)cell < endAges.Length)
                    work.SmallExplosion(endAges[cell] - row[p + 19], x, visible);
            }
        }
        return work;
    }

    [Fact]
    public void ASecondColumnAndThePrecedingUploadsBothMatter()
    {
        // Post-capsule 196. Remove each source of load independently.
        var work = new X1JammingerMainWork();
        work.Jamminger(6, 4, -25, true);
        work.Jamminger(2, 4, 254, true);
        work.Jamminger(2, 4, 261, true);
        work.Flammingle(3, 220, true);
        work.Shot(6, 190, true);
        work.Shot(1, 155, true);
        work.SmallExplosion(9, 118, true);
        work.DashDust(31, 48, true);
        work.DashDust(7, 62, true);
        Assert.True(work.Overruns(2, 11, 48));
        Assert.False(work.Overruns(1, 11, 48));
        Assert.False(work.Overruns(2, 11, 0));
    }
}
