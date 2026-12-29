using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

public sealed partial class MosquitusControl
{
    public bool ReturningZero { get; private set; }
    public bool Spark { get; private set; }
    public Vector SparkOffset { get; private set; }

    private void PursuitAim(int angle)
    {
        Aim(angle, 1);
        vx >>= 1;
        up >>= 1;
    }

    private static int Jitter(byte value)
    {
        int distance = value & 31;
        return (distance & 1) == 0 ? distance : -distance;
    }

    // $08:95F7 reads the character, not the pause permission. +$39
    // still holds the patrol counter and +$3A wraps independently.
    // The active room advances the common RNG before this routine.
    // Return true exactly when the ordinary defeat sequence starts.
    public bool AdvancePursuit(bool zero, Vector player, ResolveTerrain terrain,
        Func<byte> random, Func<int, bool, int> read)
    {
        Spark = ReturningZero = false;
        if (Phase != MosquitusPhase.Defeat || Escape == 2) return false;
        if (Escape == 0)
        {
            if (!zero) return CommonDefeat();
            Escape = 8;
            pose.Set(Scripts, 0, read);
            return false;
        }
        Timer = (Timer + 1) & 3;
        if (Timer == 0)
        {
            Spark = true;
            SparkOffset = (Jitter(random()), Jitter(random()));
        }
        if (Escape == 8)
        {
            int y = origin.Y.Floor();
            if (y < top + 62) origin += (0, random() & 3);
            else if (y >= top + 66) origin -= (0, random() & 3);
            else
            {
                Face(player);
                Escape = 10;
                PursuitAim(X3Aim32.Select(origin, player));
            }
        }
        else
        {
            // $04:C0F7 tests the step against the saved position.
            // A retarget in this visit may already reverse the next step.
            var applied = Velocity;
            origin += applied;
            if ((Pulses & 3) == 0)
            {
                int choice = random();
                PursuitAim((choice & 3) == 0 ? choice & 31 : X3Aim32.Select(origin, player));
            }
            Pulses = (byte)(Pulses + 1);
            var (corrected, contact) = terrain(origin, applied);
            origin = corrected;
            if ((contact & 3) != 0) vx = 0;
            if ((contact & 4) != 0)
            {
                ReturningZero = true;
                return CommonDefeat();
            }
        }
        AdvancePose(read);
        return false;
    }

    private bool CommonDefeat()
    {
        Escape = 2;
        Timer = 30;
        return true;
    }
}
