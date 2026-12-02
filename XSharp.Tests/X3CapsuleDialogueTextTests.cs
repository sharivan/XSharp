using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;
using Control = XSharp.Engine.Players.X3CapsuleDialogueTextControl;

namespace XSharp.Tests;

public sealed class X3CapsuleDialogueTextTests
{
    public static IEnumerable<object[]> Programs()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules/ArmorCapsuleDialogueX3.json")));
        foreach (var message in doc.RootElement.GetProperty("Messages").EnumerateArray())
            yield return [message.GetProperty("Id").GetByte(), Convert.FromHexString(message.GetProperty("Program").GetString()!)];
    }

    [Fact]
    public void PrintingUsesNativeStartupVisibilityCharacterDelayAndOrderedTileWrites()
    {
        var control = new Control([0x8A,0x89,0x86,0x08,0xC0,0x88,4,65,66,0x82]);
        Assert.True(control.Advance().RequestFont); Assert.Equal((byte)0, control.Snapshot.Visible);
        Assert.DoesNotContain(control.Advance().Commands, c => c.Kind == Control.CommandKind.WriteTile);
        Assert.Equal((byte)1, control.Snapshot.Visible);
        var a = control.Advance(); Assert.Equal((byte)0x1E, a.SoundCommand);
        Assert.Equal(new Control.Command(Control.CommandKind.WriteTile, 0x8A6, 65), Assert.Single(a.Commands));
        for (int i = 0; i < 3; i++) Assert.Empty(control.Advance().Commands);
        Assert.Equal(new Control.Command(Control.CommandKind.WriteTile, 0x8A7, 66), Assert.Single(control.Advance().Commands));
        for (int i = 0; i < 3; i++) Assert.False(control.Advance().Finished);
        Assert.True(control.Advance().Finished); Assert.False(control.Active);
        Assert.Equal(((byte)1, (byte)0), (control.Snapshot.Mouth, control.Snapshot.Visible));
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void StartHeldChangesTheNextCharacterBatchAndAdvanceInputShortensOnlyItsWait(bool advance)
    {
        var control = new Control([0x88,4,65,66,67,68,69,70,71,72,73,74,0x82]);
        control.Advance();
        Assert.Single(control.Advance(new(AdvanceRequested: advance)).Commands, c => c.Kind == Control.CommandKind.WriteTile);
        int delay = advance ? 1 : 4;
        for (int i = 1; i < delay; i++) Assert.Empty(control.Advance().Commands);
        var burst = control.Advance(new(StartHeld: true, AdvanceRequested: advance));
        Assert.Equal(Enumerable.Range(66,8).Select(c => (ushort)c), burst.Commands.Select(c => c.Value));
        Assert.Equal((byte)0x1E, burst.SoundCommand);
        // Start is also an advance input; its eight-character burst waits one update.
        var last = control.Advance(new(StartHeld: true));
        Assert.True(last.Finished); Assert.Equal((ushort)74, Assert.Single(last.Commands).Value);
    }

    [Fact]
    public void PageWaitIgnoresTheInitialInputThenBlinksAndClearsItsArrowBeforePrinting()
    {
        var control = new Control([65,0x81,66,0x82]);
        control.Advance(); control.Advance();
        control.Advance(new(AdvanceRequested: true));
        Assert.Equal(Control.Phase.PageWait, control.Snapshot.Phase); Assert.Equal((byte)1, control.Snapshot.Mouth);
        Assert.Equal((ushort)0x2025, Assert.Single(control.Advance(new(Frame: 16)).Commands).Value);
        Assert.Equal((ushort)0x2000, Assert.Single(control.Advance().Commands).Value);
        var resume = control.Advance(new(AdvanceRequested: true));
        Assert.Equal(new ushort[] { 0x2000, 66 }, resume.Commands.Select(c => c.Value));
        Assert.All(resume.Commands, c => Assert.Equal((ushort)0x821, c.Address));
        Assert.Equal((byte)0, control.Snapshot.Mouth);
    }

    [Theory]
    [InlineData(0, false, 256)] [InlineData(3, false, 3)] [InlineData(255, false, 255)]
    [InlineData(0, true, 0)] [InlineData(3, true, 0)]
    public void DelayAlwaysYieldsBeforeSamplingInputAndZeroWrapsToTwoHundredFiftySixUpdates(byte count, bool advance, int expected)
    {
        var control = new Control([0x87,count,65,0x82]); control.Advance();
        Assert.DoesNotContain(control.Advance(new(AdvanceRequested: true)).Commands, c => c.Kind == Control.CommandKind.WriteTile);
        Assert.Equal(Control.Phase.DelayFirstWait, control.Snapshot.Phase);
        var resumed = control.Advance(new(AdvanceRequested: advance));
        if (!advance)
        {
            Assert.Equal(expected, control.Snapshot.WaitRemaining); Assert.Empty(resumed.Commands);
            for (int i = 1; i < expected; i++) Assert.Empty(control.Advance().Commands);
            resumed = control.Advance();
        }
        Assert.Equal((ushort)65, Assert.Single(resumed.Commands).Value); Assert.Equal((byte)0, control.Snapshot.Mouth);
    }

    [Theory]
    [InlineData(false, false, 6)] [InlineData(true, false, 5)] [InlineData(false, true, 34)]
    public void ScrollUsesTwoPixelStepsClearsAtEightPixelsAndKeepsItsFinalYield(bool suppressTail, bool slow, int expectedGlyphTick)
    {
        var control = new Control([0x86,1,65,0x82]);
        var rows = new List<(int Tick, ushort Address)>(); int glyphTick = -1;
        for (int tick = 0; tick <= expectedGlyphTick; tick++)
        {
            var step = control.Advance(new(SlowScroll: slow, Frame: (byte)tick, SuppressSoundAndTailWait: suppressTail));
            foreach (var command in step.Commands)
            {
                if (command.Kind == Control.CommandKind.ClearRow) rows.Add((tick, command.Address));
                if (command.Kind == Control.CommandKind.WriteTile) glyphTick = tick;
            }
        }
        Assert.Equal(new[] { (slow ? 32 : 4, (ushort)0xBA0) }, rows);
        Assert.Equal(expectedGlyphTick, glyphTick); Assert.Equal((ushort)8, control.Snapshot.ScrollOffset);
        Assert.Equal((byte)0, control.Snapshot.Mouth);
    }

    [Fact]
    public void ZeroCharacterSpeedPrintsWithoutYieldAndStartupResetsOnlyAfterFontWait()
    {
        byte[] program = [0xC3,0x89,0x86,0x08,0x88,0,65,0x80,66,0x82];
        var control = new Control(program, 16, 16, 7, 3);
        program[6] = 90; // The control owns an immutable copy.
        Assert.Empty(control.Advance(new(ResourceQueueBlocked: true)).Commands);
        Assert.Equal(((byte)7,(byte)3), (control.Snapshot.Mouth,control.Snapshot.Visible));
        Assert.True(control.Advance().RequestFont);
        Assert.Equal(((byte)7,(byte)3), (control.Snapshot.Mouth,control.Snapshot.Visible));
        var step = control.Advance(new(PreserveScrollState: true, HighPriorityGlyphs: true));
        Assert.True(step.Finished); Assert.Null(step.SoundCommand);
        Assert.Equal(new[] { new Control.Command(Control.CommandKind.WriteTile, 0x8E6, 0x2C41),
            new Control.Command(Control.CommandKind.WriteTile, 0x906, 0x2C42) }, step.Commands);
    }

    [Theory, MemberData(nameof(Programs))]
    public void OriginalMessagesContinueIdenticallyThroughEveryBinaryAndJsonSnapshot(byte id, byte[] program)
    {
        var control = new Control(program); int pageWaits = 0, glyphs = 0;
        for (int tick = 0; control.Active; tick++)
        {
            Assert.True(tick < 5000, $"Message{id:X2} failed to terminate.");
            using var stream = new MemoryStream(); using var binary = new BinarySerializer(stream);
            binary.WriteObject(control); stream.Position = 0;
            var restored = Assert.IsType<Control>(binary.ReadObject()); binary.Resolve();
            var json = new Control(program); json.Restore(JsonSerializer.Deserialize<Control.State>(JsonSerializer.Serialize(control.Snapshot)));
            var input = new Control.Input(AdvanceRequested: tick % 7 == 0, StartHeld: tick % 9 == 0,
                Frame: (byte)tick, ResourceQueueBlocked: tick < 2);
            if (control.Snapshot.Phase == Control.Phase.PageWait) pageWaits++;
            var step = control.Advance(input);
            Assert.Equal(JsonSerializer.Serialize(step), JsonSerializer.Serialize(restored.Advance(input)));
            Assert.Equal(JsonSerializer.Serialize(step), JsonSerializer.Serialize(json.Advance(input)));
            Assert.Equal(control.Snapshot, restored.Snapshot); Assert.Equal(control.Snapshot, json.Snapshot);
            glyphs += step.Commands.Count(c => c.Kind == Control.CommandKind.WriteTile && c.Value < 128);
        }
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/Armor/x3-capsule-dialogue-source.json")));
        var source = receipt.RootElement.GetProperty("messages").EnumerateArray().Single(m => m.GetProperty("message").GetByte() == id);
        int controlBytes = source.GetProperty("commands").EnumerateArray().Sum(c => 1 + c.GetProperty("operands").GetArrayLength());
        Assert.True(pageWaits > 0); Assert.Equal(program.Length - controlBytes, glyphs);
    }

    [Fact]
    public void MalformedProgramsAndMismatchedOrUnalignedSnapshotsFailBeforeMutation()
    {
        foreach (var bytes in new byte[][] { [], [65], [0x89,0x82], [0x83,0x82], [0x82,65], [0x86] })
            Assert.Throws<InvalidDataException>(() => new Control(bytes));
        var control = new Control([0x89,0x86,0x08,65,0x82]); control.Advance();
        var good = control.Snapshot;
        var other = new Control([66,0x82]);
        foreach (var bad in new[] { good with { Position = 1 }, good with { Phase = (Control.Phase)255 },
            good with { WaitRemaining = 257 }, good with { ProgramSha256 = other.Snapshot.ProgramSha256 },
            good with { Phase = Control.Phase.Scroll, ScrollRows = 0 } })
        {
            Assert.Throws<ArgumentException>(() => control.Restore(bad)); Assert.Equal(good, control.Snapshot);
        }
    }

    public static IEnumerable<object[]> DialogueCases =>
        X3CapsuleHologramTests.Cases.SelectMany(c => new[] { true,false }
            .Select(first => new object[] { c[0], c[1], first }));

    [Theory, MemberData(nameof(DialogueCases))]
    public void NativeTextAndWindowSignalsDriveTheHologramWithoutInventedDialogueCompletion(int stage, ArmorCapsuleAdmission admission, bool textFirst)
    {
        var programs = Programs().ToDictionary(p => (byte)p[0], p => (byte[])p[1]);
        var hologram = new X3ArmorCapsuleHologramControl(stage, admission);
        X3CapsuleDialogueWindowControl? window = null; Control? text = null;
        byte visible = 0, mouth = 0, messageId = 0; ushort scroll = 0, lastScroll = 0;
        bool printing = false, continuation = false, reuse = false;
        int sceneLocks = 1, updateLocks = 0, sounds = 0, glyphs = 0;
        var messages = new List<byte>(); var reused = new List<bool>();
        void AdvanceText(int tick)
        {
            if (text is { Active: true })
            {
                var output = text.Advance(new(AdvanceRequested: tick % 11 == 0, Frame: (byte)tick));
                visible = text.Snapshot.Visible; mouth = text.Snapshot.Mouth;
                scroll = text.Snapshot.ScrollOffset; lastScroll = text.Snapshot.LastRenderedScroll;
                glyphs += output.Commands.Count(c => c.Kind == Control.CommandKind.WriteTile && c.Value < 128);
            }
        }
        for (int tick = 0; hologram.Active; tick++)
        {
            Assert.True(tick < 8000);
            // Exercise both host scheduling orders. This establishes signal
            // interoperability, not original game-task/actor-slot ordering.
            if (textFirst) AdvanceText(tick);
            var step = hologram.Advance(new(visible != 0, printing, mouth, text?.Active == true, continuation));
            if (step.SetContinuation is { } flag) continuation = flag;
            if (step.SoundCommand == 0x5B) sounds++;
            if (step.ReleaseSceneLock) sceneLocks--;
            if (step.DialogueMessage is { } id)
            {
                Assert.True(window == null || !window.Active);
                messages.Add(id); reused.Add(reuse); messageId = id;
                window = new(); printing = true; sceneLocks++;
            }
            if (window is { Active: true })
            {
                var output = window.Advance(new(ReuseOpenWindow: reuse, ContinuationPending: continuation,
                    TextRunning: text?.Active == true));
                if (output.InitializeWindow) updateLocks++;
                if (output.BeginText) text = new(programs[messageId], scroll, lastScroll, mouth, visible);
                if (output.FinishPrinting) printing = false;
                if (output.ReleaseSceneLocks) { sceneLocks--; updateLocks--; }
                if (output.ReuseOpenWindow is { } retained) reuse = retained;
            }
            if (!textFirst) AdvanceText(tick);
        }
        byte[] first = [0x40,0x0B,0x42,0x43,0x0D,0x41,0x0C,0x0E];
        var expected = new List<byte> { first[stage-1] };
        if (stage is 1 or 3 or 4 or 6) expected.Add(0x44);
        if (admission == ArmorCapsuleAdmission.RequiresBasePart) expected.Add(0x45);
        if (admission == ArmorCapsuleAdmission.AnotherChipInstalled) expected.Add(0x47);
        Assert.Equal(expected,messages);
        Assert.Equal(expected.Select((_,i) => i != 0), reused);
        Assert.Equal((0,0,1), (sceneLocks,updateLocks,sounds)); Assert.True(glyphs > 50);
        Assert.False(printing); Assert.False(reuse); Assert.False(continuation);
        Assert.False(window?.Active); Assert.False(text?.Active);
    }
}
