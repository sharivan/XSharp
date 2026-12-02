using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Physics.Tests;

public sealed class X2VerticalTraceTests
{
    private static readonly string Root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
    private sealed record Sample(int Frame, bool Held, int X, int Y, int Vx, int Vy, int Gravity, int State, int Substate);

    private static Sample[] Rows(string name)
    {
        return File.ReadLines(Path.Combine(Root, name)).Skip(1)
        .Select(line => line.Split(',').Select(value => int.Parse(value, CultureInfo.InvariantCulture)).ToArray())
        .Select(row => new Sample(row[0], row[1] != 0, row[2], row[3], row[4], row[5], row[6], row[7], row[8])).ToArray();
    }

    [Fact]
    public void FixtureProvenanceAndAllCaptureHashesMatch()
    {
        using var capture = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "capture.json")));
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", capture.RootElement.GetProperty("rom_sha1").GetString());
        Assert.Equal("Snes9x", capture.RootElement.GetProperty("core").GetString());
        foreach (var file in capture.RootElement.GetProperty("files_sha256").EnumerateObject())
            Assert.Equal(file.Value.GetString(), Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(Root, file.Name)))));
    }

    [Theory]
    [InlineData("jump-01.csv")]
    [InlineData("jump-02.csv")]
    [InlineData("jump-03.csv")]
    [InlineData("jump-08.csv")]
    [InlineData("jump-22.csv")]
    [InlineData("jump-60.csv")]
    public void GroundJumpMatchesOriginalUnobstructedPositionAndSpeedEveryFrame(string name)
    {
        using var capture = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "capture.json")));
        int lastFrame = capture.RootElement.GetProperty("cases").GetProperty(name).GetProperty("last_free_frame").GetInt32();
        var rows = Rows(name);
        var profile = PlayerPhysicsProfile.MegaManX2;
        FixedSingle y = FixedSingle.FromSubpixels(rows[0].Y), velocity = 0;
        foreach (var row in rows.Where(row => row.Frame >= 0 && row.Frame <= lastFrame))
        {
            var action = GroundJumpPhysics.GetAction(row.Frame + 1, row.Held, profile.PrepareGroundJumpImpulse);
            if (action is GroundJumpAction.Prepare or GroundJumpAction.Launch)
                velocity = -profile.JumpSpeed;
            if (action == GroundJumpAction.Release && velocity < 0)
                velocity = 0;
            if (action != GroundJumpAction.Prepare)
            {
                velocity = VerticalPhysics.Integrate(velocity, profile.Gravity, profile.MaximumFallSpeed);
                y += velocity;
            }
            Assert.True(row.Y == (y.RawValue >> 8), $"{name} frame {row.Frame}: position {y.RawValue >> 8} != original {row.Y}");
            Assert.Equal(-row.Vy, velocity.RawValue >> 8);
            Assert.Equal(rows[0].X, row.X);
        }
    }

    [Fact]
    public void LongFallMatchesAll65OriginalUpdatesIncludingTerminalSpeed()
    {
        var rows = Rows("fall.csv");
        FixedSingle y = FixedSingle.FromSubpixels(rows[0].Y), velocity = -FixedSingle.FromSubpixels(rows[0].Vy);
        var profile = PlayerPhysicsProfile.MegaManX2;
        Assert.Equal(66, rows.Length);
        foreach (var row in rows.Skip(1))
        {
            velocity = VerticalPhysics.Integrate(velocity, profile.Gravity, profile.MaximumFallSpeed);
            y += velocity;
            Assert.Equal(row.Y, y.RawValue >> 8);
            Assert.Equal(-row.Vy, velocity.RawValue >> 8);
        }
        Assert.Equal(-1472, rows[^1].Vy);
    }

    [Fact]
    public void SingleUpdateTapIsCancelledBeforeAnyUpwardDisplacement()
    {
        var rows = Rows("jump-01.csv");
        Assert.Equal(1363, rows[1].Vy);
        Assert.Equal(rows[0].Y, rows[1].Y);
        Assert.Equal(-64, rows[2].Vy);
        Assert.True(rows[2].Y > rows[1].Y);
        Assert.Equal(GroundJumpAction.Release, GroundJumpPhysics.GetAction(2, false, PlayerPhysicsProfile.MegaManX2.PrepareGroundJumpImpulse));
        Assert.Equal(GroundJumpAction.Launch, GroundJumpPhysics.GetAction(2, false, PlayerPhysicsProfile.Legacy.PrepareGroundJumpImpulse));
    }
}
