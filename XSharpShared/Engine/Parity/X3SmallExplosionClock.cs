using System;

namespace XSharp.Engine.Parity;

/// <summary>X3 $01:F31C, effect $02/05. Charge the body outside
/// the animation tick and the submission test.</summary>
internal readonly record struct X3SmallExplosionClock(ushort Page, byte Routine)
{
    public X3ActorBodyStep Advance(byte? nextFlags)
    {
        if (Page is < 0x1818 or >= 0x1D18 || (Page - 0x1818) % 32 != 0)
            throw new ArgumentOutOfRangeException(nameof(Page));

        return (Routine, nextFlags) switch
        {
            (0, null) => new(1, 1, 0, 1586),
            (1, < 128) => new(1, 1, 0, 238),
            (1, >= 128) => new(0, 0, 0, 446),
            _ => throw new NotSupportedException("Expected initialization or a completed explosion tick.")
        };
    }
}
