using System;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X1;

public readonly record struct X1HotarionStep(bool Trail, bool LampSound)
{
    public bool RepeatLampSound { get; init; }
}

/// <summary>One scene's shared $7F:D000/$7F:D0FF planes. The two published
/// HDMA pairs stay independent, including when both reuse this same raster.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1HotarionWindowScratch
{
    internal byte[] Memory { get; } = new byte[768];

    public X1HotarionWindowScratch() { }

    /// <summary>Recover a missing scratch plane from a retained pair of edge arrays.</summary>
    public X1HotarionWindowScratch(X1HotarionControl? published)
    {
        if (published == null) return;
        published.Left.CopyTo(Memory, 0);
        published.RightEdge.CopyTo(Memory, 255);
    }
}

/// <summary>X1 USA87:A45F..A9DE, including the native232-line window rasterizer.
/// Window arrays retain hardware byte wrapping; presentation chooses their composition.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1HotarionControl
{
    private int x, y;
    private short vertex, top;
    private byte clippedRows, above, curveRadius, shutter, contourHeight;
    private bool initialized;
    public bool Alive { get; private set; }
    public bool Right { get; private set; }
    public bool Closing { get; private set; }
    public byte LightPhase { get; private set; }
    public byte TrailWait { get; private set; }
    public bool BufferBank { get; private set; }
    public bool LightingActive => Alive && LightPhase == 4;
    public int ClosingInset => shutter;
    public int ContourHeight => contourHeight;
    public byte[] Left { get; } = new byte[234];
    public byte[] RightEdge { get; } = new byte[234];
    private byte[] windowMemory = new byte[768];
    public Vector Origin => new(FixedSingle.FromSubpixels((x << 8) >> 8), FixedSingle.FromSubpixels((y << 8) >> 8));
    public Vector Velocity => new(Right ? 6 : -6, 0);
    public Vector TrailOrigin => new(Origin.X.Floor() + (Right ? -16 : 16), Origin.Y.Floor() + 13);
    public NativeSpriteAnimation Animation { get; } = new();
    public Box Hitbox => new(-10, -8, 20, 16);

    public void Prepare(Vector origin)
    {
        x = Wrap(origin.X.RawValue >> 8); y = Wrap(origin.Y.RawValue >> 8);
        Alive = true; initialized = Right = Closing = BufferBank = false;
        LightPhase = TrailWait = clippedRows = above = curveRadius = shutter = contourHeight = 0;
        vertex = top = 0; Array.Fill(Left, (byte)255); Array.Clear(RightEdge);
        Array.Clear(windowMemory);
        Animation.Set(X1HotarionData.AnimationTable, 0, X1HotarionData.Read);
    }

    // Borrow the scene's planes for this dispatch only. The mask serializes them
    // once. Standalone controllers retain their own rasterizer and snapshot state.
    public X1HotarionStep Advance(X1HotarionWindowScratch? scratch, int playerX, int cameraX,
        int cameraY, int cameraDeltaY, bool retireOutside = true, int width = 256, int height = 224)
    {
        var local = windowMemory;
        windowMemory = scratch?.Memory ?? local;
        try
        {
            return Advance(playerX, cameraX, cameraY, cameraDeltaY, retireOutside, width, height);
        }
        finally { windowMemory = local; }
    }

    public X1HotarionStep Advance(int playerX, int cameraX, int cameraY, int cameraDeltaY, bool retireOutside = true, int width = 256, int height = 224)
    {
        if (!Alive) return default;
        bool trail = false;
        if (!initialized)
        {
            initialized = true; Right = (ushort)playerX >= (ushort)(x >> 8); TrailWait = 3;
        }
        else
        {
            x = Wrap(x + (Right ? 1536 : -1536));
            Animation.Advance(X1HotarionData.AnimationTable & 0xFF0000, X1HotarionData.Read);
            if (--TrailWait == 0) { TrailWait = 3; trail = true; }
        }
        // 87:A4A7 runs before the retirement check. Only the first outside
        // update also runs 87:A4BC after shrinking the current light window.
        bool sound = false, repeat = false;
        if (!Closing)
        {
            sound = PublishLight(cameraX, cameraY, cameraDeltaY);
            if (retireOutside && OutsideCamera(cameraX, cameraY, width, height)) Closing = true;
        }
        if (Closing)
        {
            Collapse(cameraDeltaY);
            bool closingSound = PublishLight(cameraX, cameraY, cameraDeltaY);
            repeat = sound && closingSound;
            sound |= closingSound;
            if (shutter == 240) Alive = false;
        }
        return new(trail, sound) { RepeatLampSound = repeat };
    }

    private bool PublishLight(int cx, int cy, int dy)
    {
        bool sound = UpdateLight(cx, cy, dy);
        BufferBank = !BufferBank;
        return sound;
    }

    public void BeginCollapse() => Closing = true;
    public void Retire() => Alive = false;
    public bool OutsideCamera(int cx, int cy, int width = 256, int height = 224)
        => (ushort)((x >> 8) - cx + 64) >= width + 128 || (ushort)((y >> 8) - cy + 64) >= height + 128;
    public bool VisibleInCamera(int cx, int cy, int width = 256, int height = 224)
        => (ushort)((x >> 8) - cx + 32) < width + 64 && (ushort)((y >> 8) - cy + 16) < height + 32;

    private bool UpdateLight(int cx, int cy, int dy)
    {
        if (LightPhase == 0)
        {
            // $87:A6B9 also returns to the copier, with the lane still disabled.
            if ((ushort)((x >> 8) + (Right ? -32 : 32) - cx) >= 256) { Publish(); return true; }
            LightPhase = 2; ClosingPosition(cx, cy, dy, initial: true);
            curveRadius = shutter = 0; contourHeight = 49; Rasterize(); return true;
        }
        // $87:A740 sets CGWSEL and returns to the $87:A5EB copy sequence.
        // No rasterization here. Another slot or $87:A94B may have written last.
        if (LightPhase == 2) { LightPhase = 4; Publish(); return false; }
        vertex = unchecked((short)((x >> 8) + (Right ? 232 : 24) - cx));
        if (Right) { if (vertex >= 512) vertex = 255; }
        else if (vertex < 1) vertex = 0;
        if (!Closing) { curveRadius = 12; ClosingPosition(cx, cy, dy, initial: false); }
        Rasterize(); return false;
    }

    private void ClosingPosition(int cx, int cy, int dy, bool initial)
    {
        if (initial) vertex = unchecked((short)((x >> 8) + (Right ? 232 : 24) - cx));
        top = unchecked((short)((y >> 8) - cy - 24));
        above = top < 0 ? (byte)1 : (byte)0;
        clippedRows = top < 0 ? unchecked((byte)(255 - (byte)top + (dy >= 0 ? dy + (initial ? 0 : 1) : 1))) : (byte)0;
    }

    private void Collapse(int dy)
    {
        if (contourHeight != 1) top = unchecked((short)(top + 3));
        above = top < 0 && contourHeight != 1 ? (byte)1 : (byte)0;
        clippedRows = above != 0 ? unchecked((byte)(255 - (byte)top + (dy >= 0 ? dy + 1 : 1))) : (byte)0;
        curveRadius = 0;
        int size = unchecked((sbyte)(contourHeight - 6));
        if (size < 1)
        {
            contourHeight = 1; shutter = unchecked((byte)(shutter + 24));
            if (shutter == 240) top = 232;
        }
        else contourHeight = (byte)size;
        // $87:A94B runs before publication. Phase two enables the gate
        // without recomputing these edges. Phase four rasterizes again.
        Rasterize();
    }

    private void Rasterize()
    {
        int row = 0, lut = 0; byte remaining = (byte)X1HotarionData.Read(0x86D136, true);
        if (above == 0)
        {
            do
            {
                Store(row, 255); Store(row + 1, 255); Store(255 + row, 0); Store(256 + row, 0); row += 2;
            } while (row < (ushort)top);
            if (row >= 232) { Publish(); return; }
        }
        int count = contourHeight == 0 ? 256 : contourHeight;
        for (int guard = 0; guard < 512; guard++)
        {
            if (above != 0 && clippedRows != 0 && --clippedRows == 0) row = 0;
            byte left = Right ? shutter : unchecked((byte)(vertex + curveRadius));
            byte right = Right ? unchecked((byte)(vertex - curveRadius)) : unchecked((byte)(255 - shutter));
            Store(row, left); Store(255 + row, right);
            if (!Closing)
            {
                if (remaining != 0) remaining--;
                else
                {
                    remaining = (byte)X1HotarionData.Read(0x86D136 + lut++, true);
                    if (unchecked((sbyte)(remaining - 5)) >= 0) { remaining -= 5; curveRadius++; } else curveRadius--;
                }
            }
            row++;
            count = unchecked((byte)(count - 1));
            if (count != 0 || clippedRows != 0) continue;
            do
            {
                Store(row, 255); Store(row + 1, 255); Store(255 + row, 0); Store(256 + row, 0); row += 2;
            } while (row < 232);
            Publish(); return;
        }
        throw new InvalidOperationException("Hotarion window scan did not terminate.");
    }
    private void Store(int index, byte value) { if ((uint)index < windowMemory.Length) windowMemory[index] = value; }
    private void Publish() { Array.Copy(windowMemory, Left, Left.Length); Array.Copy(windowMemory, 255, RightEdge, 0, RightEdge.Length); }
    private static int Wrap(int value) => value & 0xFFFFFF;
}

[XSharp.Serialization.Serializable]
public sealed class X1HotarionTrailControl
{
    private int x, y;
    private short upward;
    private byte lifetime;
    private bool draw = true;
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public Vector Origin => new(FixedSingle.FromSubpixels((x << 8) >> 8), FixedSingle.FromSubpixels((y << 8) >> 8));
    public Vector Velocity => new(0, FixedSingle.FromSubpixels(-upward));
    public NativeSpriteAnimation Animation { get; } = new();
    public void Initialize(Vector origin)
    {
        x = Wrap(origin.X.RawValue >> 8); y = Wrap(origin.Y.RawValue >> 8); upward = 256;
        lifetime = 30; Alive = true; Visible = false; draw = true;
        Animation.Set(X1HotarionData.AnimationTable, 1, X1HotarionData.Read);
    }
    public void Advance(int cx, int cy, int width = 256, int height = 224)
    {
        if (!Alive) return;
        if (--lifetime == 0) { Alive = Visible = false; return; }
        Animation.Advance(X1HotarionData.AnimationTable & 0xFF0000, X1HotarionData.Read);
        upward = unchecked((short)(upward - 16)); y = Wrap(y - upward); draw = !draw;
        Visible = draw && (ushort)((x >> 8) - cx + 32) < width + 64 && (ushort)((y >> 8) - cy + 16) < height + 32;
        if (draw && !Visible) Alive = false;
    }
    private static int Wrap(int value) => value & 0xFFFFFF;
}
