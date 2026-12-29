using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>$08:B5F2. Only the straight shot falls through from
/// initialization into flight. The guided shot spends a turn even
/// when its direction already matches the target.</summary>
[XSharp.Serialization.Serializable]
public sealed class RexShotControl
{
    private NativeSpriteAnimation pose = new();
    public bool Steering { get; private set; }
    public int Angle { get; private set; }
    public int Delay { get; private set; }
    public int Decisions { get; private set; }
    public int Image => pose.Frame;
    public int Flags => pose.Flags;
    public int Remaining => pose.Remaining;
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public Vector TrailOffset { get; private set; }
    public bool RequestTrail { get; private set; }
    public bool CullOutside { get; private set; }

    public void Start(Vector source, Vector fractions, bool guided, Func<int, bool, int> read)
    {
        Steering = guided;
        Origin = source.RoundToFloor() + fractions;
        RequestTrail = false;
        CullOutside = !guided;
        if (guided)
        {
            Origin += (32, -40);
            Angle = 4;
            Delay = 30;
            Decisions = 60;
            Aim(read);
        }
        else
        {
            Angle = Delay = Decisions = 0;
            Velocity = (-8, 0);
            Origin += (-16, 6);
            Origin += Velocity;
            pose.Set(RexControl.Scripts, 4, read);
        }
        pose.Advance(0x3F0000, read);
    }

    public void Move(Vector player, int clock, Func<int, bool, int> read)
    {
        Origin += Velocity;
        RequestTrail = Steering && (clock & 7) == 0;
        if (RequestTrail)
        {
            int offset = 0x06F0A9 + (Angle & 30);
            TrailOffset = ((sbyte)read(offset, true), (sbyte)read(offset + 1, true));
        }
        // $08:B77A bypasses the cull on the last adjustment.
        CullOutside = Decisions == 0;
        if (!CullOutside && --Delay == 0)
        {
            Decisions--;
            int distance = (X3Aim32.Select(Origin, player) - Angle) & 31;
            Delay = distance == 0 ? 16 : 4;
            if (distance != 0)
            {
                // The exact opposite turns clockwise.
                Angle = (Angle + (distance <= 16 ? 1 : -1)) & 31;
                Aim(read);
            }
        }
        pose.Advance(0x3F0000, read);
    }

    private void Aim(Func<int, bool, int> read)
    {
        Velocity = X3Aim32.Velocity(Angle);
        pose.Set(RexControl.Scripts, 6 + Angle / 2, read);
    }
}
