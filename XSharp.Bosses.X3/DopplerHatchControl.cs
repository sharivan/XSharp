using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>$01:DCC7. The ascending panel skips both opening patches.
/// Its animation starts only after the previous camera pass reached the
/// requested limit. The foreground closes before the floor wait.</summary>
[XSharp.Serialization.Serializable]
public sealed class DopplerHatchControl
{
    public enum Stage : byte { Setup, Waiting = 2, Start = 4, Rising = 6, Closing = 8, Support = 10, Done }
    public enum Signal { None, Lock, RequestCamera, Move, Close, Patch, Release }
    public const int Scripts = 0x3FAB6A;
    public const int ScriptLength = 0x3FAC44 - Scripts;
    // $01:DDC3 writes the same destination to both Y limits.
    public const int Top = 0x0A00;
    public static FixedSingle Step => FixedSingle.FromSubpixels(-192);
    private NativeSpriteAnimation pose = new();
    private int closureRemaining;
    public Stage Phase { get; private set; }
    public int Image => pose.Frame;
    public int Flags => pose.Flags;
    public int Remaining => pose.Remaining;
    public bool Closed => Phase >= Stage.Support;
    public bool Held => Phase is >= Stage.Start and <= Stage.Closing;
    public bool Submitted { get; private set; }

    public static bool Touches(Vector origin, Box player)
    {
        // $06:D515, $04:CC5D. A missing player descriptor is not a point.
        if (player == Box.EMPTY_BOX) return false;
        int x = origin.X.Floor(), y = origin.Y.Floor();
        var body = player.RoundOriginToFloor();
        return body.Right >= x - 12 && body.Left <= x + 12 &&
            body.Bottom >= y - 13 && body.Top <= y + 13;
    }

    public Signal Advance(bool contact, int cameraY, bool grounded, Func<int, bool, int>? read)
    {
        Submitted = false;
        switch (Phase)
        {
            case Stage.Setup:
                Phase = Stage.Waiting;
                if (read != null) pose.Set(Scripts, 2, read);
                break;
            case Stage.Waiting:
                if (contact)
                {
                    Phase = Stage.Start;
                    return Signal.Lock;
                }
                break;
            case Stage.Start:
                Phase = Stage.Rising;
                return Signal.RequestCamera;
            case Stage.Rising:
                // $01:DDCF integrates once before comparing the two Y words.
                if (cameraY != Top) return Signal.Move;
                if (read != null) pose.Set(Scripts, 3, read);
                else closureRemaining = 82; // Length before the closing marker in a host without the art bank.
                Phase = Stage.Closing;
                return Signal.Close;
            case Stage.Closing:
                if (read != null) pose.Advance(0x3F0000, read);
                if (read == null ? --closureRemaining == 0 : (pose.Flags & 128) != 0)
                {
                    Phase = Stage.Support;
                    return Signal.Patch;
                }
                Submitted = read != null;
                break;
            case Stage.Support:
                if (grounded)
                {
                    Phase = Stage.Done;
                    return Signal.Release;
                }
                break;
        }
        return Signal.None;
    }
}
