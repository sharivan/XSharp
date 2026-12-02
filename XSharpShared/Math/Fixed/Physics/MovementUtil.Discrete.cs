using XSharp.Math.Fixed.Geometry;

namespace XSharp.Math.Fixed.Physics;

public static partial class MovementUtil
{
    /// <summary>
    /// Computes the original SNES quantized ballistic aim from 65 Q13 direction pairs.
    /// Preserves integer coordinates, 16-bit arithmetic and the original height clamp/search.
    /// Output uses engine coordinates (positive Y down). The content module supplies its table.
    /// Unlike the analytic overload, this returns the native fallback directly and does not
    /// certify target reachability. Existing callers, including Dig Labour, retain analytic aiming.
    /// </summary>
    public static Vector GetObliqueLaunchVelocity(Vector launchOrigin, Vector targetOrigin,
        FixedSingle launchSpeed, FixedSingle gravity, System.ReadOnlySpan<short> directionCoefficients)
    {
        if (directionCoefficients.Length != 130)
            throw new System.ArgumentException("Expected 65 direction pairs.", nameof(directionCoefficients));
        foreach (short coefficient in directionCoefficients)
            if (coefficient is < 0 or > 8192)
                throw new System.ArgumentOutOfRangeException(nameof(directionCoefficients));
        int multiplier = (int) (launchSpeed.RawValue >> 8) >> 5;
        int acceleration = (int) (gravity.RawValue >> 8);
        if (multiplier is < 1 or > 127)
            throw new System.ArgumentOutOfRangeException(nameof(launchSpeed));
        if (acceleration is < 1 or > 8192)
            throw new System.ArgumentOutOfRangeException(nameof(gravity));
        short dx = unchecked((short) (targetOrigin.X.Floor() - launchOrigin.X.Floor()));
        ushort distanceX = unchecked((ushort) (dx < 0 ? -dx : dx));
        short dy = unchecked((short) (launchOrigin.Y.Floor() - targetOrigin.Y.Floor()));
        if (unchecked((short) (dy - 0x100)) >= 0)
            dy = 255;
        bool below = dy < 0;
        ushort magnitudeY = unchecked((ushort) (below ? -dy : dy));
        ushort distanceY = (ushort) ((magnitudeY << 8) | (magnitudeY >> 8)); // Native XBA, including its wrap.

        static (short X, short Y) Direction(int angle, System.ReadOnlySpan<short> coefficients, int scale)
        {
            int index = unchecked((byte) (angle + 1)) * 2;
            // SNES M7 multiplication returns bits 8..23.
            return ((short) (coefficients[index] * scale >> 8), (short) (coefficients[index + 1] * scale >> 8));
        }
        (ushort Time, bool Impossible) FlightTime(short speedY)
        {
            ushort accumulated = 0, stepSpeed = (ushort) speedY, count = 0;
            bool impossible = false;
            while (true)
            {
                int next = accumulated + stepSpeed;
                if (next > ushort.MaxValue || next >= distanceY)
                    break;
                count++;
                if (below)
                {
                    stepSpeed = unchecked((ushort) (stepSpeed + acceleration));
                    if (stepSpeed >= 0x2000)
                        break;
                }
                else
                {
                    if (stepSpeed < acceleration)
                    {
                        impossible = true;
                        break;
                    }
                    stepSpeed -= (ushort) acceleration;
                }
                accumulated = (ushort) next;
            }
            int baseTime = (ushort) speedY / acceleration * 2;
            return (unchecked((ushort) (below ? baseTime + count : baseTime - count)), impossible);
        }
        bool Reaches((short X, short Y) speed, ushort time) =>
            unchecked((ushort) (speed.X * unchecked((sbyte) time) >> 8)) >= distanceX;

        var velocity = Direction(255, directionCoefficients, multiplier);
        var flight = FlightTime(velocity.Y);
        if (flight.Impossible || Reaches(velocity, flight.Time))
        {
            int angle = 32;
            for (int step = 16; step != 0; step >>= 1)
            {
                velocity = Direction(angle, directionCoefficients, multiplier);
                flight = FlightTime(velocity.Y);
                angle += flight.Impossible || Reaches(velocity, flight.Time) ? step : -step;
            }
            velocity = Direction(angle, directionCoefficients, multiplier);
        }
        short speedX = dx < 0 ? unchecked((short) -velocity.X) : velocity.X;
        return (FixedSingle.FromSubpixels(speedX), -FixedSingle.FromSubpixels(velocity.Y));
    }
}
