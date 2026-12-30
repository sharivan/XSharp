namespace XSharp.Gameplay;

internal enum X3SteeringPulse { Waiting, Neutral, Up, Down }

internal static class X3FrostSteering
{
    // $01:A7BF tests the incremented counter for equality. Non-pulses
    // clear only the high byte. Up takes priority when both bits are set.
    internal static X3SteeringPulse Advance(ref byte timer, ref short nativeVy, byte pad)
    {
        timer = unchecked((byte)(timer + 1));
        if (timer != 8)
        {
            nativeVy = (short)(nativeVy & 255);
            return X3SteeringPulse.Waiting;
        }
        timer = 0;
        if ((pad & 8) != 0)
        {
            nativeVy = unchecked((short)(nativeVy + 256));
            return X3SteeringPulse.Up;
        }
        if ((pad & 4) != 0)
        {
            nativeVy = unchecked((short)(nativeVy - 256));
            return X3SteeringPulse.Down;
        }
        nativeVy = (short)(nativeVy & 255);
        return X3SteeringPulse.Neutral;
    }
}
