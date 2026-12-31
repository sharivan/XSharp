using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Boss = XSharp.Bosses.X2.OverdriveOstrichControl;

namespace XSharp.Bosses.X2;

/// <summary>
/// Overdrive Ostrich's linked roles 04 and 02. Advance once per admitted runner
/// update and deliver the non-null result to the body's next mailbox read.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed class OverdriveRunnerControl
{
    public enum Phase { Idle, Setup, Delay, Run, Transfer, Anticipation, Jump, Wait, Finished }

    public Phase Mode { get; private set; }
    public bool Active => Mode is not (Phase.Idle or Phase.Finished);
    internal Boss.Handoff? CompletedHandoff => Mode == Phase.Finished ? new(x, Y, Right) : null;
    public bool Visible { get; private set; }
    public bool Right { get; private set; }
    public Vector Origin => new(x, FixedSingle.FromRawValue(y256 << 8));
    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    public int Timer { get; private set; }
    public int Group { get; private set; }
    public int Script { get; private set; }
    public int Frame { get; private set; }
    public int Remaining { get; private set; }
    public int Flags { get; private set; }
    public int Scale { get; private set; }
    public int Sound { get; private set; }
    public bool Dust { get; private set; }
    public Vector DustOrigin => new(dustX, dustY);

    // Role 04 stays at its final frame while role 02 starts its animation.
    public bool TrailVisible { get; private set; }
    public Vector TrailOrigin => new(trailX, trailY);
    public int TrailFrame { get; private set; }
    public int TrailTicks { get; private set; }

    private bool opening;
    private int x, y256, track, previousCamera;
    private int dustX, dustY, trailX, trailY;
    private int Y => y256 >> 8;

    public void Initialize(Boss.Output request)
    {
        opening = request.Spawn switch
        {
            Boss.Emission.OpeningRunner => true,
            Boss.Emission.ReturningRunner => false,
            _ => throw new ArgumentException("Expected an Ostrich runner emission.", nameof(request))
        };
        x = request.SpawnOrigin.X.Floor();
        y256 = request.SpawnOrigin.Y.Floor() << 8;
        Right = request.SpawnRight;
        Horizontal = Upward = Timer = previousCamera = track = 0;
        Group = Script = Frame = Remaining = Flags = Scale = Sound = 0;
        TrailTicks = TrailFrame = trailX = trailY = dustX = dustY = 0;
        Dust = Visible = TrailVisible = false;
        Mode = Phase.Setup;
    }

    /// <param name="input">Player, camera and logic counter for this update.</param>
    /// <param name="admitChildImmediately">Set on the transfer update if the
    /// allocated role 02 slot is still due in the current object pass.</param>
    public Boss.Handoff? Advance(Boss.Input input, bool admitChildImmediately = false)
    {
        Sound = 0;
        Dust = false;
        if (!Active) return null;

        if (TrailTicks > 0)
            TrailVisible = --TrailTicks > 0 && InWindow(trailX, trailY, input);

        switch (Mode)
        {
            case Phase.Setup:
                // 08:F160. Spawn direction is replaced by the signed player comparison.
                Right = unchecked((short)(input.PlayerX - x)) >= 0;
                Horizontal = Right ? 0x800 : -0x800;
                y256 = (input.CameraTop + 134) << 8;
                Group = 0x4B;
                Script = 4;
                Frame = 21;
                Remaining = 4;
                Timer = opening ? 1 : 120;
                Mode = Phase.Delay;
                goto case Phase.Delay;
            case Phase.Delay:
                if (--Timer != 0) break;
                previousCamera = input.CameraLeft;
                track = unchecked((ushort)(previousCamera + (Right ? 0 : 1024)));
                Mode = Phase.Run;
                break;
            case Phase.Run:
                Run(input, admitChildImmediately);
                break;
            case Phase.Transfer:
                StartJumpActor(input);
                break;
            case Phase.Anticipation:
                Anticipate(input);
                break;
            case Phase.Jump:
                // 08:F36E tests the previous 00:D859 result before moving.
                Scale = System.Math.Max(0x1000, Scale - 0x180);
                if (!Visible)
                {
                    Timer = 30;
                    Mode = Phase.Wait;
                    break;
                }
                Project(input.CameraLeft, signed: false);
                Upward = unchecked((short)(Upward - 0x10));
                y256 = unchecked(y256 - Upward);
                if (--Remaining == 0) Remaining = 16;
                Visible = InWindow(x, Y, input);
                break;
            case Phase.Wait:
                if (--Timer != 0) break;
                Mode = Phase.Finished;
                return new Boss.Handoff(x, Y, Right);
        }
        return null;
    }

    // 08:F1F9. The projection uses the travelling coordinate before the
    // ordinary movement routine adds another +/-8 to the displayed X.
    private void Run(Boss.Input input, bool admitChildImmediately)
    {
        track = unchecked((ushort)(track + (Horizontal >> 8)));
        Project(input.CameraLeft, signed: true);
        if ((input.LogicCounter & 3) == 0)
        {
            Dust = true;
            dustX = x;
            dustY = Y + 8;
        }
        x = unchecked((short)(x + (Horizontal >> 8)));
        bool passed = unchecked((short)(x - input.PlayerX)) >= 0;
        bool transfer = opening
            ? unchecked((short)(input.CameraLeft + 184 - x)) < 0
            : passed == Right;

        if (--Remaining == 0)
        {
            Remaining = 4;
            Frame = Frame == 26 ? 21 : Frame + 1;
            Flags = Frame == 26 ? 128 : 0;
        }
        Visible = InWindow(x, Y, input);
        if (!transfer) return;
        trailX = x;
        trailY = Y;
        TrailFrame = Frame;
        TrailTicks = 3;
        Mode = Phase.Transfer;
        if (admitChildImmediately) StartJumpActor(input);
    }

    // 08:F2C9. The departing actor retains its own three-update countdown.
    private void StartJumpActor(Boss.Input input)
    {
        TrailVisible = TrailTicks > 0 && InWindow(trailX, trailY, input);
        Mode = Phase.Anticipation;
        Visible = false;
        Group = 0x4A;
        Frame = Flags = Script = Horizontal = 0;
        Remaining = 6;
        Timer = 2;
        Upward = 0x600;
        Scale = 0x2A00;
    }

    // 08:F321 checks the terminal flag before decrementing the duration.
    private void Anticipate(Boss.Input input)
    {
        if ((Flags & 128) != 0)
        {
            Mode = Phase.Jump;
            Script = 1;
            Frame = 3;
            Remaining = 16;
            Sound = 0x73;
        }
        Project(input.CameraLeft, signed: false);
        if (--Remaining == 0)
        {
            if (Frame < 2)
            {
                Frame++;
                Remaining = Frame == 1 ? 6 : 9;
            }
            else
            {
                Remaining = 1;
                Flags = 128;
            }
        }
        if (Timer > 0) Timer--;
        else Visible = InWindow(x, Y, input);
    }

    // 7F:CD98 and 7F:CD9A. Role 04 sign-extends its two shifts. Role 02
    // uses two logical shifts and retains the previous role's track.
    private void Project(int camera, bool signed)
    {
        track = unchecked((ushort)(track + previousCamera - camera));
        previousCamera = camera;
        int offset = unchecked((ushort)(track - camera));
        if (signed) offset = unchecked((short)offset);
        x = unchecked((short)(camera + (offset >> 2)));
    }

    private static bool InWindow(int px, int py, Boss.Input input) =>
        unchecked((ushort)(px - input.CameraLeft + 32)) < 320 &&
        unchecked((ushort)(py - input.CameraTop + 16)) < 256;
}
