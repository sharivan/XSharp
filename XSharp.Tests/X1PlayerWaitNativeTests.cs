using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X1PlayerWaitNativeTests
{
    [Fact]
    public void PenguinCaveGroundWaitMatchesEveryRecordedImageAndTimer()
    {
        using var file = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X1", "penguin-cave.bin.gz"));
        using var trace = new System.IO.Compression.GZipStream(file, System.IO.Compression.CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int i = 0; i <= 1848; i++) trace.ReadExactly(ram);
        // The capsule requests action 1E after the player update. The falling image survives this frame.
        Assert.Equal((30, 0, 27), ((int)ram[0xBAA], (int)ram[0xBAB], (int)ram[0xBBF]));
        var control = new X1PlayerWaitControl();
        for (int frame = 1849; frame <= 2749; frame++)
        {
            trace.ReadExactly(ram);
            var step = control.Advance(new(true, 456, 1344));
            Assert.True(step.GroundPose);
            Assert.Equal((frame, ram[0xBBF], ram[0xBBB]), (frame, step.Image, control.Snapshot.Remaining));
            Assert.Equal((0, 0), ((int)step.MotionX, (int)step.MotionY));
        }
    }

    [Fact]
    public void WaitActionAndTwentyFourBitMotionMatchOriginalInstructions()
    {
        int cases = 0;
        foreach (var phase in new[] { X1PlayerWaitControl.Phase.Pending, X1PlayerWaitControl.Phase.Air,
            X1PlayerWaitControl.Phase.Grounded, X1PlayerWaitControl.Phase.Reinitialize })
        foreach (bool floor in new[] { false, true })
        foreach (short vx in new short[] { -32768, -641, 0, 513, 32767 })
        foreach (short vy in new short[] { -32768, -1792, 0, 1408, 1472, 1536, 32767 })
        foreach (byte deceleration in new byte[] { 0, 7, 255 })
        {
            var control = new X1PlayerWaitControl();
            if (phase != X1PlayerWaitControl.Phase.Pending)
            {
                control.Advance(new(phase != X1PlayerWaitControl.Phase.Air, 0, 0));
                if (phase == X1PlayerWaitControl.Phase.Reinitialize) control.Advance(new(false, 0, 0));
            }
            var native = new Machine(control.Snapshot, floor, vx, vy, deceleration); native.Run();
            var step = control.Advance(new(floor, vx, vy, deceleration));
            Assert.Equal((native.Vx, native.Vy, native.Dx, native.Dy), (step.VelocityX, step.VelocityY, step.MotionX, step.MotionY));
            Assert.Equal(native.Selector, control.Snapshot.Phase == X1PlayerWaitControl.Phase.Air ? 0x28 : 0x22);
            Assert.Equal(native.Substate, control.Snapshot.Phase switch { X1PlayerWaitControl.Phase.Air => 2,
                X1PlayerWaitControl.Phase.Grounded => 4, _ => 0 });
            Assert.Equal(phase == X1PlayerWaitControl.Phase.Grounded ? 1 : 0, native.AnimationAdvances);
            cases++;
        }
        Assert.Equal(840, cases);
    }

    private sealed class Machine
    {
        private static readonly Dictionary<int, byte> Code = Load();
        private readonly byte[] ram = new byte[65536];
        private readonly Stack<int> calls = new();
        private readonly Stack<int> status = new();
        private int pc, a, x, p = 0x30;
        private const int D = 0x0BA8, StartX = 0x123437, StartY = 0x234580;
        private bool M8 => (p & 0x20) != 0;
        private int Mask => M8 ? 255 : 65535;
        private int Sign => M8 ? 128 : 32768;
        internal short Vx => unchecked((short)Read(D + 0x1A, false));
        internal short Vy => unchecked((short)-Read(D + 0x1C, false));
        internal short Dx => unchecked((short)(Position(4) - StartX));
        internal short Dy => unchecked((short)(Position(7) - StartY));
        private int selector;
        internal int Selector => selector;
        internal int AnimationAdvances { get; private set; }
        internal int Substate => ram[D + 3];

        internal Machine(X1PlayerWaitControl.State state, bool floor, short vx, short vy, byte deceleration)
        {
            pc = state.Phase switch { X1PlayerWaitControl.Phase.Air => 0x818B7C,
                X1PlayerWaitControl.Phase.Grounded => 0x818B94, _ => 0x818B58 };
            ram[D + 2] = 0x1E;
            ram[D + 3] = state.Phase switch { X1PlayerWaitControl.Phase.Air => 2, X1PlayerWaitControl.Phase.Grounded => 4, _ => 0 };
            selector = state.Phase == X1PlayerWaitControl.Phase.Air ? 0x28 : 0x22;
            ram[D + 0x5E] = floor ? (byte)4 : (byte)0;
            ram[D + 0x1E] = 64; ram[D + 0x1F] = deceleration;
            Write(D + 0x1A, vx, false); Write(D + 0x1C, -vy, false);
            for (int i = 0; i < 3; i++) { ram[D + 4 + i] = (byte)(StartX >> (i * 8)); ram[D + 7 + i] = (byte)(StartY >> (i * 8)); }
        }
        private static Dictionary<int, byte> Load()
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x1-capsule-player-source.json")));
            var result = new Dictionary<int, byte>();
            foreach (var span in doc.RootElement.GetProperty("source").EnumerateArray())
            {
                int start = Convert.ToInt32(span.GetProperty("address").GetString(), 16);
                byte[] bytes = Convert.FromHexString(span.GetProperty("bytes").GetString()!);
                Assert.Equal(span.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(bytes)));
                for (int i = 0; i < bytes.Length; i++) result.Add(start + i, bytes[i]);
            }
            return result;
        }
        private int Position(int offset) => ram[D + offset] | ram[D + offset + 1] << 8 | ram[D + offset + 2] << 16;
        private int Byte() => Code.TryGetValue(pc++, out byte value) ? value : throw new InvalidOperationException($"Missing opcode/data at {pc - 1:X6}");
        private int Word() => Byte() | Byte() << 8;
        private int Immediate() => M8 ? Byte() : Word();
        private int Read(int address, bool narrow) => ram[address & 65535] | (narrow ? 0 : ram[(address + 1) & 65535] << 8);
        private void Write(int address, int value, bool narrow)
        { ram[address & 65535] = (byte)value; if (!narrow) ram[(address + 1) & 65535] = (byte)(value >> 8); }
        private void Nz(int value) { p = (p & ~0x82) | ((value & Mask) == 0 ? 2 : 0) | ((value & Sign) != 0 ? 128 : 0); }
        private void LoadA(int value) { a = M8 ? (a & 0xFF00) | (value & 255) : value & 65535; Nz(a); }
        private void Compare(int value) { int left = a & Mask; Nz(left - value); p = (p & ~1) | (left >= value ? 1 : 0); }
        private void Arithmetic(int value, bool subtract)
        {
            int left = a & Mask, result = subtract ? left - value - (1 - (p & 1)) : left + value + (p & 1);
            p = (p & ~1) | (subtract ? (result >= 0 ? 1 : 0) : (result > Mask ? 1 : 0));
            LoadA(result);
        }
        private bool Jump(int target, bool call)
        {
            if (target is 0x848F07 or 0x848EEA)
            {
                if (target == 0x848F07) selector = a & 255;
                else AnimationAdvances++;
                return true;
            }
            if (call) calls.Push(pc);
            pc = target; return true;
        }
        internal void Run()
        {
            for (int count = 0; count < 500; count++)
            {
                // The motion initializer's following anti-tamper ROM comparison
                // is outside this action/motion boundary.
                if (pc == 0x819950) { if (calls.Count == 0) return; pc = calls.Pop(); continue; }
                int at = pc, op = Byte();
                switch (op)
                {
                    case 0x08: status.Push(p); break;
                    case 0x28: p = status.Pop(); break;
                    case 0xC2: p &= ~Byte(); break;
                    case 0xE2: p |= Byte(); break;
                    case 0x18: p &= ~1; break;
                    case 0x38: p |= 1; break;
                    case 0xA9: LoadA(Immediate()); break;
                    case 0xA5: LoadA(Read(D + Byte(), M8)); break;
                    case 0xAD: LoadA(Read(Word(), M8)); break;
                    case 0xBD:
                        int address = 0x860000 | ((Word() + x) & 65535);
                        LoadA(Code[address] | (M8 ? 0 : Code[address + 1] << 8)); break;
                    case 0x85: Write(D + Byte(), a, M8); break;
                    case 0x8D: Write(Word(), a, M8); break;
                    case 0x64: Write(D + Byte(), 0, M8); break;
                    case 0x9C: Write(Word(), 0, M8); break;
                    case 0xAA: x = a & ((p & 16) != 0 ? 255 : 65535); Nz(x); break;
                    case 0x29: LoadA(a & Immediate()); break;
                    case 0x49: LoadA(a ^ Immediate()); break;
                    case 0x1A: LoadA(a + 1); break;
                    case 0x3A: LoadA(a - 1); break;
                    case 0x0A: int high = (a & Sign) != 0 ? 1 : 0; LoadA(a << 1); p = (p & ~1) | high; break;
                    case 0xC9: Compare(Immediate()); break;
                    case 0xC5: Compare(Read(D + Byte(), M8)); break;
                    case 0x65: Arithmetic(Read(D + Byte(), M8), false); break;
                    case 0x6D: Arithmetic(Read(Word(), M8), false); break;
                    case 0xE5: Arithmetic(Read(D + Byte(), M8), true); break;
                    case 0xED: Arithmetic(Read(Word(), M8), true); break;
                    case 0x89: p = (p & ~2) | (((a & Immediate() & Mask) == 0) ? 2 : 0); break;
                    case 0x24:
                        int bits = Read(D + Byte(), M8);
                        p = (p & ~0xC2) | (((a & bits & Mask) == 0) ? 2 : 0) | ((bits & Sign) != 0 ? 128 : 0) | ((bits & (Sign >> 1)) != 0 ? 64 : 0); break;
                    case 0x04: case 0x14:
                        int dest = D + Byte(), old = Read(dest, M8);
                        p = (p & ~2) | ((old & a & Mask) == 0 ? 2 : 0);
                        Write(dest, op == 4 ? old | a : old & ~a, M8); break;
                    case 0xCE: int dec = Word(); int v = Read(dec, M8) - 1; Write(dec, v, M8); Nz(v); break;
                    case 0xF0: case 0xD0: case 0x30: case 0x10: case 0x70: case 0x80:
                        int delta = (sbyte)Byte();
                        bool take = op switch { 0xF0 => (p & 2) != 0, 0xD0 => (p & 2) == 0,
                            0x30 => (p & 128) != 0, 0x10 => (p & 128) == 0, 0x70 => (p & 64) != 0, _ => true };
                        if (take) pc = (pc & 0xFF0000) | ((pc + delta) & 65535); break;
                    case 0x20: case 0x4C:
                        int target = (pc & 0xFF0000) | Word(); if (!Jump(target, op == 0x20)) return; break;
                    case 0x22: int longTarget = Word() | Byte() << 16; Jump(longTarget, true); break;
                    case 0x60: case 0x6B: if (calls.Count == 0) return; pc = calls.Pop(); break;
                    default: throw new InvalidOperationException($"Unhandled opcode {op:X2} at {at:X6}");
                }
            }
            throw new InvalidOperationException("Unbounded native wait execution.");
        }
    }
}
