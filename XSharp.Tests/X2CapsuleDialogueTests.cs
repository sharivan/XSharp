using System.Text.Json.Nodes;
using System.Text;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2CapsuleDialogueTests
{
    private static byte[] Asset(string name) => File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules", name));
    private static X2CapsuleDialoguePresentation.Data Read(JsonNode? manifest = null)
    {
        using var stream = new MemoryStream(manifest == null ? Asset("ArmorCapsuleDialogueX2.json") : Encoding.UTF8.GetBytes(manifest.ToJsonString()));
        return X2CapsuleDialoguePresentation.Read(stream, Asset("ArmorCapsuleFontX2.bin"), Asset("ArmorCapsuleTextPaletteX2.bin"));
    }
    [Theory]
    [InlineData(0x0B)] [InlineData(0x0C)] [InlineData(0x0D)] [InlineData(0x0E)] [InlineData(0x19)]
    public void EveryNativeProgramRendersPreparedGlyphsAndRestoresMidMessage(byte message)
    {
        var data = Read(); Assert.Equal(5, data.Programs.Count);
        var text = new X3CapsuleDialogueTextControl(data.Programs[message]);
        var canvas = new X3CapsuleDialogueCanvas(data.Font, data.Palette); bool saved = false; int writes = 0;
        for (int tick = 0; tick < 5000 && text.Active; tick++)
        {
            var input = new X3CapsuleDialogueTextControl.Input(AdvanceRequested: tick > 150, StartHeld: tick > 150, Frame: (byte)tick);
            var step = text.Advance(input); canvas.Apply(step.Commands); writes += step.Commands.Count;
            if (!saved && text.Snapshot.Phase == X3CapsuleDialogueTextControl.Phase.CharacterWait)
            {
                using var stream = new MemoryStream(); using var binary = new BinarySerializer(stream);
                binary.WriteObject(text); stream.Position = 0; var copy = Assert.IsType<X3CapsuleDialogueTextControl>(binary.ReadObject()); binary.Resolve();
                Assert.Equal(text.Snapshot, copy.Snapshot); text = copy; saved = true;
            }
        }
        Assert.True(saved); Assert.False(text.Active); Assert.True(writes > 100);
        Assert.Equal((byte)0, text.Snapshot.Visible); Assert.Equal((byte)1, text.Snapshot.Mouth);
    }
    [Theory]
    [InlineData("Game")] [InlineData("FontHash")] [InlineData("ProgramHash")]
    [InlineData("Missing")] [InlineData("Duplicate")]
    public void InvalidPreparedDataFailsBeforeGraphicsCreation(string error)
    {
        var json = JsonNode.Parse(Asset("ArmorCapsuleDialogueX2.json"))!;
        switch (error)
        {
            case "Game": json["Game"] = "X3"; break;
            case "FontHash": json["Font"]!["FontSha256"] = "bad"; break;
            case "ProgramHash": json["Messages"]![0]!["Sha256"] = "bad"; break;
            case "Missing": json["Messages"]!.AsArray().RemoveAt(0); break;
            case "Duplicate": json["Messages"]!.AsArray().Add(json["Messages"]![0]!.DeepClone()); break;
        }
        Assert.Throws<InvalidDataException>(() => Read(json));
    }
}
