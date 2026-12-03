using System.Text.Json;

namespace XSharp.Tests;

// Runs actor4E's retained instructions. Native animation services consume the
// retained ROM script bytes; graphics allocation/drawing are explicit boundaries.
internal sealed class NativeX2CapsuleOverlayMachine
{
    private const int Dp = 0x1800;
    private readonly byte[] ram = new byte[0x8000];
    private readonly Dictionary<int, byte> rom = [];
    private readonly Stack<int> stack = [];
    private int pc, a, x, script, remaining;
    private bool m8 = true, x8 = true, carry, zero, negative, overflow;
    public bool Draw { get; private set; }
    public bool Removed { get; private set; }
    public int Sounds { get; private set; }
    public int Rewards { get; private set; }
    public byte Flags => ram[Dp + 15];
    public byte Image { get; private set; }
    public byte Graphics => ram[Dp + 0x10];
    public bool ClearPalette => (ram[Dp + 0x11] & 14) == 0;
    private int Width => m8 ? 1 : 2;
    private int Mask => m8 ? 255 : 65535;
    public NativeX2CapsuleOverlayMachine(int part, bool outbound)
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/Armor/x2-capsule-overlay-source.json")));
        foreach (var row in receipt.RootElement.GetProperty("source").EnumerateArray())
        {
            int start = Convert.ToInt32(row.GetProperty("address").GetString(), 16);
            var bytes = Convert.FromHexString(row.GetProperty("bytes").GetString()!);
            for (int i = 0; i < bytes.Length; i++) rom[start + i] = bytes[i];
        }
        ram[Dp + 0x0B] = (byte)part; ram[Dp + 3] = outbound ? (byte)1 : (byte)0;
        ram[0x9E9] = 0x40; Write(0x9DD, 128, 2); Write(0x9E0, 200, 2);
    }
    private int Read(int address, int bytes)
    {
        int result = 0;
        for (int i = 0; i < bytes; i++) result |= (address < 0x8000 ? ram[address + i] : rom[address + i]) << (i * 8);
        return result;
    }
    private void Write(int address, int value, int bytes)
    { for (int i = 0; i < bytes; i++) ram[address + i] = (byte)(value >> (8 * i)); }
    private int Fetch(int bytes = 1) { int value = Read(pc, bytes); pc += bytes; return value; }
    private int Set(int value, int mask = -1)
    { mask = mask < 0 ? Mask : mask; value &= mask; zero = value == 0; negative = (value & ((mask + 1) / 2)) != 0; return value; }
    private void Branch(bool take) { int relative = (sbyte)Fetch(); if (take) pc += relative; }
    private void Animation(bool initialize)
    {
        if (initialize) { script = 0x2FD825 + Read(0x2FD825 + a * 2, 2); remaining = Read(script, 1); }
        else if (--remaining == 0)
        {
            int next = script + 3;
            if ((Read(script + 1, 1) & 128) != 0) next += unchecked((short)Read(next, 2));
            script = next; remaining = Read(script, 1);
        }
        ram[Dp + 15] = (byte)Read(script + 1, 1); Image = (byte)Read(script + 2, 1);
    }
    public void Advance()
    {
        Draw = false;
        if (Removed) return;
        pc = 0x01CD45; m8 = x8 = true; stack.Clear();
        for (int budget = 0; budget < 1000; budget++)
        {
            int op = Fetch();
            switch (op)
            {
                case 0xA6: x = Set(Read(Dp + Fetch(), x8 ? 1 : 2), x8 ? 255 : 65535); break;
                case 0x7C: pc = (pc & 0xFF0000) | Read((pc & 0xFF0000) | (Fetch(2) + x), 2); break;
                case 0xA9: a = Set(Fetch(Width)); break;
                case 0xA5: a = Set(Read(Dp + Fetch(), Width)); break;
                case 0xAD: a = Set(Read(Fetch(2), Width)); break;
                case 0xBD: a = Set(Read(0x860000 | ((Fetch(2) + x) & 65535), Width)); break;
                case 0x85: Write(Dp + Fetch(), a, Width); break;
                case 0x8D: Write(Fetch(2), a, Width); break;
                case 0x64: Write(Dp + Fetch(), 0, Width); break;
                case 0x9C: Write(Fetch(2), 0, Width); break;
                case 0xE6: { int at = Dp + Fetch(); Write(at, Set(Read(at, Width) + 1), Width); break; }
                case 0xEE: { int at = Fetch(2); Write(at, Set(Read(at, Width) + 1), Width); break; }
                case 0x29: a = Set(a & Fetch(Width)); break;
                case 0x09: a = Set(a | Fetch(Width)); break;
                case 0x1F:
                    if (Fetch(3) != 0x7F8300) throw new InvalidOperationException("Unexpected graphics-cache attribute read.");
                    a = Set(a | 8); break; // Cache mapping affects presentation, not animation timing.
                case 0x0A: carry = (a & ((Mask + 1) / 2)) != 0; a = Set(a << 1); break;
                case 0x4A: carry = (a & 1) != 0; a = Set(a >> 1); break;
                case 0xAA: x = Set(a, x8 ? 255 : 65535); break;
                case 0x69: { int sum = a + Fetch(Width) + (carry ? 1 : 0); carry = sum > Mask; a = Set(sum); break; }
                case 0xC9: { int d = a - Fetch(Width); carry = d >= 0; Set(d); break; }
                case 0xC2: { int p = Fetch(); if ((p & 32) != 0) m8 = false; if ((p & 16) != 0) x8 = false; if ((p & 1) != 0) carry = false; break; }
                case 0x24: { int v = Read(Dp + Fetch(), Width); zero = (a & v) == 0; negative = (v & ((Mask + 1) / 2)) != 0; overflow = (v & ((Mask + 1) / 4)) != 0; break; }
                case 0x14: { int at = Dp + Fetch(), v = Read(at, Width); zero = (a & v) == 0; Write(at, v & ~a, Width); break; }
                case 0x0C: { int at = Fetch(2), v = Read(at, Width); zero = (a & v) == 0; Write(at, a | v, Width); if (at == 0x1FD0) Rewards++; break; }
                case 0x10: Branch(!negative); break;
                case 0x50: Branch(!overflow); break;
                case 0x90: Branch(!carry); break;
                case 0xD0: Branch(!zero); break;
                case 0xF0: Branch(zero); break;
                case 0x4C: pc = (pc & 0xFF0000) | Fetch(2); break;
                case 0x20: { int subroutine = Fetch(2); stack.Push(pc); pc = (pc & 0xFF0000) | subroutine; break; }
                case 0x22:
                    int call = Fetch(3);
                    if (call == 0x00851E) { if (a != 0x2B) throw new InvalidOperationException("Unexpected overlay sound."); Sounds++; }
                    else if (call == 0x08C690) Animation(true);
                    else if (call == 0x08C673) Animation(false);
                    else if (call != 0x08C9B8) throw new InvalidOperationException($"Unexpected overlay call {call:X6}.");
                    break;
                case 0x60: case 0x6B:
                    if (stack.Count == 0) return;
                    pc = stack.Pop(); break;
                case 0x5C:
                    int target = Fetch(3);
                    if (target == 0x00D859) { Draw = true; return; }
                    if (target == 0x00DB5C) { Removed = true; return; }
                    throw new InvalidOperationException($"Unexpected overlay jump {target:X6}.");
                default: throw new InvalidOperationException($"Unknown overlay opcode {op:X2} at {pc - 1:X6}.");
            }
        }
        throw new InvalidOperationException("Overlay update exceeded its instruction budget.");
    }
}
