using System.Text.Json;
using Control = XSharp.Engine.Players.X3CapsuleCollisionControl;

namespace XSharp.Tests;

// Executes retained native collision bytes. Only terminal damage is hooked;
// the fixture supplies actor rectangles, positions and previous floor flags.
internal sealed class NativeCapsuleCollisionMachine
{
    private const int Actor = 0x1200;
    private readonly int Player;
    private readonly Dictionary<int, byte> Code;
    private readonly bool x1;
    private static readonly Lazy<Dictionary<int, byte>> X1Code = new(() => LoadSource(true));
    private static readonly Lazy<Dictionary<int, byte>> X3Code = new(() => LoadSource(false));
    private static Dictionary<int, byte> LoadSource(bool x1)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            $"Fixtures/Armor/x{(x1 ? 1 : 3)}-capsule-world-source.json")));
        var result = new Dictionary<int, byte>();
        foreach (var span in doc.RootElement.GetProperty("source").EnumerateArray())
        {
            int address = Convert.ToInt32(span.GetProperty("address").GetString(), 16) & 0x7FFFFF;
            foreach (byte value in Convert.FromHexString(span.GetProperty("bytes").GetString()!)) result[address++] = value;
        }
        return result;
    }
    private readonly byte[] ram = new byte[65536];
    private readonly Stack<int> stack = new(), returns = new();
    private readonly ushort initialX, initialY;
    private readonly int stop;
    private int pc = 0x04BFAE, dp = Actor, a, x, y;
    private bool m8 = true, x8, c, n, z, v;
    private int Mask => m8 ? 255 : 65535;
    private int Width => m8 ? 1 : 2;
    private int XMask => x8 ? 255 : 65535;
    private int XWidth => x8 ? 1 : 2;
    public short Dx => unchecked((short)(Read(Player + 5, 2) - initialX));
    public short Dy => unchecked((short)(Read(Player + 8, 2) - initialY));
    public byte Flags => ram[Player + 0x2C];
    public bool Rider => (ram[Actor + 0x2C] & 1) != 0;
    public bool Crush { get; private set; }
    public NativeCapsuleCollisionMachine(ushort sx, ushort sy, Control.Rectangle solid, ushort px, ushort py, Control.Rectangle player,
        bool onFloor, bool suppressCrush = false, bool body = false, bool open = false, bool waiting = false, bool x1 = false)
    {
        this.x1 = x1; Player = x1 ? 0x0BA8 : 0x09D8;
        Code = (x1 ? X1Code : X3Code).Value;
        if (x1) { pc = 0x02D7D0; x8 = true; }
        initialX = px; initialY = py;
        Write(Actor + 5, sx, 2); Write(Actor + 8, sy, 2); Write(Actor + 0x20, 0x1000, 2);
        Write(Player + 5, px, 2); Write(Player + 8, py, 2); Write(Player + 0x22, px, 2);
        Write(Player + 0x20, 0x1010, 2); ram[Player + 0x2B] = onFloor ? (byte)4 : (byte)0;
        ram[Player + 0x27] = 1;
        ram[Actor + 0x2C] = suppressCrush ? (byte)0x80 : (byte)0;
        void Box(int at, Control.Rectangle box) { ram[at] = (byte)box.X; ram[at + 1] = (byte)box.Y; ram[at + 2] = box.HalfWidth; ram[at + 3] = box.HalfHeight; }
        Box(0x1000, solid); Box(0x1010, player);
        if (body)
        {
            pc = x1 ? 0x07CB20 : 0x13C0BC; stop = x1 ? 0x07CB51 : 0x13C0F9;
            ram[Actor + 0x0F] = open ? (byte)8 : (byte)0;
            Write(Player + 2, waiting ? 0x1E : 0, 2);
            int rectangles = x1 ? 0xD316 : 0xCC96;
            for (int i = 0; i < 40; i++) ram[rectangles + i] = Code[0x060000 + rectangles + i];
        }
    }
    private int Read(int at, int length) { int value = 0; for (int i = 0; i < length; i++) value |= ram[(at + i) & 65535] << (8 * i); return value; }
    private void Write(int at, int value, int length) { for (int i = 0; i < length; i++) ram[(at + i) & 65535] = (byte)(value >> (8 * i)); }
    private int Fetch(int length = 1) { int value = 0; for (int i = 0; i < length; i++) value |= Code[pc++] << (8 * i); return value; }
    private int Set(int value, int mask = -1) { if (mask < 0) mask = Mask; int result = value & mask; n = (result & ((mask + 1) / 2)) != 0; z = result == 0; return result; }
    private void Add(int value) { int result = a + value + (c ? 1 : 0); v = (~(a ^ value) & (a ^ result) & ((Mask + 1) / 2)) != 0; c = result > Mask; a = Set(result); }
    private void Sub(int value) { int result = a - value - (c ? 0 : 1); v = ((a ^ value) & (a ^ result) & ((Mask + 1) / 2)) != 0; c = result >= 0; a = Set(result); }
    private void Bit(int value) { z = (a & value) == 0; n = (value & ((Mask + 1) / 2)) != 0; v = (value & ((Mask + 1) / 4)) != 0; }
    private void Branch(bool take) { int offset = (sbyte)Fetch(); if (take) pc += offset; }
    private int Status => (m8 ? 32 : 0) | (x8 ? 16 : 0) | (c ? 1 : 0) | (z ? 2 : 0) | (v ? 64 : 0) | (n ? 128 : 0);
    public void Run()
    {
        for (int count = 0; count < 1000; count++)
        {
            if (pc == stop) return;
            switch (Fetch())
            {
                case 0x08: stack.Push(Status); break;
                case 0x28: { int p = stack.Pop(); m8 = (p & 32) != 0; x8 = (p & 16) != 0; c = (p & 1) != 0; z = (p & 2) != 0; v = (p & 64) != 0; n = (p & 128) != 0; break; }
                case 0x0B: stack.Push(dp); break;
                case 0x2B: dp = Set(stack.Pop(), 65535); break;
                case 0xF4: stack.Push(Fetch(2)); break;
                case 0xDA: stack.Push(x); break;
                case 0xFA: x = Set(stack.Pop(), XMask); break;
                case 0x5A: stack.Push(y); break;
                case 0x7A: y = Set(stack.Pop(), XMask); break;
                case 0xC2: { int p = Fetch(); if ((p & 32) != 0) m8 = false; if ((p & 16) != 0) x8 = false; if ((p & 1) != 0) c = false; break; }
                case 0xE2: { int p = Fetch(); if ((p & 32) != 0) m8 = true; if ((p & 16) != 0) { x8 = true; x &= 255; y &= 255; } if ((p & 1) != 0) c = true; break; }
                case 0xA9: a = Set(Fetch(Width)); break;
                case 0xA5: a = Set(Read(dp + Fetch(), Width)); break;
                case 0xAD: a = Set(Read(Fetch(2), Width)); break;
                case 0xBD: a = Set(Read(Fetch(2) + x, Width)); break;
                case 0xB9: a = Set(Read(Fetch(2) + y, Width)); break;
                case 0xA2: x = Set(Fetch(XWidth), XMask); break;
                case 0xA6: x = Set(Read(dp + Fetch(), XWidth), XMask); break;
                case 0xAC: y = Set(Read(Fetch(2), XWidth), XMask); break;
                case 0xA4: y = Set(Read(dp + Fetch(), XWidth), XMask); break;
                case 0xBC: y = Set(Read(Fetch(2) + x, XWidth), XMask); break;
                case 0x8D: Write(Fetch(2), a, Width); break;
                case 0x85: Write(dp + Fetch(), a, Width); break;
                case 0x99: Write(Fetch(2) + y, a, Width); break;
                case 0x8E: Write(Fetch(2), x, XWidth); break;
                case 0x64: Write(dp + Fetch(), 0, Width); break;
                case 0x9C: Write(Fetch(2), 0, Width); break;
                case 0x9B: y = Set(x, XMask); break;
                case 0x8A: a = Set(x); break;
                case 0x29: a = Set(a & Fetch(Width)); break;
                case 0x49: a = Set(a ^ Fetch(Width)); break;
                case 0x09: a = Set(a | Fetch(Width)); break;
                case 0x19: a = Set(a | Read(Fetch(2) + y, Width)); break;
                case 0x65: Add(Read(dp + Fetch(), Width)); break;
                case 0x69: Add(Fetch(Width)); break;
                case 0x79: Add(Read(Fetch(2) + y, Width)); break;
                case 0xE5: Sub(Read(dp + Fetch(), Width)); break;
                case 0xED: Sub(Read(Fetch(2), Width)); break;
                case 0x6D: Add(Read(Fetch(2), Width)); break;
                case 0xF9: Sub(Read(Fetch(2) + y, Width)); break;
                case 0xC9: { int result = a - Fetch(Width); c = result >= 0; Set(result); break; }
                case 0x1A: a = Set(a + 1); break;
                case 0x3A: a = Set(a - 1); break;
                case 0xC6: { int at = dp + Fetch(); Write(at, Set(Read(at, Width) - 1), Width); break; }
                case 0x24: Bit(Read(dp + Fetch(), Width)); break;
                case 0x2C: Bit(Read(Fetch(2), Width)); break;
                case 0x89: z = (a & Fetch(Width)) == 0; break;
                case 0x04: { int at = dp + Fetch(), value = Read(at, Width); z = (a & value) == 0; Write(at, value | a, Width); break; }
                case 0x0C: { int at = Fetch(2), value = Read(at, Width); z = (a & value) == 0; Write(at, value | a, Width); break; }
                case 0x1C: { int at = Fetch(2), value = Read(at, Width); z = (a & value) == 0; Write(at, value & ~a, Width); break; }
                case 0x18: c = false; break;
                case 0x38: c = true; break;
                case 0xF0: Branch(z); break;
                case 0xD0: Branch(!z); break;
                case 0x10: Branch(!n); break;
                case 0x30: Branch(n); break;
                case 0x70: Branch(v); break;
                case 0x50: Branch(!v); break;
                case 0x90: Branch(!c); break;
                case 0xB0: Branch(c); break;
                case 0x80: Branch(true); break;
                case 0x22: { int target = Fetch(3) & 0x7FFFFF; if (target == (x1 ? 0x049F2A : 0x04D06F)) { Crush = true; break; } returns.Push(pc); pc = target; break; }
                case 0x20: { int target = Fetch(2); returns.Push(pc); pc = (pc & 0xFF0000) | target; break; }
                case 0x60:
                case 0x6B: if (returns.Count == 0) return; pc = returns.Pop(); break;
                default: throw new InvalidOperationException($"Unknown capsule collision opcode at {pc - 1:X6}");
            }
        }
        throw new InvalidOperationException("Capsule collision exceeded the instruction budget.");
    }
}
