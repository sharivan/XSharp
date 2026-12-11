using System;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X1;

/// <summary>X1 USA87:A9DF..ABA2. Native climb and retained extension branches.
/// Collision queries receive signed native point offsets in world pixel coordinates.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1LadderYadderControl
{
    private int x, y;
    private ushort homeX;
    public byte Phase { get; private set; }
    public byte Subphase { get; private set; }
    public byte TurnWait { get; private set; }
    public byte HoldWait { get; private set; }
    public byte ReturnWait { get; private set; }
    public byte Attributes { get; private set; }
    public short Upward { get; private set; }
    public bool Right => (Attributes & 0x40) != 0;
    public bool Interactive => (Animation.Flags & 0x40) == 0;
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(0, FixedSingle.FromSubpixels(-Upward));
    public Box Hitbox => new(-7, -12, 14, 24);
    public NativeSpriteAnimation Animation { get; } = new();

    public bool OutsideCamera(int left, int top, int width = 256, int height = 224)
        => (ushort)((x >> 8) - left + 64) >= width + 128 || (ushort)((y >> 8) - top + 64) >= height + 128;
    public bool VisibleInCamera(int left, int top, int width = 256, int height = 224)
        => (ushort)((x >> 8) - left + 32) < width + 64 && (ushort)((y >> 8) - top + 16) < height + 32;

    public void Initialize(Vector origin)
    {
        x = Wrap(origin.X.RawValue >> 8); y = Wrap(origin.Y.RawValue >> 8);
        homeX = (ushort)(x >> 8);
        Phase = Subphase = HoldWait = ReturnWait = Attributes = 0;
        TurnWait = 32; Upward = 0;
        Select(0);
    }

    public void Advance(Func<ushort, ushort, byte> terrain)
    {
        switch (Phase)
        {
            case 0:
                if (Subphase == 0)
                {
                    Subphase = 2; HoldWait = 32; Attributes = 0x30;
                    SetIntegerX(homeX); Upward = 256; Select(0);
                }
                if (Subphase == 2) { Hold(); break; }
                Climb(terrain, false);
                break;
            case 2:
                // Retained source branch. The standard climb never assigns Phase=2;
                // no proximity-based transition is invented by this adaptation.
                Extend(false);
                break;
            case 4:
                if (Subphase == 0)
                {
                    Subphase = 2; SetIntegerX(homeX); ReturnWait = 60;
                    Attributes = 0x40; HoldWait = 32; Select(2);
                }
                if (Subphase == 2) { Hold(); break; }
                Climb(terrain, true);
                break;
            case 6:
                Extend(true);
                break;
        }
    }

    private void Hold()
    {
        if (--HoldWait == 0) Subphase = 4;
    }

    private void Climb(Func<ushort, ushort, byte> terrain, bool returning)
    {
        if (returning && --ReturnWait == 0) { Transition(6); return; }
        if (--TurnWait == 0)
        {
            TurnWait = HoldWait = 32; Subphase = 2;
            Upward = unchecked((short)-Upward);
            return;
        }
        // $29 is initialized to zero. $2A probes sixteen pixels ahead vertically.
        int offset = Upward < 0 ? 16 : -16;
        if (terrain((ushort)(x >> 8), unchecked((ushort)((y >> 8) + offset))) != 0x12)
        {
            Upward = unchecked((short)-Upward); TurnWait = 32;
        }
        y = Wrap(y - Upward);
        Animate();
    }

    private void Extend(bool returning)
    {
        if (Subphase == 0) { Subphase = 1; Select(returning ? 3 : 1); }
        Animate();
        byte flags = Animation.Flags;
        if ((flags & 0x80) != 0) { Transition(returning ? (byte)0 : (byte)4); return; }
        int index = flags & 15;
        if (returning && index == 0) Attributes = 0x70;
        else if (!returning && index == 2) Attributes = 0;
        int offset = X1LadderYadderData.Read(0x86D173 + index, true);
        SetIntegerX(unchecked((ushort)(homeX + (returning ? -offset : offset))));
    }

    private void Transition(byte phase) { Phase = phase; Subphase = 0; }
    private void SetIntegerX(ushort pixel) => x = (pixel << 8) | (x & 255);
    private static int Wrap(int value) => value & 0xFFFFFF;
    private void Select(int selector) => Animation.Set(X1LadderYadderData.AnimationTable, selector, X1LadderYadderData.Read);
    private void Animate() => Animation.Advance(0xAF0000, X1LadderYadderData.Read);
}
