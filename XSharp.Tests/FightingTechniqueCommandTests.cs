using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;
using Control = XSharp.Engine.Players.FightingTechniqueCommandControl;

namespace XSharp.Tests;

public sealed class FightingTechniqueCommandTests
{
    private static readonly Control.Admission Ready = new(true, 32, 0);

    [Theory]
    [InlineData(OriginalGame.X1, false)] [InlineData(OriginalGame.X1, true)]
    [InlineData(OriginalGame.X2, false)] [InlineData(OriginalGame.X2, true)]
    public void NativeBytesAndPortAgreeForCommandsGapsBothShotEdgesAndEveryAdmissionGate(OriginalGame game, bool right)
    {
        foreach (int gap in new[] { 1, 19, 20, 21, 22 })
        foreach (bool release in new[] { false, true })
        {
            var c = new Control(game); var native = new NativeCommand(game);
            Keys previous = Keys.NONE;
            Keys forward = right ? Keys.RIGHT : Keys.LEFT;
            Keys[] directions = game == OriginalGame.X1
                ? [Keys.DOWN, Keys.DOWN | forward, forward] : [forward, Keys.DOWN, Keys.DOWN | forward];
            foreach (var direction in directions)
            {
                Check(direction | (release ? Keys.SHOT : Keys.NONE), Ready);
                for (int i = 1; i < gap; i++) Check(release ? Keys.SHOT : Keys.NONE, Ready);
            }
            bool accepted = Check(release ? Keys.NONE : Keys.SHOT, Ready);
            Assert.Equal(gap <= 20, accepted);
            bool Check(Keys keys, Control.Admission admission)
            {
                Keys pressed = keys & ~previous;
                var expected = native.Advance(keys, previous, pressed, right, admission);
                bool actual = c.Advance(keys, previous, pressed, right, admission);
                Assert.Equal(expected, actual); Assert.Equal(native.State, c.Snapshot);
                previous = keys; return actual;
            }
        }
        // Independently execute the native helper for all 256 action bytes.
        for (int state = 0; state < 256; state++)
        {
            var c = new Control(game); var native = new NativeCommand(game);
            var snapshot = new Control.State(Control.Phase.AttackEdge, 1); c.Restore(snapshot); native.Restore(snapshot);
            var input = Ready with { NativePlayerState = (byte)state };
            Assert.Equal(native.Advance(Keys.SHOT, Keys.NONE, Keys.SHOT, right, input), c.Advance(Keys.SHOT, Keys.NONE, Keys.SHOT, right, input));
            Assert.Equal(native.State, c.Snapshot);
        }
        foreach (var rejected in new[] { Ready with { Owned = false }, Ready with { NativeHealth = 31 },
            Ready with { NativeHealth = 0xA0 }, Ready with { ActorInhibited = true },
            Ready with { ChargedProjectileActive = true }, Ready with { SpecialWeaponSelected = true } })
        {
            var c = new Control(game); var native = new NativeCommand(game);
            var saved = new Control.State(Control.Phase.AttackEdge, 20); c.Restore(saved); native.Restore(saved);
            Assert.False(c.Advance(Keys.SHOT, Keys.NONE, Keys.SHOT, right, rejected));
            Assert.False(native.Advance(Keys.SHOT, Keys.NONE, Keys.SHOT, right, rejected));
            Assert.Equal(native.State, c.Snapshot);
        }
    }

    [Theory]
    [InlineData(OriginalGame.X1)] [InlineData(OriginalGame.X2)]
    public void NativeInstructionOracleMatchesChangingDirectionsFacingAndSavedParserClocks(OriginalGame game)
    {
        var random = new Random(0x8165); var c = new Control(game); var native = new NativeCommand(game);
        Keys previous = Keys.NONE; bool right = true;
        for (int tick = 0; tick < 6000; tick++)
        {
            Keys keys = new[] { Keys.NONE, Keys.DOWN, Keys.DOWN | Keys.RIGHT, Keys.RIGHT,
                Keys.DOWN | Keys.LEFT, Keys.LEFT, Keys.UP, Keys.LEFT | Keys.RIGHT }[random.Next(8)];
            if (random.Next(3) == 0) keys |= Keys.SHOT;
            if (random.Next(17) == 0) right = !right;
            Keys pressed = keys & ~previous;
            if (random.Next(31) == 0) pressed |= Keys.SHOT;
            var input = Ready with { Owned = random.Next(7) != 0,
                NativeHealth = random.Next(7) == 0 ? (byte)31 : (byte)32,
                NativePlayerState = new byte[] { 0, 2, 4, 10, 20, 6, 18 }[random.Next(7)] };
            var before = c.Snapshot;
            var expected = native.Advance(keys, previous, pressed, right, input);
            Assert.Equal(expected, c.Advance(keys, previous, pressed, right, input));
            Assert.Equal(native.State, c.Snapshot);
            var restored = new Control(game); restored.Restore(before);
            Assert.Equal(expected, restored.Advance(keys, previous, pressed, right, input));
            Assert.Equal(c.Snapshot, restored.Snapshot);
            if (tick % 101 == 0)
            {
                using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
                binary.WriteObject(c); bytes.Position = 0;
                var copy = Assert.IsType<Control>(binary.ReadObject()); binary.Resolve();
                Assert.Equal(c.Game, copy.Game); Assert.Equal(c.Snapshot, copy.Snapshot);
            }
            previous = keys;
        }
    }

    [Fact]
    public void InvalidSnapshotsAndNonFightingGameCannotEnterTheParser()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Control(OriginalGame.X3));
        var c = new Control(OriginalGame.X1);
        Assert.Throws<ArgumentException>(() => c.Restore(new(Control.Phase.AttackEdge, 0)));
        Assert.Throws<ArgumentException>(() => c.Restore(new(Control.Phase.Neutral, 21)));
        Assert.Throws<ArgumentException>(() => c.Restore(new((Control.Phase)99, 1)));
        Assert.Equal(default, c.Snapshot);
    }

    /// <summary>Bounded M8/X8 test interpreter for the retained original parser
    /// bytes, not a second C# command algorithm. Unknown opcodes/calls fail closed.
    /// The X2 C664 action request is observed at its boundary, not emulated as a
    /// claim of the following player physics or attack's correctness.</summary>
    private sealed class NativeCommand
    {
        private readonly Dictionary<int, byte> code = new();
        private readonly byte[] ram = new byte[65536];
        private readonly int entry, page, ownership;
        private readonly bool x2;
        public Control.State State => new((Control.Phase)(ram[page + 0x7F] / 2), ram[page + 0x80]);
        internal NativeCommand(OriginalGame game)
        {
            x2 = game == OriginalGame.X2; page = x2 ? 0x9D8 : 0xBA8;
            entry = x2 ? 0xC52E : 0xA058; ownership = x2 ? 0x1FB1 : 0x1F7E;
            using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/secret-techniques-source.json")));
            var selected = source.RootElement.GetProperty("games").EnumerateArray().Single(g => g.GetProperty("game").GetString() == game.ToString());
            var block = selected.GetProperty("source")[0]; int address = Convert.ToInt32(block.GetProperty("address").GetString(), 16) & 65535;
            byte[] bytes = Convert.FromHexString(block.GetProperty("bytes").GetString()!);
            for (int i = 0; i < bytes.Length; i++) code.Add(address + i, bytes[i]);
        }
        public void Restore(Control.State state)
        { ram[page + 0x7F] = (byte)((int)state.Phase * 2); ram[page + 0x80] = state.Remaining; }
        private static byte Native(Keys keys) => (byte)((keys.HasFlag(Keys.RIGHT) ? 1 : 0) | (keys.HasFlag(Keys.LEFT) ? 2 : 0) |
            (keys.HasFlag(Keys.DOWN) ? 4 : 0) | (keys.HasFlag(Keys.UP) ? 8 : 0) | (keys.HasFlag(Keys.SHOT) ? 64 : 0));
        public bool Advance(Keys held, Keys previous, Keys pressed, bool right, Control.Admission input)
        {
            ram[page + 0x37] = Native(held); ram[page + 0x39] = Native(previous); ram[page + 0x3B] = Native(pressed);
            ram[page + 0x69] = right ? (byte)64 : (byte)0;
            ram[page + 0x8D] = input.ActorInhibited ? (byte)1 : (byte)0;
            ram[page + 0x7D] = input.ChargedProjectileActive ? (byte)1 : (byte)0;
            ram[page + 0x33] = input.SpecialWeaponSelected ? (byte)1 : (byte)0;
            ram[page + 0x27] = input.NativeHealth; ram[page + 2] = input.NativePlayerState;
            ram[ownership] = input.Owned ? (byte)128 : (byte)0;
            int pc = entry, a = 0, x = 0; bool z = false, v = false, accepted = false;
            var calls = new Stack<int>();
            byte Fetch() => code.TryGetValue(pc++, out var b) ? b : throw new InvalidDataException("Native command left retained source.");
            int Word() { int lo = Fetch(); return lo | Fetch() << 8; }
            void Z(int value) => z = (value & 255) == 0;
            void Store(int address) { ram[address] = (byte)a; if (!x2 && address == page + 2 && a == 0x42) accepted = true; }
            void Branch(bool condition) { int delta = unchecked((sbyte)Fetch()); if (condition) pc += delta; }
            for (int budget = 0; budget < 160; budget++)
            {
                switch (Fetch())
                {
                    case 0xA6: x = ram[page + Fetch()]; Z(x); break;
                    case 0x7C: int table = Word() + x; pc = code[table] | code[table + 1] << 8; break;
                    case 0xA5: a = ram[page + Fetch()]; Z(a); break;
                    case 0xAD: a = ram[Word()]; Z(a); break;
                    case 0xA9: a = Fetch(); Z(a); break;
                    case 0x29: a &= Fetch(); Z(a); break;
                    case 0x25: a &= ram[page + Fetch()]; Z(a); break;
                    case 0x45: a ^= ram[page + Fetch()]; Z(a); break;
                    case 0xC9: Z(a - Fetch()); break;
                    case 0xCD: Z(a - ram[Word()]); break;
                    case 0x24: byte value = ram[page + Fetch()]; z = (a & value) == 0; v = (value & 64) != 0; break;
                    case 0x89: z = (a & Fetch()) == 0; break;
                    case 0x85: Store(page + Fetch()); break;
                    case 0x8D: Store(Word()); break;
                    case 0x64: ram[page + Fetch()] = 0; break;
                    case 0xC6: int at = page + Fetch(); ram[at]--; Z(ram[at]); break;
                    case 0x04: int bits = page + Fetch(); z = (ram[bits] & a) == 0; ram[bits] |= (byte)a; break;
                    case 0xD0: Branch(!z); break;
                    case 0xF0: Branch(z); break;
                    case 0x70: Branch(v); break;
                    case 0x20:
                        int target = Word();
                        if (x2 && target == 0xC664) { Assert.Equal(0x42, a); accepted = true; }
                        else { calls.Push(pc); pc = target; }
                        break;
                    case 0x60: if (calls.Count == 0) return accepted; pc = calls.Pop(); break;
                    default: throw new InvalidDataException($"Unreviewed command opcode at{pc - 1:X4}.");
                }
            }
            throw new InvalidDataException("Native command exceeded its instruction budget.");
        }
    }
}
