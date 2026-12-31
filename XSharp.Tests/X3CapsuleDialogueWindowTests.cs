using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;
using Control = XSharp.Engine.Players.X3CapsuleDialogueWindowControl;

namespace XSharp.Tests;

public sealed class X3CapsuleDialogueWindowTests
{
    private static Control Open(bool reuse = false)
    {
        var control = new Control();
        Assert.True(control.Advance().RequestFont);
        Assert.True(control.Advance().BackupPalette);
        Assert.True(control.Advance(new(ReuseOpenWindow: reuse)).InitializeWindow);
        int count = 0;
        while (control.Snapshot.Phase == Control.Phase.Opening)
        {
            count++;
            var step = control.Advance();
            Assert.Equal(count == (reuse ? 1 : 89), step.BeginText);
        }
        Assert.Equal(reuse ? 1 : 89, count);
        return control;
    }

    [Fact]
    public void FontAndPaletteQueueWaitsPrecedeTheNativeEightyNineUpdateOpening()
    {
        var control = new Control();
        for (int i = 0; i < 10; i++) Assert.Equal(default, control.Advance(new(ResourceBusy: true)));
        Assert.Equal(Control.Phase.WaitForFont, control.Snapshot.Phase);
        Assert.True(control.Advance().RequestFont);
        for (int i = 0; i < 10; i++) Assert.Equal(default, control.Advance(new(ResourceBusy: true)));
        Assert.True(control.Advance().BackupPalette);
        var initialize = control.Advance();
        Assert.Equal((ushort)0x11C, initialize.PaletteResource);
        Assert.Equal(new Control.Geometry(128, 80, 0, 0), initialize.Mask);
        for (int tick = 1; tick <= 89; tick++)
        {
            var step = control.Advance();
            Assert.Equal(new Control.Geometry(128, 80, (byte)System.Math.Min(tick, 88), (byte)System.Math.Min(tick, 48)), step.Mask);
            Assert.Equal(tick == 89, step.BeginText);
        }
        Assert.Equal(Control.Phase.WaitForText, control.Snapshot.Phase);
        for (int i = 0; i < 100; i++) Assert.Equal(default, control.Advance(new(TextRunning: true)));
    }

    [Fact]
    public void ClosingFinishesOnTheFirstSingleAxisUpdateAndDefersCleanupOneUpdate()
    {
        var control = Open();
        Assert.Equal(default, control.Advance()); // FB1C selects closing for the following update.
        for (int tick = 1; tick <= 48; tick++)
        {
            var step = control.Advance();
            Assert.False(step.FinishPrinting); Assert.False(step.ReleaseSceneLocks);
            Assert.Equal(new Control.Geometry(128, 80, (byte)(88-tick), (byte)(48-tick)), step.Mask);
        }
        var finish = control.Advance();
        Assert.True(finish.FinishPrinting); Assert.True(finish.ReleaseSceneLocks); Assert.True(finish.ClearMask);
        Assert.Equal(new Control.State(Control.Phase.Cleanup, 39, 0), control.Snapshot);
        Assert.False(finish.Remove);
        var cleanup = control.Advance();
        Assert.True(cleanup.Remove); Assert.True(cleanup.RestorePreviousScene); Assert.False(cleanup.ReuseOpenWindow);
        Assert.Equal(default, control.Advance());
    }

    [Fact]
    public void ContinuationLeavesTheOpenGeometryAndLetsTheNextMessageReuseIt()
    {
        var control = Open(); control.Advance();
        var finish = control.Advance(new(ContinuationPending: true));
        Assert.True(finish.FinishPrinting); Assert.False(finish.ClearMask);
        var cleanup = control.Advance(new(ContinuationPending: true));
        Assert.True(cleanup.ReuseOpenWindow); Assert.False(cleanup.RestorePreviousScene); Assert.True(cleanup.Remove);
        Assert.Equal((88,48), ((int)control.Snapshot.HalfWidth, (int)control.Snapshot.HalfHeight));
        var next = Open(true);
        Assert.Equal(Control.Phase.WaitForText, next.Snapshot.Phase);
    }

    [Fact]
    public void ClosingResourceWaitDoesNotClearPrintingOrReleaseLocksPrematurely()
    {
        var control = Open(); control.Advance();
        for (int i = 0; i < 48; i++) control.Advance();
        Assert.Equal(default, control.Advance(new(ResourceBusy: true)));
        Assert.Equal(new Control.State(Control.Phase.Closing, 39, 0), control.Snapshot);
        var finish = control.Advance();
        Assert.True(finish.FinishPrinting); Assert.True(finish.ReleaseSceneLocks);
        Assert.Equal(new Control.State(Control.Phase.Cleanup, 38, 0), control.Snapshot);
    }

    [Theory]
    [InlineData(false, false)] [InlineData(false, true)] [InlineData(true, false)] [InlineData(true, true)]
    [InlineData(false, false, true)] [InlineData(true, true, true)]
    public void EveryWindowUpdateRestoresThroughBinaryAndJsonWithIdenticalRequests(bool reuse, bool continuation,
        bool upperWindow = false)
    {
        var control = new Control(); int textRemaining = 0;
        for (int tick = 0; tick < 250; tick++)
        {
            using var stream = new MemoryStream(); using var serializer = new BinarySerializer(stream);
            serializer.WriteObject(control); stream.Position = 0;
            var binary = Assert.IsType<Control>(serializer.ReadObject()); serializer.Resolve();
            var json = new Control();
            json.Restore(JsonSerializer.Deserialize<Control.State>(JsonSerializer.Serialize(control.Snapshot)), upperWindow);
            var input = new Control.Input(ResourceBusy: tick % 13 == 2, ReuseOpenWindow: reuse,
                ContinuationPending: continuation, TextRunning: textRemaining > 0);
            var step = control.Advance(input, upperWindow);
            Assert.Equal(step, binary.Advance(input, upperWindow));
            Assert.Equal(step, json.Advance(input, upperWindow));
            if (step.BeginText)
                Assert.Equal(upperWindow ? new Control.Geometry(128, 48, 96, 32) :
                    new Control.Geometry(128, 80, 88, 48), step.Mask);
            Assert.Equal(control.Snapshot, binary.Snapshot); Assert.Equal(control.Snapshot, json.Snapshot);
            if (textRemaining > 0) textRemaining--;
            if (step.BeginText) textRemaining = 20;
        }
        Assert.False(control.Active);
    }

    [Fact]
    public void InvalidWindowSnapshotsAreRejectedWithoutChangingLiveState()
    {
        var control = Open(); var good = control.Snapshot;
        foreach (var bad in new[] { good with { Phase = (Control.Phase)255 }, good with { HalfWidth = 89 },
            good with { HalfHeight = 49 }, good with { HalfWidth = 1 }, good with { Phase = Control.Phase.WaitForFont } })
        {
            Assert.Throws<ArgumentException>(() => control.Restore(bad)); Assert.Equal(good, control.Snapshot);
        }
    }

    [Fact]
    public void ExtractedProgramsMatchAllOrdinaryHologramMessagesAndContainOnlyReviewedCommands()
    {
        using var asset = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules/ArmorCapsuleDialogueX3.json")));
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/x3-capsule-dialogue-source.json")));
        var messages = asset.RootElement.GetProperty("Messages").EnumerateArray().ToDictionary(m => m.GetProperty("Id").GetByte());
        var expected = X3CapsuleHologramData.Messages.SelectMany(m => new[] { m.First, m.Followup })
            .Where(id => id != 0).Concat(X3CapsuleHologramData.RefusalMessages).Distinct().Order().ToArray();
        Assert.Equal(expected, messages.Keys.Order());
        foreach (var script in receipt.RootElement.GetProperty("messages").EnumerateArray())
        {
            byte id = script.GetProperty("message").GetByte(); var message = messages[id];
            var bytes = Convert.FromHexString(message.GetProperty("Program").GetString()!);
            Assert.Equal(script.GetProperty("length").GetInt32(), bytes.Length);
            Assert.Equal(script.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(bytes)));
            Assert.Equal((byte)0x82, bytes[^1]);
            foreach (var command in script.GetProperty("commands").EnumerateArray())
            {
                int offset = command.GetProperty("offset").GetInt32();
                byte opcode = command.GetProperty("opcode").GetByte();
                Assert.Contains(opcode, new byte[] { 0x80,0x81,0x82,0x86,0x87,0x88,0x89,0x8A,0xC0 });
                Assert.Equal(opcode, bytes[offset]);
                Assert.Equal(command.GetProperty("operands").EnumerateArray().Select(a => a.GetByte()).ToArray(),
                    bytes.AsSpan(offset + 1, command.GetProperty("operands").GetArrayLength()).ToArray());
            }
        }
    }
}
