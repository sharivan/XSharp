using System;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X3 USA $01:A3CD and $01:B915. The host owns the player, slots and receiver lists.</summary>
[Serializable]
internal sealed class X3GravityWellControl
{
    internal readonly record struct Input(Vector Player, int Clock, int CameraX, int CameraY,
        int Width = 256, int Height = 224, bool TouchingPlayer = false,
        bool Casting = true, bool ReleaseMarker = false, bool HighArm = false,
        bool PendingReceiver = false);

    private X3WeaponAnimation animation = new();
    private int x, y;
    private short vx, vy;
    private ushort target;
    private byte effectClock;
    private int Sign => Right ? 1 : -1;
    public bool Right { get; private set; }
    public bool Charged { get; private set; }
    public byte Routine { get; private set; }
    public byte Phase { get; private set; }
    public int Timer { get; private set; }
    public bool Alive => Routine != 0;
    public bool Visible { get; private set; }
    public byte Image => animation.Frame;
    public byte? Sound { get; private set; }
    public byte CaptureDelay { get; private set; }
    public bool ParticleRequested { get; private set; }
    public int ParticleHalf => (effectClock >> 2) & 1;
    // Sign-extend the native 16.8 coordinates before FixedSingle conversion.
    private static int Signed(int coordinate) => (coordinate << 8) >> 8;
    public Vector Origin => new(FixedSingle.FromSubpixels(Signed(x)), FixedSingle.FromSubpixels(Signed(y)));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));

    internal void Begin(Vector origin, bool right, bool charged, Input input)
    {
        if (Alive) throw new InvalidOperationException("Gravity Well is already active.");
        x = (origin.X.RawValue >> 8) & 0xFFFFFF;
        y = (origin.Y.RawValue >> 8) & 0xFFFFFF;
        Right = right;
        Charged = charged;
        Routine = 2;
        Phase = effectClock = 0;
        Timer = charged ? 300 : 0;
        vx = (short)(charged ? 0 : Sign * 1024);
        vy = 0;
        target = unchecked((ushort)((x >> 8) + Sign * 64));
        animation.Set(15, charged ? (byte)4 : (byte)0);
        Visible = !charged && InView(input);
        ClearEvents();
    }

    private bool InView(Input input)
    {
        int dx = unchecked((short)((x >> 8) - input.CameraX));
        int dy = unchecked((short)((y >> 8) - input.CameraY));
        return dx >= -32 && dx < input.Width + 32 && dy >= -32 && dy < input.Height + 32;
    }

    private void ClearEvents()
    {
        Sound = null;
        CaptureDelay = 0;
        ParticleRequested = false;
    }

    internal void Step(Input input)
    {
        ClearEvents();
        if (Routine == 0) return;
        if (Routine == 10)
        {
            Visible = false;
            Routine = 0;
            return;
        }
        if (Charged) StepCharged(input);
        else StepOrdinary(input);
    }

    private void StepOrdinary(Input input)
    {
        switch (Phase)
        {
            case 0:
                animation.Advance();
                vx -= (short)(Sign * 32);
                Move();
                // $01:A469 moves before clamping. The ADC at A48B
                // retains carry from SBC, so the stop pixel is target + 1.
                if (Sign * vx < 256) vx = (short)(Sign * 256);
                if ((x >> 8) == target + 1)
                {
                    Phase = 2;
                    animation.Set(15, 1);
                    Sound = 0x38;
                }
                break;
            case 2:
            case 6:
                if (!animation.Marker || animation.Remaining != 1) animation.Advance();
                else if (Phase == 2)
                {
                    Phase = 4;
                    Timer = 180;
                    animation.Set(15, 2);
                }
                else
                {
                    Phase = 8;
                    animation.Set(15, 0);
                    Aim(input.Player);
                }
                break;
            case 4:
                if (!Visible || --Timer == 0)
                {
                    Phase = 6;
                    Sound = 0x39;
                    animation.Set(15, 3);
                }
                else
                {
                    CaptureDelay = 60;
                    animation.Advance();
                }
                break;
            case 8:
                if (input.TouchingPlayer) { Routine = 10; return; }
                if ((input.Clock & 3) == 0) Aim(input.Player);
                Move();
                animation.Advance();
                break;
        }
        Visible = InView(input);
    }

    private void Aim(Vector player)
    {
        int index = 2 * NativeAim32.Select((ushort)(x >> 8), (ushort)(y >> 8),
            unchecked((ushort)player.X.Floor()), unchecked((ushort)player.Y.Floor()),
            static i => X3GravityWellData.Octants[i]);
        vx = (short)(2 * X3GravityWellData.Speeds[index]);
        vy = (short)(2 * X3GravityWellData.Speeds[index + 1]);
    }

    private void Move()
    {
        x = (x + vx) & 0xFFFFFF;
        y = (y - vy) & 0xFFFFFF;
    }

    private void StepCharged(Input input)
    {
        switch (Phase)
        {
            case 0:
                if (!input.Casting) { Routine = 10; return; }
                if (!input.ReleaseMarker) return;
                x = (((input.Player.X.Floor() - Sign * 2) & 65535) << 8) | (x & 255);
                y = (((input.Player.Y.Floor() - (input.HighArm ? 44 : 36)) & 65535) << 8) | (y & 255);
                Phase = 2;
                Visible = true;
                break;
            case 2:
                vy = unchecked((short)(vy + 64));
                Move();
                if (!Visible) Phase = 4;
                else
                {
                    animation.Advance();
                    Visible = InView(input);
                }
                break;
            case 4:
                if (--Timer == 0)
                {
                    if (!input.PendingReceiver) { Routine = 10; return; }
                    Timer = 1;
                }
                CaptureDelay = 1;
                effectClock = unchecked((byte)(effectClock + 1));
                ParticleRequested = (effectClock & 3) == 0;
                break;
        }
    }
}
