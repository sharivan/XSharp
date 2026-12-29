using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>X2 USA stage 07, type 3 event 3E at 01:CA9A. One call per admitted actor update.</summary>
[XSharp.Serialization.Serializable]
public sealed class OverdriveRocketControl
{
    public enum State
    {
        WaitingForPlayer, Preparing, WaitingForBoarding, Countdown, Accelerating,
        Braking, Whitening, Falling, Clearing, Removing, Finished
    }

    // Top contacts from the two solid tests, in order, before the platform moves.
    public readonly record struct Input(
        int PlayerX, int PlayerY, int CameraLeft, int LogicCounter,
        bool OnLaunchPad = false, bool OnNose = false);

    public struct Output
    {
        public bool Activate, FixCameraLeft, BeginCountdown, Launch;
        public bool Transfer, ReleasePlayer, RestoreScreen, Remove;
        public bool FaceRight, Shake, Explosion, ExplosionSound;
        public int Sound, ShakeFrames, BackgroundDeltaY, CarryY;
        public Vector PlayerDestination, CameraDestination;
    }

    public static Vector CameraMinimum => new(6048, 0);
    public static Vector CameraMaximum => new(7680, 792);

    public State Mode { get; private set; }
    public int Timer { get; private set; }
    public int WhiteLevel { get; private set; }
    internal bool AdditiveLight => WhiteLevel != 0 || Mode == State.Whitening && whiteStep != 0;
    public int Upward { get; private set; }
    public bool Visible => Mode is State.WaitingForBoarding or State.Countdown
        or State.Accelerating or State.Braking or State.Whitening;
    public bool Finished => Mode == State.Finished;
    public Vector Origin => new(FixedSingle.FromRawValue(x << 8), FixedSingle.FromRawValue(y << 8));
    public Vector Velocity => new(0, FixedSingle.FromSubpixels(-Upward));

    private int x, y, whiteStep;

    public void Initialize(Vector origin)
    {
        x = origin.X.RawValue >> 8;
        y = origin.Y.RawValue >> 8;
        Timer = WhiteLevel = Upward = whiteStep = 0;
        Mode = State.WaitingForPlayer;
    }

    public Output Advance(Input input)
    {
        Output output = default;
        switch (Mode)
        {
            case State.WaitingForPlayer:
                if (input.PlayerX < 7424) break;
                output.Activate = true;
                x = 7808 << 8;
                y = 4992 << 8;
                Timer = 33;
                Mode = State.Preparing;
                break;

            case State.Preparing:
                if (--Timer == 0) Mode = State.WaitingForBoarding;
                break;

            case State.WaitingForBoarding:
                output.FixCameraLeft = input.PlayerX > 7680;
                if (!input.OnLaunchPad) break;
                output.BeginCountdown = true;
                output.FaceRight = input.PlayerX < (x >> 8);
                Timer = 120;
                Shake(Timer, ref output);
                Mode = State.Countdown;
                break;

            case State.Countdown:
                if (--Timer == 0)
                {
                    output.Launch = true;
                    output.Sound = 0x79;
                    Mode = State.Accelerating;
                }
                else if ((Timer & 15) == 0)
                    output.Sound = 0x78;
                break;

            case State.Accelerating:
            case State.Braking:
                Ascend(input, ref output);
                break;

            case State.Whitening:
                output.BackgroundDeltaY = -8;
                Whiten(input, ref output);
                break;

            case State.Falling:
                output.BackgroundDeltaY = -8;
                if (input.PlayerY < 768) break;
                output.FaceRight = true;
                Mode = State.Clearing;
                break;

            case State.Clearing:
                output.BackgroundDeltaY = -8;
                if (--WhiteLevel != 0) break;
                output.RestoreScreen = true;
                Mode = State.Removing;
                break;

            case State.Removing:
                output.Remove = true;
                Mode = State.Finished;
                break;
        }
        return output;
    }

    private void Ascend(Input input, ref Output output)
    {
        int oldY = y >> 8;
        bool braking = Mode == State.Braking;

        // 00:D957 and 00:D919 integrate first. The cap only affects the next update.
        Upward += braking ? -0x10 : 0x10;
        y -= Upward;
        if (braking)
        {
            if (Upward < 0x400) Upward = 0x400;
            if ((y >> 8) < 2688) Mode = State.Whitening;
            RequestExplosion(input.LogicCounter, ref output);
        }
        else if (Upward > 0x900)
        {
            Upward = 0x900;
            Mode = State.Braking;
        }

        if (input.OnLaunchPad || input.OnNose) output.CarryY = (y >> 8) - oldY;
        if ((input.LogicCounter & 31) == 0) Shake(32, ref output);
        output.BackgroundDeltaY = -8;
    }

    private void Whiten(Input input, ref Output output)
    {
        // 01:CC42, CC5C and CC61 each consume a separate update.
        if (whiteStep == 0)
        {
            whiteStep = 2;
            Timer = 2;
            return;
        }
        if (whiteStep == 2)
        {
            whiteStep = 4;
            return;
        }
        if (--Timer == 0)
        {
            Timer = 2;
            if (++WhiteLevel == 31)
            {
                output.Transfer = true;
                // Release the platform attachment here so the player can fall to the arena.
                output.ReleasePlayer = true;
                output.CameraDestination = new Vector(5984, 0);
                output.PlayerDestination = new Vector((5984 + input.PlayerX - input.CameraLeft) & 0xFFFF, 96);
                Mode = State.Falling;
            }
        }

        // $01:CC63 and $01:CC77 both branch to $01:CCD7, also reached after transfer.
        RequestExplosion(input.LogicCounter, ref output);
    }

    private static void Shake(int frames, ref Output output)
    {
        output.Shake = true;
        output.ShakeFrames = frames;
    }

    // 08:E10B uses the global logic counter. Randomized sound and placement belong to the host.
    private static void RequestExplosion(int counter, ref Output output)
    {
        output.ExplosionSound = (counter & 15) == 0;
        output.Explosion = (counter & 3) == 0;
    }
}
