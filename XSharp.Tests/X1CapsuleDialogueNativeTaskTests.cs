using System.Text.Json;
using XSharp.Engine.Players;
using Xunit;
using Text = XSharp.Engine.Players.X1CapsuleDialogueTextControl;

namespace XSharp.Tests;

public sealed class X1CapsuleDialogueNativeTaskTests
{
    [Theory, MemberData(nameof(X1CapsuleDialogueTextTests.Programs), MemberType = typeof(X1CapsuleDialogueTextTests))]
    public void TextCommandsAndGlobalSignalsMatchOriginalTaskBytesAtEveryYield(byte messageId, byte[] program)
    {
        var native = new NativeTask(messageId, program);
        var control = new Text(program);
        for (int tick = 0; native.Active || control.Active; tick++)
        {
            Assert.True(tick < 6000);
            var input = new Text.Input(AdvanceRequested: tick % 11 == 0, StartHeld: tick % 23 == 0,
                SuppressSoundAndTailWait: tick % 5 == 0, SlowScroll: tick % 17 == 0,
                Frame: (byte)tick, HighPriorityGlyphs: true, ResourceQueueBlocked: tick < 2);
            var expected = native.Advance(input);
            var actual = control.Advance(input);
            Assert.True(JsonSerializer.Serialize(expected) == JsonSerializer.Serialize(actual),
                $"Message{messageId:X2} update{tick}, native PC{native.Pc:X4}: expected {JsonSerializer.Serialize(expected)}, actual {JsonSerializer.Serialize(actual)}");
            Assert.Equal((native.Memory[0x1F3D], native.Memory[0x1F3C], native.Word(0xBE)),
                (control.Snapshot.Mouth, control.Snapshot.Visible, control.Snapshot.ScrollOffset));
        }
    }

    // An independent, bounded raw-opcode executor of the receipt's80:E6C7 task.
    // It is test-only, has no disassembler/model dependency and fails unknown
    // opcodes/ROM reads/services. Only sound and scheduler API boundaries
    // are intercepted. DMA packets are decoded from the original task's RAM writes.
    private sealed class NativeTask
    {
        public readonly byte[] Memory = new byte[32768];
        private readonly Dictionary<int, byte> code = [];
        private readonly byte[] program;
        private readonly int messageAddress, messageId;
        private readonly Stack<int> returns = [];
        private readonly Stack<byte> stack = [];
        private readonly List<Text.Command> commands = [];
        private int a, x, y, bank = 0x86, wait;
        private bool m8 = true, x8 = true, zero, negative, carry;
        private byte? sound;
        private bool finished;
        public int Pc { get; private set; } = 0xE6C7;
        public bool Active => !finished;
        private int Mask => m8 ? 255 : 65535;
        private int IndexMask => x8 ? 255 : 65535;
        public ushort Word(int address) => (ushort)(Memory[address] | Memory[address + 1] << 8);

        public NativeTask(byte id, byte[] program)
        {
            this.program = program; messageId = id;
            using var asset = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules/ArmorCapsuleDialogueX1.json")));
            messageAddress = Convert.ToInt32(asset.RootElement.GetProperty("Messages").EnumerateArray()
                .Single(m => m.GetProperty("Id").GetByte() == id).GetProperty("Address").GetString(), 16);
            using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/x1-capsule-dialogue-source.json")));
            foreach (var span in receipt.RootElement.GetProperty("source").EnumerateArray())
            {
                int start = Convert.ToInt32(span.GetProperty("address").GetString(), 16);
                byte[] bytes = Convert.FromHexString(span.GetProperty("bytes").GetString()!);
                for (int i = 0; i < bytes.Length; i++) code[(start & 0x7FFFFF)+i] = bytes[i];
            }
            Memory[0x1F32] = id; Memory[0x1F33] = 1; Memory[0x1F34] = 2;
        }
        private byte Fetch() => code[Pc++];
        private int FetchWord() => Fetch() | Fetch() << 8;
        private int FetchLong() => FetchWord() | Fetch() << 16;
        private int Read(int address, bool narrow, int? dataBank = null)
        {
            int b = dataBank ?? bank;
            byte ReadByte(int offset)
            {
                if (offset < 0x8000) return Memory[offset];
                int full = b << 16 | offset;
                if (full >= messageAddress && full < messageAddress + program.Length) return program[full-messageAddress];
                int entry = 0x84C886 + messageId*2;
                if (full == entry) return (byte)messageAddress;
                if (full == entry+1) return (byte)(messageAddress >> 8);
                return code.TryGetValue(full, out byte value) ? value : throw new InvalidDataException($"Unknown native read{full:X6}");
            }
            return narrow ? ReadByte(address) : ReadByte(address) | ReadByte((address+1)&65535) << 8;
        }
        private void Write(int address, int value, bool narrow)
        {
            int oldCursor = Memory[0xA4];
            Memory[address] = (byte)value;
            if (!narrow) Memory[address+1] = (byte)(value >> 8);
            if (address == 0xBE) commands.Add(new(Text.CommandKind.Scroll, 0, Word(0xBE)));
            if (address != 0xA4) return;
            int end = Memory[0xA4];
            for (int cursor = oldCursor; cursor < end;)
            {
                int p = 0x600+cursor; Assert.Equal((byte)128, Memory[p]);
                ushort target = Word(p+1); byte size = Memory[p+3];
                if (size == 2) commands.Add(new(Text.CommandKind.WriteTile, target, Word(p+4)));
                else
                {
                    Assert.Equal(64, size);
                    Assert.All(Memory.AsSpan(p+4,size).ToArray(), value => Assert.Equal((byte)0,value));
                    commands.Add(new(Text.CommandKind.ClearRow,target,0));
                }
                cursor += size+4;
            }
        }
        private void Flags(int value, bool narrow) { int mask = narrow ? 255 : 65535; zero = (value&mask)==0; negative = (value&(narrow?128:32768))!=0; }
        private void Load(int value) { a = m8 ? a&0xFF00 | value&255 : value&65535; Flags(a,m8); }
        private void LoadX(int value) { x=value&IndexMask; Flags(x,x8); }
        private void LoadY(int value) { y=value&IndexMask; Flags(y,x8); }
        private void Push(int value, bool narrow) { if (!narrow) stack.Push((byte)(value>>8)); stack.Push((byte)value); }
        private int Pop(bool narrow) => narrow ? stack.Pop() : stack.Pop() | stack.Pop()<<8;
        private void Add(int value)
        {
            int result = (a&Mask) + (value&Mask) + (carry ? 1 : 0);
            carry = result > Mask; Load(result);
        }

        public Text.Update Advance(Text.Input input)
        {
            commands.Clear(); sound=null;
            if (finished) return new(Array.Empty<Text.Command>());
            Memory[0xA4]=0;
            Memory[0x1F25]=input.ResourceQueueBlocked?(byte)64:(byte)0;
            Memory[0x0BDE]=input.AdvanceRequested?(byte)128:(byte)0;
            Memory[0x0BDF]=input.StartHeld?(byte)16:(byte)0;
            Memory[0x1F7F]=input.SuppressSoundAndTailWait?(byte)1:(byte)0;
            Memory[0x1F37]=input.SlowScroll?(byte)1:(byte)0;
            Memory[0x0B9C]=input.Frame;
            Memory[0x1F32]=(byte)(messageId | (input.HighPriorityGlyphs ? 64 : 0));
            if (wait>0 && --wait>0) return new(Array.Empty<Text.Command>());
            for (int budget=0; budget<10000; budget++)
            {
                int address, value;
                byte opcode=Fetch();
                switch(opcode)
                {
                    case 0xA9: Load(m8?Fetch():FetchWord()); break;
                    case 0xA5: Load(Read(Fetch(),m8,0)); break;
                    case 0xAD: Load(Read(FetchWord(),m8)); break;
                    case 0xBD: Load(Read((FetchWord()+x)&65535,m8)); break;
                    case 0xBF: address=FetchLong()+x; Load(Read(address&65535,m8,address>>16)); break;
                    case 0xB1: address=Fetch(); Load(Read((Word(address)+y)&65535,m8)); break;
                    case 0xA2: LoadX(x8?Fetch():FetchWord()); break;
                    case 0xA6: LoadX(Read(Fetch(),x8,0)); break;
                    case 0xAE: LoadX(Read(FetchWord(),x8)); break;
                    case 0xA0: LoadY(x8?Fetch():FetchWord()); break;
                    case 0x85: Write(Fetch(),a,m8); break;
                    case 0x8D: Write(FetchWord(),a,m8); break;
                    case 0x9D: Write((FetchWord()+x)&65535,a,m8); break;
                    case 0x86: Write(Fetch(),x,x8); break;
                    case 0x8E: Write(FetchWord(),x,x8); break;
                    case 0x64: Write(Fetch(),0,m8); break;
                    case 0x9C: Write(FetchWord(),0,m8); break;
                    case 0xE6: address=Fetch(); value=(Read(address,m8,0)+1)&Mask; Write(address,value,m8); Flags(value,m8); break;
                    case 0xEE: address=FetchWord(); value=(Read(address,m8)+1)&Mask; Write(address,value,m8); Flags(value,m8); break;
                    case 0xC6: address=Fetch(); value=(Read(address,m8,0)-1)&Mask; Write(address,value,m8); Flags(value,m8); break;
                    case 0xCE: address=FetchWord(); value=(Read(address,m8)-1)&Mask; Write(address,value,m8); Flags(value,m8); break;
                    case 0xC8: LoadY(y+1); break;
                    case 0xE8: LoadX(x+1); break;
                    case 0xAA: LoadX(a); break;
                    case 0x8A: Load(x); break;
                    case 0x98: Load(y); break;
                    case 0xEB: a=(a>>8 | a<<8)&65535; Flags(a,true); break;
                    case 0x29: Load(a&(m8?Fetch():FetchWord())); break;
                    case 0x09: Load(a|(m8?Fetch():FetchWord())); break;
                    case 0x0D: Load(a|Read(FetchWord(),m8)); break;
                    case 0xC9: value=m8?Fetch():FetchWord(); carry=(a&Mask)>=value; Flags((a&Mask)-value,m8); break;
                    case 0xC5: value=Read(Fetch(),m8,0); carry=(a&Mask)>=value; Flags((a&Mask)-value,m8); break;
                    case 0xE0: value=x8?Fetch():FetchWord(); carry=x>=value; Flags(x-value,x8); break;
                    case 0x89: zero=((a&Mask)&(m8?Fetch():FetchWord()))==0; break;
                    case 0x04: case 0x14:
                        address=Fetch(); value=Read(address,m8,0); zero=((a&Mask)&value)==0;
                        Write(address,opcode==0x04?value|a:value&~a,m8); break;
                    case 0x69: Add(m8?Fetch():FetchWord()); break;
                    case 0x65: Add(Read(Fetch(),m8,0)); break;
                    case 0x0A: carry=(a&(m8?128:32768))!=0; Load(a<<1); break;
                    case 0x4A: carry=(a&1)!=0; Load((a&Mask)>>1); break;
                    case 0x18: carry=false; break;
                    case 0x38: carry=true; break;
                    case 0xE2: case 0xC2:
                        value=Fetch(); bool set=opcode==0xE2;
                        if((value&1)!=0) carry=set;
                        if((value&32)!=0) m8=set;
                        if((value&16)!=0) { x8=set; x&=IndexMask; y&=IndexMask; }
                        break;
                    case 0x5A: Push(y,x8); break;
                    case 0x7A: LoadY(Pop(x8)); break;
                    case 0xDA: Push(x,x8); break;
                    case 0x68: Load(Pop(m8)); break;
                    case 0xF4: Push(FetchWord(),false); break;
                    case 0xAB: bank=Pop(true); Flags(bank,true); break;
                    case 0x4C:
                        address=FetchWord();
                        if(address==0x80F8) { finished=true; return new(commands.ToArray(),sound,true); }
                        Pc=address; break;
                    case 0x7C: address=(FetchWord()+x)&65535; Pc=Read(address,false,0); break;
                    case 0x20:
                        address=FetchWord();
                        if(address is 0x8100 or 0x810C) { wait=address==0x8100?1:(a&255)==0?256:a&255; return new(commands.ToArray(),sound); }
                        if(address==0x888B) { sound=(byte)a; break; }
                        Assert.InRange(address,0xE6C7,0xE9ED); returns.Push(Pc); Pc=address; break;
                    case 0x60: Pc=returns.Pop(); break;
                    case 0x30: case 0x10: case 0xF0: case 0xD0: case 0x90: case 0xB0: case 0x80:
                        int delta=(sbyte)Fetch();
                        if(opcode==0x80 || opcode==0x30&&negative || opcode==0x10&&!negative || opcode==0xF0&&zero || opcode==0xD0&&!zero || opcode==0x90&&!carry || opcode==0xB0&&carry) Pc+=delta;
                        break;
                    default: throw new InvalidDataException($"Unknown task opcode{opcode:X2} at{Pc-1:X4}");
                }
            }
            throw new InvalidDataException("Native task exceeded the instruction budget.");
        }
    }
}
