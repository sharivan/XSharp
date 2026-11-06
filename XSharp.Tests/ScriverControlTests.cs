using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Engine.Entities.Enemies;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class ScriverControlTests
{
    [Theory]
    [InlineData(0)] [InlineData(1)]
    public void GroundControlMatchesOriginalLandingWaitJumpPreparationAndDrillEntry(int caseId)
    {
        string fixture = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "scriver-control-gap.csv");
        string csv = File.ReadAllText(fixture).Replace("\r\n", "\n");
        using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "x2-enemy-component-source.json")));
        Assert.Equal(metadata.RootElement.GetProperty("hashes").GetProperty("scriver-control-gap.csv").GetString(),
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(csv))));
        var rows = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1)
            .Select(line => line.Split(',').Select(int.Parse).ToArray()).Where(row => row[0] == caseId).ToArray();
        Assert.Equal(caseId == 0 ? 67 : 37, rows.Length);
        var control = new ScriverControl(); var initial = rows[0];
        int x = initial[8], y = initial[9];
        control.ResetAfterLanding((ushort)x, initial[17] != 0, (short)initial[11]);
        for (int index = 0; index < rows.Length; index++)
        {
            var row = rows[index];
            bool Touches(ushort definition)
            {
                int cx = definition == 0xC14D ? -24 : -31;
                if (control.FacingRight) cx = -cx;
                int cy = definition == 0xC14D ? -6 : 0;
                int hw = definition == 0xC14D ? 24 : 1, hh = definition == 0xC14D ? 18 : 3;
                return System.Math.Abs(x + cx - row[2] - row[4]) < hw + row[6] &&
                    System.Math.Abs(y + cy - row[3] - row[5]) < hh + row[7];
            }
            if (index != 0)
            {
                var action = control.Step(x, y, row[2], row[3], true, Touches);
                Assert.False(action.Move); x += action.OffsetX; y += action.OffsetY;
            }
            int[] observed = [(int)control.Mode, control.Substate, control.IdleTimer, control.FacingClock, control.CanFace,
                control.FacingRight ? 1 : 0, control.DrillTipContact ? 1 : 0, control.CollisionDefinition,
                control.Animation.Remaining, control.Animation.Flags, control.Animation.Frame, control.Animation.ScriptAddress];
            Assert.True(row[12..].SequenceEqual(observed),
                $"Native Scriver frame {row[1]}: expected {string.Join(',', row[12..])}; got {string.Join(',', observed)}.");
            Assert.Equal((row[8], row[9], row[10], row[11]), (x, y, (int)control.VelocityX, (int)control.VelocityY));
        }
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void JumpWaitsForTheOriginalMotionMarkerThenStartsItsWorldSweepNextUpdate(bool right)
    {
        var control = new ScriverControl(); control.ResetAfterLanding(5552, right, -128);
        int playerX = right ? 5700 : 5400;
        for (int frame = 488; frame <= 554; frame++)
        {
            var action = control.Step(5552, 83, playerX, 0, true, _ => false);
            Assert.False(action.Move);
            Assert.Equal(frame == 554 ? (right ? 10 : -10) : 0, action.OffsetX);
            Assert.Equal(frame == 554 ? -6 : 0, action.OffsetY);
            if (frame >= 534) Assert.Equal(1280, control.VelocityY);
        }
        Assert.True(control.Step(5552, 83, playerX, 0, true, _ => false).Move);
        Assert.Throws<InvalidOperationException>(() => control.Step(5552, 83, playerX, 0, true, _ => false));
    }

    [Fact]
    public void SaveRestoresAPendingSweepAndTheLandingTransitionRetainsIncomingSpeed()
    {
        var control = new ScriverControl(); control.Reset(1000, false, 0);
        Assert.True(control.Step(1000, 88, 800, 0, true, _ => false).Move);
        using var stream = new MemoryStream(); using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(control); stream.Position = 0;
        var restored = (ScriverControl)serializer.ReadObject();
        foreach (var value in new[] { control, restored })
        {
            value.CompleteMotion(1000, 800, 0, -64, 0);
            Assert.Equal(ScriverMode.Airborne, value.Mode);
            Assert.True(value.Step(1000, 83, 800, 0, true, _ => false).Move);
            value.CompleteMotion(1000, 800, 0, -128, 4);
            Assert.Equal(ScriverMode.Landing, value.Mode);
            Assert.Equal(-128, value.VelocityY);
            Assert.Equal(5, value.Animation.Remaining);
        }
        Assert.Equal(control.Animation.ScriptAddress, restored.Animation.ScriptAddress);
    }

    [Theory]
    [InlineData(95, 31, 2)] [InlineData(96, 31, 0)] [InlineData(95, 32, 0)]
    public void AlternateSubtypeUsesOriginalProximityBoundaries(int dx, int dy, int substate)
    {
        var control = new ScriverControl(); control.Reset(1000, false, 1);
        control.Step(1000, 200, 1000 - dx, 200 - dy, true, _ => false);
        Assert.Equal(substate, control.Substate);
    }
}
