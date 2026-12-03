using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;
using Control = XSharp.Engine.Players.X2ArmorCapsuleHologramControl;

namespace XSharp.Tests;

public sealed class X2CapsuleHologramTests
{
    [Theory]
    [InlineData(1, 0x0D)] [InlineData(6, 0x0C)] [InlineData(7, 0x0B)]
    [InlineData(8, 0x0E)] [InlineData(11, 0x19)]
    public void SourceFacingMessageAndFadeMarkersRetainTheirOrder(int stage, byte message)
    {
        var control = new Control(stage); Assert.Equal(stage is 6 or 11, control.MirrorSourceFacing);
        var initial = control.Advance(); Assert.Equal((byte)0xF6, initial.AudioControlCommand);
        Assert.Equal((byte)2, initial.AudioControlParameter);
        for (int tick = 2; tick <= 38; tick++)
        {
            var step = control.Advance(); Assert.Equal((tick - 2) % 4 != 3, step.Draw);
            Assert.Equal(tick == 38 ? message : (byte?)null, step.DialogueMessage);
        }
        var opening = control.Advance(new(Visible: true, Printing: true));
        Assert.True(opening.CreatePortrait); Assert.Equal((byte)0x5B, opening.SoundCommand);
        control.Advance(); var fading = control.Advance();
        Assert.Equal((byte)0xF5, fading.AudioControlCommand); Assert.Equal((byte)0x10, fading.AudioControlParameter);
        for (int tick = 1; tick <= 36; tick++)
        {
            var step = control.Advance(); Assert.Equal(tick == 18 ? (byte?)0xF1 : null, step.AudioControlCommand);
            Assert.Equal(tick == 36, step.RestorePlayerAndCamera);
        }
        Assert.True(control.Advance().Remove); Assert.Equal(default, control.Advance());
    }
    public static IEnumerable<object[]> MouthCases => from oldMouth in new byte[] { 0, 1, 2, 255 }
        from mouth in new byte[] { 0, 1, 2, 255 } from printing in new[] { false, true }
        from advance in new[] { false, true } select new object[] { oldMouth, mouth, printing, advance };
    [Theory, MemberData(nameof(MouthCases))]
    public void MouthGateMatchesBoundedExecutionOfTheOriginalInstructions(byte oldMouth, byte mouth, bool printing, bool advance)
    {
        using var json = Receipt(); var memory = new Dictionary<int, byte>();
        foreach (var span in json.RootElement.GetProperty("source").EnumerateArray())
        {
            int address = Convert.ToInt32(span.GetProperty("address").GetString(), 16);
            var raw = Convert.FromHexString(span.GetProperty("bytes").GetString()!);
            for (int i = 0; i < raw.Length; i++) memory[address + i] = raw[i];
        }
        memory[0x1F3F] = printing ? (byte)128 : (byte)0; memory[0x60] = advance ? (byte)1 : (byte)0;
        memory[0x1F51] = mouth; memory[0x36] = oldMouth; memory[2] = 2;
        int pc = 0x29B4AA, a = 0, advances = 0; bool z = false, n = false; byte? selected = null;
        byte Fetch() => memory[pc++]; int Word() => Fetch() | Fetch() << 8;
        void Flags() { z = a == 0; n = (a & 128) != 0; }
        for (int budget = 0; ; budget++)
        {
            Assert.True(budget < 40); byte op = Fetch(); if (op == 0x60) break;
            switch (op)
            {
                case 0xAD: a = memory[Word()]; Flags(); break;
                case 0xA5: a = memory[Fetch()]; Flags(); break;
                case 0xA9: a = Fetch(); Flags(); break;
                case 0x85: memory[Fetch()] = (byte)a; break;
                case 0x64: memory[Fetch()] = 0; break;
                case 0xC5: z = a == memory[Fetch()]; break;
                case 0x30: case 0xF0: case 0xD0: case 0x80:
                    int offset = (sbyte)Fetch(); if (op == 0x80 || op == 0x30 && n || op == 0xF0 && z || op == 0xD0 && !z) pc += offset; break;
                case 0x22:
                    int target = Word() | Fetch() << 16;
                    if (target == 0x08C690) selected = (byte)a;
                    else { Assert.Equal(0x08C673, target); advances++; }
                    break;
                default: throw new InvalidDataException($"Unknown X2 mouth opcode {op:X2}.");
            }
        }
        var control = new Control(1); for (int i = 0; i < 38; i++) control.Advance();
        control.Advance(new(Visible: true, Printing: true, Mouth: oldMouth));
        control.Advance(new(Printing: printing, Mouth: mouth, AdvanceSpeech: advance));
        Assert.Equal(selected ?? 2, control.Snapshot.Animation); Assert.Equal(8 - advances, control.Snapshot.AnimationRemaining);
        Assert.Equal(memory[0x36], control.Snapshot.PreviousMouth);
        Assert.Equal(memory[2] == 4 ? Control.Phase.DematerializeStart : Control.Phase.Speaking, control.Snapshot.Phase);
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void WorldAndPortraitContinueAcrossEveryJsonAndBinaryBoundary(bool portrait)
    {
        var control = new Control(6, portrait);
        for (int tick = 0; tick < 180; tick++)
        {
            var input = new Control.Dialogue(tick < 70, tick < 70, (byte)(tick % 3), tick % 2 == 0);
            var copy = new Control(6, portrait); copy.Restore(JsonSerializer.Deserialize<Control.State>(JsonSerializer.Serialize(control.Snapshot)));
            using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
            binary.WriteObject(control); bytes.Position = 0; var restored = Assert.IsType<Control>(binary.ReadObject()); binary.Resolve();
            var step = control.Advance(input); Assert.Equal(step, copy.Advance(input)); Assert.Equal(step, restored.Advance(input));
            if (portrait) { Assert.Null(step.SoundCommand); Assert.Null(step.AudioControlCommand); }
        }
        Assert.False(control.Active);
    }
    [Fact]
    public void InvalidSnapshotsDoNotReplaceTheCurrentController()
    {
        var control = new Control(7); var before = control.Snapshot;
        foreach (var invalid in new[] { before with { Stage = 2 }, before with { BlinkRemaining = 0 }, before with { Animation = 0 } })
        { Assert.ThrowsAny<ArgumentException>(() => control.Restore(invalid)); Assert.Equal(before, control.Snapshot); }
    }
    private static JsonDocument Receipt() => JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
        "Fixtures/Armor/x2-capsule-hologram-source.json")));
}
