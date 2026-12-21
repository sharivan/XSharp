using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X3 small effect 02, sheet 08, selector 05. The caller owns the cue.</summary>
internal sealed class X3SmallExplosionEffect : ExplosionEffect
{
    private int age;
    private bool submitted;

    public X3SmallExplosionEffect() => EffectSound = ExplosionEffectSound.NONE;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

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

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        KillOnOffscreen = Animating = false;
        CheckCollisionWithSolidSprites = false;
        age = 0;
        Present();
    }

    internal void RestoreMotion(int elapsed, byte flags)
    {
        age = elapsed;
        RestoreImportedAge(elapsed + 1);
        submitted = elapsed >= 0 && (flags & 127) != 0;
        Visible = elapsed >= 0 && (flags & 128) != 0;
        CurrentAnimation.CurrentFrame = System.Math.Max(0, elapsed);
    }

    private void Present()
    {
        CurrentAnimation.CurrentFrame = age;
        var camera = Engine.Camera;
        if (camera == null)
        {
            submitted = Visible = true;
            return;
        }
        var view = Engine.EffectCameraLeftTop;
        int x = Origin.X.Floor() - view.X.Floor(), y = Origin.Y.Floor() - view.Y.Floor();
        submitted = Visible = x >= -32 && x < camera.Width.Floor() + 32 &&
            y >= -32 && y < camera.Height.Floor() + 32;
    }

    protected override void OnThink()
    {
        base.OnThink();
        AdvanceBurst();
    }

    internal void AdvanceBurst()
    {
        // $00:DB07 clears bit 7. $01:F342 tests the previous submission
        // before advancing the script, including after a failed draw.
        if ((age >= 0 && !submitted) || age == 21)
        {
            Kill();
            return;
        }
        age++;
        Present();
    }

    protected override void DoPhysics() { }
}
