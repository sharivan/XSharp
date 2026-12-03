using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;
using Text = XSharp.Engine.Players.X1CapsuleDialogueTextControl;

namespace XSharp.Tests;

public sealed class X1CapsuleDialogueTextTests
{
    public static IEnumerable<object[]> Programs()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules/ArmorCapsuleDialogueX1.json")));
        foreach (var message in doc.RootElement.GetProperty("Messages").EnumerateArray())
            yield return [message.GetProperty("Id").GetByte(), Convert.FromHexString(message.GetProperty("Program").GetString()!)];
    }

    [Fact]
    public void NativeSpacingConsumesItsOperandAndPrintingAtDelayOneStillEmitsX1Sound()
    {
        var text = new Text([0x89, 0x86, 8, 65, 0x83, 3, 66, 0x82]);
        Assert.Empty(text.Advance().Commands);
        var a = text.Advance(); Assert.Equal((byte)0x0B, a.SoundCommand);
        Assert.Contains(new Text.Command(Text.CommandKind.WriteTile, 0x8A6, 65), a.Commands);
        var b = text.Advance(); Assert.Equal((byte)0x0B, b.SoundCommand);
        Assert.Equal(new Text.Command(Text.CommandKind.WriteTile, 0x8AA, 66), Assert.Single(b.Commands));
        Assert.True(text.Advance().Finished);
    }

    [Theory, MemberData(nameof(Programs))]
    public void EveryNativeProgramContinuesThroughBinaryAndJsonSaves(byte id, byte[] program)
    {
        var text = new Text(program); int glyphs = 0, pages = 0;
        for (int tick = 0; text.Active; tick++)
        {
            Assert.True(tick < 6000, $"X1 message{id:X2} did not terminate.");
            var json = new Text(program); json.Restore(JsonSerializer.Deserialize<Text.State>(JsonSerializer.Serialize(text.Snapshot)));
            using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
            binary.WriteObject(text); bytes.Position = 0;
            var restored = Assert.IsType<Text>(binary.ReadObject()); binary.Resolve();
            var input = new Text.Input(AdvanceRequested: tick % 7 == 0, StartHeld: tick % 9 == 0, Frame: (byte)tick,
                ResourceQueueBlocked: tick < 2);
            if (text.Snapshot.Phase == Text.Phase.PageWait) pages++;
            var step = text.Advance(input);
            Assert.Equal(JsonSerializer.Serialize(step), JsonSerializer.Serialize(json.Advance(input)));
            Assert.Equal(JsonSerializer.Serialize(step), JsonSerializer.Serialize(restored.Advance(input)));
            Assert.Equal(text.Snapshot, json.Snapshot); Assert.Equal(text.Snapshot, restored.Snapshot);
            glyphs += step.Commands.Count(c => c.Kind == Text.CommandKind.WriteTile && (c.Value & 0x2000) == 0);
        }
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/x1-capsule-dialogue-source.json")));
        var source = receipt.RootElement.GetProperty("messages").EnumerateArray().Single(m => m.GetProperty("message").GetByte() == id);
        int controls = source.GetProperty("commands").EnumerateArray().Sum(c => 1 + c.GetProperty("operands").GetArrayLength());
        Assert.True(pages > 0); Assert.Equal(program.Length - controls, glyphs);
    }

    [Fact]
    public void InvalidProgramsAndSnapshotsFailBeforeMutation()
    {
        foreach (var program in new byte[][] { [], [65], [0x83], [0x89, 0x82], [0x84, 0x82], [0x82, 65] })
            Assert.Throws<InvalidDataException>(() => new Text(program));
        var text = new Text([0x89, 0x86, 8, 65, 0x82]); text.Advance(); var before = text.Snapshot;
        foreach (var bad in new[] { before with { Position = 1 }, before with { Phase = (Text.Phase)99 },
            before with { WaitRemaining = 257 }, before with { ProgramSha256 = "bad" } })
        {
            Assert.ThrowsAny<ArgumentException>(() => text.Restore(bad)); Assert.Equal(before, text.Snapshot);
        }
    }
}
