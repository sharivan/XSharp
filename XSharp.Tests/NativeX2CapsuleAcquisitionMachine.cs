using System.Text.Json;
using XSharp.Engine.Players;

namespace XSharp.Tests;

/// <summary>Bounded instruction interpreter for the retained29:9522..97B5
/// source bytes. Only external allocation, RNG, palette/audio and player-service
/// calls are substituted. Unknown instructions/calls fail rather than guessing.</summary>
internal sealed class NativeX2CapsuleAcquisitionMachine
{
    private readonly Dictionary<int, byte> rom = new();
    private readonly Dictionary<int, byte> extendedRam = new();
    private readonly byte[] ram = new byte[65536];
    private const int Body = 0x1400;
    private int a, x, y, pc;
    private bool m8 = true, x8 = true, zero, negative, carry;
    private readonly Stack<int> returns = new();
    private readonly List<int> slots = new();
    private int available, attempts;
    private bool overlayAvailable;
    public int RandomCalls { get; private set; }
    public int AllocationAttempts { get; private set; }
    public byte Substate => ram[Body + 3];
    public byte Remaining => ram[Body + 0x33];
    public byte WalkoutRemaining => ram[Body + 0x3C];
    public ushort Held => (ushort)Read(0xA8, 2);
    public ushort Pressed => (ushort)Read(0xAC, 2);
    public List<int> Palettes { get; } = new();
    public List<int> Sounds { get; } = new();
    public int? Overlay { get; private set; }
    public X3ArmorCapsulePulseControl.State Pulse => new(ram[Body + 0x34], ram[Body + 0x35], ram[Body + 0x36],
        ram[Body + 0x38], ram[Body + 0x37], ram[Body + 0x3A], ram[Body + 0x39]);
    public IReadOnlyList<X3ArmorCapsulePulseControl.Particle> Particles => slots.Select(slot =>
        new X3ArmorCapsulePulseControl.Particle(unchecked((short)(Read(slot + 5, 2) - 2048)),
            unchecked((short)(Read(slot + 8, 2) - 1024)), ram[slot + 0xB])).ToArray();

    public NativeX2CapsuleAcquisitionMachine(int stage)
    {
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/Armor/x2-capsule-world-source.json")));
        foreach (var span in source.RootElement.GetProperty("source").EnumerateArray())
        {
            int start = Convert.ToInt32(span.GetProperty("address").GetString(), 16);
            var bytes = Convert.FromHexString(span.GetProperty("bytes").GetString()!);
            for (int i = 0; i < bytes.Length; i++) rom[start + i] = bytes[i];
        }
        ram[0x1FAD] = (byte)stage; Write(Body + 5, 2048, 2); Write(Body + 8, 1024, 2);
    }
    public void Advance(int availableParticles = 4, bool availableOverlay = true)
    {
        available = availableParticles; overlayAvailable = availableOverlay;
        attempts = 0; slots.Clear(); Palettes.Clear(); Sounds.Clear(); Overlay = null;
        pc = 0x290000 | (Substate switch
        { 0 => 0x9522, 2 => 0x959A, 4 => 0x95BF, 6 => 0x95E1, 8 => 0x9611,
          10 => 0x9623, 12 => 0x9634, 14 => 0x9660, _ => throw new InvalidOperationException("Terminal/invalid native substate.") });
        //29:939C/93B8 and97B6 clear carry before the bounded collider-table
        //adds; their PHP/PLP contact helpers preserve that zero carry at dispatch.
        returns.Clear(); m8 = x8 = true; carry = false; a &= 255; x &= 255; y &= 255;
        for (int count = 0; count < 10000; count++)
        {
            int site = pc, op = Fetch(); int width = m8 ? 1 : 2, mask = m8 ? 255 : 65535;
            int indexWidth = x8 ? 1 : 2;
            switch (op)
            {
                case 0xA9: SetA(Operand(width)); break;
                case 0xA2: x = Operand(indexWidth); Flags(x, indexWidth); break;
                case 0xAE: x = Read(Operand(2), indexWidth); Flags(x, indexWidth); break;
                case 0xA0: y = Operand(indexWidth); Flags(y, indexWidth); break;
                case 0xA5: SetA(Read(Body + Fetch(), width)); break;
                case 0xAD: SetA(Read(Operand(2), width)); break;
                case 0xBD: SetA(Read((Operand(2) + x) & 65535, width)); break;
                case 0xB9: SetA(Read((Operand(2) + y) & 65535, width)); break;
                case 0xBF: SetA(Read(Operand(3) + x, width)); break;
                case 0x85: Write(Body + Fetch(), a, width); break;
                case 0x8D: Write(Operand(2), a, width); break;
                case 0x9D: Write((Operand(2) + x) & 65535, a, width); break;
                case 0x9F: Write(Operand(3) + x, a, width); break;
                case 0x64: Write(Body + Fetch(), 0, width); break;
                case 0x9C: Write(Operand(2), 0, width); break;
                case 0x9E: Write((Operand(2) + x) & 65535, 0, width); break;
                case 0xC6: Modify(Body + Fetch(), -1, width); break;
                case 0xCE: Modify(Operand(2), -1, width); break;
                case 0xE6: Modify(Body + Fetch(), 1, width); break;
                case 0xFE: Modify((Operand(2) + x) & 65535, 1, width); break;
                case 0xC2: Mode(Fetch(), false); break;
                case 0xE2: Mode(Fetch(), true); break;
                case 0x18: carry = false; break;
                case 0x38: carry = true; break;
                case 0x69: Add(Operand(width)); break;
                case 0x65: Add(Read(Body + Fetch(), width)); break;
                case 0x6D: Add(Read(Operand(2), width)); break;
                case 0xE5: Add(Read(Body + Fetch(), width) ^ mask); break;
                case 0x29: SetA((a & mask) & Operand(width)); break;
                case 0x2D: SetA((a & mask) & Read(Operand(2), width)); break;
                case 0x4D: SetA((a & mask) ^ Read(Operand(2), width)); break;
                case 0x1C:
                    int address = Operand(2), value = Read(address, width); zero = (value & a & mask) == 0;
                    Write(address, value & ~a, width); break;
                case 0xC9:
                    int operand = Operand(width); carry = (a & mask) >= operand; Flags((a - operand) & mask, width); break;
                case 0xAA: x = a & (x8 ? 255 : 65535); Flags(x, indexWidth); break;
                case 0xA8: y = a & (x8 ? 255 : 65535); Flags(y, indexWidth); break;
                case 0x8A: SetA(x); break;
                case 0x88: y = (y - 1) & (x8 ? 255 : 65535); Flags(y, indexWidth); break;
                case 0xCA: x = (x - 1) & (x8 ? 255 : 65535); Flags(x, indexWidth); break;
                case 0x1A: SetA(a + 1); break;
                case 0x0A: carry = (a & (m8 ? 128 : 32768)) != 0; SetA(a << 1); break;
                case 0x10: Branch(!negative); break;
                case 0xD0: Branch(!zero); break;
                case 0xF0: Branch(zero); break;
                case 0x80: Branch(true); break;
                case 0x20:
                    int target = 0x290000 | Operand(2);
                    if (target == 0x29974B) Overlay = a & 255;
                    returns.Push(pc); pc = target; break;
                case 0x4C: pc = 0x290000 | Operand(2); break;
                case 0x22: External(Operand(3)); break;
                case 0x60: if (returns.Count == 0) return; pc = returns.Pop(); break;
                default: throw new InvalidDataException($"Unknown X2 capsule opcode {op:X2} at {site:X6}.");
            }
        }
        throw new InvalidDataException("Unbounded X2 capsule instruction path.");
    }
    private void External(int target)
    {
        switch (target)
        {
            case 0x00851E: Sounds.Add(a & 255); break;
            case 0x018011: Palettes.Add(y); break;
            case 0x018000: break; // temporary object graphics request
            case 0x08DF21: m8 = x8 = true; x &= 255; y &= 255; break; // player/projectile cleanup service
            case 0x08DCDD: case 0x08DD15: break; // player action/celebration requests
            case 0x00DA97:
                AllocationAttempts++; bool allocated = attempts++ < available;
                a = allocated ? 0 : 1; zero = allocated; negative = false;
                if (allocated) { x = 0x1800 + slots.Count * 0x40; Array.Clear(ram, x, 0x40); slots.Add(x); }
                break;
            case 0x00DAE5: a = overlayAvailable ? 0 : 1; zero = overlayAvailable; negative = false; x8 = false; x = 0x1A00; break;
            case 0x08CB42: RandomCalls++; SetA(RandomWord(RandomCalls)); break;
            default: throw new InvalidDataException($"Unmodeled native capsule call {target:X6}.");
        }
    }
    public static ushort RandomWord(int call) => unchecked((ushort)(0xAB00 + call * 971));
    private void Mode(int bits, bool set)
    {
        if ((bits & 32) != 0) m8 = set;
        if ((bits & 16) != 0) { x8 = set; if (set) { x &= 255; y &= 255; } }
        if ((bits & 1) != 0) carry = set;
    }
    private void Add(int value)
    { int mask = m8 ? 255 : 65535, sum = (a & mask) + value + (carry ? 1 : 0); carry = sum > mask; SetA(sum); }
    private void SetA(int value)
    { a = m8 ? (a & 0xFF00) | (value & 255) : value & 65535; Flags(a, m8 ? 1 : 2); }
    private void Modify(int address, int delta, int width)
    { int value = (Read(address, width) + delta) & (width == 1 ? 255 : 65535); Write(address, value, width); Flags(value, width); }
    private void Flags(int value, int width)
    { zero = (value & (width == 1 ? 255 : 65535)) == 0; negative = (value & (width == 1 ? 128 : 32768)) != 0; }
    private int Read(int address, int width)
    {
        int value = 0;
        for (int i = 0; i < width; i++)
        {
            int at = address + i;
            byte b = at < 32768 ? ram[at] : at < 65536 ? rom[0x860000 | at] : extendedRam.GetValueOrDefault(at);
            value |= b << (i * 8);
        }
        return value;
    }
    private void Write(int address, int value, int width)
    {
        for (int i = 0; i < width; i++)
            if (address + i < 65536) ram[address + i] = (byte)(value >> (i * 8));
            else extendedRam[address + i] = (byte)(value >> (i * 8));
    }
    private int Fetch() => rom[pc++];
    private int Operand(int width) { int value = 0; for (int i = 0; i < width; i++) value |= Fetch() << (i * 8); return value; }
    private void Branch(bool taken) { int delta = (sbyte)Fetch(); if (taken) pc = (pc & 0xFF0000) | ((pc + delta) & 65535); }
}
