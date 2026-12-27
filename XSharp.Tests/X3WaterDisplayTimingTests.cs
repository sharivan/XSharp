using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // X3 USA, BSNESv115+, linux-x3-water.json in research revision 21134b24.
    // Compare HDMA bounds and BG3 register timing independently of texels.
    private Probe PrepareX3WaterDisplay()
    {
        var player = SolidPlayer("x3");
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        LoadX3Water(4);
        Assert.Equal(960, X3WaterAt(2432, 512, (2560, 640)));
        return player;
    }

    private static (int FirstInterior, int ColumnZeroRows) X3WaterScreenRows(WaterWindow? screen, int height = 224)
    {
        if (screen is not { } window) return (-1, 0);
        Span<WaterWindow> bands = stackalloc WaterWindow[3];
        int count = BaseEngine.ProjectX3WaterWindow(bands, window, 0, 0, 256, height);
        int first = -1, zeroRows = 0;
        foreach (var band in bands[..count])
        {
            if (band.Right > 1 && first < 0) first = band.Top;
            if (band.Left == 0) zeroRows += band.Bottom - band.Top;
        }
        return (first, zeroRows);
    }

    [Theory]
    [InlineData(2555, 733, 2557, 740,    0, -220,  -1)] // 1382
    [InlineData(2557, 740, 2559, 745, -220, -215, 220)] // 1383
    [InlineData(2559, 745, 2560, 751, -215, -209, 215)] // 1384
    [InlineData(2560, 827, 2560, 828, -133, -132, 133)] // 1424
    [InlineData(2560, 831, 2560, 832, -129, -128, 129)] // 1428
    [InlineData(2560, 832, 2560, 833, -128, -127, 128)] // 1429
    [InlineData(2560, 869, 2560, 870,  -91,  -90,  91)] // 1466
    [InlineData(2560, 870, 2560, 871,  -90,  -89,  90)] // 1467
    public void X3WaterDisplayShowsThePublishedWindowAndPriorScrollAtTheEntrance(
        int priorX, int priorY, int x, int y, int displayV, int shadowV, int firstInterior)
    {
        var player = PrepareX3WaterDisplay();
        engine.LatchWaterDisplay();
        Assert.Equal(960, X3WaterAt(priorX, priorY, (2681, 960)));
        engine.SubmitWaterScroll();
        Assert.Null(player.DisplayedWaterWindow);
        Assert.Null(player.DisplayedWaterScroll);

        engine.LatchWaterDisplay();
        Assert.Equal(960, X3WaterAt(x, y, (2681, 960)));
        engine.SubmitWaterScroll();
        Assert.Equal(new WaterScroll(priorX, displayV), player.DisplayedWaterScroll);
        Assert.Equal(new WaterScroll(x, shadowV), player.SubmittedWaterScroll);
        Assert.Equal((firstInterior, 224), X3WaterScreenRows(player.DisplayedWaterWindow));
        Assert.Equal((-shadowV, 224), X3WaterScreenRows(player.SubmittedWaterWindow));
        Assert.Equal(960, engine.CurrentWaterSurface);
    }

    [Fact]
    public void X3WaterDisplayRetainsTheScreenEdgeAcrossCameraMotionAndSnapshotNotification()
    {
        var player = PrepareX3WaterDisplay();
        X3WaterAt(2368, 832, (2496, 960));
        engine.SubmitWaterScroll();
        engine.LatchWaterDisplay();
        X3WaterAt(2381, 848, (2509, 960));
        engine.SubmitWaterScroll();

        // The left edge lives in the table, independent of the current camera.
        // A restore notification must not promote the pending pair a second time.
        ((IEntitySnapshotListener)player).OnSnapshotRestored();
        Assert.Equal(new WaterWindow(128, 2496, 128, 704), player.DisplayedWaterWindow);
        Assert.Equal(new WaterWindow(115, 2483, 112, 688), player.SubmittedWaterWindow);
        Assert.Equal(new WaterScroll(2368, -128), player.DisplayedWaterScroll);
        Assert.Equal(new WaterScroll(2381, -112), player.SubmittedWaterScroll);
        Assert.Equal((128, 128), X3WaterScreenRows(player.DisplayedWaterWindow));
        engine.LatchWaterDisplay();
        Assert.Equal((112, 112), X3WaterScreenRows(player.DisplayedWaterWindow));
    }

    [Fact]
    public void X3WaterDisplayDelaysTheDrainTableButRetiresTheLayerOnTheCurrentVisit()
    {
        var (player, door) = PrepareX3Drain();
        engine.LatchWaterDisplay();
        Assert.Equal(960, X3WaterAt(4608, 1280, (4635.09375, 1455)));
        engine.SubmitWaterScroll();
        Assert.Equal(new WaterScroll(4352, -240), player.DisplayedWaterScroll);
        Assert.Equal(512, player.SubmittedWaterWindow?.Right); // Restricted through 4740.
        int columnOnly = 0;
        for (int frame = 4741; frame <= 4995; frame++)
        {
            engine.LatchWaterDisplay();
            if (frame == 4741) door.OnEndClosing();
            else door.AdvanceHold();
            engine.AdvanceX3WaterGate();
            engine.SubmitWaterScroll();
            int dt = frame - 4741;
            int first = dt <= 1 ? 0 : dt <= 224 ? dt - 1 : -1;
            if (first < 0) columnOnly++;
            int displayed = dt <= 1 ? -240 : -System.Math.Min(223, dt - 1);
            int shadow = dt == 0 ? -240 : -System.Math.Min(223, dt);
            Assert.Equal(new WaterScroll(dt == 0 ? 4352 : 4608, displayed), player.DisplayedWaterScroll);
            Assert.Equal(new WaterScroll(4608, shadow), player.SubmittedWaterScroll);
            Assert.Equal((first, 224), X3WaterScreenRows(player.DisplayedWaterWindow));
            Assert.Equal((dt < 224 ? dt : -1, 224), X3WaterScreenRows(player.SubmittedWaterWindow));
            Assert.Equal(960, engine.CurrentX3WaterReference);
        }
        Assert.Equal(30, columnOnly); // 4966..4995. The CPU has 31 visits without an interior.

        engine.LatchWaterDisplay(); // 4996
        door.AdvanceHold();
        engine.AdvanceX3WaterGate();
        engine.SubmitWaterScroll();
        Assert.Null(engine.CurrentX3WaterReference);
        Assert.Null(engine.CurrentWaterSurface);
        Assert.Null(player.SubmittedWaterWindow);
        Assert.Equal(new WaterScroll(4608, -223), player.SubmittedWaterScroll);
        // The old table alone still admits all 224 rows. This capture's
        // $39:B826 write at V=43/H=168 cuts it after row 42. Project only
        // that prefix here. The engine does not measure a PPU beam position.
        Assert.Equal((-1, 224), X3WaterScreenRows(player.DisplayedWaterWindow));
        Assert.Equal((-1, 43), X3WaterScreenRows(player.DisplayedWaterWindow, 43));

        engine.LatchWaterDisplay(); // 4997
        Assert.Null(player.DisplayedWaterWindow);
        Assert.Equal((-1, 0), X3WaterScreenRows(player.DisplayedWaterWindow));
    }
}
