using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;
using Control = XSharp.Engine.Players.X1ArmorCapsuleAcquisitionControl;

namespace XSharp.Tests;

public sealed class X1CapsuleAcquisitionTests
{
    [Theory]
    [InlineData(2, 525)] [InlineData(4, 821)] [InlineData(5, 645)] [InlineData(8, 663)]
    public void SourceTimersAndEveryByteInputSurviveSnapshots(int stage, int completeAt)
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/Armor/x1-capsule-acquisition-source.json")));
        var source = receipt.RootElement.GetProperty("stages").EnumerateArray().Single(s => s.GetProperty("stage").GetInt32() == stage);
        var heldInputs = new List<Keys>();
        foreach (var entry in source.GetProperty("entries").EnumerateArray())
        {
            Keys keys = entry.GetProperty("keys").EnumerateArray().Aggregate(Keys.NONE, (k, n) => k | Enum.Parse<Keys>(n.GetString()!));
            heldInputs.AddRange(Enumerable.Repeat(keys, entry.GetProperty("duration").GetInt32()));
        }
        Assert.Equal(completeAt, 525 + heldInputs.Count);
        var control = new Control(stage); var boundaries = new List<(int, Control.Boundary)>();
        int random = 0, allocations = 0; Keys last = Keys.NONE;
        for (int tick = 1; tick <= completeAt; tick++)
        {
            var copy = new Control(stage); copy.Restore(JsonSerializer.Deserialize<Control.State>(JsonSerializer.Serialize(control.Snapshot)));
            using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
            binary.WriteObject(control); bytes.Position = 0;
            var restored = Assert.IsType<Control>(binary.ReadObject()); binary.Resolve();
            var step = control.Advance(() => { allocations++; return true; }, () => { random++; return 31; });
            Assert.Equal(JsonSerializer.Serialize(step), JsonSerializer.Serialize(copy.Advance(() => true, () => 31)));
            Assert.Equal(JsonSerializer.Serialize(step), JsonSerializer.Serialize(restored.Advance(() => true, () => 31)));
            Assert.Equal(control.Snapshot, restored.Snapshot);
            if (step.Boundary != Control.Boundary.None) boundaries.Add((tick, step.Boundary));
            if (tick is >= 525 && tick < completeAt)
            {
                Keys held = heldInputs[tick - 525]; Assert.Equal(held, step.ForcedHeld); Assert.Equal(held & ~last, step.Pressed); last = held;
            }
            foreach (var particle in step.Particles) { Assert.Equal(15, particle.OffsetX); Assert.Equal(-24, particle.OffsetY); }
            if (step.PaletteResource.HasValue && tick > 1) Assert.InRange(step.PaletteResource.Value, (ushort)0x160, (ushort)0x166);
        }
        Assert.Equal(new[] { (1, Control.Boundary.BeginAcquisition), (21, Control.Boundary.BeginCharge),
            (256, Control.Boundary.CreateIncomingOverlay), (404, Control.Boundary.EndBeam),
            (434, Control.Boundary.CreateOutgoingOverlay), (464, Control.Boundary.RequestExitPose),
            (524, Control.Boundary.BeginWalkout), (completeAt, Control.Boundary.Complete) }, boundaries);
        Assert.False(control.Active); Assert.Equal(allocations, random);
    }

    [Fact]
    public void PulseFailureStopsTheBurstWithoutConsumingRandomness()
    {
        var pulse = new X1ArmorCapsulePulseControl();
        for (int i = 0; i < 7; i++) Assert.Empty(pulse.AdvanceParticles(false, () => throw new Exception(), () => throw new Exception()));
        int attempts = 0, words = 0;
        var particles = pulse.AdvanceParticles(false, () => ++attempts < 3, () => { words++; return 0; });
        Assert.Equal(3, attempts); Assert.Equal(2, words); Assert.Equal(2, particles.Count);
        Assert.All(particles, p => Assert.Equal(-16, p.OffsetX));
    }

    [Fact]
    public void InvalidStagesAndNestedStatesDoNotPartiallyReplaceTheController()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Control(3)); //Hadouken is separate.
        var control = new Control(8); var initial = control.Snapshot;
        foreach (var invalid in new[] { initial with { Stage = 9 }, initial with { Remaining = 1 },
            initial with { Phase = (Control.Phase)99 }, initial with { WalkoutEntry = 1 },
            initial with { Pulse = initial.Pulse with { GrowthStage = 0 } } })
        { Assert.ThrowsAny<ArgumentException>(() => control.Restore(invalid)); Assert.Equal(initial, control.Snapshot); }
    }
}
