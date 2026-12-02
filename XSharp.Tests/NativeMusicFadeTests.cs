using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Sound;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class NativeMusicFadeTests
{
    [Fact]
    public void CapsuleFadeOutAndBackUseIndependentMusicGainAndNativeEndpoints()
    {
        var fade = new NativeMusicFadeControl(); Assert.Equal(1, fade.Gain);
        fade.Submit(0xF6, 2);
        for (int i = 0; i < 127; i++) fade.AdvanceTick();
        Assert.True(fade.Gain > 0); fade.AdvanceTick(); Assert.Equal(0, fade.Gain);
        Assert.Equal((byte)1, fade.Snapshot.Direction);
        fade.Submit(0xF5, 0x10);
        for (int i = 0; i < 15; i++) fade.AdvanceTick();
        Assert.InRange(fade.Gain, 0.8f, 0.999f);
        fade.AdvanceTick(); Assert.Equal(1, fade.Gain); Assert.Equal((byte)0, fade.Snapshot.Direction);
    }

    [Fact]
    public void EveryCommandAndRampBranchMatchesRetainedSpcInstructions()
    {
        int cases = 0;
        foreach (byte direction in new byte[] { 0, 1, 255 })
        foreach (ushort step in new ushort[] { 0, 512, 4096, 65280 })
        foreach (ushort accumulated in new ushort[] { 0, 1, 32768, 65279, 65280, 65535 })
        foreach (byte command in new byte[] { 0xF5, 0xF6 })
        foreach (byte parameter in new byte[] { 0, 2, 16, 255 })
        {
            var state = new NativeMusicFadeControl.State(direction, step, accumulated);
            var control = new NativeMusicFadeControl(); control.Restore(state);
            var native = new Machine(state, parameter);
            native.Run(command == 0xF5 ? 0x066E : 0x0672);
            control.Submit(command, parameter); Assert.Equal(native.Raw, Raw(control));
            for (int i = 0; i < 4; i++)
            {
                native.Run(0x03DA, 0x03EF); control.AdvanceTick();
                Assert.Equal(native.Raw, Raw(control));
            }
            cases++;
        }
        Assert.Equal(576, cases);
        static (byte, ushort, ushort) Raw(NativeMusicFadeControl c) => (c.Snapshot.Direction, c.Snapshot.Step, c.Snapshot.Accumulator);
    }

    [Fact]
    public void EverySixteenBitGainLevelMatchesTheOriginalInterpolatedCurve()
    {
        var control = new NativeMusicFadeControl(); var machine = new Machine(default, 0);
        for (int level = 0; level <= 65535; level++)
        {
            control.Restore(new(255, 0, (ushort)level));
            Assert.Equal(machine.Curve((ushort)level) / 256f, control.Gain);
        }
    }

    [Fact]
    public void AudioClockAndPendingQueueContinueThroughJsonAndBinaryStates()
    {
        var control = new NativeMusicFadeControl(); control.Submit(0xF6, 2, 2);
        control.Advance(); Assert.Equal((byte)0, control.Snapshot.Direction);
        control.Advance(); Assert.Equal((byte)1, control.Snapshot.Direction);
        for (int tick = 0; tick < 350; tick++)
        {
            if (tick == 70) control.Submit(0xF5, 16, 2);
            var restored = new NativeMusicFadeControl();
            restored.Restore(JsonSerializer.Deserialize<NativeMusicFadeControl.State>(JsonSerializer.Serialize(control.Snapshot)));
            using var stream = new MemoryStream(); using var binary = new BinarySerializer(stream);
            binary.WriteObject(control); stream.Position = 0;
            var copied = Assert.IsType<NativeMusicFadeControl>(binary.ReadObject()); binary.Resolve();
            control.Advance(); restored.Advance(); copied.Advance();
            Assert.Equal(control.Snapshot, restored.Snapshot); Assert.Equal(control.Snapshot, copied.Snapshot);
            Assert.Equal(control.Gain, copied.Gain);
        }
        var before = control.Snapshot;
        Assert.Throws<ArgumentException>(() => control.Restore(before with { Direction = 2 }));
        Assert.Throws<ArgumentException>(() => control.Restore(before with { Step = 1 }));
        Assert.Throws<ArgumentException>(() => control.Restore(before with { PendingCommand = 0xF5 }));
        Assert.Equal(before, control.Snapshot);
    }

    //Bounded SPC700 executor: runs the receipt's command, accumulator and curve
    //instructions. DSP writes/timers/voice arbitration are outside this oracle.
    private sealed class Machine
    {
        private static readonly Dictionary<int, byte> Code = Load();
        private readonly byte[] ram = new byte[256];
        private readonly Stack<int> calls = new();
        private int a, x, y, pc; private bool c, z;
        internal (byte, ushort, ushort) Raw => (ram[0xD4], (ushort)Word(0xD5), (ushort)Word(0xD7));
        internal Machine(NativeMusicFadeControl.State state, byte parameter)
        { ram[0xD4] = state.Direction; StoreWord(0xD5, state.Step); StoreWord(0xD7, state.Accumulator); ram[0xF7] = parameter; }
        private static Dictionary<int, byte> Load()
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/Armor/x3-capsule-audio-source.json")));
            var result = new Dictionary<int, byte>();
            foreach (var row in doc.RootElement.GetProperty("source").EnumerateArray().Where(r => r.GetProperty("space").GetString() == "APU"))
            {
                byte[] bytes = Convert.FromHexString(row.GetProperty("bytes").GetString()!);
                Assert.Equal(row.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(bytes)));
                int start = Convert.ToInt32(row.GetProperty("address").GetString(),16);
                for (int i = 0; i < bytes.Length; i++) result[start+i] = bytes[i];
            }
            return result;
        }
        private int Read(int address) => address < 256 ? ram[address] : Code[address];
        private int Word(int address) => Read(address) | Read(address+1)<<8;
        private void StoreWord(int address,int value) { ram[address]=(byte)value; ram[address+1]=(byte)(value>>8); }
        private int Byte() => Code[pc++];
        private int OperandWord() => Byte() | Byte()<<8;
        private int Set(int value) { int result=value&255; z=result==0; return result; }
        private int Ya { get => a | y<<8; set { a=value&255; y=(value>>8)&255; z=(value&65535)==0; } }
        private void Branch(bool take) { int delta=(sbyte)Byte(); if(take)pc+=delta; }
        internal byte Curve(ushort value) { Ya=value;Run(0x0C44);return (byte)a; }
        internal void Run(int start,int stop=-1)
        {
            pc=start; calls.Clear();
            for(int count=0;count<300;count++)
            {
                if(pc==stop)return;
                int at=pc,op=Byte();
                switch(op)
                {
                    case 0xCD:x=Set(Byte());break;
                    case 0x8D:y=Set(Byte());break;
                    case 0xE8:a=Set(Byte());break;
                    case 0xE5:a=Set(Read(OperandWord()));break;
                    case 0x05:a=Set(a|Read(OperandWord()));break;
                    case 0xEC:y=Set(Read(OperandWord()));break;
                    case 0xEB:y=Set(Read(Byte()));break;
                    case 0xDD:a=Set(y);break;
                    case 0xFD:y=Set(a);break;
                    case 0x5D:x=Set(a);break;
                    case 0xDC:y=Set(y-1);break;
                    case 0x3E:int v=Read(Byte());c=x>=v;z=x==v;break;
                    case 0x0B:int shift=Byte(),old=Read(shift);c=(old&128)!=0;ram[shift]=(byte)Set(old<<1);break;
                    case 0x4B:int right=Byte(),before=Read(right);c=(before&1)!=0;ram[right]=(byte)Set(before>>1);break;
                    case 0x7C:int carry=c?128:0;c=(a&1)!=0;a=Set((a>>1)|carry);break;
                    case 0x8F:int immediate=Byte();ram[Byte()]=(byte)immediate;break;
                    case 0xC4:ram[Byte()]=(byte)a;break;
                    case 0xCB:ram[Byte()]=(byte)y;break;
                    case 0xD8:ram[Byte()]=(byte)x;break;
                    case 0xBA:Ya=Word(Byte());break;
                    case 0xDA:StoreWord(Byte(),Ya);break;
                    case 0x7A:int sum=Ya+Word(Byte());c=sum>65535;Ya=sum;break;
                    case 0x9A:int difference=Ya-Word(Byte());c=difference>=0;Ya=difference;break;
                    case 0x3F:int target=OperandWord();calls.Push(pc);pc=target;break;
                    case 0x6F:if(calls.Count==0)return;pc=calls.Pop();break;
                    case 0x2F:Branch(true);break;
                    case 0xF0:Branch(z);break;
                    case 0x90:Branch(!c);break;
                    case 0xF3:int flags=Read(Byte());Branch((flags&128)==0);break;
                    case 0xFE:y=(y-1)&255;Branch(y!=0);break;
                    case 0xF6:a=Set(Read(OperandWord()+y));break;
                    case 0x80:c=true;break;
                    case 0x60:c=false;break;
                    case 0xB6:int diff=a-Read(OperandWord()+y)-(c?0:1);c=diff>=0;a=Set(diff);break;
                    case 0x96:int add=a+Read(OperandWord()+y)+(c?1:0);c=add>255;a=Set(add);break;
                    case 0xCF:Ya=a*y;break;
                    default:throw new InvalidOperationException($"Unhandled SPC opcode {op:X2} at {at:X4}.");
                }
            }
            throw new InvalidOperationException("Unbounded SPC fade execution.");
        }
    }
}
