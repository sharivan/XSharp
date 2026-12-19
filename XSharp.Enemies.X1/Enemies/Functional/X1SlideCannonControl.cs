using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

public enum X1SlideCannonPhase { Waiting, Sliding, Flashing, Firing }

/// <summary>One X1 $3F record. The gun and platform share a travel cycle, with independent clocks.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1SlideCannonControl
{
    private static readonly int[] FiringFrames = [2, 3, 4, 5, 4, 3];
    private bool platform;
    private bool reverseAfterWait;
    private bool outerStop;
    private int firingStep;

    public X1SlideCannonPhase Phase { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool FacesRight { get; private set; }
    public int Frame { get; private set; }
    public int Timer { get; private set; }

    private int RestFrame => platform ? 0 : 1;
    private int FlashFrame => platform ? 7 : 8;

    public void Initialize(Vector origin, bool facesRight, bool platform)
    {
        this.platform = platform;
        Origin = origin;
        FacesRight = facesRight;
        Velocity = (facesRight ? 1 : -1, 0);
        reverseAfterWait = outerStop = false;
        firingStep = 0;
        Wait(90);
    }

    private void Wait(int updates)
    {
        Phase = X1SlideCannonPhase.Waiting;
        Frame = RestFrame;
        Timer = updates;
    }

    /// <summary>Returns true only when the gun requests a laser, regardless of slot availability.</summary>
    public bool Advance()
    {
        switch (Phase)
        {
            case X1SlideCannonPhase.Waiting:
                if (--Timer == 0)
                {
                    if (reverseAfterWait)
                    {
                        Velocity = (-Velocity.X, 0);
                        reverseAfterWait = false;
                    }
                    Phase = X1SlideCannonPhase.Sliding;
                    Timer = 69;
                }
                break;

            case X1SlideCannonPhase.Sliding:
                // $87:B31F decrements before moving. The terminal update only changes the pose.
                if (--Timer != 0)
                    Origin += Velocity;
                else
                {
                    Phase = X1SlideCannonPhase.Flashing;
                    Timer = 3;
                    Frame = FlashFrame;
                }
                break;

            case X1SlideCannonPhase.Flashing:
                if (--Timer != 0)
                {
                    Frame = Timer == 2 ? RestFrame : FlashFrame;
                    break;
                }
                reverseAfterWait = true;
                outerStop = !outerStop;
                if (platform || !outerStop)
                {
                    Wait(outerStop ? 82 : 30);
                    break;
                }
                Phase = X1SlideCannonPhase.Firing;
                firingStep = 0;
                Frame = FiringFrames[0];
                Timer = 2;
                return true;

            case X1SlideCannonPhase.Firing:
                // $87:B3B0 checks the end flag before advancing the animation.
                // Selector 2 therefore spends 19 updates here, then 63 at rest.
                if (firingStep == FiringFrames.Length - 1)
                    Wait(63);
                else if (--Timer == 0)
                {
                    Frame = FiringFrames[++firingStep];
                    Timer = 4;
                }
                break;
        }
        return false;
    }
}
