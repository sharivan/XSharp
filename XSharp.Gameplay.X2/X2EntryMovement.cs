using XSharp.Engine.Players;

namespace XSharp.Gameplay.X2;

/// <summary>Continue the charge and its running particle through the
/// standing initializer and normal motion. The small pool keeps stale
/// fractions when a dust or spark slot is reclaimed.</summary>
internal sealed class X2EntryMovement
{
    private readonly X2NormalStageTasks.DashEffect?[] effects = new X2NormalStageTasks.DashEffect?[40];
    private readonly byte[] fractions = new byte[40];
    private X2BusterChargeControl? charge;

    internal ulong Occupied;
    internal ushort EnemyHeaders { get; }
    internal bool Active => charge != null;

    internal X2EntryMovement(ReadOnlySpan<byte> ram)
    {
        for (int i = 0; i < 40; ++i) fractions[i] = ram[0x1818 + 32 * i + 7];
        // The incoming enemy pool has no active handlers. $DA7D still
        // skips any free header with a stale high byte.
        for (int i = 0; i < 15; ++i)
            if (ram[0x0D18 + 64 * i + 1] != 0) EnemyHeaders |= (ushort)(1 << i);
    }

    internal X2NmiAudioState Dispatch(X2NormalGameplayClock clock, X2TeleportPlayer teleport,
        X2ChargeParticleTask particle, Func<ushort, ushort, byte> tile, byte health, bool arms)
    {
        if (charge == null)
        {
            if (teleport.Contacts != 4 || teleport.Action != 0 || teleport.Step != 0)
                throw new NotSupportedException("Expected a grounded X2 entrance.");
            charge = new();
            charge.Restore(teleport.Charge);
        }
        if (!charge.Charging || (clock.Held & 0x4000) == 0 || (clock.Pressed & 0x4030) != 0)
            throw new NotSupportedException("The X2 entrance charge changed weapon or fired.");
        var prior = clock.Player;
        var next = clock.DispatchChargingPlayer(Occupied, tile, charge, arms);
        Occupied = next.SmallSlots;
        X2NormalStageTasks.AllocateEffects(prior, next, effects, fractions);
        byte floor = clock.Player.Mode is 6 or 8 or 0x54 or 0x5E or 0x56 ? (byte)8 : (byte)0;
        clock.ResolveChargingPlayer(floor, 0, tile, particle, charge.Snapshot, health, arms);

        // Only requests pending at the following NMI affect its work.
        if (next.RefreshArmor && next.Player.Mode is 0x14 or 0x54 or 6)
            return new(true, true, 10);
        // $97DB from a stride reaches $9827 on this same visit.
        if (prior.Mode == 4 && next.Player is { Mode: 6, Substate: 2 } || prior is { Mode: 6, Substate: 0 })
            return new(true, true, 8);
        return prior is { Mode: 8, Contacts2B: 4 } ? new(true, true, 9) : default;
    }

    internal int VisitEffects(X2NormalGameplayClock clock, Span<int> handlers,
        Span<X2Cx4SpriteRecord> sprites, ref int count, out int sparks) =>
        X2NormalStageTasks.VisitEffects(clock, effects, fractions, ref Occupied, handlers, sprites, ref count, out sparks);
}
