using System;
using System.Buffers.Binary;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X3 effect 0C, selector zero. Its slot and clock also run without a presentation sheet.</summary>
internal sealed class X3WaterSplash : SpriteEffect
{
    internal const string Sheet = "X3 Water Splash";
    private static ReadOnlySpan<byte> Durations => [4, 4, 6, 6, 6, 8, 8];
    private const int Script = 0xAB1C;
    private int elapsed;
    private long initialized;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    [Precache] internal new static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        // The shared bubble packet starts at image seven. Never substitute
        // its frames for a missing selector-zero animation.
        if (Engine.GetSpriteSheetByName(Sheet)?.GetFrameSequence("Original")?.Count == Durations.Length)
        {
            SpriteSheetName = Sheet;
            SetAnimationNames("Original");
        }
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        Animating = KillOnOffscreen = CheckCollisionWithSolidSprites = false;
        // $01:F64F branches directly to $01:F677 on initialization.
        elapsed = 0;
        AdvanceSplash();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initialized) AdvanceSplash();
    }

    internal static int Image(int age)
    {
        if (age <= 0) return -1;
        for (int i = 0; i < Durations.Length; i++)
        {
            if (age < Durations[i]) return i;
            age -= Durations[i];
        }
        return -1;
    }

    internal void AdvanceSplash()
    {
        int image = Image(++elapsed);
        if (image < 0 || Engine.Camera is { } camera &&
            !X3WeaponArea.Contains(Origin, Engine.EffectCameraLeftTop, camera.Width.Floor(), camera.Height.Floor(), 32))
        {
            Kill();
            return;
        }
        Present(image, true);
    }

    private void Present(int image, bool submitted)
    {
        Visible = submitted && CurrentAnimation != null;
        if (CurrentAnimation != null && image >= 0) CurrentAnimation.CurrentFrame = image;
    }

    internal static bool TryRead(ReadOnlySpan<byte> row, out int age)
    {
        age = 0;
        if (row.Length != 32 || row[0] != 1 || row[10] != 0x0C || row[11] != 0) return false;
        // A newly allocated record may still contain its previous script.
        if (row[1] == 0) return true;
        if (row[1] != 1 || row[22] != 0x1A || row[15] != 0) return false;
        int offset = BinaryPrimitives.ReadUInt16LittleEndian(row[20..]) - Script;
        int image = offset / 3;
        if (offset < 0 || offset % 3 != 0 || image >= Durations.Length ||
            (row[23] & 127) != image || row[19] == 0 || row[19] > Durations[image]) return false;
        for (int i = 0; i <= image; i++) age += Durations[i];
        age -= row[19];
        return age > 0;
    }

    internal void RestoreMotion(int age, byte flags)
    {
        elapsed = age;
        RestoreImportedAge(age);
        Present(Image(age), age > 0 && (flags & 0x80) != 0);
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
