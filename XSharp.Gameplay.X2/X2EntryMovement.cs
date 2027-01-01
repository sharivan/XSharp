using XSharp.Engine.Players;

namespace XSharp.Gameplay.X2;

/// <summary>Continue the charge and its running particle through the
/// standing initializer and normal motion. The small pool keeps stale
/// fractions when a dust or spark slot is reclaimed.</summary>
internal sealed class X2EntryMovement
{
    private readonly X2NormalStageTasks.DashEffect?[] effects = new X2NormalStageTasks.DashEffect?[40];
    private readonly byte[] fractionsX = new byte[40], fractions = new byte[40];
    private X2BusterChargeControl? charge;
    private readonly Queue<byte> commands = new();
    private bool released;
    private byte lives;
    internal byte[] Items { get; }
    internal X2Cx4SpriteRecord? Pickup { get; private set; }

    internal X2AirborneBusterTask Arm { get; }
    internal X2ArmFlightWork? Flight { get; private set; }

    internal ulong Occupied;
    internal X2EntryActors Actors { get; }
    internal bool Active => charge != null;
    internal ReadOnlySpan<byte> SmallFractions => fractions;

    internal X2EntryMovement(ReadOnlySpan<byte> ram)
    {
        for (int i = 0; i < 40; ++i)
        {
            fractionsX[i] = ram[0x1818 + 32 * i + 4];
            fractions[i] = ram[0x1818 + 32 * i + 7];
        }
        lives = ram[0x1FB3];
        Items = ram.Slice(0x1518, 0x300).ToArray();
        for (int i = 0; i < Items.Length; i += 48)
            if (Items[i] != 0)
                throw new NotSupportedException("The X2 entrance needs an empty item pool.");
        Actors = new(ram);
        Arm = new(ram);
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
        if ((clock.Pressed & 0x30) != 0)
            throw new NotSupportedException("The X2 entrance charge changed weapon.");
        if (released) return VisitArm(clock, tile, health);
        if (!charge.Charging || (clock.Pressed & 0x4000) != 0)
            throw new NotSupportedException("The X2 entrance needs a running charge.");
        released = (clock.Held & 0x4000) == 0;
        if (released && (teleport.Weapon != 0 || !arms))
            throw new NotSupportedException("Expected the upgraded X2 Buster release.");
        var prior = clock.Player;
        var next = clock.DispatchChargingPlayer(Occupied, tile, charge, arms);
        Occupied = next.SmallSlots;
        X2NormalStageTasks.AllocateEffects(prior, next, effects, fractions);
        if (released && next.Player is not { Mode: 0x4E, Arm: { Stock8E: 2, Stock8F: 2 } })
            throw new NotSupportedException("Expected both airborne X2 arm stocks.");
        byte floor = clock.Player.Mode is 6 or 8 or 0x4E or 0x54 or 0x5E or 0x56 ? (byte)8 : (byte)0;
        Span<int> enemies = stackalloc int[15];
        int count = Actors.Visit(clock, tile, ref Occupied, enemies, floor);
        clock.ResolveChargingPlayer(floor, 0, tile, particle, charge.Snapshot, health, arms, enemies[..count]);

        // Only requests pending at the following NMI affect its work.
        if (released) return new(true, true, 3);
        if (next.RefreshArmor && next.Player.Mode is 0x14 or 0x54 or 6)
            return new(true, true, 10);
        // $97DB from a stride reaches $9827 on this same visit.
        if (prior.Mode == 4 && next.Player is { Mode: 6, Substate: 2 } || prior is { Mode: 6, Substate: 0 })
            return new(true, true, 8);
        return prior is { Mode: 8, Contacts2B: 4 } ? new(true, true, 9) : default;
    }

    private X2NmiAudioState VisitArm(X2NormalGameplayClock clock, Func<ushort, ushort, byte> tile, byte health)
    {
        var prior = clock.Player;
        Flight = clock.DispatchAirborneBuster(Arm, Occupied, tile, out var dispatch);
        Occupied = dispatch.SmallSlots;
        X2NormalStageTasks.AllocateEffects(prior, dispatch, effects, fractions);
        // The arm cue and dash can both post on a single player visit.
        if (Flight.Launch is { } launch) commands.Enqueue(launch.Sound);
        if (Flight.Display.NotifyStoredShot) commands.Enqueue(7);
        if (dispatch.RefreshArmor && dispatch.Player.Mode == 0x54) commands.Enqueue(10);

        Span<int> pickups = stackalloc int[1];
        int collected = VisitPickup(clock, tile, health, pickups);
        Span<int> enemies = stackalloc int[15];
        int count = Actors.Visit(clock, tile, ref Occupied, enemies, 8, Arm,
            Arm.WeaponMask == 0 ? [] : Flight.Weapons, Flight.Launch?.Posted1F1E ?? 0);
        if (Actors.Disk is { Landed: true }) commands.Enqueue(9);
        if (Actors.StartedBurst) commands.Enqueue(0x23);
        clock.ResolvePlayer(8, 0, tile, Flight.WeaponHandlers, Flight.EffectHandlers,
            pool1518: pickups[..collected], pool0D18: enemies[..count]);
        return commands.TryDequeue(out byte command) ? new(true, true, command) : default;
    }

    private int VisitPickup(X2NormalGameplayClock clock, Func<ushort, ushort, byte> tile, byte health,
        Span<int> handlers)
    {
        Pickup = null;
        int count = 0;
        for (int i = 0; i < Items.Length; i += 48)
        {
            if (Items[i] == 0) continue;
            if (count != 0) throw new NotSupportedException("Multiple X2 item visits.");
            var item = X2PlacedLifeWork.VisitEntry(Items.AsSpan(i, 48), clock.CameraX, clock.CameraY,
                clock.Player, health, tile, lives);
            handlers[count++] = item.HandlerMasterCycles;
            if (item.Sprite is { } sprite) Pickup = sprite with { OwnerAddress = (ushort)(0x1518 + i) };
            if (item.UpdatedLives.HasValue) lives = item.UpdatedLives.Value;
            if (item.SoundRequest.HasValue) commands.Enqueue(item.SoundRequest.Value);
        }
        return count;
    }

    internal int VisitBurst(X2NormalGameplayClock clock, Span<int> handlers, Span<X2Cx4SpriteRecord> sprites,
        out int count)
    {
        count = 0;
        if (Actors.Burst is not { Finished: false } burst) return 0;
        return burst.Visit(clock, ref Occupied, fractionsX, fractions, handlers, sprites, out count);
    }

    internal int VisitEffects(X2NormalGameplayClock clock, Span<int> handlers,
        Span<X2Cx4SpriteRecord> sprites, ref int count, out int sparks) =>
        X2NormalStageTasks.VisitEffects(clock, effects, fractions, ref Occupied, handlers, sprites, ref count, out sparks);
}
