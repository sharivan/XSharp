using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Players;
using Xunit;
using Control = XSharp.Engine.Players.X3CapsuleCollisionControl;

namespace XSharp.Tests;

public sealed class X3CapsuleCollisionTests
{
    private static readonly Dictionary<int, byte> Code = LoadSource();
    private static Dictionary<int, byte> LoadSource()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/x3-capsule-world-source.json")));
        var result = new Dictionary<int, byte>();
        foreach (var span in doc.RootElement.GetProperty("source").EnumerateArray())
        {
            int address = Convert.ToInt32(span.GetProperty("address").GetString(), 16) & 0x7FFFFF;
            foreach (byte value in Convert.FromHexString(span.GetProperty("bytes").GetString()!)) result[address++] = value;
        }
        return result;
    }
    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)] [InlineData(3)]
    public void BoundedDisplacementMatchesOriginalContactAndResolutionOpcodes(int rectangle)
    {
        int source = 0x86CC96 + rectangle * 4;
        byte Byte(int address)
        {
            int key = address & 0x7FFFFF;
            Assert.True(Code.ContainsKey(key), $"Missing original collision byte {key:X6}.");
            return Code[key];
        }
        var box = new Control.Rectangle((sbyte)Byte(source), (sbyte)Byte(source + 1), Byte(source + 2), Byte(source + 3));
        var player = new Control.Rectangle(0, -1, 6, 14);
        foreach (ushort origin in new ushort[] { 0, 1200, 65520 })
        foreach (int dx in new[] { -40, -32, -26, -25, -24, -18, -8, 0, 8, 18, 24, 25, 26, 32, 40 })
        foreach (int dy in new[] { -65, -46, -45, -44, -30, -18, -15, -8, 0, 8, 14, 20, 26, 27, 28, 37, 38, 47, 48, 49, 60, 61 })
        {
            ushort x = unchecked((ushort)(origin + dx)), y = unchecked((ushort)(origin + dy));
            var native = new Machine(origin, origin, box, x, y, player, onFloor: true);
            native.Run();
            var contact = Control.Intersect(origin, origin, box, x, y, player);
            var actual = Control.Resolve(contact, playerWasOnFloor: true);
            Assert.Equal((native.Dx, native.Dy, native.Flags, native.Rider, native.Crush),
                (actual.DeltaX, actual.DeltaY, actual.PlayerFlags, actual.Rider, actual.CrushRequest));
        }
    }

    [Fact]
    public void SuppressionAndZeroDepthEdgesDoNotInventDisplacementOrCrushing()
    {
        Assert.Equal(default, Control.Resolve(default));
        var edge = new Control.Contact(true, -1, -1, 1, 1);
        Assert.Equal(new Control.Resolution(0, 0, 4, true, false), Control.Resolve(edge));
        var underside = new Control.Contact(true, 8, 3, 8, 3);
        Assert.False(Control.Resolve(underside, true, true).CrushRequest);
        Assert.False(Control.Resolve(underside, false).CrushRequest);
        Assert.True(Control.Resolve(underside, true).CrushRequest);
    }

    [Theory]
    [InlineData(false, false)] [InlineData(true, false)]
    [InlineData(false, true)] [InlineData(true, true)]
    public void UndersideCrushRequiresPreviousFloorAndActorPermission(bool onFloor, bool suppressCrush)
    {
        var actor = new Control.Rectangle(0, 14, 18, 32);
        var player = new Control.Rectangle(0, -1, 6, 14);
        var native = new Machine(1200, 1200, actor, 1200, 1258, player, onFloor, suppressCrush);
        native.Run();
        var actual = Control.Resolve(Control.Intersect(1200, 1200, actor, 1200, 1258, player), onFloor, suppressCrush);
        Assert.Equal((native.Dx, native.Dy, native.Flags, native.Rider, native.Crush),
            (actual.DeltaX, actual.DeltaY, actual.PlayerFlags, actual.Rider, actual.CrushRequest));
        Assert.Equal(onFloor && !suppressCrush, actual.CrushRequest);
    }

    [Theory]
    [InlineData(false, false, false)] [InlineData(false, false, true)]
    [InlineData(false, true, false)] [InlineData(false, true, true)]
    [InlineData(true, false, false)] [InlineData(true, false, true)]
    [InlineData(true, true, false)] [InlineData(true, true, true)]
    public void WholeBodyDispatchMatchesOriginalPushOrderSideFlagsAndCrushSuppression(bool open, bool waiting, bool onFloor)
    {
        var player = new Control.Rectangle(0, -1, 6, 14);
        foreach (ushort origin in new ushort[] { 0, 1200, 65520 })
        foreach (int dx in new[] { -40, -32, -26, -25, -24, -18, -8, 0, 8, 18, 24, 25, 26, 32, 40 })
        foreach (int dy in new[] { -65, -46, -45, -44, -30, -18, -15, -8, 0, 8, 14, 20, 26, 27, 28, 37, 38, 47, 48, 49, 60, 61 })
        {
            ushort x = unchecked((ushort)(origin + dx)), y = unchecked((ushort)(origin + dy));
            var native = new Machine(origin, origin, default, x, y, player, onFloor,
                body: true, open: open, waiting: waiting);
            native.Run();
            var actual = Control.ResolveBody(origin, origin, x, y, player, open, waiting, onFloor);
            Assert.Equal((native.Dx, native.Dy, native.Rider, native.Crush),
                (actual.DeltaX, actual.DeltaY, actual.Rider, actual.CrushRequest));
            Assert.Equal((native.Flags & 1) != 0, actual.Contact.BlockingSides.HasFlag(Direction.RIGHT));
            Assert.Equal((native.Flags & 2) != 0, actual.Contact.BlockingSides.HasFlag(Direction.LEFT));
            Assert.Equal((native.Flags & 4) != 0, actual.Contact.BlockingSides.HasFlag(Direction.DOWN));
            Assert.Equal((native.Flags & 8) != 0, actual.Contact.BlockingSides.HasFlag(Direction.UP));
            var wall = (native.Flags & 128) == 0 ? Direction.NONE : (native.Flags & 64) == 0 ? Direction.RIGHT : Direction.LEFT;
            Assert.Equal(wall, actual.Contact.WallJumpSide);
            Assert.False(actual.CrushRequest); //13:C0BC sets80 before any helper.
        }
    }

    // Execute the retained04:BFAE and04:CC5C bytes. Only the terminal damage
    // callback is intercepted. Unknown code/opcodes fail; this is not a PPU or
    // a world-collision/scheduler emulator.
    private sealed class Machine
    {
        private const int Actor = 0x1200, Player = 0x09D8;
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
        public Machine(ushort sx, ushort sy, Control.Rectangle solid, ushort px, ushort py, Control.Rectangle player,
            bool onFloor, bool suppressCrush = false, bool body = false, bool open = false, bool waiting = false)
        {
            initialX = px; initialY = py;
            Write(Actor + 5, sx, 2); Write(Actor + 8, sy, 2); Write(Actor + 0x20, 0x1000, 2);
            Write(Player + 5, px, 2); Write(Player + 8, py, 2); Write(Player + 0x22, px, 2);
            Write(Player + 0x20, 0x1010, 2); ram[Player + 0x2B] = onFloor ? (byte)4 : (byte)0;
            ram[0x09FF] = 1;
            ram[Actor + 0x2C] = suppressCrush ? (byte)0x80 : (byte)0;
            void Box(int at, Control.Rectangle box) { ram[at] = (byte)box.X; ram[at + 1] = (byte)box.Y; ram[at + 2] = box.HalfWidth; ram[at + 3] = box.HalfHeight; }
            Box(0x1000, solid); Box(0x1010, player);
            if (body)
            {
                pc = 0x13C0BC; stop = 0x13C0F9;
                ram[Actor + 0x0F] = open ? (byte)8 : (byte)0;
                Write(Player + 2, waiting ? 0x1E : 0, 2);
                for (int i = 0; i < 40; i++) ram[0xCC96 + i] = Code[0x06CC96 + i];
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
                    case 0x22: { int target = Fetch(3); if (target == 0x04D06F) { Crush = true; break; } returns.Push(pc); pc = target; break; }
                    case 0x20: { int target = Fetch(2); returns.Push(pc); pc = (pc & 0xFF0000) | target; break; }
                    case 0x60:
                    case 0x6B: if (returns.Count == 0) return; pc = returns.Pop(); break;
                    default: throw new InvalidOperationException($"Unknown capsule collision opcode at {pc - 1:X6}");
                }
            }
            throw new InvalidOperationException("Capsule collision exceeded the instruction budget.");
        }
    }
}
