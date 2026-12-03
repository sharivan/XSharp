using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;
using Control = XSharp.Engine.Players.X2ArmorCapsuleParticleControl;

namespace XSharp.Tests;

public sealed class X2CapsuleParticleTests
{
    public static IEnumerable<object[]> Cases()
    {
        for (byte growth = 0; growth < 8; growth++)
            foreach (ushort random in new ushort[] { 0, 0x7FF, 0x800, 0xFFFF })
                foreach (ushort y in new ushort[] { 618, 65520 }) yield return [growth, random, y];
    }

    [Theory, MemberData(nameof(Cases))]
    public void MotionRetirementAndRandomCallsMatchOriginalOpcodes(byte growth, ushort random, ushort y)
    {
        var source = new NativeCapsuleParticleMachine(growth, y, random, x2: true);
        var control = new Control(growth, y);
        int randomCalls = 0;
        for (int tick = 0; control.Active || !source.Removed; tick++)
        {
            Assert.True(tick < 200);
            source.Advance();
            var step = control.Advance(() => { randomCalls++; return random; });
            Assert.Equal((source.YRaw, source.Velocity, source.Removed, source.Draw),
                (control.Snapshot.YRaw, control.Snapshot.Velocity, !control.Active, step.Draw));
            Assert.Equal(source.RandomCalls, randomCalls);
            if (step.Draw) Assert.Equal((byte)12, step.Image);
            // Every update must resume identically in both binary and JSON saves.
            using var stream = new MemoryStream(); using var serializer = new BinarySerializer(stream);
            serializer.WriteObject(control); stream.Position = 0;
            var binary = Assert.IsType<Control>(serializer.ReadObject()); serializer.Resolve();
            Assert.Equal(control.Snapshot, binary.Snapshot);
            var json = new Control(growth, y);
            json.Restore(JsonSerializer.Deserialize<Control.State>(JsonSerializer.Serialize(control.Snapshot)));
            Assert.Equal(binary.Advance(() => random), json.Advance(() => random));
            Assert.Equal(binary.Snapshot, json.Snapshot);
        }
        Assert.Equal(1, randomCalls);
    }

    [Fact]
    public void InvalidSnapshotsAreRejectedWithoutChangingTheParticle()
    {
        var control = new Control(1, 200); var before = control.Snapshot;
        Assert.Throws<ArgumentOutOfRangeException>(() => new Control(8, 200));
        Assert.Throws<ArgumentException>(() => control.Restore(before with { YRaw = -1 }));
        Assert.Throws<ArgumentException>(() => control.Restore(before with { YRaw = 1 << 24 }));
        Assert.Throws<ArgumentException>(() => control.Restore(before with { TargetY = 0 }));
        Assert.Throws<ArgumentException>(() => control.Restore(before with { Phase = (Control.Phase)99 }));
        Assert.Equal(before, control.Snapshot);
    }

}
