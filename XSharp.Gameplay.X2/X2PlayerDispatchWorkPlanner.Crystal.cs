using System.Buffers.Binary;
using XSharp.Engine.Players;

namespace XSharp.Gameplay.X2;

// $08:B6E7 and $B85C. The player increments +35. The weapon later
// increments +AA. A late +3D rejection leaves the energy write intact.
internal readonly record struct X2CrystalEmission(int MasterCycles, ushort Energy,
    byte Posted = 0, int? Slot = null)
{
    internal static X2CrystalEmission TryEmit(ReadOnlySpan<byte> bank06, ushort energy, byte equipment,
        ushort slots, byte active = 0, byte total = 0, byte pending = 0, byte trigger = 0, byte gate = 0)
    {
        if (bank06.Length != 0x8000 || slots >= 0x200)
            throw new ArgumentException("Expected bank $06 and the X2 nine-slot weapon mask.");
        return TryEmitEntry(energy, equipment, slots, active, total, pending, trigger, gate, bank06);
    }

    internal static X2CrystalEmission TryEmitEntry(ushort energy, byte equipment, ushort slots, byte active,
        byte total = 0, byte pending = 0, byte trigger = 0, byte gate = 0, ReadOnlySpan<byte> bank06 = default)
    {
        if (slots >= 0x200) throw new ArgumentOutOfRangeException(nameof(slots));
        if (active >= 1) return new(254, energy, pending);
        if (pending != 0) return new(302, energy, pending);
        if ((trigger & 4) != 0) return new(410, energy);
        int index = System.Numerics.BitOperations.TrailingZeroCount(~(uint)slots);
        if (index == 9) return new(2244, energy);
        int search = 174 * index;
        if (total >= 3) return new(search + 1038, energy);
        int cost = bank06.IsEmpty ? 0x100 : BinaryPrimitives.ReadUInt16LittleEndian(bank06[0x2F2A..]);
        if (cost == 0 || !bank06.IsEmpty && bank06[0x2F62] != 7)
            throw new InvalidDataException("Unexpected X2 Crystal Hunter cost or actor.");
        if ((equipment & 5) == 5)
        {
            cost >>= 1;
            search += 56;
        }
        if ((energy & 0x3F00) == 0) return new(search + 1824, energy);
        ushort changed = (ushort)((energy - cost) | 0x8000);
        return gate != 0 ? new(search + 3618, changed, 8) : new(search + 5920, changed, 8, index);
    }
}

public static partial class X2PlayerDispatchWorkPlanner
{
    // The ordinary weapon shares the dash animation base at $9CBA/$9D59.
    // +50 and the selected weapon survive the disappearance of the shot.
    internal static X2PlayerDispatchWork MeasureCrystal(X2PlayerDispatchState player,
        X2PlayerDispatchInput input, Func<ushort, ushort, byte> readTile, byte equipment,
        ReadOnlySpan<byte> bank06, ushort energy, bool captured, out X2CrystalEmission emission)
    {
        bool held = (input.Held & FireButton) != 0;
        bool press = (input.Pressed & FireButton) != 0;
        var shot = player.Shot;
        if (player.Arm is not { Weapon33: 2, Stock8E: 0, Stock8F: 0, Charged7D: 0, TriggerA5: <= 1 } ||
            (equipment & 2) == 0 || (input.Pressed & ~input.Held) != 0 || input.WeaponSlots is not ushort slots ||
            (input.Pressed & 0x30) != 0 || player.Mode is not (0x54 or 0x56 or 8 or 6 or 4 or 0x14 or 0x10 or 0x12) ||
            shot.ChargeMode58 is not (0 or 2 or 4 or 6) || shot.ChargeMode58 >= 4 && (!held || press) ||
            shot.ChargeMode58 == 6 && shot.Charge57 >= 139 ||
            press && (player.Mode is not (0x14 or 0x54) || player.Substate != 1))
            throw new NotSupportedException("Expected a normal X2 Crystal Hunter dash shot or a continuing charge.");

        var charge = new X2BusterChargeControl();
        charge.Restore(player.ArmCharge);
        // $BECC checks the outgoing count before the global crystal count.
        int work = (shot.Active35 != 0 ? 286 : captured ? 394 : 740) - 740;
        bool request = false;
        if (shot.ChargeMode58 >= 2 && held && !press)
            work += AdvanceCharge(charge, true, out request, special: true) - 900;
        else
        {
            charge.StepSpecial(held, press, frozen: false, canFire: true, arms: true);
            work += (shot.ChargeMode58 == 0 ? held ? 1084 : 968 : 992) - 900;
        }
        var next = charge.Snapshot;
        byte? gun = null;
        emission = new(0, energy);
        if (press)
        {
            emission = X2CrystalEmission.TryEmitEntry(energy, equipment, slots, shot.Active35, bank06: bank06);
            work += 10 + emission.MasterCycles;
            if (emission.Slot.HasValue)
            {
                var pose = new X2PlayerAnimationClock();
                pose.ImportInitialState(player.Animation.ScriptAddress, player.Animation.Remaining, player.Animation.FrameFlags);
                int phase = pose.State.Flags & 15;
                if (phase > 3 || pose.State.ScriptAddress != 0xA614 + 3 * phase &&
                    pose.State.ScriptAddress != 0xA62A + 3 * phase)
                    throw new NotSupportedException("Expected an X2 dash pose before the shot.");
                pose.Set((byte)(0x13 + phase));
                gun = (byte)(2 * (0x13 + (pose.State.Flags & 15)));
                pose.RestorePreviousCountdown();
                player = player with { Animation = pose.State };
                shot = shot with { Timer50 = 16, Active35 = 1 };
            }
        }
        if (shot.Timer50 is > 16 and not 255)
            throw new NotSupportedException("Expected an active or idle X2 shooting pose.");
        var movement = Move(player with { Shot = default }, input with
        {
            Held = (ushort)(input.Held & ~(0x30 | FireButton)),
            Pressed = (ushort)(input.Pressed & ~FireButton)
        }, readTile, inactiveShot: shot.Timer50 == 255, firingTimer: shot.Timer50 == 255 ? null : shot.Timer50);
        if (shot.Timer50 != 255)
            shot = shot with { Timer50 = movement.Player.Shot.Timer50 };
        return movement with
        {
            IntrinsicMasterCycles = movement.IntrinsicMasterCycles + work,
            FiredPose = gun,
            ChargeParticleRequested = request,
            ArmDisplay = player.Arm.PaletteCountdown5A == 1 ? new(charge.AppliedPaletteIndex, false) : default,
            Player = movement.Player with
            {
                Shot = shot with { Charge57 = next.Counter, ChargeMode58 = next.Phase },
                Arm = movement.Player.Arm with
                {
                    PaletteTimer5B = next.PaletteLevel, PaletteCountdown5A = next.PaletteTimer,
                    PaletteSelector82 = next.PaletteIndex
                }
            }
        };
    }
}

public sealed partial class X2NormalGameplayClock
{
    internal X2PlayerDispatchWork DispatchCrystalHunter(X2CrystalHunterTask task,
        ulong smallSlots, Func<ushort, ushort, byte> readTile, byte equipment, ReadOnlySpan<byte> image,
        X2ChargeParticleTask particle)
    {
        if (image.Length < 7 * 32768)
            throw new NotSupportedException("Expected the X2 Crystal Hunter transfer and cost banks.");
        return DispatchEntryCrystal(task, smallSlots, readTile, equipment, particle,
            image.Slice(5 * 32768, 32768), image.Slice(6 * 32768, 32768));
    }

    internal X2PlayerDispatchWork DispatchEntryCrystal(X2CrystalHunterTask task, ulong smallSlots,
        Func<ushort, ushort, byte> readTile, byte equipment, X2ChargeParticleTask particle,
        ReadOnlySpan<byte> bank05 = default, ReadOnlySpan<byte> bank06 = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        ArgumentNullException.ThrowIfNull(particle);
        if (selectedWeapon != 2 || selectedEnergy is not byte energy || weaponStock.Length != 21)
            throw new NotSupportedException("Expected a live X2 Crystal Hunter inventory.");
        Start(X2NormalGameplayPhase.Player);
        previousX = X;
        previousY = Y;
        Charge(X2MainActorWorkPlanner.NormalEntryMasterCycles);
        LogicCounter = unchecked((byte)(LogicCounter + 1));
        var input = new X2PlayerDispatchInput(Held, Pressed, LogicCounter, smallSlots, Seed,
            WeaponSlots: task.WeaponMask);
        ushort available = (ushort)((energy << 8) | weaponStock[selectedWeapon - 1]);
        var work = X2PlayerDispatchWorkPlanner.MeasureCrystal(Player, input, readTile, equipment,
            bank06, available, task.Captured, out var emission);
        // $B8C6 sets bit 15 until the HUD consumes the change.
        weaponStock[selectedWeapon - 1] = (byte)emission.Energy;
        selectedEnergy = weaponStock[selectedWeapon] = (byte)((emission.Energy >> 8) & 127);
        if (work.WallDust is X2WallSlideParticle dust)
            Seed = dust.Seed;
        if (work.ArmDisplay.CopiedSelector is byte palette)
            Loader.Queue.RequestChargePalette(palette);
        Loader.Queue.Append(work.Transfers);
        Charge(work.IntrinsicMasterCycles);
        if (work.RefreshArmor) pendingArmor = activeArmor;
        Player = task.Visit(work, emission, CameraX, CameraY, Loader.Queue, bank05);
        if (work.ChargeParticleRequested)
            Player = Player with { Arm = Player.Arm with { TriggerA5 = particle.Request(Player.Arm.TriggerA5) } };
        Phase = X2NormalGameplayPhase.Terrain;
        return task.CreatedImpact is { } impact
            ? work with { SmallSlots = work.SmallSlots | (1UL << impact.Slot) }
            : work;
    }
}
