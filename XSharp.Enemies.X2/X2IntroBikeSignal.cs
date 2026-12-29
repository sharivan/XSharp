using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Scene publisher at $2A:F637/F688/F6A9. Only the bike owns the release threshold.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X2IntroBikeSignal
{
    private enum Phase : byte { Approach, Following, Detached, Broken }
    private Phase phase;
    internal Vector Origin { get; private set; }
    internal bool Released => phase == Phase.Broken;
    internal bool Braking => phase == Phase.Following;
    internal bool Detached => phase == Phase.Detached;

    // Runs in the small-object pass, after enemies consume the previous $1F53.
    internal bool Advance(Vector player)
    {
        switch (phase)
        {
            case Phase.Approach:
                Origin = player.RoundToFloor();
                if (Origin.X >= 0xD40)
                    phase = Phase.Following;
                break;
            case Phase.Following:
                Origin = player.RoundToFloor();
                if (Origin.X >= 0xEA0)
                    phase = Phase.Detached;
                break;
            case Phase.Detached:
                if (Origin.X >= 0xFE0)
                {
                    phase = Phase.Broken;
                    return true;
                }
                Origin += (12, 0);
                break;
        }
        return false;
    }
}
