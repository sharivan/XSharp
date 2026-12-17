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
        control.Initialize((AclandaProjectileKind) initial[3], new Vector(FixedSingle.FromSubpixels(initial[7]), FixedSingle.FromSubpixels(initial[8])), false, Vector.NULL_VECTOR);
        foreach (var row in rows)
        {
            Assert.Equal(row[3], (int) control.Kind);
            Assert.True(control.Step(true, row[4], row[5], (byte) row[6]).Alive);
            int[] observed = [(control.Origin.X.RawValue >> 8) & 0xFFFFFF, (control.Origin.Y.RawValue >> 8) & 0xFFFFFF,
                control.VelocityX, control.VelocityY, control.Routine, control.Timer, control.FlashRemaining,
                control.Animation.Remaining, control.Animation.Flags, control.Animation.Frame, control.Animation.ScriptAddress];
            Assert.True(row[7..].SequenceEqual(observed),
                $"Projectile case {caseId}, frame {row[1]}: expected {string.Join(',', row[7..])}, got {string.Join(',', observed)}.");
        }
    }

    [Theory]
    [InlineData(AclandaProjectileKind.NarrowBody)]
    [InlineData(AclandaProjectileKind.WideBody)]
    public void ParentLossCancelsTheDelayedProjectileBeforeItMoves(AclandaProjectileKind kind)
    {
        var control = new AclandaProjectileControl();
        control.Initialize(kind, (1000, 100), false, Vector.NULL_VECTOR);
        Assert.False(control.Step(false, 900, 0, 0).Alive);
        Assert.Equal(new Vector(1000, 100), control.Origin);
    }

    [Theory]
    [InlineData(AclandaProjectileKind.NarrowBody, 0)]
    [InlineData(AclandaProjectileKind.WideBody, 2)]
    [InlineData(AclandaProjectileKind.BallisticHead, 4)]
    public void NamedSnapshotPreservesAttackAndRemainingTrajectory(AclandaProjectileKind kind, int originalCode)
    {
        Assert.Equal(originalCode, (int) kind);
        var controller = new AclandaProjectileControl();
        controller.Initialize(kind, (1000, 100), true, (4, -2));
        for (byte tick = 0; tick < 10; tick++)
            Assert.True(controller.Step(true, 900, 0, tick).Alive);

        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteSnapshotHeader();
        serializer.WriteObject(controller);
        stream.Position = 0;
        Assert.True(serializer.ReadSnapshotHeader());
        var restored = Assert.IsType<AclandaProjectileControl>(serializer.ReadObject());
        Assert.Equal(kind, restored.Kind);
        for (byte tick = 10; tick < 120; tick++)
        {
            var step = controller.Step(true, 900, 0, tick);
            Assert.Equal(step, restored.Step(true, 900, 0, tick));
            Assert.Equal(controller.Origin, restored.Origin);
            Assert.Equal(controller.Animation.ScriptAddress, restored.Animation.ScriptAddress);
            if (!step.Alive) return;
        }
        Assert.Fail("Projectile outlived its camera bounds or flash timer.");
    }

    [Fact]
    public void BallisticHeadShotAppliesGravityOnItsInitializationUpdateAndRestores()
    {
        var control = new AclandaProjectileControl();
        control.Initialize(AclandaProjectileKind.BallisticHead, (1000, 100), true, (4, -2));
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
