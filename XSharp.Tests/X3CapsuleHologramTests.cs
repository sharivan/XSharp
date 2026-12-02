using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;
using Control = XSharp.Engine.Players.X3ArmorCapsuleHologramControl;

namespace XSharp.Tests;

public sealed class X3CapsuleHologramTests
{
    private static Control Ready(int stage = 1, ArmorCapsuleAdmission admission = ArmorCapsuleAdmission.Available)
    {
        var control = new Control(stage, admission);
        for (int tick = 1; tick <= 38; tick++) control.Advance();
        Assert.Equal(Control.Phase.WaitForDialogue, control.Snapshot.Phase);
        return control;
    }

    [Theory]
    [InlineData(1, 0x40, true, false)] [InlineData(2, 0x0B, false, false)]
    [InlineData(3, 0x42, true, false)] [InlineData(4, 0x43, true, false)]
    [InlineData(5, 0x0D, false, false)] [InlineData(6, 0x41, true, true)]
    [InlineData(7, 0x0C, false, false)] [InlineData(8, 0x0E, false, false)]
    [InlineData(10, 0x46, true, false)]
    public void MaterializationUsesNativeStageMessageFacingAndThreeOnOneOffDrawClock(int stage, byte message, bool followup, bool mirror)
    {
        var control = new Control(stage);
        Assert.Equal(mirror, control.MirrorSourceFacing);
        var initial = control.Advance();
        Assert.True(initial.Initialize); Assert.False(initial.Draw);
        Assert.Equal((ushort)0xE4, initial.PaletteResource);
        Assert.Equal((byte)0xF6, initial.AudioControlCommand); Assert.Equal((byte)2, initial.AudioControlParameter);
        for (int tick = 2; tick <= 38; tick++)
        {
            var step = control.Advance();
            Assert.Equal((tick - 2) % 4 != 3, step.Draw);
            Assert.Equal(tick == 38 ? (byte)0 : (byte)(6 - (tick - 2) / 6), step.Image);
            Assert.Equal(tick == 38 ? message : (byte?)null, step.DialogueMessage);
            Assert.Equal(tick == 38 && followup ? true : (bool?)null, step.SetContinuation);
        }
        Assert.Equal(Control.Phase.WaitForDialogue, control.Snapshot.Phase);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void WindowOpeningQueuesVoiceOnceAndHeldMouthChangesKeepNativeAdvanceOrdering(bool suppress)
    {
        var control = Ready();
        for (int update = 0; update < 20; update++)
        {
            var waiting = control.Advance();
            Assert.Null(waiting.SoundCommand); Assert.Equal(0, waiting.Image);
            Assert.Equal(8, control.Snapshot.AnimationRemaining);
        }
        var open = control.Advance(new(Visible: true, Printing: true, SuppressVoiceCue: suppress));
        Assert.Equal(suppress ? null : (byte?)0x5B, open.SoundCommand);
        Assert.Equal(2, control.Snapshot.Animation); Assert.Equal(8, control.Snapshot.AnimationRemaining);
        var speaking = control.Advance(new(Printing: true, Mouth: 1, AdvanceSpeech: true));
        Assert.Null(speaking.SoundCommand);
        Assert.Equal(1, control.Snapshot.Animation);
        Assert.Equal(7, control.Snapshot.AnimationRemaining); // Old37=0 selects1 AND advances in this update.
        control.Advance(new(Printing: true, Mouth: 2));
        Assert.Equal(7, control.Snapshot.AnimationRemaining);
        Assert.Equal(2, control.Snapshot.PreviousMouth); // Held updates still sample1F51.
        control.Advance(new(Printing: true, Mouth: 2, AdvanceSpeech: true));
        Assert.Equal(6, control.Snapshot.AnimationRemaining);
        control.Advance(new(Printing: true, Mouth: 0, AdvanceSpeech: true));
        Assert.Equal(2, control.Snapshot.Animation); Assert.Equal(7, control.Snapshot.AnimationRemaining);
    }

    public static IEnumerable<object[]> Cases => Enumerable.Range(1, 8).Select(stage => new object[] { stage, ArmorCapsuleAdmission.Available })
        .Concat(new[] { 1, 3, 4, 6 }.SelectMany(stage => new[] { ArmorCapsuleAdmission.RequiresBasePart, ArmorCapsuleAdmission.AnotherChipInstalled }
            .Select(admission => new object[] { stage, admission })));

    public static IEnumerable<object[]> NativeMouthCases =>
        from previous in new byte[] { 0, 1, 2, 255 }
        from current in new byte[] { 0, 1, 2, 255 }
        from printing in new[] { false, true }
        from advance in new[] { false, true }
        select new object[] { previous, current, printing, advance };

    [Theory, MemberData(nameof(NativeMouthCases))]
    public void MouthSelectionMatchesExecutionOfOriginalInstructionBytes(byte previous, byte current, bool printing, bool advance)
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/x3-capsule-hologram-source.json")));
        var span = receipt.RootElement.GetProperty("source").EnumerateArray().Single(s => s.GetProperty("address").GetString() == "05C837");
        byte[] bytes = Convert.FromHexString(span.GetProperty("bytes").GetString()!);
        // Independent bounded execution of05:C92D..C95E. Calls are observed at
        // the animation API boundary; the port's state machine is not reused.
        var memory = new Dictionary<int, byte> { [0x1F3F] = printing ? (byte)128 : (byte)0,
            [0x0060] = advance ? (byte)1 : (byte)0, [0x1F51] = current, [0x37] = previous, [3] = 2 };
        int pc = 0x05C92D - 0x05C837, accumulator = 0, calls = 0;
        bool zero = false, negative = false; byte? selection = null;
        byte Fetch() => bytes[pc++];
        void Flags(int value) { zero = (value & 255) == 0; negative = (value & 128) != 0; }
        for (int budget = 0; ; budget++)
        {
            Assert.True(budget < 64, "Native speech routine did not return.");
            byte opcode = Fetch();
            if (opcode == 0x60) break;
            switch (opcode)
            {
                case 0xAD:
                    accumulator = memory[Fetch() | Fetch() << 8]; Flags(accumulator); break;
                case 0xA5:
                    accumulator = memory[Fetch()]; Flags(accumulator); break;
                case 0xA9:
                    accumulator = Fetch(); Flags(accumulator); break;
                case 0xC5:
                    Flags(accumulator - memory[Fetch()]); break;
                case 0x85:
                    memory[Fetch()] = (byte)accumulator; break;
                case 0xE6:
                    byte offset = Fetch(); memory[offset]++; Flags(memory[offset]); break;
                case 0x30: case 0xF0: case 0xD0: case 0x80:
                    sbyte delta = (sbyte)Fetch();
                    if (opcode == 0x80 || opcode == 0x30 && negative || opcode == 0xF0 && zero || opcode == 0xD0 && !zero) pc += delta;
                    break;
                case 0x22:
                    int address = Fetch() | Fetch() << 8 | Fetch() << 16;
                    if (address == 0x04B967) selection = (byte)accumulator;
                    else { Assert.Equal(0x04B94A, address); calls++; }
                    break;
                default: throw new InvalidDataException($"Unreviewed source opcode {opcode:X2}.");
            }
        }
        var control = Ready();
        control.Advance(new(Visible: true, Printing: true, Mouth: previous));
        control.Advance(new(Printing: printing, Mouth: current, AdvanceSpeech: advance));
        Assert.Equal(selection ?? 2, control.Snapshot.Animation);
        Assert.Equal(8 - calls, control.Snapshot.AnimationRemaining);
        Assert.Equal(memory[0x37], control.Snapshot.PreviousMouth);
        Assert.Equal(memory[3] == 4 ? Control.Phase.ExtensionDecision : Control.Phase.SpeakingFirst, control.Snapshot.Phase);
    }

    [Theory, MemberData(nameof(Cases))]
    public void DialoguesFinishBeforeNativeDisappearanceRestorationAndDeferredRetirement(int stage, ArmorCapsuleAdmission admission)
    {
        var control = new Control(stage, admission);
        var messages = new List<byte>(); var music = new List<(byte, byte?)>();
        int restores = 0, releases = 0, removals = 0;
        bool continuation = false;
        for (int tick = 0; control.Active; tick++)
        {
            Assert.InRange(tick, 0, 150);
            var input = new Control.Dialogue(Visible: true, ContinuationPending: continuation);
            var step = control.Advance(input);
            if (step.SetContinuation is { } flag) continuation = flag;
            if (step.DialogueMessage is { } message) messages.Add(message);
            if (step.AudioControlCommand is { } command) music.Add((command, step.AudioControlParameter));
            if (step.RestorePlayerAndCamera)
            {
                restores++; Assert.Equal(Control.Phase.Retire, control.Snapshot.Phase);
                Assert.Equal((ushort)0xA0, step.PaletteResource); Assert.False(step.Remove);
            }
            if (step.ReleaseSceneLock) releases++;
            if (step.Remove) { removals++; Assert.False(step.Draw); }
        }
        byte[] first = [0x40, 0x0B, 0x42, 0x43, 0x0D, 0x41, 0x0C, 0x0E];
        var expected = new List<byte> { first[stage - 1] };
        if (stage is 1 or 3 or 4 or 6) expected.Add(0x44);
        if (admission == ArmorCapsuleAdmission.RequiresBasePart) expected.Add(0x45);
        if (admission == ArmorCapsuleAdmission.AnotherChipInstalled) expected.Add(0x47);
        Assert.Equal(expected, messages);
        Assert.Equal(new[] { ((byte)0xF6, (byte?)2), ((byte)0xF5, (byte?)0x10), ((byte)0xF1, (byte?)null) }, music);
        Assert.Equal((1, 1, 1), (restores, releases, removals));
        Assert.False(continuation);
        Assert.Equal(default, control.Advance());
    }

    [Theory, MemberData(nameof(Cases))]
    public void BinaryAndJsonSnapshotsKeepBlinkSpeechAndEveryTransition(int stage, ArmorCapsuleAdmission admission)
    {
        var control = new Control(stage, admission);
        bool continuation = false;
        for (int tick = 0; tick < 180; tick++)
        {
            var input = new Control.Dialogue(true, tick % 7 != 0, (byte)(tick % 3), tick % 2 == 0, continuation);
            using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
            binary.WriteObject(control); bytes.Position = 0;
            var restored = Assert.IsType<Control>(binary.ReadObject()); binary.Resolve();
            var json = new Control(stage, admission);
            json.Restore(JsonSerializer.Deserialize<Control.State>(JsonSerializer.Serialize(control.Snapshot)));
            var step = control.Advance(input);
            Assert.Equal(step, restored.Advance(input)); Assert.Equal(step, json.Advance(input));
            Assert.Equal(control.Snapshot, restored.Snapshot); Assert.Equal(control.Snapshot, json.Snapshot);
            if (step.SetContinuation is { } flag) continuation = flag;
        }
        Assert.False(control.Active);
    }

    [Fact]
    public void InvalidStageAdmissionAndSnapshotDoNotEnterTheNativeDispatchTables()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Control(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Control(9));
        Assert.Throws<ArgumentException>(() => new Control(1, ArmorCapsuleAdmission.AlreadyAcquired));
        Assert.Throws<ArgumentException>(() => new Control(2, ArmorCapsuleAdmission.RequiresBasePart));
        var control = Ready(); var before = control.Snapshot;
        foreach (var invalid in new[] { before with { Stage = 15 }, before with { Phase = (Control.Phase)99 },
            before with { Animation = 999 }, before with { Entry = 999 }, before with { AnimationRemaining = 0 },
            before with { BlinkHidden = true, BlinkRemaining = 2 }, before with { Admission = ArmorCapsuleAdmission.AlreadyAcquired },
            before with { Animation = 5 }, before with { Phase = Control.Phase.Retire } })
        {
            Assert.ThrowsAny<ArgumentException>(() => control.Restore(invalid));
            Assert.Equal(before, control.Snapshot);
        }
    }

    [Fact]
    public void RegeneratedReceiptRetainsAllNativeFrameDurationsLoopsAndMessageBindings()
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/Armor/x3-capsule-hologram-source.json")));
        var root = receipt.RootElement;
        Assert.Equal(0x89, root.GetProperty("spriteAssembly").GetInt32());
        foreach (var animation in root.GetProperty("animations").EnumerateArray())
        {
            int selector = animation.GetProperty("selector").GetInt32();
            var expected = animation.GetProperty("entries").EnumerateArray().ToArray();
            Assert.Equal(expected.Length, X3CapsuleHologramData.Animations[selector].Length);
            Assert.Equal(animation.GetProperty("loop").GetInt32(), X3CapsuleHologramData.Loops[selector]);
            for (int i = 0; i < expected.Length; i++)
                Assert.Equal((expected[i].GetProperty("duration").GetByte(), expected[i].GetProperty("flags").GetByte(), expected[i].GetProperty("image").GetByte()),
                    (X3CapsuleHologramData.Animations[selector][i].Duration, X3CapsuleHologramData.Animations[selector][i].Flags, X3CapsuleHologramData.Animations[selector][i].Image));
        }
        Assert.Equal(new byte[] { 3, 1 }, X3CapsuleHologramData.BlinkDurations);
        Assert.Equal(new byte[] { 0x45, 0x47 }, X3CapsuleHologramData.RefusalMessages);
    }
}
