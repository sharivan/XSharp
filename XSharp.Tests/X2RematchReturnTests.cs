using XSharp.Engine;
using XSharp.Engine.Games;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2RematchReturnTests
{
    [Theory]
    [InlineData(10)]
    [InlineData(36)]
    [InlineData(74)]
    [InlineData(157)]
    [InlineData(162)]
    public void SnapshotKeepsTheSameMenuAndPendingVisit(int elapsed)
    {
        var level = X2SelectedStageTests.Level(12);
        var manager = new CampaignGameManager("continue", [level], level.Id);
        var screen = new X2RematchReturn();
        static Keys Edge(int t) => t == 157 ? Keys.JUMP : Keys.NONE;
        for (int t = 0; t < elapsed; t++)
            screen.Advance(manager, Keys.START, Edge(t), () => 0x3B98);
        using var stream = new MemoryStream();
        using var writer = new XSharp.Serialization.BinarySerializer(stream);
        writer.WriteValue(typeof(X2RematchReturn), screen);
        stream.Position = 0;
        var copy = Assert.IsType<X2RematchReturn>(writer.ReadValue(typeof(X2RematchReturn)));
        for (int t = elapsed; t <= 206; t++)
        {
            screen.Advance(manager, Keys.START, Edge(t), () => throw new InvalidOperationException());
            copy.Advance(manager, Keys.START, Edge(t), () => throw new InvalidOperationException());
            Assert.Equal(screen.Password, copy.Password);
            Assert.Equal(screen.Brightness, copy.Brightness);
            Assert.Equal(screen.Selector?.Phase, copy.Selector?.Phase);
            Assert.Equal(screen.Selector?.Map.Position, copy.Selector?.Map.Position);
            Assert.Equal(screen.Selector?.Handoff, copy.Selector?.Handoff);
        }
        Assert.Equal(5, copy.Selector!.Handoff!.Value.Stage);
    }

    // Same six CPU displays as test_x2_return_password.py. The values
    // are the state after the single random draw made at $00:F043.
    [Theory]
    [InlineData(0x3B98, 0, 0, false, 0, 0, 0, "7561385435248281")]
    [InlineData(0x2974, 0xEF, 0xAB, true, 0x82, 0x87, 0x88, "2756885648227782")]
    [InlineData(2, 0x33, 0x28, true, 4, 5, 6, "1568424422878656")]
    [InlineData(0, 0xFF, 0xFF, true, 128, 128, 128, "8377814368227651")]
    [InlineData(1, 0x80, 1, false, 0, 0x82, 8, "3511686884646251")]
    [InlineData(3, 0x10, 3, false, 3, 0, 128, "6755126231846246")]
    public void AllCellsIncludeCollectedPartsAndTankFlags(ushort random, byte gear, byte hearts, bool move,
        byte agile, byte serges, byte violen, string expected)
    {
        Assert.Equal(expected, X2RematchReturn.Display(gear, hearts, move, new(agile, serges, violen), random));
    }

    [Theory]
    [InlineData(Keys.START)]
    [InlineData(Keys.JUMP)]
    [InlineData(Keys.SHOT)]
    [InlineData(Keys.WEAPON)]
    [InlineData(Keys.DASH)]
    public void FadeUsesEntirePairsAndOnlyTheSelectorRequiresANewPress(Keys held)
    {
        var level = X2SelectedStageTests.Level(12);
        var manager = new CampaignGameManager("password", [level], level.Id);
        var menu = new X2RematchReturn();
        int draws = 0;
        ushort Next() { draws++; return 0x3B98; }
        for (int t = 0; t <= 34; t++)
        {
            menu.Advance(manager, held, Keys.NONE, Next);
            Assert.Equal(t == 0 ? (byte?)0x1E : null, menu.Command);
            Assert.Equal(t < 4 ? 0 : System.Math.Min(15, (t - 4) / 2 + 1), menu.Brightness);
            Assert.Equal(t == 34, menu.AcceptsInput);
            Assert.False(menu.Finished);
            Assert.Equal("7561385435248281", menu.Password);
        }
        for (int t = 0; t < 12; t++)
        {
            menu.Advance(manager, Keys.MOVEMENT_KEYS | Keys.SELECT | Keys.LWS | Keys.RWS, Keys.START, Next);
            Assert.True(menu.AcceptsInput);
        }
        for (int t = 0; t < 34; t++)
        {
            menu.Advance(manager, held, Keys.NONE, Next);
            Assert.False(menu.AcceptsInput);
            Assert.Equal(System.Math.Max(0, 15 - (t + 1) / 2), menu.Brightness);
            Assert.Null(menu.Selector);
        }

        // $00:96D1 at t=0, fresh confirmation t=88, stage handoff t=137.
        for (int t = 0; t <= 137; t++)
        {
            menu.Advance(manager, held, t == 88 ? Keys.START : Keys.NONE, Next);
            var map = Assert.IsType<X2StageSelectControl>(menu.Selector);
            Assert.Equal(t == 0 ? (byte?)0x23 : null, menu.Command);
            if (t < 87) Assert.True(map.Phase < 10);
            if (t == 87) Assert.Equal((10, 63), ((int)map.Phase, (int)map.Cursor));
            if (t == 88) Assert.Equal(12, map.Phase);
            if (t < 137) Assert.Null(map.Handoff);
            else Assert.Equal(new X2StageHandoff(5, 0, 63, true, default), map.Handoff);
        }
        Assert.Equal(1, draws);
    }
}
