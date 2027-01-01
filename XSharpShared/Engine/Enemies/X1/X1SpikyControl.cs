using System;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X1;

/// <summary>X1 USA82:9BCB..9F4A. Shell, slope, wall-hop and exposed-wheel
/// controllers. Terrain and signed8.8 motion are independent of the host.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1SpikyControl
{
    private int x, y;
    private short savedHorizontal;
    private byte accelerationX, slopeMode, previousSlope;
    private bool accelerateRight;
    private sbyte probeX, probeY;
    public byte Phase { get; private set; }
    public byte Subphase { get; private set; }
    public byte SlopePhase { get; private set; }
    public byte Grade { get; private set; }
    public byte Contact { get; private set; }
    public byte Below { get; private set; }
    public byte Side { get; private set; }
    public byte Airborne { get; private set; }
    public byte Gravity { get; private set; }
    public byte DeathCounter { get; private set; }
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public bool Right { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public bool Destruction { get; private set; }
    public bool SuppressDrop { get; private set; }
    public bool Bare => Phase == 4;
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    public NativeSpriteAnimation Animation { get; } = new();
    public static X1TerrainCollider Collider => new(0, 3, 13, 16, 13);

    public void Initialize(Vector origin, Vector target, Func<X1TerrainSample, byte> sample, bool presetRight = false,
        byte previousSide = 0)
    {
        x = Wrap(origin.X.RawValue >> 8); y = Wrap(origin.Y.RawValue >> 8);
        bool towardRight = (ushort) target.X.Floor() >= (ushort) origin.X.Floor();
        Right = presetRight || towardRight;
        Horizontal = (short) (towardRight ? 384 : -384); Upward = -1024; savedHorizontal = 384;
        Phase = 2; Subphase = SlopePhase = Grade = Contact = Below = Gravity = DeathCounter = 0;
        Side = previousSide;
        slopeMode = 6; previousSlope = accelerationX = 0; accelerateRight = false;
        Destruction = SuppressDrop = false; Alive = true; Visible = false; Airborne = 255;
        Terrain((ushort) (x >> 8), (ushort) (y >> 8), sample);
        Select(0);
        UpdateSlope();
    }
    public void ShedShell()
    {
        if (Bare) return;
        Phase = 4; Subphase = 0; DeathCounter = 0; Select(2);
    }
    public void BeginDestruction(byte delay = 1)
    {
        Phase = 4; DeathCounter = delay;
    }
    public void Advance(Func<X1TerrainSample, byte> sample)
    {
        if (!Alive) return;
        if (Bare) Exposed(sample);
        else
        {
            switch (Subphase)
            {
                case 0: Roll(sample); break;
                case 2: Slope(sample); Animate(); break;
                case 4:
                    MoveWithGravity(sample);
                    if ((Contact & 4) != 0)
                    {
                        Subphase = SlopePhase = 0; Select(0); Right = !Right;
                        Horizontal = unchecked((short) -savedHorizontal); Upward = -1024;
                    }
                    break;
            }
            Animate();
        }
        if (!Alive) return;
        UpdateSlope();
        // Native8490A0 reuses the last terrain offsets at the corrected origin.
        if (sample(new(0, (ushort) ((x >> 8) + probeX), (ushort) ((y >> 8) + probeY))) == 0x3F)
        {
            SuppressDrop = true; BeginDestruction();
        }
    }
    private void UpdateSlope()
    {
        // USA Rev 1 $82:9C2F runs after both the initialization and motion
        // handlers. A wheel placed on a slope enters it on its next update.
        Grade = ClassifySlope();
        if (!Bare && Grade < 4 && SlopePhase == 0) Subphase = 2;
    }
    private void Roll(Func<X1TerrainSample, byte> sample)
    {
        if (slopeMode is not (0 or 2)) Horizontal = (short) (Right ? 384 : -384);
        else if (!Right)
        {
            Horizontal = unchecked((short) (Horizontal + 4));
            if (unchecked((short) (Horizontal + 384)) >= 0) { slopeMode = 6; Horizontal = -384; }
        }
        else
        {
            Horizontal = unchecked((short) (Horizontal - 4));
            if (unchecked((short) (Horizontal - 384)) < 0) { slopeMode = 6; Horizontal = 384; }
        }
        MoveAndResolve(sample);
        SlopePhase = 0;
        if ((Contact & 3) != 0) Wall();
    }
    private void Wall()
    {
        if ((Contact & 4) == 0)
        {
            Right = !Right; Horizontal = unchecked((short) -savedHorizontal);
        }
        else
        {
            Subphase = 4; Select(1); Upward = 1536; savedHorizontal = Horizontal;
            Horizontal = 0; Gravity = 192;
        }
    }
    private void Slope(Func<X1TerrainSample, byte> sample)
    {
        if (SlopePhase == 0)
        {
            Gravity = 0; slopeMode = previousSlope = Grade;
            if (Grade < 4)
            {
                accelerationX = (byte) (Grade < 2 ? 4 : 3); SlopePhase = 2;
                accelerateRight = (Grade is 0 or 2) == Right;
                Select(Grade is 0 or 2 ? 3 : 6);
            }
            return;
        }
        // Source compares only the high byte, rather than clamping the word.
        if ((byte) (Horizontal >> 8) != 4)
        {
            if (Horizontal == 0) { Right = !Right; Select(3); }
            Horizontal = unchecked((short) (Horizontal + (accelerateRight ? accelerationX : -accelerationX)));
        }
        Move();
        byte grade = ClassifySlope(); // Uses the previous terrain result before the new query.
        if (grade >= 4) { Subphase = 0; Select(0); }
        else if (grade != previousSlope) SlopePhase = 0;
        ResolveAfterMove(sample);
        if ((Contact & 3) != 0) Wall();
    }
    private void Exposed(Func<X1TerrainSample, byte> sample)
    {
        if (DeathCounter != 0)
        {
            if (--DeathCounter == 0) { Alive = Visible = false; Destruction = true; }
            return;
        }
        if (Contact == 0 || Animation.Flags == 0x80) { DeathCounter = 3; return; }
        if (Animation.Flags == 1)
        {
            ushort oldX = (ushort) (x >> 8), oldY = (ushort) (y >> 8);
            if ((Contact & 4) != 4) { Gravity = 192; ApplyGravity(); Move(); }
            else Gravity = 0;
            Upward = unchecked((short) (Upward + (Right ? Gravity : -Gravity)));
            Horizontal = unchecked((short) (Horizontal + (Right ? -5 : 5)));
            Move(); Airborne = 1; Terrain(oldX, oldY, sample);
        }
        Animate();
    }
    private ushort previousX, previousY;
    private void Move()
    {
        previousX = (ushort) (x >> 8); previousY = (ushort) (y >> 8);
        x = Wrap(x + Horizontal); y = Wrap(y - Upward);
    }
    private void MoveAndResolve(Func<X1TerrainSample, byte> sample)
    {
        Move(); ResolveAfterMove(sample);
    }
    private void ResolveAfterMove(Func<X1TerrainSample, byte> sample)
    {
        Airborne = Bare ? (byte) 1 : (byte) 255;
        Terrain(previousX, previousY, sample);
    }
    private void Terrain(ushort oldX, ushort oldY, Func<X1TerrainSample, byte> sample)
    {
        var result = X1EnemyTerrain.Resolve(Origin, oldX, oldY, Upward, Gravity, Airborne, Right, Collider, sample, Below, Side);
        x = Wrap(result.Origin.X.RawValue >> 8); y = Wrap(result.Origin.Y.RawValue >> 8);
        Contact = result.Contact; Below = result.Below; Side = result.Side;
        Airborne = result.Airborne; Gravity = result.Gravity;
        probeX = result.ProbeOffsetX; probeY = result.ProbeOffsetY;
    }
    private void MoveWithGravity(Func<X1TerrainSample, byte> sample) { ApplyGravity(); MoveAndResolve(sample); }
    private void ApplyGravity() => Upward = unchecked((short) (Upward - Gravity));
    private byte ClassifySlope()
    {
        byte grade = Below == 0 ? (byte) 4 : unchecked((sbyte) (Below - 3)) < 0 ? (byte) 0 :
            unchecked((sbyte) (Below - 5)) < 0 ? (byte) 1 : unchecked((sbyte) (Below - 9)) < 0 ? (byte) 2 :
            unchecked((sbyte) (Below - 13)) < 0 ? (byte) 3 : (byte) 4;
        if (grade == 4) return (byte) (Horizontal == 0 ? Right ? 4 : 5 : Horizontal < 0 ? 5 : 4);
        return Horizontal == 0 ? Right ? X1SpikyData.ReverseGrade(grade) : grade : Horizontal < 0 ? grade : X1SpikyData.ReverseGrade(grade);
    }
    private static int Wrap(int value) => value & 0xFFFFFF;
    private void Select(int selector) => Animation.Set(X1SpikyData.AnimationTable, selector, X1SpikyData.Read);
    private void Animate() => Animation.Advance(0xAF0000, X1SpikyData.Read);
    public void UpdateViewport(int left, int top, int width = 256, int height = 224, bool retire = true)
    {
        if (retire && ((ushort) (Origin.X.Floor() - left + 64) >= width + 128 ||
                       (ushort) (Origin.Y.Floor() - top + 64) >= height + 128)) Alive = false;
        Visible = Alive && (ushort) (Origin.X.Floor() - left + 32) < width + 64 &&
            (ushort) (Origin.Y.Floor() - top + 16) < height + 32;
    }
}
