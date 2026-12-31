using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>$02:EBB8..EDBB. Each leader runs before its three followers.
/// Only the leader checks the floor and the player.</summary>
[XSharp.Serialization.Serializable]
public sealed class MaohArmControl
{
    public enum Phase { Resting, Outbound, Holding, Returning }
    public enum Step { None, Impact, Break }
    public Phase State { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool Visible { get; private set; }
    public int Age { get; private set; }
    public int Timer { get; private set; }
    public byte Contact { get; private set; }
    private Vector position;

    public Step Advance(int part, MaohControl body, Func<int, int, CollisionData> material)
    {
        bool leader = part < 2;
        int side = part & 1;
        Visible = true;
        Step step = Step.None;
        switch (State)
        {
            case Phase.Resting:
                position = new(MaohControl.Home + (side == 0 ? -80 : 80), body.Y);
                if (body.Arm != side)
                    Visible = leader;
                else
                {
                    Contact = 0;
                    Velocity = new(Scale(body.Thrust.X, part), Scale(body.Thrust.Y, part));
                    State = Phase.Outbound;
                }
                break;
            case Phase.Outbound:
                position += Velocity;
                if (!leader)
                {
                    if (body.Command != 0) State = Phase.Holding;
                    break;
                }
                Age++;
                var projected = position + (body.Projection, 0);
                bool outside = projected.X >= 7168 || projected.Y < 256;
                if (!outside && projected.Y < 388)
                {
                    var probe = X3FlatTerrain.Probe(projected, Velocity, 16, 16, 4, false, material);
                    Contact = probe.Flags;
                    if (Contact == 0) break;
                    // $02:ECC7 restores raw X even after a side correction.
                    position = new(position.X, probe.Position.Y);
                }
                if (!outside) step = Step.Impact;
                Timer = 60;
                body.Hold();
                State = Phase.Holding;
                break;
            case Phase.Holding:
                if (leader)
                {
                    if (Timer == 60 && position.Y.Floor() % 256 < 130 && (Contact & 4) != 0)
                        step = Step.Break;
                    if (--Timer == 0) body.Retract();
                }
                if (body.Command == 2)
                {
                    State = Phase.Returning;
                    Velocity = -Velocity;
                }
                break;
            case Phase.Returning:
                position += Velocity;
                if (leader && --Age == 0) body.Finish();
                // Followers remain visible on the visit that clears the marker.
                if (body.Command == 0) State = Phase.Resting;
                break;
        }
        Origin = position + (body.Projection, 0);
        return step;
    }

    // $02:EFF2 uses two right shifts. Keep their separate truncations.
    private static FixedSingle Scale(FixedSingle speed, int part)
    {
        int raw = (speed * 256).Floor(), magnitude = System.Math.Abs(raw);
        int scaled = (part / 2) switch
        {
            1 => (magnitude >> 1) + (magnitude >> 2),
            2 => magnitude >> 1,
            3 => magnitude >> 2,
            _ => magnitude
        };
        return FixedSingle.FromSubpixels(raw < 0 ? -scaled : scaled);
    }
}
