using System;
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
