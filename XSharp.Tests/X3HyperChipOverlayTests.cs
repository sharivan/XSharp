using System.Text.Json;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X3HyperChipOverlayTests
{
    private static readonly ArmorParts[] Parts = [ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs];

    [Fact]
    public void TerminalRoutingMatchesTheRetainedNativeBranchForEveryRewardAndHyperCycle()
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/Armor/x3-capsule-overlay-source.json")));
        var spans = receipt.RootElement.GetProperty("source").EnumerateArray().ToArray();
        byte[] code = Convert.FromHexString(spans.Single(r => r.GetProperty("address").GetString() == "05C6C7").GetProperty("bytes").GetString()!);
        byte[] parts = Convert.FromHexString(spans.Single(r => r.GetProperty("address").GetString() == "86CDDB").GetProperty("bytes").GetString()!);
        var animations = receipt.RootElement.GetProperty("sheets")[0].GetProperty("animations");
        int cases = 0;
        for (byte reward = 0; reward <= 8; reward++)
        for (byte cycle = 0; cycle < (reward == 8 ? 4 : 1); cycle++)
        foreach (bool outbound in new[] { false, true })
        {
            var control = new X3ArmorCapsuleOverlayControl(Parts[reward & 3], reward >= 4, outbound, reward == 8);
            int selector = cycle != 0 ? 2 : outbound ? 1 : 0;
            control.Restore(control.Snapshot with { Phase = X3ArmorCapsuleOverlayControl.Phase.Animate,
                Cycle = cycle, Entry = animations[selector].GetProperty("entries").GetArrayLength() - 2, AnimationRemaining = 1 });
            var step = control.Advance();
            var ram = new byte[256]; ram[0x0B] = reward; ram[0x36] = cycle;
            ram[0x0F] = 128; int pc = 0xC76E, a = 0, x = 0, y = 0; bool zero = false, negative = false;
            int? resource = null, selected = null;
            int Read() => code[pc++ - 0xC6C7];
            void Set(int value) { a = value & 255; zero = a == 0; negative = (a & 128) != 0; }
            void Branch(bool take) { int delta = (sbyte)Read(); if (take) pc += delta; }
            for (int count = 0; pc != 0xC7A1 && count < 100; count++)
            {
                switch (Read())
                {
                    case 0xA5: Set(ram[Read()]); break;
                    case 0xC9: int delta = a - Read(); zero = (delta & 255) == 0; negative = (delta & 128) != 0; break;
                    case 0xD0: Branch(!zero); break;
                    case 0xE6: int address = Read(); ram[address]++; zero = ram[address] == 0; negative = (ram[address] & 128) != 0; break;
                    case 0x10: Branch(!negative); break;
                    case 0xA8: y = a; break;
                    case 0x0A: Set(a << 1); break;
                    case 0xAA: x = a; break;
                    case 0xBD: int table = Read() | Read() << 8; Assert.Equal(0xCDDB, table); Set(parts[x]); break;
                    case 0x85: ram[Read()] = (byte)a; break;
                    case 0x98: Set(y); break;
                    case 0x20: Assert.Equal(0xC7AC, Read() | Read() << 8); resource = (0x60 + (a & 3)) * 2; break;
                    case 0xA9: Set(Read()); break;
                    case 0x22: Assert.Equal(0x04B967, Read() | Read() << 8 | Read() << 16); selected = a; ram[0x0F] = 0; break;
                    case 0x80: Branch(true); break;
                    case 0x24: int flags = ram[Read()]; zero = (a & flags) == 0; break;
                    case 0x50: Branch(true); break; //Terminal80 and selector02's first00 both have overflow clear.
                    default: throw new InvalidOperationException($"Unexpected terminal-branch opcode at{pc - 1:X4}.");
                }
            }
            Assert.Equal(0xC7A1, pc);
            Assert.Equal(ram[0x36], control.Snapshot.Cycle);
            Assert.Equal(ram[1] == 4, control.Snapshot.Phase == X3ArmorCapsuleOverlayControl.Phase.Finish);
            Assert.Equal(resource.HasValue, step.RequestGraphics);
            if (resource.HasValue) { Assert.Equal(resource.Value, control.GraphicsRequest); Assert.Equal(ram[0x16], control.AnimationSheet); Assert.Equal(2, selected); }
            cases++;
        }
        Assert.Equal(24, cases);
    }

    [Theory]
    [InlineData(false, 231)]
    [InlineData(true, 171)]
    public void AllFourPartsUseSourceTimelinesAndOnlyTheFirstPartWaitsForGraphics(bool outbound, int removedAt)
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/Armor/x3-capsule-overlay-source.json")));
        var animations = receipt.RootElement.GetProperty("sheets")[0].GetProperty("animations");
        var control = new X3ArmorCapsuleOverlayControl(ArmorParts.Helmet, outbound: outbound, hyperChip: true);
        int cycle = 0, entry = 0, age = 0, start = outbound ? 2 : 7, markers = 0, sounds = 0;
        var requests = new List<(int Tick, ushort Resource)>();
        for (int tick = 1; tick <= removedAt; tick++)
        {
            var step = control.Advance();
            if (step.RequestGraphics) requests.Add((tick, control.GraphicsRequest));
            if (step.SoundCommand.HasValue) { Assert.Equal((byte)0x2B, step.SoundCommand); sounds++; }
            Assert.Equal(tick == start - 1, step.InitializePresentation);
            if (tick < start) { Assert.False(step.Draw); continue; }
            if (tick == removedAt)
            {
                Assert.True(step.Remove); Assert.False(step.Draw); Assert.False(control.Active); break;
            }
            var entries = animations[cycle == 0 ? outbound ? 1 : 0 : 2].GetProperty("entries");
            if (age == entries[entry].GetProperty("duration").GetInt32()) { entry++; age = 0; }
            bool switched = false;
            if ((entries[entry].GetProperty("flags").GetInt32() & 128) != 0 && cycle < 3)
            {
                cycle++; entry = age = 0; switched = true;
                entries = animations[2].GetProperty("entries");
            }
            var frame = entries[entry];
            Assert.Equal(Parts[cycle], control.Part);
            Assert.Equal((byte)(0x8D + cycle), control.AnimationSheet);
            Assert.True(step.Draw); Assert.Equal(frame.GetProperty("image").GetByte(), step.Image);
            Assert.Equal(frame.GetProperty("flags").GetByte(), step.AnimationFlags);
            Assert.Equal(!switched && tick != start && (step.AnimationFlags & 64) != 0, step.RequestReward);
            if (step.RequestReward) markers++;
            age++;
        }
        Assert.Equal(4, control.Snapshot.Cycle);
        Assert.Equal(outbound ? 0 : 1, sounds);
        Assert.Equal(outbound ? 6 : 8, markers); //The source holds flag40 for two updates per incoming/02 cycle.
        var expected = outbound ? new[] { (14, (ushort)194), (66, (ushort)196), (118, (ushort)198) }
            : new[] { (1, (ushort)192), (74, (ushort)194), (126, (ushort)196), (178, (ushort)198) };
        Assert.Equal(expected, requests);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EveryHyperCycleContinuesAcrossJsonAndBinarySnapshots(bool outbound)
    {
        var control = new X3ArmorCapsuleOverlayControl(ArmorParts.Helmet, outbound: outbound, hyperChip: true);
        for (int tick = 0; tick < 240; tick++)
        {
            var restored = new X3ArmorCapsuleOverlayControl(ArmorParts.Arms);
            restored.Restore(JsonSerializer.Deserialize<X3ArmorCapsuleOverlayControl.State>(JsonSerializer.Serialize(control.Snapshot)));
            using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
            binary.WriteObject(control); bytes.Position = 0;
            var copied = Assert.IsType<X3ArmorCapsuleOverlayControl>(binary.ReadObject()); binary.Resolve();
            var step = control.Advance();
            Assert.Equal(step, restored.Advance()); Assert.Equal(step, copied.Advance());
            Assert.Equal(control.Snapshot, copied.Snapshot); Assert.Equal(control.Part, copied.Part);
        }
    }

    [Fact]
    public void HyperSnapshotsRejectImpossibleCyclesAndKeepOldOrdinaryJsonCompatible()
    {
        var ordinary = new X3ArmorCapsuleOverlayControl(ArmorParts.Arms);
        ordinary.Restore(JsonSerializer.Deserialize<X3ArmorCapsuleOverlayControl.State>(
            "{\"Part\":4,\"Enhanced\":false,\"Outbound\":false,\"Phase\":0,\"WaitRemaining\":0,\"Entry\":-1,\"AnimationRemaining\":0}"));
        Assert.False(ordinary.HyperChip); Assert.Equal(ArmorParts.Arms, ordinary.Part);
        var control = new X3ArmorCapsuleOverlayControl(ArmorParts.Helmet, hyperChip: true); var initial = control.Snapshot;
        foreach (var value in new[] { initial with { Part = ArmorParts.Arms }, initial with { Enhanced = false },
            initial with { Cycle = 1 }, initial with { Cycle = 4 }, initial with { Cycle = 5 }, initial with { HyperChip = false, Cycle = 1 } })
        { Assert.Throws<ArgumentException>(() => control.Restore(value)); Assert.Equal(initial, control.Snapshot); }
        Assert.Throws<ArgumentException>(() => new X3ArmorCapsuleOverlayControl(ArmorParts.Arms, hyperChip: true));
    }

    [Fact]
    public void HyperRewardRecordsAndEquipsAllFourChipsOnceAndPreservesTheSelectedWeapon()
    {
        var engine = new Mock<BaseEngine> { CallBase = true }.Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("hyper", new LevelDefinition("stage", () => new MemoryStream())));
        engine.RegisterSpecialWeapon(new(BaseEngine.HyperChargeWeaponId, "Hyper Charge", 28, 1), _ => true);
        engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, 3);
        Assert.False(engine.TryAcquireX3HyperChip());
        foreach (var slot in Parts) Assert.True(engine.TryAcquireX3ArmorCapsule(slot));
        string selected = engine.SelectedSpecialWeapon?.Id;
        Assert.True(engine.TryAcquireX3HyperChip());
        foreach (var slot in Parts)
        {
            Assert.Equal(new ArmorPartEquipment(OriginalGame.X3, true), engine.PlayerArmorEquipment.Get(slot));
            Assert.True(engine.GameManager.OwnsArmorUpgrade(OriginalGame.X3, slot, true));
        }
        Assert.Equal(selected, engine.SelectedSpecialWeapon?.Id);
        Assert.Equal(28, engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId));
        string saved = engine.GameManager.CaptureState();
        engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, 2);
        engine.EquipArmor(ArmorLoadout.Empty);
        Assert.False(engine.TryAcquireX3HyperChip());
        Assert.Equal(2, engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId));
        Assert.Equal(ArmorLoadout.Empty, engine.PlayerArmorEquipment);
        engine.GameManager.RestoreState(saved);
        foreach (var slot in Parts)
            Assert.True(engine.GameManager.OwnsArmorUpgrade(OriginalGame.X3, slot, true));
        Assert.False(engine.TryAcquireX3HyperChip());
    }
}
