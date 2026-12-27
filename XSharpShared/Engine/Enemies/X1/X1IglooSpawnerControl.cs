using System;
using System.Buffers.Binary;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X1;

/// <summary>X1 USA87:E397..E461. Native word timers and global six-Tombot gate;
/// no world, renderer, audio, ROM or RNG dependency.</summary>
[Serializable]
public sealed class X1IglooSpawnerControl
{
    public byte Phase { get; private set; } = 2;
    public ushort Remaining { get; private set; } = 60;
    public byte SpawnCounter { get; private set; } = 96;

    // $87:E397..E461. The stationary body can survive well outside
    // the viewport. Only intact, hidden generators can resume here.
    public static bool TryReadHidden(ReadOnlySpan<byte> record, out X1IglooSpawnerControl control)
    {
        control = null;
        if (record.Length != 64 || record[0] != 1 || record[2] != 0 || record[3] != 0 ||
            record[10] != 0x57 || record[11] != 0 || record[14] != 0 ||
            BinaryPrimitives.ReadUInt16LittleEndian(record[0x20..]) != 0xD465 ||
            record[0x27] != 16 || record[0x28] != 0x11 || record[0x3A] != 0 || record[0x3B] != 0xCB)
            return false;

        byte phase = record[1], counter = record[0x35];
        ushort remaining = BinaryPrimitives.ReadUInt16LittleEndian(record[0x33..]);
        // +35 is untouched in the initial wait. Both burst lengths
        // are multiples of 96, and both counters tick until the pause.
        bool valid = phase switch
        {
            2 => remaining is > 0 and <= 60,
            4 => remaining is > 0 and <= 384 && counter == 1 + (remaining - 1) % 96,
            6 => remaining is > 0 and <= 288 && counter is > 0 and <= 96,
            _ => false
        };
        if (!valid) return false;
        control = new X1IglooSpawnerControl { Phase = phase, Remaining = remaining, SpawnCounter = counter };
        return true;
    }

    public void Initialize()
    {
        Phase = 2;
        Remaining = 60;
        SpawnCounter = 96;
    }

    public void Advance(int activeTombots, Action attemptSpawn)
    {
        if (activeTombots < 0) throw new ArgumentOutOfRangeException(nameof(activeTombots));
        if (--Remaining == 0)
        {
            if (Phase == 4)
            {
                Phase = 6;
                Remaining = 288;
            }
            else
            {
                Remaining = Phase == 2 ? (ushort)288 : (ushort)384;
                Phase = 4;
                SpawnCounter = 96;
            }
            return;
        }
        if (Phase != 4) return;
        //84:A1D0 returns two bytes per active actor. The branch compares with0C.
        if (activeTombots >= 6)
        {
            Phase = 6;
            Remaining = 288;
            return;
        }
        if (--SpawnCounter != 0) return;
        SpawnCounter = 96; // Reset before allocation; a failed attempt is not retried immediately.
        attemptSpawn?.Invoke();
    }
}
