using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;
using Control = XSharp.Engine.Players.X1CapsuleDialogueWindowControl;

namespace XSharp.Tests;

public sealed class X1CapsuleDialogueWindowTests
{
    [Theory]
    [InlineData(2)] [InlineData(3)] [InlineData(4)] [InlineData(5)] [InlineData(8)] [InlineData(9)]
    public void ResourceWaitOpeningTextAndFullClosingUseX1Scheduling(int stage)
    {
        var window = new Control(stage);
        Assert.Equal(default, window.Advance(new(ResourceBusy: true)));
        Assert.True(window.Advance().RequestTextMapClear);
        var initialize = window.Advance(new(ResourceBusy: true));
        Assert.True(initialize.InitializeWindow);
        Assert.Equal(stage == 5 ? null : (byte?)0x12, initialize.PaletteTransfer);
        Assert.Equal(new Control.Geometry(128, 80, 0, 0), initialize.Mask);
        for (int i = 1; i <= 88; i++)
        {
            var step = window.Advance(); Assert.False(step.BeginText);
            Assert.Equal(new Control.Geometry(128, 80, (byte)i, (byte)System.Math.Min(i, 48)), step.Mask);
        }
        Assert.True(window.Advance().BeginText);
        for (int i = 0; i < 20; i++)
        {
            Assert.Equal(default, window.Advance(new(TextRunning: true)));
            Assert.Equal(Control.Phase.WaitForText, window.Snapshot.Phase);
        }
        Assert.Equal(default, window.Advance()); Assert.Equal(Control.Phase.Closing, window.Snapshot.Phase);
        for (int i = 1; i <= 88; i++)
        {
            var step = window.Advance(new(ResourceBusy: true));
            Assert.False(step.FinishPrinting);
            Assert.Equal(new Control.Geometry(128, 80, (byte)(88 - i), (byte)System.Math.Max(48 - i, 0)), step.Mask);
        }
        Assert.Equal(default, window.Advance(new(ResourceBusy: true)));
        var finish = window.Advance();
        Assert.True(finish.FinishPrinting); Assert.True(finish.ClearMask); Assert.True(finish.ReleaseSceneLocks);
        Assert.False(finish.Remove);
        var cleanup = window.Advance(); Assert.True(cleanup.Remove); Assert.True(cleanup.RestorePreviousScene);
        Assert.Equal((byte)(0x60 + stage * 2), cleanup.RestorePaletteTransfer);
        Assert.False(window.Active); Assert.Equal(default, window.Advance());
    }

    [Fact]
    public void EveryOpeningAndClosingExtentMatchesOriginalInstructionsIncludingResourceBusyBoundary()
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/x1-capsule-dialogue-source.json")));
        var span = receipt.RootElement.GetProperty("source").EnumerateArray().Single(e => e.GetProperty("address").GetString() == "83F51A");
        byte[] source = Convert.FromHexString(span.GetProperty("bytes").GetString()!);
        foreach (bool opening in new[] { false, true })
        foreach (bool busy in new[] { false, true })
        for (int extent = 0; extent <= 88; extent++)
        {
            byte width = (byte)extent, height = (byte)(opening ? System.Math.Min(extent, 48) : System.Math.Max(extent - 40, 0));
            var ram = new byte[65536];
            ram[7] = 88; ram[8] = 48; ram[0x1A] = width; ram[0x1B] = height; ram[2] = opening ? (byte)0 : (byte)4;
            ram[0x1F25] = busy ? (byte)1 : (byte)0;
            int pc = opening ? 0x83F5C5 : 0x83F5FB, a = 0;
            bool zero = false, text = false, mask = false, finish = false;
            byte Fetch() => source[pc++ - 0x83F51A];
            int Word() => Fetch() | Fetch() << 8;
            for (int budget = 0; ; budget++)
            {
                Assert.True(budget < 64);
                if (pc == 0x83F61A) { finish = true; break; } // Queue accepted: cleanup body follows.
                byte op = Fetch(); if (op == 0x6B) break;
                switch (op)
                {
                    case 0x9C: ram[Word()] = 0; break;
                    case 0xA5: a = ram[Fetch()]; zero = a == 0; break;
                    case 0xAD: a = ram[Word()]; zero = a == 0; break;
                    case 0xA9: a = Fetch(); zero = a == 0; break;
                    case 0xC5: zero = a == ram[Fetch()]; break;
                    case 0x85: ram[Fetch()] = (byte)a; break;
                    case 0xEE: int address = Word(); ram[address]++; zero = ram[address] == 0; break;
                    case 0xE6: byte inc = Fetch(); ram[inc]++; zero = ram[inc] == 0; break;
                    case 0xC6: byte dec = Fetch(); ram[dec]--; zero = ram[dec] == 0; break;
                    case 0xF0: case 0xD0:
                        sbyte delta = (sbyte)Fetch(); if (op == 0xF0 ? zero : !zero) pc += delta; break;
                    case 0x22:
                        Assert.Equal(0x80E9EE, Word() | Fetch() << 16); text = true; break;
                    case 0x20:
                        Assert.Equal(0xF67E, Word()); mask = true; break;
                    default: throw new InvalidDataException($"Unreviewed X1 window opcode {op:X2}.");
                }
            }
            var window = new Control(3);
            window.Restore(new(3, opening ? Control.Phase.Opening : Control.Phase.Closing, width, height));
            var step = window.Advance(new(ResourceBusy: busy));
            Assert.Equal((ram[0x1A], ram[0x1B]), (window.Snapshot.HalfWidth, window.Snapshot.HalfHeight));
            Assert.Equal(text, step.BeginText); Assert.Equal(mask, step.Mask.HasValue); Assert.Equal(finish, step.FinishPrinting);
            Assert.Equal(finish ? Control.Phase.Cleanup : ram[2] == 2 ? Control.Phase.WaitForText :
                opening ? Control.Phase.Opening : Control.Phase.Closing, window.Snapshot.Phase);
        }
    }

    [Theory]
    [InlineData(2)] [InlineData(3)] [InlineData(4)] [InlineData(5)] [InlineData(8)] [InlineData(9)]
    [InlineData(0, false)] [InlineData(0, true)]
    public void SaveContinuationPreservesAllWindowPhases(int stage, bool farewell = false)
    {
        var window = farewell ? Control.CreateIntroFarewell() : new Control(stage);
        for (int tick = 0; tick < 240; tick++)
        {
            var input = new Control.Input(ResourceBusy: tick % 11 == 0, TextRunning: tick < 120);
            var json = new Control(stage);
            json.Restore(JsonSerializer.Deserialize<Control.State>(JsonSerializer.Serialize(window.Snapshot)));
            using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
            binary.WriteObject(window); bytes.Position = 0;
            var restored = Assert.IsType<Control>(binary.ReadObject()); binary.Resolve();
            var step = window.Advance(input);
            Assert.Equal(step, json.Advance(input)); Assert.Equal(step, restored.Advance(input));
            Assert.Equal(window.Snapshot, json.Snapshot); Assert.Equal(window.Snapshot, restored.Snapshot);
        }
        Assert.False(window.Active);
    }

    [Fact]
    public void InvalidGeometryAndPhaseAreRejectedBeforeStateMutation()
    {
        var window = new Control(3); var before = window.Snapshot;
        foreach (var state in new[] { before with { Stage = 1 }, before with { IntroFarewell = true }, before with { Phase = (Control.Phase)99 },
            before with { HalfWidth = 255 }, before with { Phase = Control.Phase.Opening, HalfWidth = 20, HalfHeight = 10 },
            before with { Phase = Control.Phase.WaitForText }, before with { Phase = Control.Phase.Cleanup, HalfWidth = 1 } })
        {
            Assert.ThrowsAny<ArgumentException>(() => window.Restore(state)); Assert.Equal(before, window.Snapshot);
        }
    }
}
