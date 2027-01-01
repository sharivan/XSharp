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
    private byte floorState;
    internal byte Lives { get; private set; }
    internal byte[] Items { get; }
    internal X2Cx4SpriteRecord? Pickup { get; private set; }

    internal X2AirborneBusterTask Arm { get; }
    internal X2ChargeParticleTask Particle { get; private set; }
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
        Lives = ram[0x1FB3];
        Items = ram.Slice(0x1518, 0x300).ToArray();
        for (int i = 0; i < Items.Length; i += 48)
            if (Items[i] != 0)
                throw new NotSupportedException("The X2 entrance needs an empty item pool.");
        Actors = new(ram);
        Arm = new(ram);
        Particle = Arm.CreateChargeParticle();
    }

    internal X2NmiAudioState Dispatch(X2NormalGameplayClock clock, X2TeleportPlayer teleport,
        Func<ushort, ushort, byte> tile, byte health, bool arms)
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
        if (released) commands.Enqueue(3);
        else if (next.RefreshArmor && next.Player.Mode is 0x14 or 0x54 or 6) commands.Enqueue(10);
        // $97DB from a stride reaches $9827 on this same visit.
        else if (prior.Mode == 4 && next.Player is { Mode: 6, Substate: 2 } || prior is { Mode: 6, Substate: 0 })
            commands.Enqueue(8);
        else if (prior is { Mode: 8, Contacts2B: 4 }) commands.Enqueue(9);

        floorState = clock.Player.Mode is 6 or 8 or 0x4E or 0x54 or 0x5E or 0x56 ? (byte)8 : (byte)0;
        Span<int> enemies = stackalloc int[15];
        int count = Actors.Visit(clock, tile, ref Occupied, enemies, commands, floorState);
        clock.ResolveChargingPlayer(floorState, 0, tile, Particle, charge.Snapshot, health, arms, enemies[..count]);
        return PendingCommand();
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
        // $08:9BB5 and $08:9AA3 post once on the initial wall action.
        if (prior is { Mode: 0x12, Substate: 0 }) commands.Enqueue(0x12);
        if (prior is { Mode: 6 or 0x10, Substate: 0 }) commands.Enqueue(8);
        if (prior.Mode == 8 && dispatch.Player.Mode is 4 or 10) commands.Enqueue(9);
        if (prior.Mode != 0x14 && dispatch.Player.Mode == 0x14 ||
            prior.Mode == 0 && dispatch.Player.Mode == 0x20) commands.Enqueue(10);

        Span<int> pickups = stackalloc int[1];
        int collected = VisitPickup(clock, tile, health, pickups);
        if (dispatch.ChargeParticleRequested)
        {
            // $08:BC54 reuses the actual $0B48 pool after the last trail.
            Particle = Arm.BeginChargeParticle(dispatch);
            commands.Enqueue(2);
        }
        Span<int> enemies = stackalloc int[15];
        int count = Actors.Visit(clock, tile, ref Occupied, enemies, commands, floorState, Arm,
            Arm.WeaponMask == 0 ? [] : Flight.Weapons, Flight.Launch?.Posted1F1E ?? 0);
        // $BA5B and $BA31 reset +2F for sliding and landing. Kicking
        // directly from a fall preserves the previous reach instead.
        if (dispatch.Player.Mode == 0x12 || prior.Mode == 8 && dispatch.Player.Mode is 4 or 10)
            floorState = 0;
        else if (dispatch.Player.Mode == 8 && prior.Mode != 8)
            floorState = 8;
        if (Particle.Active)
        {
            if (!Flight.EffectHandlers.IsEmpty)
                throw new NotSupportedException("The X2 arm trails still own the charge pool.");
            clock.ResolveChargingPlayer(floorState, 0, tile, Particle, Flight.Player.ArmCharge, health,
                true, enemies[..count], Flight.WeaponHandlers, pickups[..collected]);
        }
        else
            clock.ResolvePlayer(floorState, 0, tile, Flight.WeaponHandlers, Flight.EffectHandlers,
                pool1518: pickups[..collected], pool0D18: enemies[..count]);
        return PendingCommand();
    }

    // Only requests pending at the following NMI affect its work.
    private X2NmiAudioState PendingCommand() =>
        commands.TryDequeue(out byte command) ? new(true, true, command) : default;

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
                clock.Player, health, tile, Lives);
            handlers[count++] = item.HandlerMasterCycles;
            if (item.Sprite is { } sprite) Pickup = sprite with { OwnerAddress = (ushort)(0x1518 + i) };
            if (item.UpdatedLives.HasValue) Lives = item.UpdatedLives.Value;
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
