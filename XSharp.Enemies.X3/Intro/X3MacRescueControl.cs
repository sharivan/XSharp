using XSharp.Enemies.Common.Native;
using XSharp.Engine.Collision;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Stage 00's fixed slot from $03:AD26. The stage event wakes
/// this record after the linked hanger retires. The pilot exchanges only
/// integer positions with the captive, preserving each actor's fraction.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X3MacRescueControl
{
    internal enum Stage
    {
        Hanging = 2, Approach = 4, Fall = 6, Landed = 8, Swap = 10,
        Message = 12, Prepare = 14, Depart = 16
    }

    private static readonly Box TerrainBox = ((0, -1), (-6, -17), (6, 17));
    private NativeSpriteAnimation animation = new();
    private int speed;
    internal Stage Phase { get; private set; }
    internal Vector Origin { get; private set; }
    internal bool Submitted { get; private set; }
    internal bool Retired { get; private set; }
    internal int Pose => animation.Frame;
    internal int Flags => animation.Flags;
    internal int Remaining => animation.Remaining;
    internal bool Zero => Phase >= Stage.Message;
    internal bool Speak { get; private set; }
    internal bool StartWalk { get; private set; }
    internal delegate bool RestorePilot(ref Vector position);

    internal void Start(Vector origin, Func<int, bool, int> read)
    {
        Phase = Stage.Hanging;
        Origin = origin;
        Submitted = true;
        animation.Set(X3MacCaptureControl.HeroScripts, 0x7B, read);
    }

    internal void Wake()
    {
        if (Phase == Stage.Hanging) Phase = Stage.Approach;
    }

    internal void Advance(Vector camera, Layout layout, bool stationary, bool printing, bool mouthOpen,
        RestorePilot swap, Func<int, bool, int> readX, Func<int, bool, int> readZero)
    {
        StartWalk = Speak = false;
        if (Retired) return;
        switch (Phase)
        {
            case Stage.Hanging:
                if ((Flags & 128) == 0) animation.Advance(0x3F0000, readX);
                break;
            case Stage.Approach:
                StartWalk = true;
                Phase = Stage.Fall;
                animation.Set(X3MacCaptureControl.HeroScripts, 0x57, readX);
                break;
            case Stage.Fall:
                // $02:D6F8 integrates the new speed before $03:BAF6
                // limits the stored Q8 value for the next visit.
                speed += 64;
                var step = X3ProjectileTerrain.ProbeBothAxes(layout, Origin, (0, FixedSingle.FromSubpixels(speed)),
                    TerrainBox, 8);
                speed = System.Math.Min(speed, 0x580);
                Origin = step.Position;
                if ((step.Flags & 4) == 0) break;
                Phase = Stage.Landed;
                animation.Set(X3MacCaptureControl.HeroScripts, 0x50, readX);
                break;
            case Stage.Landed:
                if (stationary) Phase = Stage.Swap;
                break;
            case Stage.Swap:
                var position = Origin;
                if (!swap(ref position)) return;
                Origin = position;
                Phase = Stage.Message;
                Speak = true;
                animation.Set(X3ZeroPoseControl.Scripts, 0x87, readZero);
                break;
            case Stage.Message:
                if (printing)
                {
                    if (mouthOpen || Flags != 0) animation.Advance(0x3F0000, readZero);
                    break;
                }
                Phase = Stage.Prepare;
                animation.Set(X3ZeroPoseControl.Scripts, 0x7F, readZero);
                break;
            case Stage.Prepare:
                if ((Flags & 128) == 0)
                {
                    animation.Advance(0x3F0000, readZero);
                    break;
                }
                Phase = Stage.Depart;
                animation.Set(X3ZeroPoseControl.Scripts, 0x7D, readZero);
                break;
            case Stage.Depart:
                Origin -= new Vector(0, FixedSingle.FromSubpixels(0xAA6));
                // $03:AEBA tests the previous submission after moving.
                if (!Submitted) Retired = true;
                break;
        }
        Submitted = !Retired && X3MacShotControl.InView(Origin, camera);
    }
}
