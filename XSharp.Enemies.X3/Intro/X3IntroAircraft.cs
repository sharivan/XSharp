using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Aircraft $14 ($07:BB2A). Each record has an independent
/// launch delay, horizontal pass and offscreen retirement.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X3IntroAircraft
{
    private static readonly int[] OffsetX = [-40, -40, -40, 176];
    private static readonly int[] OffsetY = [112, 176, 64, 0];
    private static readonly int[] Delay = [10, 120, 180, 300];
    private static readonly int[] Travel = [255, 255, 255, 1];
    private static readonly int[] Horizontal = [0x400, 0x300, 0x280, -0x100];

    private readonly int type;
    private int x, y, vertical, timer, distance, animation;
    internal bool Active { get; private set; }
    internal bool Visible { get; private set; }
    internal bool Falling => distance == 0;
    internal int VerticalFraction => y & 255;
    internal int Pose => (type is 1 or 2 ? 6 : 0) + animation / 2;
    internal Vector Origin => X3IntroControl.Point(x, y);
    internal Vector Speed => X3IntroControl.Point(Horizontal[type], -vertical);

    internal X3IntroAircraft(int type)
    {
        this.type = type;
        timer = Delay[type];
        distance = Travel[type];
    }

    internal void Advance(bool launch, int cameraX, int cameraY)
    {
        if (launch)
        {
            Active = true;
            return;
        }
        if (!Active) return;
        if (timer > 0)
        {
            if (--timer == 0)
            {
                x = (cameraX + OffsetX[type]) << 8;
                y = (cameraY + OffsetY[type]) << 8;
            }
            return;
        }
        if (distance > 0)
            distance--;
        else
        {
            if (!Visible)
            {
                Active = false;
                return;
            }
            vertical = System.Math.Max(vertical, -0x580) - 0x20;
            y -= vertical;
        }
        x += Horizontal[type];
        animation = (animation + 1) % 12;
        Visible = InView(x >> 8, y >> 8, cameraX, cameraY);
    }

    internal static bool InView(int x, int y, int cameraX, int cameraY) =>
        (uint)(x - cameraX + 96) < 448 && (uint)(y - cameraY + 80) < 384;
}
