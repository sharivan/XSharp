using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.Common.Native;

/// <summary>Explicit boundary between translated object code and game services.
/// A service must preserve M/X and the caller's private stack. Flags and A/X may be returned.
/// Unknown services and memory reads must fail, never silently return zero.</summary>
public interface INativeObjectHost
{
    int ReadData(int busAddress, bool byteWidth);
    void Call(int busAddress, NativeObjectCpu cpu);
}

/// <summary>Small native-mode 65C816 register/slot model for generated controllers.
/// This is not a SNES emulator: there is no scheduler, device, bus or implicit game service.
/// The hidden accumulator high byte survives 8-bit operations; SEP/REP do not change N/Z.</summary>
[Serializable]
public sealed class NativeObjectCpu
{
    public byte[] Slot { get; private set; } = new byte[256];
    public ushort A
    {
        get; private set;
    }
    public ushort X
    {
        get; private set;
    }
    public bool M8 { get; private set; } = true;
    public bool X8 { get; private set; } = true;
    public bool Carry
    {
        get; set;
    }
    public bool Zero
    {
        get; private set;
    }
    public bool Negative
    {
        get; private set;
    }
    public bool Overflow
    {
        get; private set;
    }
    private byte[] stack = new byte[32];
    private int stackSize;
    public int Accumulator => A & Mask;
    private int Mask => M8 ? 255 : 65535;

    public void Begin()
    {
        if (!M8 || !X8 || stackSize != 0)
            throw new InvalidOperationException("Native procedure needs M=8, X=8 and a balanced private stack.");
    }
    public void End()
    {
        Begin();
    }

    public void Invoke(INativeObjectHost host, int address)
    {
        bool oldM = M8, oldX = X8;
        int oldStack = stackSize;
        host.Call(address, this);
        if (oldM != M8 || oldX != X8 || oldStack != stackSize)
            throw new InvalidOperationException($"Native service ${address:X6} violated its width/stack contract.");
    }
    public int Read(int offset, bool byteWidth)
    {
        return byteWidth ? Slot[offset] : Slot[offset] | Slot[offset + 1] << 8;
    }

    public void Write(int offset, int value, bool byteWidth)
    {
        Slot[offset] = (byte) value;
        if (!byteWidth)
            Slot[offset + 1] = (byte) (value >> 8);
    }
    private void Flags(int value, bool byteWidth)
    {
        value &= byteWidth ? 255 : 65535;
        Zero = value == 0;
        Negative = (value & (byteWidth ? 128 : 32768)) != 0;
    }
    public void Load(int value)
    {
        A = (ushort) ((M8 ? A & 0xFF00 : 0) | (value & Mask));
        Flags(A, M8);
    }
    public void LoadX(int value)
    {
        X = (ushort) (value & (X8 ? 255 : 65535));
        Flags(X, X8);
    }
    public void Tax()
    {
        LoadX(A);
    }

    public void And(int value)
    {
        Load(Accumulator & value);
    }

    public void Or(int value)
    {
        Load(Accumulator | value);
    }

    public void Xor(int value)
    {
        Load(Accumulator ^ value);
    }

    public void Increment()
    {
        Load(Accumulator + 1);
    }

    public void Decrement()
    {
        Load(Accumulator - 1);
    }

    public void Compare(int value)
    {
        int result = Accumulator - (value & Mask);
        Carry = result >= 0;
        Flags(result, M8);
    }
    public void Subtract(int value)
    {
        int a = Accumulator, operand = value & Mask, result = a - operand - (Carry ? 0 : 1);
        Overflow = ((a ^ operand) & (a ^ result) & (M8 ? 128 : 32768)) != 0;
        Carry = result >= 0;
        Load(result);
    }
    public void ShiftLeft()
    {
        int value = Accumulator;
        Carry = (value & (M8 ? 128 : 32768)) != 0;
        Load(value << 1);
    }
    public void RotateRight()
    {
        int value = Accumulator, result = (value >> 1) | (Carry ? (M8 ? 128 : 32768) : 0);
        Carry = (value & 1) != 0;
        Load(result);
    }
    public void TestBits(int offset, bool set)
    {
        int value = Read(offset, M8);
        Zero = (value & Accumulator) == 0;
        Write(offset, set ? value | Accumulator : value & ~Accumulator, M8);
    }
    public void SetWidths(int mask, bool set)
    {
        if ((mask & ~0x30) != 0)
            throw new InvalidOperationException("Only reviewed M/X changes are supported.");
        if ((mask & 0x20) != 0)
            M8 = set;
        if ((mask & 0x10) != 0)
        {
            X8 = set;
            if (set)
                X &= 255;
        }
    }
    public void PushA()
    {
        if (stackSize + (M8 ? 1 : 2) > stack.Length)
            throw new InvalidOperationException("Private stack overflow.");
        if (!M8)
            stack[stackSize++] = (byte) (A >> 8);
        stack[stackSize++] = (byte) A;
    }
    public void PullA()
    {
        if (stackSize < (M8 ? 1 : 2))
            throw new InvalidOperationException("Private stack underflow.");
        int value = stack[--stackSize];
        if (!M8)
            value |= stack[--stackSize] << 8;
        Load(value);
    }
}
