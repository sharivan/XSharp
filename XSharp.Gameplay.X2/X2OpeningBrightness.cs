namespace XSharp.Gameplay.X2;

/// <summary>
/// X2 USA $00:85F7..863E and the ordinary slot delay at $00:8114.
/// Posting runs the first step immediately. Only admitted slot visits
/// decrement the byte delay, including the final one-count suspension.
/// </summary>
internal sealed class X2OpeningBrightness(byte initialValue = 0)
{
    private enum Operation : byte { Idle, Rise, Fall, Release }

    private Operation operation;
    private byte interval;
    private byte amount;

    public byte Value { get; private set; } = initialValue;
    public byte Delay { get; private set; }
    public bool Active => operation != Operation.Idle;

    public void Reset(byte value = 0)
    {
        operation = Operation.Idle;
        Value = value;
        Delay = 0;
    }

    public void Rise(byte delay = 2, byte step = 1) => Post(Operation.Rise, delay, step);
    public void Fall(byte delay = 2, byte step = 1) => Post(Operation.Fall, delay, step);

    private void Post(Operation direction, byte delay, byte step)
    {
        operation = direction;
        interval = delay;
        amount = step;
        Step();
    }

    public void Advance()
    {
        if (!Active)
            return;
        Delay = unchecked((byte) (Delay - 1));
        if (Delay == 0)
            Step();
    }

    private void Step()
    {
        if (operation == Operation.Release || (operation == Operation.Rise && Value == 15))
        {
            Reset(Value);
            return;
        }

        if (operation == Operation.Rise)
        {
            // $8601 leaves carry set for values above 15, including $80.
            int sum = Value + amount + (Value > 15 ? 1 : 0);
            Value = (byte) System.Math.Min(15, sum & 0x7F);
        }
        else if ((Value & 15) == 0)
        {
            Value = 0x80;
            Delay = 1;
            operation = Operation.Release;
            return;
        }
        else
        {
            // $862E clamps on the sign of the eight-bit difference.
            int difference = (Value - amount) & 255;
            Value = (byte) (difference < 128 ? difference : 0);
        }
        Delay = interval;
    }
}
