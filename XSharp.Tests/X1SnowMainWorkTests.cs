using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine.Timing;
using Xunit;

namespace XSharp.Tests;

public sealed class X1SnowMainWorkTests
{
    [Fact]
    public void EmptySnowPassDoesNotChangeOtherControllers()
    {
        var snow = new X1SnowMainWork();
        var stage = new X1JammingerMainWork();
        var vehicle = new X1VehicleMainWork();
        for (int i = 0; i < 12; i++)
            stage.Shot(12, 120, true);
        Assert.True(vehicle.ExtraClocks(stage, 0) > 267500);
        Assert.False(snow.Overruns(stage, vehicle, 0));
        snow.Projectile(0, false);
        Assert.False(snow.Overruns(stage, vehicle, 0));
    }

    [Fact]
    public void SnowPassUsesIntegerMovementAndTheWeaponExclusionByte()
    {
        var stage = new X1JammingerMainWork();
        var vehicle = new X1VehicleMainWork();
        static X1SnowMainWork Sample(bool moved, bool ground, bool excluded, bool rolling = true)
        {
            var snow = new X1SnowMainWork();
            snow.Shooter(2, 0, 30, true);
            snow.Ball(1, 100, true, moved, ground, rolling);
            snow.Weapon(excluded);
            return snow;
        }
        int Cost(bool moved, bool ground, bool excluded) =>
            Sample(moved, ground, excluded).Clocks(stage, vehicle, 0);
        int rolling = Cost(true, true, false);
        Assert.Equal(9106 - 220, rolling - Cost(false, true, false));
        Assert.Equal(10010 - 4296, Cost(true, false, false) - rolling);
        Assert.Equal(2 * (2026 - 44), rolling - Cost(true, true, true));
        Assert.Equal(7714 - 7390, rolling - Sample(true, true, false, false).Clocks(stage, vehicle, 0));
        var hidden = new X1SnowMainWork();
        hidden.Shooter(2, 0, 100, false);
        hidden.Weapon(false);
        Assert.Equal(6304, hidden.Clocks(stage, vehicle, 0));
    }

    [Fact]
    public void CameraStreamsAtMostOnePairPerAxisAndLayer()
    {
        Assert.Equal(0, X1SnowMainWork.Scroll(17, 20, 18, 23));
        Assert.Equal(2 * 24560, X1SnowMainWork.Scroll(31, 0, 128, 0));
        Assert.Equal(2 * (24560 + 900), X1SnowMainWork.Scroll(31, 36, 32, 36));
        Assert.Equal(2 * 24524, X1SnowMainWork.Scroll(128, 0, 31, 0));
        Assert.Equal(30076 + 1818, X1SnowMainWork.Scroll(240, 7, 240, 8));
        Assert.Equal(2 * 30040 + 1818, X1SnowMainWork.Scroll(488, 16, 488, 15));
    }

    [Fact]
    public void SnowControllersPredictTheSixInterruptedListsWithoutUsingTheSavedCursor()
    {
        using var stream = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", "penguin-stage-ending", "native", "scene.bin.gz")), CompressionMode.Decompress);
        var previous = new byte[8192];
        var current = new byte[8192];
        var waits = new List<int>();
        var yielded = new List<int>();
        var ages = new int[31];
        int sample = 0, scans = 0, largestOnTime = 0, smallestLate = int.MaxValue;
        (int Clocks, bool Overrun) pending = default;
        stream.ReadExactly(previous);
        while (stream.Read(current, 0, 1) == 1)
        {
            stream.ReadExactly(current.AsSpan(1));
            sample++;
            bool held = previous[0xB9C] == current[0xB9C];
            if (pending.Clocks != 0)
            {
                // The observation labels the previous prediction only.
                // A post-yield hold has already finished its OBJ work.
                bool late = previous[0x30] == 3;
                Assert.Equal((sample, late), (sample, pending.Overrun));
                if (late)
                {
                    Assert.True(held);
                    Assert.Equal(2, current[0x30]);
                    Assert.Equal(0xD58D, Word(previous, 0x136));
                    Assert.Equal(0x9AA5, Word(previous, 0x13A));
                    waits.Add(sample);
                    smallestLate = System.Math.Min(smallestLate, pending.Clocks);
                }
                else
                {
                    largestOnTime = System.Math.Max(largestOnTime, pending.Clocks);
                    if (held)
                    {
                        Assert.Equal(0x9C21, Word(previous, 0x13A));
                        yielded.Add(sample);
                    }
                }
            }
            pending = default;
            if (!held)
            {
                var (snow, stage, vehicle, priorTiles) = Measure(previous, current, ages);
                if (sample == 526)
                    CheckStageServices(snow, stage, vehicle, priorTiles);
                if (snow.HasBody)
                    pending = (snow.Clocks(stage, vehicle, priorTiles), snow.Overruns(stage, vehicle, priorTiles));
                if (pending.Clocks != 0)
                    scans++;
            }
            (previous, current) = (current, previous);
        }
        Assert.Equal(382, scans);
        Assert.Equal(new[] { 286, 290, 292, 316, 371, 382 }, waits);
        Assert.Equal(new[] { 527 }, yielded);
        Assert.Equal((266964, 268480), (largestOnTime, smallestLate));
    }

    private static int Word(byte[] row, int at) => BinaryPrimitives.ReadUInt16LittleEndian(row.AsSpan(at));

    private static (X1SnowMainWork, X1JammingerMainWork, X1VehicleMainWork, int)
        Measure(byte[] previous, byte[] row, int[] ages)
    {
        var snow = new X1SnowMainWork();
        var stage = new X1JammingerMainWork();
        var vehicle = new X1VehicleMainWork();
        int left = Word(row, 0x1E4D), top = Word(row, 0x1E50);
        int oldLeft = Word(previous, 0x1E4D), oldTop = Word(previous, 0x1E50);
        for (int p = 0xE68; p < 0x1628; p += 64)
        {
            if (row[p] == 0 || row[p + 1] == 0)
                continue;
            int x = Word(row, p + 5) - left, image = row[p + 23] & 127, id = row[p + 10];
            bool visible = (row[p + 14] & 128) != 0;
            if (p >= 0x1428)
            {
                if (id == 0x23)
                    snow.Projectile(x, visible);
            }
            else if (p >= 0x1228)
            {
                int parts = id switch
                {
                    0 or 6 => 1,
                    1 when row[p + 1] == 8 && row[p + 2] is 2 or 4 => image == 0 ? 4 : 6,
                    1 => 8,
                    3 => image is 2 or 3 ? 4 : 6,
                    _ => 0
                };
                if (parts == 0)
                    continue;
                stage.Shot(parts, x, visible);
                snow.Weapon(row[p + 0x30] != 0, previous[p] == 0 && id is 0 or 6 ? (p - 0x1228) / 64 : null);
            }
            else if (id == 4)
            {
                stage.Flammingle(image, x, visible);
                snow.Flammingle(visible, row[p + 2] == 0 && row[p + 0x34] == 0);
            }
            else if (id == 0x57)
            {
                int oldX = Word(row, p + 5) - oldLeft, oldY = Word(row, p + 8) - oldTop;
                vehicle.Igloo(x, oldX, oldY);
                snow.Igloo(row[p + 1], oldX, oldY);
            }
            else if (id == 0x53)
                snow.Shooter(row[p + 1], image, x, visible);
            else if (id == 0x54)
                snow.Ball(image, x, visible, Word(row, p + 5) != Word(previous, p + 5),
                    (row[p + 0x2B] & 4) != 0, row[p + 2] == 2);
        }
        for (int p = 0x1928; p < 0x1D08; p += 32)
        {
            int index = (p - 0x1928) / 32;
            bool active = row[p] != 0 && row[p + 1] != 0;
            ages[index] = active && row[p + 10] == 2 ? ages[index] + 1 : 0;
            if (!active)
                continue;
            int x = Word(row, p + 5) - left, image = row[p + 23] & 127;
            bool visible = (row[p + 14] & 128) != 0;
            switch (row[p + 10])
            {
                case 2: stage.SmallExplosion(ages[index], x, visible); break;
                case 0x10: snow.Dust(x, visible); break;
                case 0x2B: snow.Debris(image, x, visible); break;
                case 0x31: stage.DashDust(image, x, visible); break;
            }
        }
        if (!snow.HasBody)
            return default;
        if (row[0xC98] != 0 && (row[0xCA6] & 128) != 0)
            snow.Charge(row[0xCAF] & 127, Word(row, 0xC9D) - left);
        if (row[0xC78] != 0 && row[0xC8E] == 0x5F)
            vehicle.AirLegs(row[0xC8F] & 127, Word(row, 0xBAD) - left);
        ReadOnlySpan<byte> counts =
        [
            8, 9, 9, 5, 5, 6, 9, 7, 5, 9, 10, 9, 10, 5, 7, 8,
            6, 8, 7, 10, 7, 6, 8, 7, 8, 10, 8, 10, 11, 8, 9, 9,
            7, 9, 11, 9, 12, 12, 8, 11, 12, 8, 13, 8, 11, 11, 8, 13,
            8, 7, 7, 9, 9, 6, 5, 4, 1, 6, 6, 1
        ];
        snow.Player(counts[row[0xBBF] & 127], row[0x1F25], row[0xBAA] == 8, row[0xBAA] == 6);
        snow.Camera(oldLeft, oldTop, left, top);
        return (snow, stage, vehicle, previous[0x1F25]);
    }

    private static void CheckStageServices(X1SnowMainWork snow, X1JammingerMainWork stage,
        X1VehicleMainWork vehicle, int priorTiles)
    {
        Assert.True(snow.HasBody);
        Assert.Equal(238196, snow.Clocks(stage, vehicle, priorTiles));
        // Vary one service at a time while retaining the same admitted
        // actor and scroll work. None of these visits interrupts OBJ.
        for (int omit = 0; omit <= 6; omit++)
        {
            var work = snow;
            if (omit != 1) work.FallingAmmo(collected: omit != 6);
            if (omit != 2) work.ClosedDoor();
            if (omit != 3) work.CameraRegion(false);
            if (omit != 4) work.CameraRegion(true);
            if (omit != 5) work.AdmitCheckpoint();
            Assert.False(work.Overruns(stage, vehicle, priorTiles));
            Assert.Equal(omit == 0, work.MissesDispatch(stage, vehicle, priorTiles));
            if (omit is 0 or 6)
                Assert.Equal(omit == 0 ? 267894 : 266340, work.DispatchClocks(stage, vehicle, priorTiles));
        }
    }
}
