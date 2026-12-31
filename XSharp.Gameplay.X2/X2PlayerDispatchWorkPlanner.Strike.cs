using System.Buffers.Binary;
using XSharp.Engine.Players;

namespace XSharp.Gameplay.X2;

// $08:B6E7, including the caller's JSR. The second weapon slot is
// claimed and charged even when $01:982B will refund it in this scan.
internal readonly record struct X2StrikeEmission(int MasterCycles, ushort Energy, byte Posted = 0, int? Slot = null)
{
    internal static X2StrikeEmission TryEmit(ReadOnlySpan<byte> bank06, ushort energy, byte equipment,
        ushort slots, byte active, byte trigger, bool boosted, bool attached, byte pending = 0, byte gate = 0,
        bool charged = false, byte liveCharge = 0)
    {
        if (bank06.Length != 32768 || slots >= 512)
            throw new ArgumentException("Expected bank $06 and the nine-slot weapon mask.");
        if (active >= 2) return new(254, energy, pending);
        if (pending != 0) return new(302, energy, pending);
        if ((trigger & 4) != 0) return new(410, energy);
        int index = System.Numerics.BitOperations.TrailingZeroCount(~(uint)slots);
        if (index == 9) return new(2308, energy);
        // $B84B tests both counts after the free-header search. The
        // charged selector has a nonzero preliminary ID at $AF24.
        int search = 174 * index;
        if (charged && (active != 0 || liveCharge != 0))
            return new(search + (active != 0 ? 1160 : 1200), energy);
        search += charged ? 188 : boosted ? 94 : 0;
        int cost = BinaryPrimitives.ReadUInt16LittleEndian(bank06[0x2F34..]);
        if (cost == 0 || bank06[0x2F67] != 12)
            throw new InvalidDataException("Unexpected X2 Strike Chain cost or actor.");
        if ((equipment & 5) == 5)
        {
            cost >>= 1;
            search += 56;
        }
        if ((energy & 0x3F00) == 0) return new(search + 1738, energy);
        if (charged)
        {
            // $B8D6 reads the extra debit even for the chain, whose
            // surcharge is zero. The second reduction checks bit zero.
            if (bank06[0x2F72] != 0x15 || BinaryPrimitives.ReadUInt16LittleEndian(bank06[0x2F4A..]) != 0)
                throw new InvalidDataException("Unexpected charged X2 Strike Chain cost or actor.");
            search += (equipment & 1) != 0 ? 1032 : 976;
        }
        int amount = (energy & 0x3FFF) - cost;
        if (amount < 0) throw new NotSupportedException("Insufficient X2 chain energy.");
        ushort changed = (ushort)(amount | 0xC000);
        if (charged)
            return gate != 0 ? new(search + 3010, changed, 22)
                : new(search + 5422 + (attached ? 56 : 0), changed, 22, index);
        return gate != 0 ? new(search + 3010, changed, 13)
            : new(search + 5360 + (attached ? 56 : 0), changed, 13, index);
    }
}

public static partial class X2PlayerDispatchWorkPlanner
{
    // $08:C43E supplies a second fire edge while the tip is live.
    // $BBD1 uses the physical pad for charge.
    internal static X2PlayerDispatchWork MeasureStrike(X2PlayerDispatchState player,
        X2PlayerDispatchInput input, Func<ushort, ushort, byte> readTile, byte equipment,
        ReadOnlySpan<byte> bank06, ushort energy, bool attached, out X2StrikeEmission emission)
    {
        var shot = player.Shot;
        bool press = (input.Pressed & FireButton) != 0;
        bool release = !attached && !press && shot.ChargeMode58 is 8 or 10;
        bool charged = release || attached && player.Arm.Charged7D == 1;
        bool released = attached && !charged && (input.Held & FireButton) == 0;
        if (charged)
        {
            bool dash = player is { Mode: 0x14, Substate: 1, Descriptor20: 0xB045, Contacts2B: 4 } &&
                (input.Held & Dash) != 0;
            bool jump = player is { Mode: 6 or 8, Substate: 0 or 2, Descriptor20: 0xA153, Contacts2B: 0 }
                or { Mode: 6, Substate: 2, Descriptor20: 0xA153, Contacts2B: 8 };
            if ((!dash && !jump) || (player.Flags11 & 64) == 0 || (equipment & 2) == 0 ||
                player.Arm is not { Weapon33: 12, Active7E: 64, TriggerA5: 10 or 11 } ||
                (input.Held & ~(Right | Dash | JumpButton)) != 0 || (input.Held & Right) == 0 ||
                (input.Pressed & ~JumpButton) != 0 || input.WeaponSlots != (attached ? 1 : 0) ||
                (release ? !dash || player.Arm.Stock8E != player.Arm.Stock8F ||
                    player.Arm is not { Charged7D: 0, Stock8E: 1 or 2, PaletteTimer5B: 1,
                    PaletteCountdown5A: 1 or 2 } || shot is not { Timer50: 255, Active35: 0 }
                    : shot is not { Timer50: 15 or 16, ChargeMode58: 0, Active35: 1 } ||
                        player.Arm is not { Stock8E: 0, Stock8F: 0, PaletteTimer5B: 0, PaletteCountdown5A: 0 }))
                throw new NotSupportedException("Expected a rightward charged chain dash or jump.");
        }
        else if (player is not { Mode: 6 or 8, Substate: 2, Descriptor20: 0xA153, Contacts2B: 0 } ||
            player.Arm is not { Weapon33: 12, Charged7D: 0, Active7E: 0 or 64, Stock8E: 0, Stock8F: 0,
                PaletteTimer5B: 0, PaletteCountdown5A: 0 } || (player.Flags11 & 64) == 0 ||
            (input.Held & ~(Right | FireButton | JumpButton | Dash | 0x30)) != 0 ||
            (input.Held & Right) == 0 || !attached && (input.Held & FireButton) == 0 || (input.Pressed & ~FireButton) != 0 ||
            (equipment & 2) == 0 || press == attached || input.WeaponSlots != (attached ? 1 : 0) ||
            (attached ? shot is not { Active35: 1, ChargeMode58: 2 or 0, Charge57: < 20, Timer50: 15 } || !released && shot.ChargeMode58 == 0
                      : shot is not { Active35: 0, ChargeMode58: 0, Timer50: 255 }))
            throw new NotSupportedException("Expected a rightward airborne chain request before the first charge tier.");

        var charge = new X2BusterChargeControl();
        charge.Restore(player.ArmCharge);
        // Substitute $BECC and $BBD1 for the idle work already in Move.
        // The two C43E paths differ by the synthetic write and $BDF0.
        int work = (attached ? 286 : 740) - 740 + 46 + (attached ? 102 : 0);
        if (release)
        {
            charge.StepSpecial(false, false, frozen: false, canFire: true, arms: true);
            // $9CB0 sees +59 and skips the synthetic edge test.
            work += 7804 - 900 - 56;
            if (player.Arm.PaletteCountdown5A == 1)
                work += 5502 - (player.Arm.PaletteSelector82 & 2);
        }
        else if (charged)
        {
            // $BBD1 still tests +7D but never enters the held
            // charge handler already counted along the ordinary edge.
            work += 660 - 900;
        }
        else if (released)
        {
            // The synthetic fire edge keeps the pose throughout a pull,
            // while releasing the physical button ends a short charge.
            charge.StepSpecial(false, false, frozen: false, canFire: true, arms: true);
            work += (shot.ChargeMode58 == 2 ? 1038 : 1014) - 900;
        }
        else if (press)
        {
            charge.StepSpecial(true, true, frozen: false, canFire: true, arms: true);
            work += 1084 - 900;
        }
        else
            work += 46 + AdvanceCharge(charge, true, out _, special: true) - 900;
        var next = charge.Snapshot;
        emission = X2StrikeEmission.TryEmit(bank06, energy, equipment, input.WeaponSlots.Value, shot.Active35,
            player.Arm.TriggerA5, player.DashBoost55 != 0, attached, charged: release,
            liveCharge: player.Arm.Charged7D);
        if (emission.Slot == null)
            throw new NotSupportedException("The Strike Chain requires a free slot and weapon energy.");
        work += 10 + emission.MasterCycles;

        // $B781 selects the shooting script and restores the old
        // countdown. The gun uses this pose even if the jump ends below.
        var pose = new X2PlayerAnimationClock();
        pose.ImportInitialState(player.Animation.ScriptAddress, player.Animation.Remaining, player.Animation.FrameFlags);
        // $9832 and $98AB start the new movement script before the
        // fire check, so its initial phase replaces the previous flags.
        int poseBase = player.Mode switch { 0x14 => 19, 6 => 1, _ => 4 };
        int selector = poseBase + (player.Substate == 0 ? 0 : pose.State.Flags & 15);
        if (charged ? selector is not (>= 1 and <= 6 or 22) : selector is not (3 or 4 or 5 or 6))
            throw new NotSupportedException("Unmeasured X2 chain pose.");
        pose.Set((byte)selector);
        pose.RestorePreviousCountdown();
        player = player with { Animation = pose.State };
        shot = shot with { Timer50 = 16, Active35 = (byte)(shot.Active35 + 1) };
        var movement = Move(player with { Shot = default }, input with
        {
            Held = (ushort)(input.Held & ~(0x30 | FireButton)),
            Pressed = (ushort)(input.Pressed & ~FireButton)
        }, readTile, inactiveShot: false, firingTimer: shot.Timer50);
        if (player.Mode == 6 && movement.Player is { Mode: 8, Substate: 2 })
        {
            // The fall dispatch checks the same command again while
            // the player still owns both slots.
            if (shot.Active35 != 2)
                throw new NotSupportedException("The first launch reached fall dispatch.");
            work += 10 + 254;
        }
        return movement with
        {
            IntrinsicMasterCycles = movement.IntrinsicMasterCycles + work,
            FiredPose = (byte)(2 * selector),
            SelectionSound = release ? (byte)3 : null,
            ArmDisplay = release && player.Arm.PaletteCountdown5A == 1 ? new(player.Arm.PaletteSelector82, false) : default,
            Player = movement.Player with
            {
                Shot = shot with { Charge57 = next.Counter, ChargeMode58 = next.Phase,
                    Timer50 = movement.Player.Shot.Timer50 },
                Arm = movement.Player.Arm with
                {
                    PaletteTimer5B = next.PaletteLevel, PaletteCountdown5A = next.PaletteTimer,
                    PaletteSelector82 = next.PaletteIndex, Stock8E = next.FirstStored, Stock8F = next.SecondStored
                }
            }
        };
    }
}

public sealed partial class X2NormalGameplayClock
{
    internal ushort WeaponEnergy => selectedWeapon == 0 || selectedEnergy is null
        ? (ushort)0 : (ushort)((selectedEnergy.Value << 8) | weaponStock[selectedWeapon - 1]);

    internal X2PlayerDispatchWork DispatchStrikeChain(X2StrikeChainTask task,
        ulong smallSlots, Func<ushort, ushort, byte> readTile, byte equipment, ReadOnlySpan<byte> image)
    {
        ArgumentNullException.ThrowIfNull(task);
        if (selectedWeapon != 12 || selectedEnergy == null || weaponStock.Length != 21 || image.Length < 7 * 32768)
            throw new NotSupportedException("Expected a live X2 Strike Chain inventory.");
        Start(X2NormalGameplayPhase.Player);
        previousX = X;
        previousY = Y;
        Charge(X2MainActorWorkPlanner.NormalEntryMasterCycles);
        LogicCounter = unchecked((byte)(LogicCounter + 1));
        var input = new X2PlayerDispatchInput(Held, Pressed, LogicCounter, smallSlots, Seed,
            WeaponSlots: task.Active ? (ushort)1 : (ushort)0);
        var work = X2PlayerDispatchWorkPlanner.MeasureStrike(Player, input, readTile, equipment,
            image.Slice(6 * 32768, 32768), WeaponEnergy, task.Active, out var emission);
        if (task.Active)
            Pressed |= 0x4000;
        // $01:982B restores the original amount on every secondary
        // request, including the visit in which the tip is removed.
        else
        {
            weaponStock[selectedWeapon - 1] = (byte)emission.Energy;
            selectedEnergy = weaponStock[selectedWeapon] = (byte)((emission.Energy >> 8) & 127);
        }
        if (emission.Posted == 22) Loader.Queue.ApplyArmDisplay(work.ArmDisplay, true);
        Loader.Queue.Append(work.Transfers);
        Charge(work.IntrinsicMasterCycles);
        if (work.RefreshArmor) pendingArmor = activeArmor;
        Player = work.Player;
        task.Prepare(work, emission, previousX, Loader.Queue, image.Slice(5 * 32768, 32768), (Held & 0x4000) != 0);
        Phase = X2NormalGameplayPhase.Terrain;
        return work;
    }

    internal X2LatePlayerWork ResolveStrikeChain(X2StrikeChainTask task, byte floor,
        Func<ushort, ushort, byte> readTile, ReadOnlySpan<int> pool0D18,
        X2ChargeParticleTask? particle = null, byte health = 0)
    {
        ArgumentNullException.ThrowIfNull(task);
        Start(X2NormalGameplayPhase.Terrain);
        Player = task.Visit();
        ReadOnlySpan<int> links = task.LinkHandlers;
        if (particle != null && particle.Active)
        {
            if (!links.IsEmpty) throw new NotSupportedException("Strike links and aura require separate slots.");
            byte trigger = particle.Visit(Player.Arm.TriggerA5, Player.ArmCharge, health, true,
                X, Y, Player.Flags11, CameraX, CameraY);
            Player = Player with { Arm = Player.Arm with { TriggerA5 = trigger } };
            links = new[] { particle.HandlerMasterCycles };
        }
        Charge(task.InitialScan + X2MainActorWorkPlanner.BetweenPlayerCalls(task.WeaponHandlers, links,
            pool0D18: pool0D18));
        return ResolveTerrain(floor, Player.Ladder.Skip64, readTile);
    }
}
