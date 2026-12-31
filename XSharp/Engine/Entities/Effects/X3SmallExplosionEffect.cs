using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Entities.Effects;

// $07:F6E0 supplies fixed attributes $34 and action one before the
// $10 handler. The animation is shared with $02 but never copies X's layer.
internal sealed class X3FloorExplosion : BossDefeatExplosion
{
    internal byte InheritedQueue { get; set; }
    protected override byte? OriginalObjectQueue => InheritedQueue;
    protected override int InitialAge => 1; // $02:F2D6 advances the script on the first visit.

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Layer = 1;
    }
}

/// <summary>X3 small effect 02, sheet 08, selector 05. The caller owns the cue.</summary>
internal sealed class X3SmallExplosionEffect : BossDefeatExplosion
{
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(CameraEventSlotAddress);

    // A lethal contact can freeze X after the controllers have already run.
    // Admit the new effect before that update skips the camera pass. Its
    // existing pose then stays on hold with the rest of the scene.
    public override bool UpdateAfterCamera => !Spawning || Engine.Player is not { Alive: true, Freezed: true, Dying: true };

    protected override void OnThink()
    {
        // The camera pass resumes one visit before X leaves the active slot.
        if (Engine.Player is { Alive: true, Dying: true }) return;
        base.OnThink();
    }

    internal static bool TryRead(ReadOnlySpan<byte> row, out int age)
    {
        age = -1;
        if (row.Length != 32 || row[0] != 1 || row[10] != 2 || row[11] != 5 || row[22] != 8)
            return false;
        // Before $01:F31C runs, the timer and pointer can still belong to a previous owner.
        if (row[1] == 0) return true;
        if (row[1] != 1 || row[15] != 0) return false;
        ReadOnlySpan<byte> durations = [1, 2, 3, 3, 3, 3, 3, 2, 2];
        ReadOnlySpan<byte> images = [5, 6, 5, 7, 8, 9, 10, 11, 13];
        int offset = BinaryPrimitives.ReadUInt16LittleEndian(row[20..]) - 0x8598;
        int step = offset / 3;
        if (offset < 0 || offset % 3 != 0 || step >= durations.Length ||
            (row[23] & 127) != images[step] || row[19] == 0 || row[19] > durations[step])
            return false;
        age = -row[19];
        for (int i = 0; i <= step; i++) age += durations[i];
        return true;
    }
}
