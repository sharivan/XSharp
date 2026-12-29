using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

internal enum BlastStage { Charge, Bloom, Pulse, Spark, Expand, Arm, Fly, Stop }

/// <summary>The primary and secondary travel through independent projectile slots.</summary>
[XSharp.Serialization.Serializable]
internal sealed class DRexBlast : DRexMotion
{
    internal DRexPhase Phase { get; private set; }
    internal BlastStage Stage { get; private set; }
    internal bool Entered { get; private set; }
    internal bool Secondary { get; private set; }
    internal bool Emit { get; private set; }
    internal bool Launch { get; private set; }
    internal int Radius { get; private set; }
    internal int Lift { get; private set; }
    internal int Delay { get; private set; }
    internal DRexAnimation Animation;

    internal void Place(Vector origin, bool secondary, DRexBlast? previous = null)
    {
        Set(origin);
        Secondary = secondary;
        if (previous == null) return;
        // A released record keeps its velocities and current image.
        // The release service clears the script flags independently.
        Horizontal = previous.Horizontal;
        Upward = previous.Upward;
        Radius = previous.Radius;
        Lift = previous.Lift;
        Animation = previous.Animation;
        Animation.ClearMarker();
    }

    private void Next()
    {
        Entered = false;
        Stage++;
    }

    internal void Advance(int left, int playerY, bool cancel)
    {
        Emit = Launch = false;
        if (Phase == DRexPhase.Setup)
        {
            Phase = DRexPhase.Active;
            Stage = Secondary ? BlastStage.Pulse : BlastStage.Charge;
            return;
        }
        if (Phase != DRexPhase.Active)
        {
            Phase = DRexPhase.Gone;
            return;
        }

        if (!Entered)
        {
            Entered = true;
            Enter(playerY);
        }
        else if (Stage == BlastStage.Fly)
        {
            if (PixelsX <= left)
            {
                SnapX(left);
                Next();
            }
            else
            {
                // $82:81B2 treats the two adjustment bytes independently.
                Upward += Lift;
                MoveX();
                MoveY();
                Animation.Advance();
            }
        }
        else if (Stage == BlastStage.Stop)
        {
            if (Animation.Last) Phase = DRexPhase.Ending;
            Animation.Advance();
        }
        else if (--Ticks == 0 && Stage == BlastStage.Charge)
        {
            // $88:BE1F does not advance the primary animation on the
            // handoff visit, even when the secondary allocation fails.
            Next();
            Emit = true;
        }
        else
        {
            if (Ticks == 0)
            {
                if (Stage == BlastStage.Bloom) Phase = DRexPhase.Ending;
                else Next();
            }
            Animation.Advance();
        }
        if (cancel) Phase = DRexPhase.Ending;
    }

    private void Enter(int playerY)
    {
        switch (Stage)
        {
            case BlastStage.Charge:
                Ticks = 30;
                Radius = 38;
                Animation.Start(2);
                break;
            case BlastStage.Bloom:
                Ticks = 60;
                Animation.Start(3);
                break;
            case BlastStage.Pulse:
                Ticks = Delay = 30;
                Animation.Start(4);
                break;
            case BlastStage.Spark:
                Ticks = 30;
                Animation.Start(5);
                break;
            case BlastStage.Expand:
                Ticks = 30;
                Delay = 0;
                Radius = 20;
                Animation.Start(6);
                break;
            case BlastStage.Arm:
                Ticks = 30;
                Radius = 26;
                Animation.Start(7);
                break;
            case BlastStage.Fly:
                Horizontal = -1536;
                Upward = 0;
                Lift = System.Math.Max(0, PixelsY - playerY) >> 2;
                Launch = true;
                break;
            case BlastStage.Stop:
                Delay = 0;
                Animation.Start(5);
                break;
        }
    }
}
