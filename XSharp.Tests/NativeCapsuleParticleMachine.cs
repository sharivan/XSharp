using System.Text.Json;
using Xunit;

namespace XSharp.Tests;

// Execute retained X1 small-pool37 / X2-X3 scene39 bytes and their Q8 motion helpers.
// The drawing boundary and animation selector are intercepted; this is not
// a PPU, scene allocator or scheduling parity test. Unknown reads/opcodes fail.
internal sealed class NativeCapsuleParticleMachine
{
    private const int Dp = 0x1818; // Keep actor fields separate from absolute scratch0000.
    private readonly byte[] memory = new byte[65536];
    private readonly Dictionary<int, byte> code = [];
    private readonly Stack<int> returns = [];
    private readonly Stack<byte> status = [];
    private readonly ushort random;
    private readonly bool x1, x2;
    private int pc, a, x; private bool m8 = true, x8 = true, carry, negative, zero;
    public int RandomCalls { get; private set; }
    public bool Removed { get; private set; }
    public bool Draw { get; private set; }
    public int YRaw => Read(Dp + 7, 3);
    public short Velocity => unchecked((short)Read(Dp + 0x1C, 2));
    private int Mask => m8 ? 255 : 65535;
    private int Width => m8 ? 1 : 2;

    public NativeCapsuleParticleMachine(byte growth, ushort y, ushort random, bool x1 = false, bool x2 = false)
    {
        this.random = random; this.x1 = x1; this.x2 = x2;
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            $"Fixtures/Armor/x{(x1 ? 1 : x2 ? 2 : 3)}-capsule-particle-source.json")));
        foreach (var span in receipt.RootElement.GetProperty("source").EnumerateArray())
        {
            int start = Convert.ToInt32(span.GetProperty("address").GetString(), 16);
            var bytes = Convert.FromHexString(span.GetProperty("bytes").GetString()!);
            for (int i = 0; i < bytes.Length; i++) code[start + i] = bytes[i];
        }
        memory[Dp] = 1; memory[Dp + 0x0B] = growth; Write(Dp + 7, y << 8, 3);
    }
    private int Read(int address, int size)
    {
        int value = 0;
        // Bank00's upper half is ROM as well: X2's motion helper lives there.
        for (int i = 0; i < size; i++) value |= (address < 0x8000 ? memory[address + i] : code[address + i]) << (8 * i);
        return value;
    }
    private void Write(int address, int value, int size)
    { for (int i = 0; i < size; i++) memory[address + i] = (byte)(value >> (8 * i)); }
    private int Fetch(int count = 1) { int value = Read(pc, count); pc += count; return value; }
    private int Set(int value, int mask = -1)
    { int result = value & (mask < 0 ? Mask : mask); zero = result == 0; negative = (result & ((mask < 0 ? Mask : mask) + 1) / 2) != 0; return result; }
    private void Add(int value) { int sum = a + value + (carry ? 1 : 0); carry = sum > Mask; a = Set(sum); }
    private void Sub(int value) { int result = a - value - (carry ? 0 : 1); carry = result >= 0; a = Set(result); }
    private void Branch(bool take) { int relative = (sbyte)Fetch(); if (take) pc += relative; }

    public void Advance()
    {
        Draw = false; if (Removed) return;
        pc = x1 ? 0x82FA6A : x2 ? 0x02E827 : 0x39B64C; returns.Clear(); status.Clear(); m8 = x8 = true;
        for (int step = 0; step < 500; step++)
        {
            int op = Fetch();
            switch (op)
            {
                case 0xAF:
                    int paletteAddress = Fetch(3);
                    if (!(x1 && paletteAddress == 0x7F8325 || x2 && paletteAddress == 0x7F8388)) throw new InvalidOperationException($"Unexpected palette mapping read {paletteAddress:X6}");
                    a = Set(0x38); break; // Palette flag is not a motion dependency.
                case 0xA6: x = Set(Read(Dp + Fetch(), x8 ? 1 : 2), x8 ? 255 : 65535); break;
                case 0x7C: pc = (pc & 0xFF0000) | Read((pc & 0xFF0000) | (Fetch(2) + x), 2); break;
                case 0xA9: a = Set(Fetch(Width)); break;
                case 0xA5: a = Set(Read(Dp + Fetch(), Width)); break;
                case 0x85: Write(Dp + Fetch(), a, Width); break;
                case 0x64: Write(Dp + Fetch(), 0, Width); break;
                case 0x8D: Write(Fetch(2), a, Width); break;
                case 0x9C: Write(Fetch(2), 0, Width); break;
                case 0xCE: { int address = Fetch(2); Write(address, Set(Read(address, Width) - 1), Width); break; }
                case 0xC2: { int p = Fetch(); if ((p & 32) != 0) m8 = false; if ((p & 16) != 0) x8 = false; if ((p & 1) != 0) carry = false; break; }
                case 0xE2: { int p = Fetch(); if ((p & 32) != 0) m8 = true; if ((p & 16) != 0) x8 = true; if ((p & 1) != 0) carry = true; break; }
                case 0xFC: { int table = Fetch(2); returns.Push(pc); pc = (pc & 0xFF0000) | Read((pc & 0xFF0000) | (table + x), 2); break; }
                case 0x60: case 0x6B: pc = returns.Pop(); break;
                case 0x5C:
                    int target = Fetch(3);
                    if (target == (x1 ? 0x8280B4 : x2 ? 0x00D859 : 0x02D636)) { Draw = true; return; }
                    if (target == (x1 ? 0x828398 : x2 ? 0x00DB5C : 0x02D928)) { Removed = true; return; }
                    throw new InvalidOperationException($"Unknown particle jump {target:X6}");
                case 0x22:
                    target = Fetch(3);
                    if (target == (x1 ? 0x849086 : x2 ? 0x08CB42 : 0x04BE35)) { RandomCalls++; a = Set(random); break; }
                    if (target == (x1 ? 0x848F07 : x2 ? 0x08C690 : 0x04B967)) { Assert.Equal(3, a); break; }
                    Assert.Equal(x1 ? 0x828174 : x2 ? 0x00D919 : 0x02D6F8, target); returns.Push(pc); pc = target; break;
                case 0x29: a = Set(a & Fetch(Width)); break;
                case 0x0A: carry = (a & ((Mask + 1) / 2)) != 0; a = Set(a << 1); break;
                case 0xAA: x = Set(a, x8 ? 255 : 65535); break;
                case 0xBD: a = Set(Read(0x860000 | ((Fetch(2) + x) & 65535), Width)); break;
                case 0x38: carry = true; break;
                case 0x18: carry = false; break;
                case 0xED: Sub(Read(Fetch(2), Width)); break;
                case 0xE5: Sub(Read(Dp + Fetch(), Width)); break;
                case 0x65: Add(Read(Dp + Fetch(), Width)); break;
                case 0x69: Add(Fetch(Width)); break;
                case 0x49: a = Set(a ^ Fetch(Width)); break;
                case 0x1A: a = Set(a + 1); break;
                case 0x3A: a = Set(a - 1); break;
                case 0xC5: { int difference = a - Read(Dp + Fetch(), Width); carry = difference >= 0; Set(difference); break; }
                case 0x24: { int value = Read(Dp + Fetch(), Width); zero = (value & a) == 0; negative = (value & ((Mask + 1) / 2)) != 0; break; }
                case 0x90: Branch(!carry); break;
                case 0x10: Branch(!negative); break;
                case 0x80: Branch(true); break;
                case 0x08: status.Push((byte)((m8 ? 32 : 0) | (x8 ? 16 : 0) | (carry ? 1 : 0))); break;
                case 0x28: { int p = status.Pop(); m8 = (p & 32) != 0; x8 = (p & 16) != 0; carry = (p & 1) != 0; break; }
                default: throw new InvalidOperationException($"Unknown particle opcode {op:X2} at {pc - 1:X6}");
            }
        }
        throw new InvalidOperationException("Particle update exceeded the opcode budget.");
    }
}
