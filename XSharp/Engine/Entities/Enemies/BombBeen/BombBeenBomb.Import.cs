using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Content;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities.Enemies.BombBeen;

public partial class BombBeenBomb
{
    // $82:A05B reserves a child independently of the carrier's type-3
    // record. $82:8C54 keeps it until retirement or the final blast cell.
    internal static bool RestoreActiveChildren(BaseEngine engine, ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (!engine.UseOriginalObjectSlots || !engine.UpdatePlayerPhysicsBeforeActors ||
            engine.CurrentGame != OriginalGame.X1 || ram.Length != 8192 ||
            !engine.Entities.OfType<BombBeen>().Any(bee => bee.UseX1CameraEventSlot))
            return false;

        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8);
        var pending = new List<(ushort Address, int Tick, int Age, NativeSpriteAnimation Blast, FixedSingle? Launch)>();
        for (int index = 0; index < slots.Capacity; index++)
        {
            ushort address = (ushort)(slots.StartAddress + index * slots.SlotSize);
            var record = ram.Slice(address, slots.SlotSize);
            if (record[0] == 0 || record[10] != 0x0B)
                continue;
            if (!slots.Pool.IsVacant(index) ||
                !TryReadChild(record, out int elapsed, out int age, out var script, out var launch))
                return false;
            pending.Add((address, elapsed, age, script, launch));
        }
        if (pending.Count == 0 || engine.Entities.Count + pending.Count > Consts.MAX_ENTITIES)
            return false;

        foreach (var (address, elapsed, age, script, launch) in pending)
        {
            var record = ram.Slice(address, slots.SlotSize);
            BombBeenBomb child = launch is FixedSingle speed
                ? engine.Entities.Create<BombBeenBomb>(new { Velocity = (speed, 0) })
                : engine.Entities.Create<BombBeenBomb>();
            if (!slots.TryRestoreUntilDeath(child, address, record))
                throw new InvalidDataException("The imported Bomb Been projectile slot already has an owner.");
            child.Origin = (Position(record[4..]), Position(record[7..]));
            if (launch.HasValue)
            {
                // $80:D257 already visited the child pool before the carrier
                // reserved this slot. As in DropBomb, keep the old velocity
                // until the normal spawn pass applies the launch parameters.
                child.InheritChildVelocity(slots);
                child.Spawn();
                child.Visible = false;
                continue;
            }
            spawn(child);
            child.RestoreChild(slots, record, elapsed, script);
            child.RestoreImportedAge(age);
        }
        return true;

        static FixedSingle Position(ReadOnlySpan<byte> value) =>
            FixedSingle.FromSubpixels(value[0] | BinaryPrimitives.ReadUInt16LittleEndian(value[1..]) << 8);
    }

    private static bool TryReadChild(ReadOnlySpan<byte> record, out int elapsed, out int age,
        out NativeSpriteAnimation script, out FixedSingle? launch)
    {
        elapsed = age = 0;
        script = null;
        launch = null;
        if (record[0] != 1)
            return false;
        if (record[1] == 0)
        {
            // $82:A043 writes the ordinal and aim. $82:8C7D reads the
            // signed speed on initialization. The old script, gravity,
            // HP and fuse in a recycled slot do not describe this child.
            launch = (record[11] & 127) switch
            {
                0 => BombBeen.FIRST_BOMB_SPEED_X,
                1 => BombBeen.SECOND_BOMB_SPEED_X,
                2 => BombBeen.THIRD_BOMB_SPEED_X,
                _ => null
            };
            if (launch is not FixedSingle magnitude)
                return false;
            if ((record[11] & 128) != 0)
                launch = -magnitude;
            return true;
        }
        if (record[1] is not (2 or 4 or 6 or 8) ||
            record[0x1E] != 0x40 || (record[0x27] & 127) != 1 || record[0x28] != 0x0B ||
            record[0x16] != (record[1] == 8 ? 0x25 : 0x24))
            return false;
        // $82:8C7A supplies gravity $40 after one initialization dispatch.
        // Contact retains the last flight velocity through the entire fuse.
        int fall = -BinaryPrimitives.ReadInt16LittleEndian(record[0x1C..]);
        if (fall < 0 || fall % 0x40 != 0)
            return false;
        age = 1 + fall / 0x40;
        int cursor = BinaryPrimitives.ReadUInt16LittleEndian(record[0x14..]);
        int image = record[0x17] & 127;
        // +$37/38 are still recycled storage during free flight.
        if (record[1] == 2)
            return cursor == 0xB671 && record[0x13] == 8 && record[0x0F] == 0x80 && image == 9;

        // $82:C125 contains the four successive fuse lengths. If support
        // disappeared early, the blast retains the unspent stage and timer.
        ReadOnlySpan<byte> lengths = [40, 20, 10, 10];
        int stage = record[0x37], remaining = record[0x38];
        if (stage == 4 && remaining == 0 && record[1] == 8)
            elapsed = BombBeen.BOMB_FRAMES_TO_EXPLODE;
        else
        {
            if (stage >= lengths.Length || remaining == 0 || remaining > lengths[stage])
                return false;
            for (int i = 0; i <= stage; i++)
                elapsed += lengths[i];
            elapsed -= remaining;
        }

        age += elapsed;
        if (record[1] == 8)
        {
            if (stage != 4)
                age++; // Lost support without spending a fuse count.
            // Advance only the shared animation metadata. Do not replay the
            // explosion sound, damage callbacks, stage motion or any RNG.
            script = new();
            script.Set(X1SkyClawData.BlastAnimationTable, 0, X1SkyClawData.Read);
            while ((script.Flags & 128) == 0)
            {
                if (script.ScriptAddress == cursor && script.Remaining == record[0x13])
                    return script.Frame == image && script.Flags == record[0x0F];
                script.Advance(0xAF0000, X1SkyClawData.Read);
                age++;
            }
            return false;
        }

        // $AF:B676..B6B5. Stage zero starts on contact. Subsequent
        // stages also consume one script tick on the transition.
        int duration = 8 >> stage;
        int cellAge = lengths[stage] - remaining + (stage == 0 ? 0 : 1);
        int frame = (cellAge / duration) & 1;
        bool floor = record[1] == 4;
        return cursor == (floor ? 0xB676 : 0xB696) + stage * 8 + frame * 3 &&
            record[0x13] == duration - cellAge % duration && record[0x0F] == frame * 128 &&
            image == (floor ? 10 : 12) + frame;
    }

    private void RestoreChild(SnesObjectPoolController slots, ReadOnlySpan<byte> record, int elapsed,
        NativeSpriteAnimation script)
    {
        InheritChildVelocity(slots);
        Direction = record[1] == 4 ? Direction.NONE :
            (record[0x11] & 64) != 0 ? Direction.RIGHT : Direction.LEFT;
        tick = elapsed;
        if (record[1] == 8)
        {
            State = BombBeenBombState.EXPLODING;
            blast = script;
            if (HasBlastSequence)
            {
                PaletteName = BombBeen.BlastSheet;
                SetCurrentAnimationByName("BombBlast", blast.Frame);
            }
        }
        else if (record[1] != 2)
        {
            State = BombBeenBombState.PLANTED;
            CurrentAnimation.CurrentFrame = 8 * BlinkFrame;
        }
        Animating = false;
        Visible = (record[14] & 128) != 0 && (record[1] != 8 || HasBlastSequence);
    }
}
