using XSharp.Engine;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

public readonly record struct X2MainControllerWork(ushort Held, ushort Pressed, ushort Seed, int IntrinsicMasterCycles);
public readonly record struct X2MainAdmission(X2MainControllerWork Controller, long? NmiEntry, bool InterruptedLoad);

/// <summary>
/// Optional normal X2 USA slot-zero resume. Requires delay 1, saved byte
/// indexes, mode $02/$04/$04, positive or zero $1F32 and clear $1F24/$1F37.
/// Supply the raw pad for the admitted update and the previous mapped word.
/// No controller, engine RNG or elapsed-field counter is advanced here.
/// </summary>
public static class X2NormalPlayerAdmission
{
    /// <summary>Pack the physical controller bits before the per-game mapper.</summary>
    internal static ushort Pad(Keys keys)
    {
        return (ushort)(Flag(Keys.JUMP, 0x8000) | Flag(Keys.SHOT, 0x4000) |
            Flag(Keys.SELECT, 0x2000) | Flag(Keys.START, 0x1000) |
            Flag(Keys.UP, 0x800) | Flag(Keys.DOWN, 0x400) | Flag(Keys.LEFT, 0x200) | Flag(Keys.RIGHT, 0x100) |
            Flag(Keys.DASH, 0x80) | Flag(Keys.WEAPON, 0x40) | Flag(Keys.LWS, 0x20) | Flag(Keys.RWS, 0x10));

        int Flag(Keys button, int bits) => (keys & button) != 0 ? bits : 0;
    }

    /// <summary>
    /// Intrinsic CPU work from $8100 with a posted display through arrival
    /// at $CE75. The six masks at $7E:FFC0..FFC5 are in game binding order.
    /// The returned seed includes the $98FB call to $08:CB42.
    /// </summary>
    public static X2MainControllerWork Decode(ushort pad, ushort previous, ushort seed, ReadOnlySpan<byte> bindings)
    {
        if (bindings.Length != 6)
            throw new ArgumentException("Expected the six X2 control masks.", nameof(bindings));
        // $E52E assembles B,Y,A,X,L,R,Select,Start in descending bits and
        // copies the four direction bits unchanged. $E56B tests full masks.
        int buttons = ((pad >> 8) & 0xC0) | ((pad >> 2) & 0x3C) | ((pad >> 12) & 3);
        int held = pad & 0x0F00;
        ReadOnlySpan<ushort> actions = [0x4000, 0x8000, 0x80, 0x20, 0x10, 0x1000];
        int mapping = 2004;
        for (int i = 0; i < bindings.Length; i++)
        {
            int mask = bindings[i];
            if (mask == 0)
                mapping -= 34; // Untaken BNE, CLC and BRA instead of AND/CMP.
            else if ((buttons & mask) == mask)
                held |= actions[i];
        }

        // $8100..810A, resume through $8156, $9641/$96AE/$9785,
        // $98D6..98FF and $CE73/$CE74, then the two called routines.
        int clocks = 110 + 430 + 248 + 356 + mapping + 376;
        return new((ushort) held, (ushort) (held & ~previous), NextSeed(seed), clocks);
    }

    internal static ushort NextSeed(ushort seed)
    {
        byte high = unchecked((byte) ((seed * 3) >> 8));
        return (ushort) ((high << 8) | ((seed + high) & 255));
    }

    /// <summary>
    /// Run from $80F8 up to $CE75 on the supplied clock. A post retained
    /// by the decoder admits immediately. Otherwise charge the wait loop,
    /// service the normal NMI once and keep the new post for the requester.
    /// A non-null NmiEntry means that the supplied pending queues were serviced.
    /// </summary>
    public static X2MainAdmission Run(SnesNtscCpuClock clock, X2ObjectGraphicsLoader loader,
        ushort pad, ushort previous, ushort seed, ReadOnlySpan<byte> bindings,
        ReadOnlySpan<byte> tileSizes = default, X2NmiAudioState audio = default)
    {
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(loader);
        if (loader.DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses)
            throw new InvalidOperationException("Expected an X2 scheduler pass boundary.");

        var controller = Decode(pad, previous, seed, bindings);
        var timing = new X2GraphicsInterruptTiming(clock);
        // $80F8 REP, LDX, TXS, SEP. Model each sample if already close
        // to the edge. A pending NMI can replace the implied idle of TXS.
        for (int i = 0; i < 4; i++)
        {
            bool interrupt = i switch
            {
                1 => timing.Instruction(24),
                2 => timing.Instruction(14, 6, implied: true),
                _ => timing.Instruction(22, 6)
            };
            if (interrupt)
                Service(timing, clock, loader, tileSizes, audio);
        }

        bool interruptedLoad = false;
        while (!loader.DisplaySignalPending)
        {
            interruptedLoad = timing.Instruction(32); // $8100 LDA $09CE.
            if (!interruptedLoad && !timing.Instruction(22, 6)) // $8103 BEQ.
                continue;
            Service(timing, clock, loader, tileSizes, audio);
            // RTI restores Z from the already completed zero load. The
            // taken branch still executes before LDA can read the new post.
            if (interruptedLoad)
                clock.AdvanceCpuWork(22);
        }
        if (clock.AdvanceCpuWork(controller.IntrinsicMasterCycles).VBlankEdges != 0)
            throw new NotSupportedException("The ordinary X2 resume crossed another display interrupt.");
        return new(controller, timing.Count == 0 ? null : timing.LastEntry, interruptedLoad);
    }

    private static void Service(X2GraphicsInterruptTiming timing, SnesNtscCpuClock clock,
        X2ObjectGraphicsLoader loader, ReadOnlySpan<byte> tileSizes, X2NmiAudioState audio)
    {
        if (loader.DisplaySignalPending)
            throw new NotSupportedException("Expected an unposted display at the normal NMI.");
        timing.Enter();
        timing.Return(loader.ServiceNormalNmi(clock, tileSizes, audio));
    }
}
