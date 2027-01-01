using XSharp.Engine.Parity;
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
    internal X2HeartInventory Inventory { get; private set; }
    internal byte Acquisition { get; private set; }
    internal byte[] Items { get; }
    internal X2Cx4SpriteRecord? Pickup { get; private set; }

    private readonly SnesObjectSlot firstWeapon;
    internal X2CrystalHunterTask? Crystal { get; private set; }
    internal X2ImpactSparkTask? Impact { get; private set; }
    internal X2AirborneBurnerTask? Burner { get; private set; }
    internal X2AirborneBusterTask Arm { get; }
    internal X2ChargeParticleTask Particle { get; private set; }
    internal X2ArmFlightWork? Flight { get; private set; }

    internal ulong Occupied;
    internal X2EntryActors Actors { get; }
    internal bool Active => charge != null;
    internal Span<byte> SmallFractions => fractions;

    internal X2EntryMovement(ReadOnlySpan<byte> ram)
    {
        for (int i = 0; i < 40; ++i)
        {
            fractionsX[i] = ram[0x1818 + 32 * i + 4];
            fractions[i] = ram[0x1818 + 32 * i + 7];
        }
        Lives = ram[0x1FB3];
        Inventory = new(ram[0x1FD1], ram[0x1FD1], ram[0x1FD3], ram[0x1F1D] != 0);
        Acquisition = ram[0x1F4F];
        Items = ram.Slice(0x1518, 0x300).ToArray();
        for (int i = 0; i < Items.Length; i += 48)
            if (Items[i] != 0)
                throw new NotSupportedException("The X2 entrance needs an empty item pool.");
        Actors = new(ram);
        firstWeapon = new(0x10D8, ram[0x10DC], ram[0x10DF]);
        Arm = new(ram);
        Particle = Arm.CreateChargeParticle();
    }

    internal X2NmiAudioState Dispatch(X2NormalGameplayClock clock, X2TeleportPlayer teleport,
        Func<ushort, ushort, byte> tile, byte equipment)
    {
        bool arms = (equipment & 2) != 0;
        if (charge == null)
        {
            if (teleport.Contacts != 4 || teleport.Action != 0 || teleport.Step != 0)
                throw new NotSupportedException("Expected a grounded X2 entrance.");
            charge = new();
            charge.Restore(teleport.Charge);
        }
        if (Burner != null)
            return VisitSelection(clock, tile, equipment);
        if ((clock.Pressed & 0x30) != 0)
            throw new NotSupportedException("The X2 entrance charge changed weapon.");
        if (released) return VisitArm(clock, tile);
        if (!charge.Charging || (clock.Pressed & 0x4000) != 0)
            throw new NotSupportedException("The X2 entrance needs a running charge.");
        if (teleport.Weapon == 0x10 && (clock.Held & 0x4000) == 0)
        {
            if (Arm.WeaponMask != 0)
                throw new NotSupportedException("The X2 Speed Burner entrance needs a vacant weapon pool.");
            return VisitSelection(clock, tile, equipment);
        }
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
        clock.ResolveChargingPlayer(floorState, 0, tile, Particle, charge.Snapshot, Inventory.Health, arms, enemies[..count]);
        return PendingCommand();
    }

    private X2NmiAudioState VisitSelection(X2NormalGameplayClock clock, Func<ushort, ushort, byte> tile, byte equipment)
    {
        bool arms = (equipment & 2) != 0;
        var prior = clock.Player;
        bool release = Burner == null || !Burner.Active && prior.Arm.Weapon33 == 0x10 &&
            prior.Shot.ChargeMode58 >= 8 && (clock.Held & 0x4000) == 0;
        if (release)
        {
            // The first charge comes from teleport. Later releases take
            // the selector's current charge and the previous slot fractions.
            if (Burner != null) charge!.Restore(prior.ArmCharge);
            Burner = new(Crystal?.ReleasedSlot ?? Burner?.ReleasedSlot ?? firstWeapon);
            Crystal = null;
        }
        var flame = release || Burner!.Active ? Burner : null;
        if (flame != null && (clock.Pressed & 0x30) != 0)
            throw new NotSupportedException("Weapon switch during the X2 Speed Burner dash.");
        X2CrystalHunterTask? crystal = null;
        if (prior.Arm.Weapon33 == 2 && (clock.Pressed & 0x30) == 0 &&
            (Crystal != null || (clock.Pressed & 0x4000) != 0))
            crystal = Crystal ??= new(Burner!.ReleasedSlot, tile);
        var next = flame != null
            ? clock.DispatchEntryBurner(flame, Occupied, tile, charge!, arms)
            : crystal != null
                ? clock.DispatchEntryCrystal(crystal, Occupied, tile, equipment, Particle)
                : clock.DispatchEntrySelection(Occupied, tile, arms, Crystal?.WeaponMask ?? Arm.WeaponMask, Particle);
        Occupied = next.SmallSlots;
        X2NormalStageTasks.AllocateEffects(prior, next, effects, fractions);
        if (next.SelectionSound is byte sound) commands.Enqueue(sound);
        if (next.RefreshArmor && next.Player.Mode is 0x54 or 0x14) commands.Enqueue(10);
        if (next.ChargeParticleRequested) commands.Enqueue(2);
        if (prior.Mode is 8 or 6 && next.Player.Mode is 4 or 10)
        {
            floorState = 0;
            commands.Enqueue(9);
        }
        if (prior is { Mode: 6 or 0x10, Substate: 0 }) commands.Enqueue(8);
        if (prior is { Mode: 0x12, Substate: 0 }) commands.Enqueue(0x12);
        if (next.Player.Mode == 0x12) floorState = 0;
        if (next.Player.Mode == 6 && prior.Mode is not (6 or 0x10) || next.Player.Mode == 8 && prior.Mode != 8)
            floorState = 8;
        if (crystal?.Cue is byte cue) commands.Enqueue(cue);
        if (flame?.Audio is { Pending: true } posted) commands.Enqueue(posted.Command);
        Span<int> pickups = stackalloc int[1];
        int collected = VisitPickup(clock, tile, pickups, out var grant);
        if (grant.HasValue && (Actors.Occupied != 0 || Particle.Submitted))
            throw new NotSupportedException("Unexpected enemy or particle at X2 carried heart contact.");
        if (crystal?.CreatedImpact is { } impact)
        {
            if (Impact != null) throw new NotSupportedException("Overlapping X2 Crystal Hunter impacts.");
            Impact = impact;
        }
        Span<int> enemies = stackalloc int[15];
        int count = Actors.Visit(clock, tile, ref Occupied, enemies, commands, floorState,
            weapons: (flame?.Carrier ?? crystal?.Weapon) is { } shot ? [shot] : [], crystal: crystal);
        int weapon = flame?.HandlerMasterCycles ?? crystal?.HandlerMasterCycles ?? 0;
        scoped ReadOnlySpan<int> active = weapon == 0 ? [] : [weapon];
        if (grant is { } heart)
            ResolveGrant(clock, heart, active, [], tile);
        else
            clock.ResolveChargingPlayer(floorState, 0, tile, Particle,
                flame != null ? charge!.Snapshot : clock.Player.ArmCharge, Inventory.Health,
                arms, enemies[..count], active, pickups[..collected]);
        return PendingCommand();
    }

    private X2NmiAudioState VisitArm(X2NormalGameplayClock clock, Func<ushort, ushort, byte> tile)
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
        int collected = VisitPickup(clock, tile, pickups, out var grant);
        if (dispatch.ChargeParticleRequested)
        {
            // $08:BC54 reuses the actual $0B48 pool after the last trail.
            Particle = Arm.BeginChargeParticle(dispatch);
            commands.Enqueue(2);
        }
        Span<int> enemies = stackalloc int[15];
        if (grant.HasValue && Actors.Occupied != 0)
            throw new NotSupportedException("The X2 heart pause requires an empty enemy pool.");
        int count = Actors.Visit(clock, tile, ref Occupied, enemies, commands, floorState, Arm,
            Arm.WeaponMask == 0 ? [] : Flight.Weapons, Flight.Launch?.Posted1F1E ?? 0);
        // $BA5B and $BA31 reset +2F for sliding and landing. Kicking
        // directly from a fall preserves the previous reach instead.
        if (dispatch.Player.Mode == 0x12 || prior.Mode == 8 && dispatch.Player.Mode is 4 or 10)
            floorState = 0;
        else if (dispatch.Player.Mode == 8 && prior.Mode != 8)
            floorState = 8;
        int particleCycles = 0;
        if (Particle.Active)
        {
            if (!Flight.EffectHandlers.IsEmpty)
                throw new NotSupportedException("The X2 arm trails still own the charge pool.");
            clock.VisitChargeParticle(Particle, Flight.Player.ArmCharge, Inventory.Health, true);
            particleCycles = Particle.HandlerMasterCycles;
        }
        scoped ReadOnlySpan<int> armEffects = particleCycles == 0 ? Flight.EffectHandlers : [particleCycles];
        if (grant is { } heart)
            ResolveGrant(clock, heart, Flight.WeaponHandlers, armEffects, tile);
        else
            clock.ResolvePlayer(floorState, 0, tile, Flight.WeaponHandlers, armEffects,
                pool1518: pickups[..collected], pool0D18: enemies[..count]);
        return PendingCommand();
    }

    private void ResolveGrant(X2NormalGameplayClock clock, X2PlacedHeartWork heart,
        ReadOnlySpan<int> weapons, ReadOnlySpan<int> effects, Func<ushort, ushort, byte> tile)
    {
        clock.ResolveHeartGrant(heart, Inventory, weapons, effects, floorState, tile);
        if (heart.Award is { } award)
            Inventory = award with { Health = (byte)(award.Health & 127) };
    }

    // Only requests pending at the following NMI affect its work.
    private X2NmiAudioState PendingCommand() =>
        commands.TryDequeue(out byte command) ? new(true, true, command) : default;

    private int VisitPickup(X2NormalGameplayClock clock, Func<ushort, ushort, byte> tile,
        Span<int> handlers, out X2PlacedHeartWork? grant)
    {
        Pickup = null;
        grant = null;
        int count = 0;
        for (int i = 0; i < Items.Length; i += 48)
        {
            if (Items[i] == 0) continue;
            if (count != 0) throw new NotSupportedException("Multiple X2 item visits.");
            var slot = Items.AsSpan(i, 48);
            X2Cx4SpriteRecord? draw;
            byte? sound;
            if (slot[10] == 0x0B)
            {
                var item = X2PlacedHeartWork.VisitEntry(slot, clock.CameraX, clock.CameraY, clock.Player,
                    Inventory, tile, X2PlacedHeartWork.EntryGraphics(clock.Loader));
                handlers[count++] = item.HandlerMasterCycles;
                Inventory = Inventory with { Owned = item.Owned };
                Acquisition = item.Acquisition ?? Acquisition;
                if (item.PausesActors || item.HeldOnEntry) grant = item;
                draw = item.Sprite;
                sound = item.SoundRequest;
            }
            else
            {
                var item = X2PlacedLifeWork.VisitEntry(slot, clock.CameraX, clock.CameraY,
                    clock.Player, Inventory.Health, tile, Lives);
                handlers[count++] = item.HandlerMasterCycles;
                if (item.UpdatedLives.HasValue) Lives = item.UpdatedLives.Value;
                draw = item.Sprite;
                sound = item.SoundRequest;
            }
            if (draw is { } sprite) Pickup = sprite with { OwnerAddress = (ushort)(0x1518 + i) };
            if (sound.HasValue) commands.Enqueue(sound.Value);
        }
        return count;
    }

    internal int VisitImpact(X2NormalGameplayClock clock, out X2Cx4SpriteRecord? sprite)
    {
        var impact = Impact!;
        int work = impact.Visit(clock.CameraX, clock.CameraY);
        sprite = impact.Sprite;
        if (impact.Released)
        {
            Occupied &= ~(1UL << impact.Slot);
            Impact = null;
        }
        return work;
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
