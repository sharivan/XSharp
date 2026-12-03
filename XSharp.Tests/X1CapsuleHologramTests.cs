using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;
using Control = XSharp.Engine.Players.X1ArmorCapsuleHologramControl;

namespace XSharp.Tests;

public sealed class X1CapsuleHologramTests
{
    private static Control Ready(int stage = 2)
    {
        var control = new Control(stage);
        for (int i = 0; i < 38; i++) control.Advance();
        Assert.Equal(Control.Phase.WaitForDialogue, control.Snapshot.Phase);
        return control;
    }

    [Theory]
    [InlineData(2, 0x0D)] [InlineData(3, 0x19)] [InlineData(4, 0x0E)]
    [InlineData(5, 0x0C)] [InlineData(8, 0x0B)]
    public void NativeMessagesFacingMaterializationAndThreeOnOneOffClock(int stage, byte message)
    {
        var control = new Control(stage);
        Assert.Equal(stage == 3, control.UseHadoukenGraphics);
        Assert.Equal(stage == 4, control.MirrorSourceFacing);
        var initial = control.Advance();
        Assert.True(initial.Initialize); Assert.False(initial.Draw);
        Assert.Equal((byte)0xF6, initial.AudioControlCommand); Assert.Equal((byte)2, initial.AudioControlParameter);
        for (int tick = 2; tick <= 38; tick++)
        {
            var step = control.Advance();
            Assert.Equal((tick - 2) % 4 != 3, step.Draw);
            Assert.Equal(tick == 38 ? (byte)0 : (byte)(6 - (tick - 2) / 6), step.Image);
            Assert.Equal(tick == 38 ? message : (byte?)null, step.DialogueMessage);
        }
    }

    [Fact]
    public void WindowOpeningRequestsOnePortraitAndVoiceThenRestoresOnNativeDisappearanceMarker()
    {
        var control = Ready(3);
        for (int i = 0; i < 20; i++)
        {
            var waiting = control.Advance();
            Assert.False(waiting.CreatePortrait); Assert.Null(waiting.SoundCommand);
            Assert.Equal(8, control.Snapshot.AnimationRemaining);
        }
        var open = control.Advance(new(Visible: true, Printing: true));
        Assert.True(open.CreatePortrait); Assert.Equal((byte)0xAE, open.SoundCommand);
        for (int i = 0; i < 10; i++)
        {
            var speaking = control.Advance(new(Visible: true, Printing: true));
            Assert.False(speaking.CreatePortrait); Assert.Null(speaking.SoundCommand);
        }
        control.Advance(); Assert.Equal(Control.Phase.DematerializeStart, control.Snapshot.Phase);
        var start = control.Advance();
        Assert.Equal((byte)0xF5, start.AudioControlCommand); Assert.Equal((byte)0x10, start.AudioControlParameter);
        for (int tick = 1; tick <= 36; tick++)
        {
            var step = control.Advance();
            Assert.Equal(tick == 18 ? (byte?)0xF1 : null, step.AudioControlCommand);
            Assert.Equal(tick == 36, step.RestorePlayerAndCamera);
            Assert.False(step.Remove);
        }
        Assert.Equal(Control.Phase.Retire, control.Snapshot.Phase);
        Assert.True(control.Advance().Remove); Assert.False(control.Active);
        Assert.Equal(default, control.Advance());
    }

    [Fact]
    public void PortraitHasItsOwnUngatedAnimationNoBlinkOrSceneAudioAndDrawsOnceAfterWindowCloses()
    {
        var control = new Control(4, true);
        Assert.False(control.MirrorSourceFacing);
        Assert.Null(control.Advance().AudioControlCommand);
        var first = control.Advance(new(Mouth: 1));
        Assert.True(first.Draw); Assert.Equal(4, control.Snapshot.Animation);
        var talking = control.Advance(new(Visible: true, Mouth: 0));
        Assert.True(talking.Draw); Assert.Equal(4, control.Snapshot.Animation); Assert.Equal(2, control.Snapshot.AnimationRemaining);
        control.Advance(new(Visible: true, Mouth: 1));
        Assert.Equal(3, control.Snapshot.Animation); Assert.Equal(2, control.Snapshot.AnimationRemaining);
        var last = control.Advance();
        Assert.True(last.Draw); Assert.False(last.Remove); Assert.False(last.RestorePlayerAndCamera);
        Assert.Equal(Control.Phase.Retire, control.Snapshot.Phase);
        Assert.True(control.Advance().Remove);
    }

    public static IEnumerable<object[]> MouthCases => from previous in new byte[] { 0, 1, 2, 255 }
        from current in new byte[] { 0, 1, 2, 255 } from printing in new[] { false, true }
        from advance in new[] { false, true } select new object[] { previous, current, printing, advance };

    [Theory, MemberData(nameof(MouthCases))]
    public void MouthSelectionMatchesBoundedExecutionOfOriginalInstructionBytes(byte previous, byte current, bool printing, bool advance)
    {
        using var receipt = Receipt();
        byte[] bytes = Convert.FromHexString(receipt.RootElement.GetProperty("source")[0].GetProperty("bytes").GetString()!);
        var memory = new Dictionary<int, byte> { [0x1F2C] = printing ? (byte)128 : (byte)0,
            [0x60] = advance ? (byte)1 : (byte)0, [0x1F3D] = current, [0x36] = previous, [2] = 2, [3] = 1 };
        int pc = 0xA88C - 0xA793, a = 0, advances = 0; byte? selection = null;
        bool zero = false, negative = false;
        byte Fetch() => bytes[pc++];
        void Flags(int value) { zero = (value & 255) == 0; negative = (value & 128) != 0; }
        for (int budget = 0; ; budget++)
        {
            Assert.True(budget < 64);
            byte op = Fetch(); if (op == 0x60) break;
            switch (op)
            {
                case 0xAD: a = memory[Fetch() | Fetch() << 8]; Flags(a); break;
                case 0xA5: a = memory[Fetch()]; Flags(a); break;
                case 0xA9: a = Fetch(); Flags(a); break;
                case 0xC5: Flags(a - memory[Fetch()]); break;
                case 0x85: memory[Fetch()] = (byte)a; break;
                case 0x64: memory[Fetch()] = 0; break;
                case 0x30: case 0xF0: case 0xD0: case 0x80:
                    sbyte delta = (sbyte)Fetch();
                    if (op == 0x80 || op == 0x30 && negative || op == 0xF0 && zero || op == 0xD0 && !zero) pc += delta;
                    break;
                case 0x22:
                    int address = Fetch() | Fetch() << 8 | Fetch() << 16;
                    if (address == 0x848F07) selection = (byte)a;
                    else { Assert.Equal(0x848EEA, address); advances++; }
                    break;
                default: throw new InvalidDataException($"Unreviewed speech opcode {op:X2}.");
            }
        }
        var control = Ready();
        control.Advance(new(Visible: true, Printing: true, Mouth: previous));
        control.Advance(new(Printing: printing, Mouth: current, AdvanceSpeech: advance));
        Assert.Equal(selection ?? 2, control.Snapshot.Animation);
        Assert.Equal(8 - advances, control.Snapshot.AnimationRemaining);
        Assert.Equal(memory[0x36], control.Snapshot.PreviousMouth);
        Assert.Equal(memory[2] == 4 ? Control.Phase.DematerializeStart : Control.Phase.Speaking, control.Snapshot.Phase);
    }

    public static IEnumerable<object[]> Routes => from stage in new[] { 2, 3, 4, 5, 8 }
        from portrait in new[] { false, true } select new object[] { stage, portrait };

    [Theory, MemberData(nameof(Routes))]
    public void EveryTransitionAndHeldMouthClockSurvivesJsonAndBinaryContinuation(int stage, bool portrait)
    {
        var control = new Control(stage, portrait);
        for (int tick = 0; tick < 180; tick++)
        {
            var input = new Control.Dialogue(tick < 70, tick < 70, (byte)(tick % 3), tick % 2 == 0);
            var json = new Control(stage, portrait);
            json.Restore(JsonSerializer.Deserialize<Control.State>(JsonSerializer.Serialize(control.Snapshot)));
            using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
            binary.WriteObject(control); bytes.Position = 0;
            var restored = Assert.IsType<Control>(binary.ReadObject()); binary.Resolve();
            var step = control.Advance(input);
            Assert.Equal(step, json.Advance(input)); Assert.Equal(step, restored.Advance(input));
            Assert.Equal(control.Snapshot, json.Snapshot); Assert.Equal(control.Snapshot, restored.Snapshot);
        }
        Assert.False(control.Active);
    }

    [Fact]
    public void InvalidStatesAreRejectedWithoutMutatingTheController()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Control(1));
        var control = Ready(); var before = control.Snapshot;
        foreach (var state in new[] { before with { Stage = 0 }, before with { Phase = (Control.Phase)99 },
            before with { Animation = 999 }, before with { Entry = 999 }, before with { AnimationRemaining = 0 },
            before with { BlinkHidden = true, BlinkRemaining = 2 }, before with { IsPortrait = true },
            before with { Phase = Control.Phase.Retire } })
        {
            Assert.ThrowsAny<ArgumentException>(() => control.Restore(state));
            Assert.Equal(before, control.Snapshot);
        }
    }

    [Fact]
    public void GeneratedScriptsAndBothGraphicsBindingsMatchTheRetainedSourceReceipt()
    {
        using var receipt = Receipt(); var root = receipt.RootElement;
        Assert.Equal(0x86, root.GetProperty("dataBank").GetInt32());
        Assert.Equal(new[] { 0x9A, 0xAC }, root.GetProperty("spriteAssemblies").EnumerateArray().Select(e => e.GetInt32()));
        foreach (var animation in root.GetProperty("animations").EnumerateArray())
        {
            int selector = animation.GetProperty("selector").GetInt32();
            var source = animation.GetProperty("entries").EnumerateArray().ToArray();
            Assert.Equal(source.Length, X1CapsuleHologramData.Animations[selector].Length);
            Assert.Equal(animation.GetProperty("loop").GetInt32(), X1CapsuleHologramData.Loops[selector]);
            for (int i = 0; i < source.Length; i++)
                Assert.Equal((source[i].GetProperty("duration").GetByte(), source[i].GetProperty("flags").GetByte(), source[i].GetProperty("image").GetByte()),
                    (X1CapsuleHologramData.Animations[selector][i].Duration, X1CapsuleHologramData.Animations[selector][i].Flags, X1CapsuleHologramData.Animations[selector][i].Image));
        }
    }
    private static JsonDocument Receipt() => JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
        "Fixtures/Armor/x1-capsule-hologram-source.json")));
}
