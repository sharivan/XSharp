using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class AclandaProjectileTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void DelayedLaunchExpansionAndFlightMatchBothOriginalProjectiles(int caseId)
    {
        string directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        string text = File.ReadAllText(Path.Combine(directory, "aclanda-projectiles-gap.csv")).Replace("\r\n", "\n");
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "aclanda-projectiles-source.json")));
        Assert.Equal(source.RootElement.GetProperty("fixture_sha256").GetString(), Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))));
        var rows = text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1)
            .Select(line => line.Split(',').Select(int.Parse).ToArray()).Where(row => row[0] == caseId).ToArray();
        var initial = rows[0];
        var control = new AclandaProjectileControl();
        control.Initialize((byte) initial[3], new Vector(FixedSingle.FromSubpixels(initial[7]), FixedSingle.FromSubpixels(initial[8])), false, Vector.NULL_VECTOR);
        foreach (var row in rows)
        {
            Assert.True(control.Step(true, row[4], row[5], (byte) row[6]).Alive);
            int[] observed = [(control.Origin.X.RawValue >> 8) & 0xFFFFFF, (control.Origin.Y.RawValue >> 8) & 0xFFFFFF,
                control.VelocityX, control.VelocityY, control.Routine, control.Timer, control.FlashRemaining,
                control.Animation.Remaining, control.Animation.Flags, control.Animation.Frame, control.Animation.ScriptAddress];
            Assert.True(row[7..].SequenceEqual(observed),
                $"Projectile case {caseId}, frame {row[1]}: expected {string.Join(',', row[7..])}, got {string.Join(',', observed)}.");
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public void ParentLossCancelsTheDelayedProjectileBeforeItMoves(byte subtype)
    {
        var control = new AclandaProjectileControl();
        control.Initialize(subtype, (1000, 100), false, Vector.NULL_VECTOR);
        Assert.False(control.Step(false, 900, 0, 0).Alive);
        Assert.Equal(new Vector(1000, 100), control.Origin);
    }

    [Fact]
    public void BallisticHeadShotAppliesGravityOnItsInitializationUpdateAndRestores()
    {
        var control = new AclandaProjectileControl();
        control.Initialize(4, (1000, 100), true, (4, -2));
        Assert.True(control.Step(false, 900, 0, 0).Alive);
        Assert.Equal(new Vector(1004, 98.25), control.Origin);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(control);
        stream.Position = 0;
        var restored = (AclandaProjectileControl) serializer.ReadObject();
        for (int index = 0; index < 40; index++)
        {
            Assert.Equal(control.Step(true, 900, 0, (byte) index), restored.Step(true, 900, 0, (byte) index));
            Assert.Equal(control.Origin, restored.Origin);
        }
    }
}
