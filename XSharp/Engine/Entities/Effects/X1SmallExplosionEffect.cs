using System;
using System.Buffers.Binary;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities.Effects;

/// <summary>The common X1 helper84:A4AB reserves small effect02 before debris.
/// Keep this additional state on a new type so legacy ExplosionEffect snapshots
/// retain their field layout. Art, precache and callbacks are inherited.</summary>
internal sealed class X1SmallExplosionEffect : ExplosionEffect, IX1SmallPoolEffect
{
    private int? importedAge;
    [XSharp.Serialization.NotSerializable] private bool? importedVisibility;

    // $AF:A85D, small effect $02/$05. The last $80 marker retires the
    // object. Resolve the image as well as the timer before taking its slot.
    internal static Sprite Import(BaseEngine engine, int slot, ReadOnlySpan<byte> record)
    {
        if (record.Length != 32 || record[0] != 1 || record[1] != 1 || record[10] != 2 ||
            record[11] != 5 || record[22] != 8)
            return null;

        ReadOnlySpan<byte> durations = [1, 2, 3, 3, 3, 3, 3, 2, 2];
        ReadOnlySpan<byte> images = [5, 6, 5, 7, 8, 9, 10, 11, 13];
        int offset = BinaryPrimitives.ReadUInt16LittleEndian(record[20..]) - 0xA85D;
        int index = offset / 3;
        if (offset < 0 || offset % 3 != 0 || index >= durations.Length ||
            record[19] == 0 || record[19] > durations[index] || (record[23] & 127) != images[index])
            return null;

        int age = -record[19];
        for (int i = 0; i <= index; ++i)
            age += durations[i];
        X1SmallExplosionEffect burst = engine.Entities.Create<X1SmallExplosionEffect>();
        if (burst == null)
            return null;
        burst.NativeSlot = slot;
        burst.EffectSound = ExplosionEffectSound.NONE;
        burst.Origin = (FixedSingle.FromPixelsAndSubPixels(BinaryPrimitives.ReadUInt16LittleEndian(record[5..]), record[4]),
            FixedSingle.FromPixelsAndSubPixels(BinaryPrimitives.ReadUInt16LittleEndian(record[8..]), record[7]));
        burst.Layer = (record[0x11] >> 4) & 1;
        burst.importedAge = age;
        burst.importedVisibility = (record[0x0E] & 0x80) != 0;
        return burst;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        releasedSlot = -1;
        if (importedAge is not int age)
        {
            // $81:EE8D takes only the player's live OBJ priority on the
            // initialization tick. Imported bursts already own their priority.
            Layer = Engine.Player?.Layer ?? Engine.NativePlayerLayer;
            return;
        }
        importedAge = null;
        RestoreImportedAge(age);
        CurrentAnimation.CurrentFrame = age + 1;
        if (age == 21)
            KillOnNextFrame();
    }

    public int NativeSlot { get; set; } = -1;
    [XSharp.Serialization.NamedSnapshotOnly] private int releasedSlot = -1;
    internal int SubmittedSlot => NativeSlot >= 0 ? NativeSlot : releasedSlot;
    public override bool InitializeInCurrentUpdate => Engine.UpdatePlayerPhysicsBeforeActors;
    public override bool UpdateAfterCamera => Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1;

    // $81:EE97 submits the first image through $82:80B4 but leaves a
    // hidden burst allocated until the next small-effect pass.
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // Import activates this slot before replacing the checkpoint camera.
        // The saved sample already contains the result of $82:80B4.
        if (UpdateAfterCamera)
            Visible = importedVisibility ?? InDrawWindow();
        importedVisibility = null;
    }

    protected override void OnFrame()
    {
        // $81:EEA2 queues the last image before $82:8398 frees its
        // record. A later admission can reuse the slot on this visit.
        if (UpdateAfterCamera && NativeSlot >= 0 && FrameCounter == 21 &&
            frameToKill > 0 && LifecycleFrame >= frameToKill && InDrawWindow())
        {
            SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31).ReleaseSlot(this, Origin);
            releasedSlot = NativeSlot;
            NativeSlot = -1;
            KillOnNextFrame();
            return;
        }
        base.OnFrame();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!UpdateAfterCamera)
            return;

        // $81:EEB2 tests the new scroll before advancing the animation.
        Visible = InDrawWindow();
        if (!Visible)
            Kill();
    }

    internal void SubtractTileColumns(int top, Span<int> available)
    {
        var frame = NativeFrame(out int image);
        if (frame == null) return;
        var box = frame.BoundingBox;
        int first = PixelOrigin.Y.Floor() + box.Top.Floor() - top;
        int end = System.Math.Min(available.Length, first + box.Height.Floor());
        int columns = box.Width.Floor() / 8;
        // Image 7 ends in three 8x8 entries below its 16x16 pair.
        for (int y = System.Math.Max(0, first); y < end; y++)
            available[y] -= image == 7 && y - first >= 16 ? 3 : columns;
    }

    private int PresentationIndex => System.Math.Min((int)FrameCounter, CurrentAnimation.CurrentFrame);

    private SpriteSheet.Frame NativeFrame(out int image)
    {
        int index = PresentationIndex;
        image = index switch
        {
            0 or >= 3 and < 6 => 5,
            < 3 => 6,
            < 18 => 5 + index / 3,
            < 20 => 11,
            _ => 13
        };
        return Engine.Content?.X1ExplosionSheetOwner?.FullName is { } key &&
            Engine.GetSpriteSheetByName(key)?.GetFrameSequence("Original") is { Count: >= 14 } frames
            ? frames[image] : null;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        // $AF:A85D selects images 5, 6, 5, 7, 8, 9, 10, 11, 13.
        // The shared sheet centers each 38x48 crop at (19,24). Assembly
        // $08 anchors each burst higher, independently of the effect slot.
        // Late spawns have already advanced the animation clock before
        // their first draw. FrameCounter still names the submitted image,
        // including the last tick when the animation cursor is clamped.
        // The common crop omits the light gray edges. The X1 module
        // already owns all fourteen images with their assembly pivots.
        if (NativeFrame(out _) is { } native &&
            Engine.GetPaletteByName(Engine.Content.X1ExplosionSheetOwner.FullName) is { } palette)
        {
            if (SubmittedSlot < 0 || !X1DefeatScanlines.DrawClipped(Engine, target, animation, SubmittedSlot, native, palette))
                animation.Render(target, native, presentationPalette: palette);
            return;
        }
        int index = PresentationIndex;
        int rise = index switch
        {
            >= 6 and < 9 => 14,
            >= 15 and < 18 => 12,
            18 or 19 => 15,
            >= 20 => 16,
            _ => 13
        };
        var sequence = animation.SpriteSheet.GetFrameSequence(animation.FrameSequenceName);
        animation.Render(target, sequence[index], animation.DrawOrigin - (0, rise));
    }

    private bool InDrawWindow()
    {
        if (Engine.Camera is not { } camera)
            return true;
        var view = Engine.WorldCameraLeftTop;
        return !OutsideX1Viewport(Origin.X.Floor() - view.X.Floor(), Origin.Y.Floor() - view.Y.Floor(),
            camera.Width.Floor(), camera.Height.Floor());
    }
}
