using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Fixed actor $0CC8, dispatched from $03:A85C before X.
/// The landed countdown and the window's printing latch are independent.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X3IntroPartner
{
    internal enum Phase
    {
        Init, Jump = 2, Ride = 4, Dash = 6, Saber = 8, Fall = 10, Wait = 12,
        Talk = 14, Pause = 16, Leave = 18, Ascend = 20, Remove = 22
    }

    private static readonly int[] SaberTicks = [3, 3, 1, 2, 3, 3, 6, 16, 3, 3, 3];
    private static readonly int[] SaberImages = [7, 8, 9, 9, 10, 11, 12, 13, 11, 8, 7];
    private static readonly int[] Falling = [25, 100, 26, 27, 101];
    private int x, y, horizontal, vertical, timer, frame;
    internal bool Active { get; private set; }
    internal bool Visible { get; private set; }
    internal bool BeginDialogue { get; private set; }
    internal bool Speaking { get; set; }
    internal bool Slash { get; private set; }
    internal Phase State { get; private set; }
    internal int Group { get; private set; }
    internal int Pose { get; private set; }
    internal Vector Origin => X3IntroControl.Point(x, y);
    internal Vector Speed => X3IntroControl.Point(horizontal, -vertical);

    internal void Request() => Active = true;

    private void Move()
    {
        vertical -= 0x40;
        x += horizontal;
        y -= vertical;
    }

    private void AirLimit() => vertical = System.Math.Max(vertical, -0x580);

    internal void Advance(int cameraX, int cameraY, int endX, int carrierX, int carrierY,
        bool messageOpen, Func<int, int, int?> floor)
    {
        Slash = BeginDialogue = false;
        if (!Active) return;
        switch (State)
        {
            case Phase.Init:
                x = (cameraX + 256) << 8;
                y = (cameraY + 224) << 8;
                horizontal = -0x100;
                vertical = 0x700;
                State = Phase.Jump;
                Group = 0x4A;
                Pose = 24;
                return;
            case Phase.Jump:
                Move();
                if (vertical < 0 && (y >> 8) >= cameraY + 120)
                {
                    Pose = 39;
                    timer = 6;
                    State = Phase.Ride;
                }
                break;
            case Phase.Ride:
                x = ((carrierX + 24) << 8) | (x & 255);
                y = (carrierY << 8) | (y & 255);
                if (cameraX >= endX - 48)
                {
                    horizontal = 0x600;
                    vertical = 0x380;
                    timer = 4;
                    Pose = 42;
                    State = Phase.Dash;
                }
                else if (Pose < 41 && --timer == 0)
                {
                    Pose++;
                    timer = 6;
                }
                break;
            case Phase.Dash:
                Move();
                if (Pose == 43)
                {
                    horizontal = 0;
                    frame = 0;
                    timer = SaberTicks[frame];
                    State = Phase.Saber;
                    Group = 0x4B;
                    Pose = SaberImages[frame];
                }
                else if (--timer == 0)
                    Pose++;
                break;
            case Phase.Saber:
                Move();
                AirLimit();
                if (frame == SaberImages.Length - 1)
                {
                    State = Phase.Fall;
                    Group = 0x4A;
                    frame = 0;
                    timer = 4;
                    Pose = Falling[frame];
                }
                else
                {
                    Slash = frame == 2;
                    if (--timer == 0)
                    {
                        frame++;
                        timer = SaberTicks[frame];
                        Pose = SaberImages[frame];
                    }
                }
                break;
            case Phase.Fall:
                AirLimit();
                Move();
                if (floor(x >> 8, (y >> 8) + 26) is int ground)
                {
                    y = ((ground - 25) << 8) | (y & 255);
                    Pose = 0;
                    timer = 60;
                    State = Phase.Wait;
                }
                else if (--timer == 0)
                {
                    frame = frame == 4 ? 3 : frame + 1;
                    Pose = Falling[frame];
                    timer = 4;
                }
                break;
            case Phase.Wait:
                if (--timer == 0)
                {
                    BeginDialogue = true;
                    State = Phase.Talk;
                    timer = 60;
                    frame = 8;
                }
                break;
            case Phase.Talk:
                // $03:BAD1 advances $87 only while printing. The second
                // cell may finish during a pause, but the first one waits.
                if (!messageOpen)
                {
                    Pose = 0;
                    State = Phase.Pause;
                }
                else if ((Speaking || Pose == 99) && --frame == 0)
                {
                    Pose = Pose == 0 ? 99 : 0;
                    frame = 8;
                }
                break;
            case Phase.Pause:
                if (--timer == 0)
                {
                    Pose = 62;
                    timer = 7;
                    State = Phase.Leave;
                }
                break;
            case Phase.Leave:
                if (timer == 0)
                {
                    State = Phase.Ascend;
                    vertical = 0xAA6;
                    Pose = 60;
                }
                else
                    Pose = --timer >= 3 ? Pose + 1 : 61;
                break;
            case Phase.Ascend:
                y -= vertical;
                if (!Visible)
                {
                    State = Phase.Remove;
                    return;
                }
                break;
            case Phase.Remove:
                Active = false;
                return;
        }
        Visible = (uint)((x >> 8) - cameraX + 32) < 320 && (uint)((y >> 8) - cameraY + 32) < 288;
    }
}
