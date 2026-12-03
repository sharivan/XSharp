using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;
using Control = XSharp.Engine.Players.X2ArmorCapsuleAcquisitionControl;

namespace XSharp.Tests;

public sealed class X2CapsuleAcquisitionTests
{
    public static IEnumerable<object[]> Routes => from stage in new[] { 1, 6, 7, 8 }
        from available in Enumerable.Range(0, 5) from overlay in new[] { false, true } select new object[] { stage, available, overlay };
    [Theory]
    [MemberData(nameof(Routes))]
    public void EveryUpdateMatchesTheActualSourceInstructionsIncludingPoolFailure(int stage, int available, bool overlay)
    {
        var native = new NativeX2CapsuleAcquisitionMachine(stage);
        var control = new Control(stage);
        int random = 0, attempts = 0;
        for (int tick = 1; tick <= 1000; tick++)
        {
            int burstAttempt = 0;
            var step = control.Advance(() => { attempts++; return burstAttempt++ < available; },
                () => NativeX2CapsuleAcquisitionMachine.RandomWord(++random));
            native.Advance(available, overlay);
            Assert.Equal((byte)((int)control.Snapshot.Phase * 2), native.Substate);
            Assert.Equal(control.Snapshot.Remaining, native.Remaining);
            Assert.Equal(random, native.RandomCalls); Assert.Equal(attempts, native.AllocationAttempts);
            Assert.Equal(step.Particles, native.Particles);
            if (tick >= 21) Assert.Equal(control.Snapshot.Pulse, native.Pulse);
            Assert.Equal(step.PaletteResource, native.Palettes.Count == 0 ? null : (ushort?)native.Palettes[0]);
            Assert.Equal(step.SoundCommand, native.Sounds.Count == 0 ? null : (byte?)native.Sounds[0]);
            Assert.Equal(step.Boundary switch { Control.Boundary.CreateIncomingOverlay => 0,
                Control.Boundary.CreateOutgoingOverlay => 1, _ => (int?)null }, native.Overlay);
            if (step.Boundary == Control.Boundary.EndBeam)
                Assert.Equal(new[] { 0x162, 0x100 }, native.Palettes); // body bank, then original player/weapon bank
            if (step.ForcedHeld is { } held && tick > 1)
            {
                Assert.Equal(FromNative(native.Held), held); Assert.Equal(FromNative(native.Pressed), step.Pressed);
                Assert.Equal(control.Snapshot.WalkoutRemaining, native.WalkoutRemaining);
            }
            if (tick % 71 == 0)
            {
                using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
                binary.WriteObject(control); bytes.Position = 0;
                var restored = Assert.IsType<Control>(binary.ReadObject()); binary.Resolve();
                Assert.Equal(control.Snapshot, restored.Snapshot); control = restored;
            }
            if (!control.Active)
            {
                Assert.Equal(stage switch { 1 => 655, 6 => 578, 7 => 653, _ => 815 }, tick);
                return;
            }
        }
        Assert.Fail("X2 source route did not reach completion.");
    }
    private static Keys FromNative(ushort word)
    {
        Keys keys = Keys.NONE;
        foreach (var (bit, key) in new[] { (0x8000, Keys.JUMP), (0x4000, Keys.SHOT), (0x0800, Keys.UP),
            (0x0400, Keys.DOWN), (0x0200, Keys.LEFT), (0x0100, Keys.RIGHT), (0x0080, Keys.DASH),
            (0x0020, Keys.LWS), (0x0010, Keys.RWS) })
            if ((word & bit) != 0) keys |= key;
        return keys;
    }
    [Fact]
    public void InvalidStagesAndSnapshotsCannotPartiallyReplaceState()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Control(11)); // Shoryuken scene is separate.
        var control = new Control(7); var before = control.Snapshot;
        foreach (var value in new[] { before with { Remaining = 1 }, before with { WalkoutEntry = 1 },
            before with { Stage = 2 }, before with { Pulse = before.Pulse with { GrowthStage = 8 } } })
        { Assert.ThrowsAny<ArgumentException>(() => control.Restore(value)); Assert.Equal(before, control.Snapshot); }
    }
}
