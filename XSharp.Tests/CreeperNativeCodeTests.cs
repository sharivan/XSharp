using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1.Native;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class CreeperNativeCodeTests
{
    private static string Fixture(string name)
    {
        return Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", name);
    }

    [Fact]
    public void OriginalProcedureBytesHaveTheRecordedHashAndRevision()
    {
        using var source = JsonDocument.Parse(File.ReadAllText(Fixture("x1-creeper-source.json")));
        Assert.Equal(CreeperCode.RomSha1, source.RootElement.GetProperty("RomSha1").GetString());
        Assert.Equal(source.RootElement.GetProperty("Sha256").GetString(),
            Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Fixture("x1-creeper-code.bin")))));
        Assert.Equal(255, File.ReadAllBytes(Fixture("x1-creeper-code.bin")).Length);
    }

    [Fact]
    public void GeneratedSourceIsReproducibleFromThePinnedLocalRomWhenAvailable()
    {
        string? path = Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1");
        if (string.IsNullOrEmpty(path))
            return; // Source fixture and opcode comparison below always run without a ROM.
        var recipe = JsonSerializer.Deserialize<NativeControllerRecipe>(File.ReadAllText(Fixture("x1-creeper.json")))!;
        Assert.Equal(File.ReadAllText(Fixture("CreeperCode.g.cs.txt")).Replace("\r\n", "\n"),
            NativeControllerTranspiler.Generate(RomImage.Load(path), recipe));
    }

    [Theory]
    [InlineData(0x82A9D1)]
    [InlineData(0x82AA23)]
    [InlineData(0x82AA89)]
    public void GeneratedProceduresMatchOriginalOpcodesAcrossFiveThousandContexts(int entry)
    {
        // Independent raw-opcode executor below never uses Cpu65816.Decode, the
        // transpiler, or NativeObjectCpu for its arithmetic and instruction semantics.
        byte[] bytes = File.ReadAllBytes(Fixture("x1-creeper-code.bin"));
        var random = new Random(0x1F + entry);
        for (int test = 0; test < 5000; test++)
        {
            var cpu = new NativeObjectCpu();
            random.NextBytes(cpu.Slot);
            cpu.Slot[0x0B] = (byte) (test % 3);
            cpu.Slot[0x0C] = 0;
            cpu.Load(random.Next(65536));
            cpu.Carry = (test & 1) != 0;
            var host = new Host((byte) (test % 8), (ushort) random.Next(65536), (test & 8) != 0);
            var oracle = new OpcodeOracle(bytes, cpu.Slot, cpu.A, cpu.Carry, cpu.Zero, cpu.Negative, host);
            switch (entry)
            {
                case 0x82A9D1:
                    CreeperCode.Initialize(cpu, host);
                    break;
                case 0x82AA23:
                    CreeperCode.Airborne(cpu, host);
                    break;
                case 0x82AA89:
                    CreeperCode.Grounded(cpu, host);
                    break;
            }
            oracle.Run(entry);
            Assert.Equal(oracle.Slot, cpu.Slot);
            Assert.Equal((oracle.A, oracle.X, oracle.C, oracle.Z, oracle.N, oracle.M8),
                ((int) cpu.A, (int) cpu.X, cpu.Carry, cpu.Zero, cpu.Negative, cpu.M8));
            Assert.Equal(oracle.Calls, host.Calls);
        }
    }

    [Theory]
    [InlineData(0, -512)]
    [InlineData(1, -256)]
    [InlineData(2, -128)]
    public void InitializationUsesTheDataBank86SpeedTable(int subtype, int speed)
    {
        var cpu = new NativeObjectCpu();
        cpu.Slot[0x0B] = (byte) subtype;
        CreeperCode.Initialize(cpu, new Host(0, 0, false));
        Assert.Equal(speed, (short) cpu.Read(0x1A, false));
        Assert.Equal(2, cpu.Slot[1]); // Parent-held mode, not automatically airborne in native code.
        Assert.Equal(64, cpu.Slot[0x1E]);
        Assert.Equal(0xCB5A, cpu.Read(0x20, false));
    }

    [Theory]
    [InlineData(99, -128, false)]
    [InlineData(100, 128, true)]
    [InlineData(101, 128, true)]
    public void LandingChoosesHalfPixelSpeedIncludingTheEqualPositionCarry(int playerX, int speed, bool right)
    {
        var cpu = new NativeObjectCpu();
        cpu.Write(5, 100, false);
        CreeperCode.Airborne(cpu, new Host(4, (ushort) playerX, false));
        Assert.Equal(6, cpu.Slot[1]);
        Assert.Equal(speed, (short) cpu.Read(0x1A, false));
        Assert.Equal(right, (cpu.Slot[0x11] & 64) != 0);
    }

    [Fact]
    public void WidthChangesPreserveFlagsAndTheHiddenAccumulatorByte()
    {
        var cpu = new NativeObjectCpu();
        cpu.SetWidths(0x20, false);
        cpu.Load(0xAB00);
        cpu.SetWidths(0x20, true);
        Assert.False(cpu.Zero);
        Assert.True(cpu.Negative);
        cpu.Load(0x12);
        Assert.Equal(0xAB12, cpu.A);
        cpu.Carry = true;
        cpu.RotateRight();
        cpu.RotateRight();
        cpu.ShiftLeft();
        cpu.ShiftLeft();
        Assert.True(cpu.Carry); // The landing sequence transfers the original carry into facing/speed.
        cpu.SetWidths(0x20, false);
        Assert.Equal(0xAB10, cpu.A);
    }

    [Fact]
    public void NativeCpuSaveStateRestoresSubsequentProcedureExecution()
    {
        var cpu = new NativeObjectCpu();
        var host = new Host(4, 130, false);
        CreeperCode.Initialize(cpu, host);
        CreeperCode.Airborne(cpu, host);
        using var bytes = new MemoryStream();
        using var serializer = new XSharp.Serialization.BinarySerializer(bytes);
        serializer.WriteObject(cpu);
        bytes.Position = 0;
        var restored = (NativeObjectCpu) serializer.ReadObject();
        for (int frame = 0; frame < 200; frame++)
        {
            var input = new Host((byte) (frame % 8), (ushort) (frame * 3), false);
            CreeperCode.Grounded(cpu, input);
            CreeperCode.Grounded(restored, input);
            Assert.Equal(cpu.Slot, restored.Slot);
            Assert.Equal((cpu.A, cpu.X, cpu.Carry, cpu.Zero, cpu.Negative),
                (restored.A, restored.X, restored.Carry, restored.Zero, restored.Negative));
        }
    }

    [Fact]
    public void HostCannotSilentlyChangeTheReviewedWidthsOrReadPastTheSpeedTable()
    {
        var cpu = new NativeObjectCpu();
        Assert.Throws<InvalidOperationException>(() => cpu.Invoke(new WidthViolatingHost(), 0x82827D));
        cpu = new();
        cpu.Slot[0x0B] = 3;
        Assert.Throws<InvalidOperationException>(() => CreeperCode.Initialize(cpu, new Host(0, 0, false)));
    }

    private sealed class WidthViolatingHost : INativeObjectHost
    {
        public int ReadData(int address, bool byteWidth)
        {
            throw new InvalidOperationException();
        }

        public void Call(int address, NativeObjectCpu cpu)
        {
            cpu.SetWidths(0x20, false);
        }
    }

    private sealed class Host(byte contacts, ushort playerX, bool outside) : INativeObjectHost
    {
        public List<int> Calls { get; } = [];
        public int ReadData(int address, bool byteWidth)
        {
            Assert.True(byteWidth);
            return address switch
            {
                0x860BAD => playerX & 255,
                0x860BAE => playerX >> 8,
                _ => throw new InvalidOperationException($"Unreviewed test read {address:X6}.")
            };
        }
        public void Call(int address, NativeObjectCpu cpu)
        {
            Calls.Add(address);
            Apply(address, cpu.Slot, cpu.Accumulator);
            if (address == 0x82806E)
                cpu.Carry = outside;
        }
        public void Apply(int address, byte[] slot, int selector)
        {
            // Deliberately controlled services, not claims about original world/animation routines.
            switch (address)
            {
                case 0x82827D:
                    slot[1] = 2;
                    slot[0x11] = 0x0A;
                    Array.Clear(slot, 0x1A, 6);
                    break;
                case 0x848F07:
                    slot[0x13] = 7;
                    slot[0x14] = (byte) selector;
                    break;
                case 0x8491BE:
                    slot[0x2B] = contacts;
                    break;
                case 0x848EEA:
                    slot[0x13]--;
                    break;
                case 0x828398:
                    slot[0] = 0;
                    break;
                case 0x8281E8:
                case 0x82823E:
                case 0x82806E:
                    break;
                default:
                    throw new InvalidOperationException($"Unreviewed test service {address:X6}.");
            }
        }
        public bool Outside => outside;
    }

    /// <summary>Test-only executable oracle for this 255-byte original procedure span.
    /// Services are controlled inputs; this is not a second game engine or a SNES emulator.</summary>
    private sealed class OpcodeOracle(byte[] code, byte[] slot, int initialA, bool carry, bool zero, bool negative, Host host)
    {
        public byte[] Slot { get; } = (byte[]) slot.Clone();
        public int A = initialA, X;
        public bool C = carry, Z = zero, N = negative, M8 = true;
        public List<int> Calls { get; } = [];
        private readonly Stack<byte> stack = new();
        private int Mask => M8 ? 255 : 65535;
        private int Read(int offset)
        {
            return Slot[offset] | (M8 ? 0 : Slot[offset + 1] << 8);
        }

        private void Store(int offset, int value)
        {
            Slot[offset] = (byte) value;
            if (!M8)
                Slot[offset + 1] = (byte) (value >> 8);
        }
        private void NZ(int value, bool narrow)
        {
            value &= narrow ? 255 : 65535;
            Z = value == 0;
            N = (value & (narrow ? 128 : 32768)) != 0;
        }
        private void Load(int value)
        {
            A = (A & ~Mask) | (value & Mask);
            NZ(A, M8);
        }
        public void Run(int entry)
        {
            int pc = entry - 0x82A9D1, fuel = 4096;
            int Byte() => code[pc++];
            int Word()
            {
                int lo = Byte();
                return lo | Byte() << 8;
            }
            int Immediate() => M8 ? Byte() : Word();
            void Branch(bool take)
            {
                int delta = (sbyte) Byte();
                if (take)
                    pc += delta;
            }
            while (--fuel > 0)
            {
                int value, result, offset;
                switch (Byte())
                {
                    case 0xA5:
                        Load(Read(Byte()));
                        break;
                    case 0xA9:
                        Load(Immediate());
                        break;
                    case 0xAD:
                        offset = Word();
                        Load(host.ReadData(0x860000 | offset, true) | (M8 ? 0 : host.ReadData(0x860000 | (offset + 1), true) << 8));
                        break;
                    case 0xBD:
                        offset = Word() + X - 0xCB64;
                        byte[] speed = [0, 2, 0, 1, 128, 0];
                        Load(speed[offset] | (M8 ? 0 : speed[offset + 1] << 8));
                        break;
                    case 0x85:
                        Store(Byte(), A);
                        break;
                    case 0x64:
                        Store(Byte(), 0);
                        break;
                    case 0x29:
                        Load(A & Immediate());
                        break;
                    case 0x49:
                        Load(A ^ Immediate());
                        break;
                    case 0x04:
                        offset = Byte();
                        value = Read(offset);
                        Z = (value & A & Mask) == 0;
                        Store(offset, value | (A & Mask));
                        break;
                    case 0x14:
                        offset = Byte();
                        value = Read(offset);
                        Z = (value & A & Mask) == 0;
                        Store(offset, value & ~(A & Mask));
                        break;
                    case 0xE5:
                        value = Read(Byte());
                        result = (A & Mask) - value - (C ? 0 : 1);
                        C = result >= 0;
                        Load(result);
                        break;
                    case 0x1A:
                        Load((A & Mask) + 1);
                        break;
                    case 0x0A:
                        value = A & Mask;
                        C = (value & (M8 ? 128 : 32768)) != 0;
                        Load(value << 1);
                        break;
                    case 0x6A:
                        value = A & Mask;
                        result = (value >> 1) | (C ? (M8 ? 128 : 32768) : 0);
                        C = (value & 1) != 0;
                        Load(result);
                        break;
                    case 0xAA:
                        X = A & 255;
                        NZ(X, true);
                        break;
                    case 0x48:
                        if (!M8)
                            stack.Push((byte) (A >> 8));
                        stack.Push((byte) A);
                        break;
                    case 0x68:
                        value = stack.Pop();
                        if (!M8)
                            value |= stack.Pop() << 8;
                        Load(value);
                        break;
                    case 0xC2:
                        if ((Byte() & 0x20) != 0)
                            M8 = false;
                        break;
                    case 0xE2:
                        if ((Byte() & 0x20) != 0)
                            M8 = true;
                        break;
                    case 0x38:
                        C = true;
                        break;
                    case 0xF0:
                        Branch(Z);
                        break;
                    case 0xD0:
                        Branch(!Z);
                        break;
                    case 0x90:
                        Branch(!C);
                        break;
                    case 0xB0:
                        Branch(C);
                        break;
                    case 0x80:
                        Branch(true);
                        break;
                    case 0x22:
                        int address = Word() | Byte() << 16;
                        Calls.Add(address);
                        host.Apply(address, Slot, A & Mask);
                        if (address == 0x82806E)
                            C = host.Outside;
                        break;
                    case 0x60:
                        Assert.Empty(stack);
                        Assert.True(M8);
                        return;
                    default:
                        throw new InvalidDataException($"Oracle encountered an unreviewed opcode at {pc - 1:X}.");
                }
            }
            throw new InvalidOperationException("Opcode oracle budget exceeded.");
        }
    }
}
