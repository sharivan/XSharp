using System;

namespace XSharp.Gameplay.X1;

/// <summary>X1 Gun Volt body ($82:DA34..DB7C). The idle timer also runs during recovery.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1GunVoltControl
{
    public const byte Idle = 2, Missiles = 4, Sparks = 6;
    public const int IdleDuration = 60;

    // $AF:BBF1 selectors 0, 1 and 7. The attack loops back to the last
    // windup image between missiles. Recovery returns to the idle cycle.
    private static readonly (int Ticks, int Image)[] Windup =
    [
        (3, 0), (3, 1), (3, 2), (3, 3), (3, 4), (3, 5), (20, 4), (4, 4),
        (3, 6), (3, 7), (5, 8), (4, 9), (20, 10)
    ];
    private static readonly (int Ticks, int Image)[] Fire =
        [(1, 10), (2, 11), (3, 12), (8, 11), (29, 10)];
    private static readonly (int Ticks, int Image)[] Recovery =
        [(4, 10), (4, 20), (4, 4), (4, 5), (4, 4), (4, 3), (3, 2), (4, 1), (4, 0)];

    // $86:CDF6 indexes a pair in reverse order for each of eight patterns.
    private static readonly int[] Ports = [0, 1, 2, 3, 2, 1, 3, 0, 1, 3, 0, 2, 3, 2, 1, 0];
    private static readonly (int Forward, int Y)[] Offsets = [(25, 6), (8, 6), (6, -3), (23, -3)];

    public byte Phase { get; private set; } = Idle;
    public int IdleTicks { get; private set; } = IdleDuration;
    public int History { get; private set; }
    public int Pattern { get; private set; }
    public int RemainingMissiles { get; private set; }
    public int Image { get; private set; }
    public int Remaining { get; private set; } = 4;
    public bool Recovering { get; private set; }
    public bool Firing { get; private set; }
    private int step;

    public (int Forward, int Y) MissileOffset => Offsets[Ports[2 * Pattern + (RemainingMissiles & 1)]];

    // $84:AC35 forces the first attack and prevents a third identical decision.
    private bool ChooseAttack(Func<ushort> next)
    {
        bool attack = History == 0 || (next() & 1) == 0;
        bool repeat = attack == (History >= 128);
        int count = repeat ? (History & 127) + 1 : 1;
        if (count == 3)
        {
            attack = !attack;
            count = 1;
        }
        History = (attack ? 128 : 0) | count;
        return attack;
    }

    /// <returns>True on entry to the launch image only.</returns>
    public bool Advance(Func<ushort> next, int missileCount = 2)
    {
        if (Phase == Idle)
        {
            if (--Remaining == 0)
            {
                if (Recovering && ++step < Recovery.Length)
                    (Remaining, Image) = Recovery[step];
                else
                {
                    Image = Recovering ? 0 : Image ^ 1;
                    Recovering = false;
                    Remaining = 4;
                }
            }
            if (--IdleTicks != 0)
                return false;
            if (!ChooseAttack(next))
            {
                IdleTicks = IdleDuration;
                return false;
            }

            Phase = (next() & 1) == 0 ? Missiles : Sparks;
            RemainingMissiles = missileCount > 0 ? missileCount - 1 : 0;
            Pattern = next() & 7;
            step = 0;
            (Remaining, Image) = Windup[step];
            return false;
        }

        if (--Remaining != 0)
            return false;

        if (!Firing && ++step < Windup.Length)
        {
            (Remaining, Image) = Windup[step];
            return false;
        }

        step = Firing ? (step + 1) % Fire.Length : 0;
        Firing = true;
        (Remaining, Image) = Fire[step];
        if (step == Fire.Length - 1 && (Phase == Sparks || --RemainingMissiles < 0))
        {
            Phase = Idle;
            IdleTicks = IdleDuration;
            Firing = false;
            Recovering = true;
            step = 0;
            (Remaining, Image) = Recovery[step];
        }
        return Firing && Image == 12;
    }
}
