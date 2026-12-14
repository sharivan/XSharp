using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class IntroMovieEnemyTests
{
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
        CheckRetirement(0xE68, 202, 5778);
        CheckRetirement(0xEA8, 222, 5807);

        void CheckRetirement(int slot, int frame, int left)
        {
            var (body, last, contact, _) = bodies[slot];
            Assert.Equal(349 + frame, last + 1);
            Assert.Equal(8, body.Phase);
            body.Advance(default, contact); // Phase 8 retains its aim.
            body.UpdateViewport(left, 256);
            Assert.False(body.Alive);
        }
    }
}
