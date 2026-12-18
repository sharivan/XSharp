using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class IntroMovieEnemyTests
{
    [Theory]
    [InlineData(0xE68, "0108000056B015D3400136008DFB8180002B0401ACCA5984D000CC0066FF141AC2D0AF1540010101030013040000350000001B0A000004F01500000100010000", 201)]
    [InlineData(0xEA8, "0106000080C215B03D01360092FB8100002B0401A6CA5982D000DA00B300141AC2D0C2153D010102030FEB00000000000000000A070004001630003007000000", 221)]
    public void ActiveJammingerContinuesFromTascarSnapshot(int address, string hex, int expectedUpdates)
    {
        var record = Convert.FromHexString(hex);
        var control = X1JammingerControl.FromActiveRecord(record);
        int updates = 0;
        foreach (var line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "jamminger.csv")).Skip(1))
        {
            int[] row = Array.ConvertAll(line.Split(','), int.Parse);
            if (row[0] <= 349 || row[1] != address) continue;
            Vector Position(int i) => new(FixedSingle.FromSubpixels(row[i]), FixedSingle.FromSubpixels(row[i + 1]));
            control.Advance(Position(2), false);
            control.UpdateViewport(row[12], row[13]);
            Assert.True(control.Alive);
            Assert.Equal(Position(6), control.Origin);
            Assert.Equal(row[8], control.Horizontal);
            Assert.Equal(row[9], control.Upward);
            Assert.Equal(row[4], control.Phase);
            Assert.Equal(row[5], control.Subphase);
            Assert.Equal(row[10], control.Animation.Frame);
            updates++;
        }
        Assert.Equal(expectedUpdates, updates);
        record[0x14] = 0xFF;
        Assert.Throws<ArgumentException>(() => X1JammingerControl.FromActiveRecord(record));
    }

    [Fact]
    public void JammingerAreaReplaysEveryActiveBodyFromItsAllocation()
    {
        var bodies = new Dictionary<int, (X1JammingerControl Control, int Frame, bool Contact, Vector Spawn)>();
        int placements = 0, updates = 0;
        foreach (string line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "jamminger.csv")).Skip(1))
        {
            var row = Array.ConvertAll(line.Split(','), int.Parse);
            int frame = row[0], slot = row[1];
            Vector Position(int i) => new(FixedSingle.FromSubpixels(row[i]), FixedSingle.FromSubpixels(row[i+1]));
            if (row[4] == 0)
            {
                bodies[slot] = (new(), frame, false, Position(6));
                placements++;
                continue;
            }

            var (body, last, contact, spawn) = bodies[slot];
            Assert.Equal(last + 1, frame);
            if (body.Phase == 0)
                body.Initialize(spawn);
            else
                body.Advance(Position(2), contact);

            Assert.True(body.Origin == Position(6) && body.Horizontal == row[8] && body.Upward == row[9] &&
                body.Phase == row[4] && body.Subphase == row[5] && body.Animation.Frame == row[10],
                $"Expected {line}, actual {body.Origin} v={body.Horizontal},{body.Upward} phase={body.Phase}/{body.Subphase} image={body.Animation.Frame}");
            body.UpdateViewport(row[12], row[13]);
            Assert.True(body.Alive, $"Retired too early at {frame} in slot {slot}");
            bodies[slot] = (body, frame, row[11] != 0, spawn);
            updates++;
        }
        Assert.Equal(5, placements);
        Assert.Equal(632, updates);

        // First absent frames in TAScar. The actor runs before the camera scroll.
        CheckRetirement(0xE68, 202, 5778, 78, 87);
        CheckRetirement(0xEA8, 222, 5807, 212, 6);

        void CheckRetirement(int slot, int frame, int left, int xFraction, int yFraction)
        {
            var (body, last, contact, _) = bodies[slot];
            Assert.Equal(349 + frame, last + 1);
            Assert.Equal(8, body.Phase);
            body.Advance(default, contact); // Phase 8 retains its aim.
            body.UpdateViewport(left, 256);
            Assert.False(body.Alive);
            // The final movement on the offscreen tick survives in the freed enemy slot.
            Assert.Equal(FixedSingle.FromSubpixels(xFraction), body.Origin.X - body.Origin.X.Floor());
            Assert.Equal(FixedSingle.FromSubpixels(yFraction), body.Origin.Y - body.Origin.Y.Floor());
        }
    }
}
