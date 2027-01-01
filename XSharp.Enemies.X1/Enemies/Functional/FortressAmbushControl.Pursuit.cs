using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal sealed partial class FortressAmbushControl
{
    private static readonly Pose Run = new(0xC810, 0, (3, 0), (3, 1), (3, 2), (3, 3));
    private static readonly Pose Stand = new(0xC81E, 0, (96, 4), (4, 5));
    private static readonly Pose Talk = new(0xC826, 0,
        (6, 4), (6, 6), (6, 4), (6, 6), (6, 4), (6, 6), (6, 4), (6, 5), (6, 6), (6, 4), (6, 6));
    private static readonly Pose Land = new(0xC909, 0, (1, 16), (1, 15), (1, 14), (1, 13), (1, 12), (1, 4), (1, 4));
    private static readonly Pose Fall = new(0xC920, 0, (20, 17));

    // $88:D238..D351. The small effect calls $82:8321 after the enemy pass.
    // Its 60-visit delay and this actor's conversation run independently.
    internal StoryRequest Pursue(Window window, Func<X1TerrainSample, byte> read)
    {
        if (Phase == 4)
        {
            Phase = 0;
            return default;
        }
        var previous = Origin;
        StoryRequest request = default;
        switch (Action, Step)
        {
            case (0, 0):
                Step = 2;
                Upward = -2048;
                Select(14);
                break;
            case (0, 2):
                if ((Contact & 4) != 0)
                {
                    Step = 4;
                    Select(13);
                }
                Move(0);
                break;
            case (0, 4):
                if ((Flags & 128) != 0)
                {
                    Action = 2;
                    Step = 0;
                }
                Tick();
                break;
            case (2, 0):
                LastMouth = window.Mouth;
                Step = 2;
                Select(2);
                request = new(Message: 0x15, Portrait: 8);
                break;
            case (2, 2):
                Mouth(window, 1, 2, 1, closingStep: 4);
                break;
            case (2, 4):
                if (!window.Printing)
                {
                    Action = 4;
                    Step = 0;
                }
                break;
            case (4, 0):
                Step = 2;
                Horizontal = 1024;
                Delay = 80;
                Select(1);
                break;
            case (4, 2):
                if (--Delay == 0)
                {
                    Step = 4;
                    Select(0);
                }
                break;
            case (4, 4):
                if (Origin.X >= 2320)
                {
                    Phase = 4;
                    request = new(Release: true);
                }
                Origin += (4, 0);
                Tick();
                break;
        }
        if (Action != 4 || Step == 0) Terrain(previous, true, read);
        return request;
    }
}
