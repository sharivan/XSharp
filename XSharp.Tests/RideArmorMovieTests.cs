using System.Text.Json;
using XSharp.Engine;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class RideArmorTests
{
    [Fact]
    public void RideArmorControllerFollowsMovieOpeningWithExplicitNativeContactAssistance()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/X1/ride-armor-movie-control.json")));
        var rows = document.RootElement.GetProperty("Frames").EnumerateArray().ToArray();
        var c = Ready();
        Keys previous = Keys.NONE;
        bool enteringLand = false;
        for (int i = 1; i < rows.Length; i++)
        {
            var row = rows[i];
            int contacts = rows[i - 1].GetProperty("Contacts").GetInt32();
            Keys held = (Keys) row.GetProperty("Input").GetInt32();
            // $80:9107 increments $0B9C once per gameplay update. Movie frame 373
            // holds this clock immediately after the igloo map rewrite.
            // This is declared reference assistance, not autonomous SNES lag emulation.
            if (row.GetProperty("LogicCounter").GetInt32() != rows[i - 1].GetProperty("LogicCounter").GetInt32())
            {
                var previousState = c.State;
                c.Step(held, held & ~previous, (contacts & 4) != 0, (contacts & 8) != 0, (contacts & 3) != 0);
                Assert.Equal(enteringLand, c.LandingThisFrame);
                enteringLand = previousState != RideArmorState.Land && c.State == RideArmorState.Land;
                previous = held;
            }
            int frame = row.GetProperty("Frame").GetInt32();
            Assert.True((int) c.State == row.GetProperty("State").GetInt32(), $"Frame {frame}: native state {row.GetProperty("State")}, actual {c.State}");
            Assert.True(c.Animation.Frame == row.GetProperty("FrameIndex").GetInt32(), $"Frame {frame}: native pose {row.GetProperty("FrameIndex")}, actual {c.Animation.Frame}");
        }
    }
}
