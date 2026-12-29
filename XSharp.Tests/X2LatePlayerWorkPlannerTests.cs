using System.Runtime.CompilerServices;
using XSharp.Engine.IO;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2LatePlayerWorkPlannerTests
{
    [Theory]
    [InlineData(431, 431, 0, 0, 0xB045, 4, 16530, 4641835666L, 506, 6, 4641852716L)]
    [InlineData(402, 405, -768, 8, 0xA153, 0, 23884, 4767260870L, 1158, 260, 4767285474L)]
    public void MeasuredLateCallMatchesBothNativeBoundaries(int previousY, int y, int speed, int reach,
        int descriptor, int contacts, int expectedClocks, long start, int h, int v, long end)
    {
        // $00:CF1A..CF1E, gap-graphics-workload-phases.csv. Positions at
        // $08:C314 come from the original player step, before terrain.
        var result = X2LatePlayerWorkPlanner.Measure(5389, (ushort) previousY, 5392, (ushort) y,
            (short) speed, 0x62, (byte) reach, 0, (ushort) descriptor, WireStage());
        Assert.Equal(new X2LatePlayerWork(expectedClocks, 5392, (ushort) y, (byte) contacts), result);
        var clock = new SnesNtscCpuClock(start, h, v, oddField: true);
        clock.AdvanceCpuWork(result.IntrinsicMasterCycles);
        Assert.Equal(end, clock.MasterCycles);
    }

    [Theory]
    // Separate register traces at landing, left and right wall, then
    // rising, contacting a ceiling and staying on its corrected pixel.
    // Durations here are instruction sums, not measured wall time.
    [InlineData(5528, 431, 5531, 436, -1088, 0x62, 8, 5531, 431, 4, 16450)]
    [InlineData(5686, 111, 5683, 115, -1088, 0x22, 8, 5686, 115, 2, 20978)]
    [InlineData(5721, 137, 5724, 138, -384, 0x62, 0, 5721, 138, 1, 17634)]
    [InlineData(5409, 230, 5410, 227, 723, 0x62, 0, 5410, 227, 0, 21842)]
    [InlineData(5410, 227, 5412, 225, 659, 0x62, 0, 5412, 226, 8, 18666)]
    [InlineData(5412, 226, 5412, 226, 659, 0x62, 8, 5412, 226, 0, 11600)]
    public void TerrainChangesTheNextProbeAndMayTerminateTheSearch(int oldX, int oldY, int x, int y,
        int speed, int flags, int reach, int finalX, int finalY, int contacts, int expectedClocks)
    {
        var result = X2LatePlayerWorkPlanner.Measure((ushort) oldX, (ushort) oldY, (ushort) x, (ushort) y,
            (short) speed, (byte) flags, (byte) reach, 0, 0xA153, WireStage());
        Assert.Equal(new X2LatePlayerWork(expectedClocks, (ushort) finalX, (ushort) finalY, (byte) contacts), result);
    }

    [Fact]
    public void UnchangedPixelsSelectTheVelocityPathAndReachOnlyWhenEnabled()
    {
        var samples = new List<(int X, int Y)>();
        byte Read(ushort x, ushort y)
        {
            samples.Add((x, y));
            return x == 94 ? (byte) 0xBB : (byte) 0;
        }

        // No side probes. The left foot finds a solid with the high bit
        // set. The downward reach is added before the lookup and pushout.
        var standing = X2LatePlayerWorkPlanner.Measure(100, 100, 100, 100, 0, 0x62, 0, 0, 0xA153, Read);
        Assert.Equal(new[] { (100, 122), (94, 122) }, samples);
        Assert.Equal((ushort) 95, standing.Y);
        Assert.Equal((byte?) 4, standing.Contacts2B);
        samples.Clear();
        var falling = X2LatePlayerWorkPlanner.Measure(100, 100, 100, 100, -1, 0x62, 8, 0, 0xA153, Read);
        Assert.Equal(new[] { (100, 116), (94, 116) }, samples);
        Assert.Equal(standing.IntrinsicMasterCycles - 4, falling.IntrinsicMasterCycles);
        samples.Clear();
        var turned = X2LatePlayerWorkPlanner.Measure(100, 100, 100, 100, -1, 0x22, 8, 0, 0xA153, Read);
        Assert.Equal(falling.IntrinsicMasterCycles - 2 * 24, turned.IntrinsicMasterCycles);
    }

    [Fact]
    public void DisabledCollisionAndMissingShapeDoNotClearContactsOrReadTerrain()
    {
        static byte Unexpected(ushort x, ushort y) => throw new InvalidOperationException();
        Assert.Equal(new X2LatePlayerWork(306, 12, 21, null),
            X2LatePlayerWorkPlanner.Measure(11, 20, 12, 21, 0, 0, 0, 1, 0xFFFF, Unexpected));
        Assert.Equal(new X2LatePlayerWork(604, 12, 21, null),
            X2LatePlayerWorkPlanner.Measure(11, 20, 12, 21, 0, 0, 0, 0, 0, Unexpected));
        Assert.Throws<NotSupportedException>(() =>
            X2LatePlayerWorkPlanner.Measure(11, 20, 12, 21, 0, 0, 0, 0, 0xFFFF, Unexpected));
    }

    [Theory]
    [InlineData(1, 12044, 12236, 11378)]
    [InlineData(-1, 13652, 13844, 6218)]
    public void WaterAndLadderTopsUseSeparateCeilingAndFloorHandlers(int speed, int air, int water, int top)
    {
        X2LatePlayerWork Probe(byte tile) => X2LatePlayerWorkPlanner.Measure(
            100, 100, 100, 100, (short) speed, 0x62, 8, 0, 0xA153, (_, _) => tile);

        Assert.Equal(new X2LatePlayerWork(air, 100, 100, 0), Probe(0));
        Assert.Equal(new X2LatePlayerWork(water, 100, 100, 0), Probe(0x0D));
        Assert.Equal(Probe(0x0D), Probe(0x0E));
        Assert.Equal(speed > 0 ? new X2LatePlayerWork(top, 100, 100, 0) :
            new X2LatePlayerWork(top, 100, 95, 4), Probe(0x13));
    }

    [Fact]
    public void UnsupportedSpikesAndMudDoNotUseTheOrdinarySidePush()
    {
        foreach (byte tile in new byte[] { 0x11, 0x3E, 0x3F })
            Assert.Throws<NotSupportedException>(() =>
                X2LatePlayerWorkPlanner.Measure(100, 99, 101, 100, -256, 0x62, 8, 0, 0xA153, (_, _) => tile));
        Assert.Throws<NotSupportedException>(() =>
            X2LatePlayerWorkPlanner.Measure(100, 101, 100, 100, 256, 0x62, 8, 0, 0xA153, (_, _) => 0x3E));
    }

    [Theory]
    [InlineData(1, 151, 16738, 23652, 23806)]
    [InlineData(2, 143, 16768, 23682, 23806)]
    [InlineData(3, 151, 16672, 23568, 23788)]
    [InlineData(4, 143, 16620, 23538, 23788)]
    [InlineData(5, 155, 16828, 23872, 23874)]
    [InlineData(6, 151, 16828, 23872, 23874)]
    [InlineData(7, 147, 16828, 23872, 23874)]
    [InlineData(8, 143, 16806, 23806, 23852)]
    [InlineData(9, 155, 16758, 23848, 23874)]
    [InlineData(10, 151, 16758, 23848, 23874)]
    [InlineData(11, 147, 16758, 23848, 23874)]
    [InlineData(12, 143, 16736, 23782, 23852)]
    public void OnlyCenterProbesCanSettleOnTheTwelveSlopePrograms(byte kind, int y,
        int hit, int miss, int side)
    {
        static X2LatePlayerWork Sweep(int x, int y, Func<ushort, ushort, byte> read) =>
            X2LatePlayerWorkPlanner.Measure((ushort)(x - 3), (ushort)y, (ushort)x, (ushort)y,
                0, 0x62, 0, 0, 0xB045, read);
        bool rising = kind is <= 2 or >= 5 and <= 8;
        ushort x = (ushort)(rising ? 143 : 128);
        ushort far = (ushort)(rising ? 128 : 143);
        Assert.Equal(new X2LatePlayerWork(hit, x, (ushort)y, 4),
            Sweep(x, 153, (_, row) => row >= 160 ? kind : (byte)0));
        Assert.Equal(new X2LatePlayerWork(miss, far, 138, 0),
            Sweep(far, 138, (_, row) => row >= 160 ? kind : (byte)0));
        Assert.Equal(new X2LatePlayerWork(side, 128, 153, 0),
            Sweep(128, 153, (col, row) => col < 128 && row >= 160 ? kind : (byte)0));
        Assert.Equal(new X2LatePlayerWork(side, 143, 153, 0),
            Sweep(143, 153, (col, row) => col >= 144 && row >= 160 ? kind : (byte)0));
        foreach (byte under in new byte[] { 0x39, 0x3A })
            Assert.Equal(new X2LatePlayerWork(hit + 3958, x, (ushort)y, 4),
                Sweep(x, 154, (_, row) => row >= 176 ? under : row >= 160 ? kind : (byte)0));
    }

    [Theory]
    [InlineData(0x41)]
    [InlineData(0x39)]
    [InlineData(0x3F)]
    public void UnsupportedFloorHandlersHaveNoFallbackCost(int tile)
    {
        Assert.Throws<NotSupportedException>(() =>
            X2LatePlayerWorkPlanner.Measure(100, 99, 100, 100, -256, 0x62, 8, 0, 0xA153, (_, _) => (byte) tile));
    }

    internal static Func<ushort, ushort, byte> WireStage([CallerFilePath] string source = "") =>
        StageForeground(2, source);

    internal static Func<ushort, ushort, byte> StageForeground(byte stage, [CallerFilePath] string source = "")
    {
        using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!,
            "..", "XSharp.LevelSandbox", "Assets", "Levels", "X2", $"{stage:D2}.xlevel"));
        var data = LevelPackage.Read(stream).Entries;
        var layout = data["layouts/layouts.json"][0].GetProperty("scenes");
        var scenes = data["scenes/scenes.json"];
        var blocks = data["blocks/blocks.json"];
        var maps = data["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
        return (x, y) =>
        {
            int scene = layout[y / 256][x / 256].GetInt32();
            int block = scenes[scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            int map = blocks[block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
            return maps[map].GetProperty("collision").GetByte();
        };
    }
}
