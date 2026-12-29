using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Projectile $1A at $08:CC01. Velocity uses world Y (positive down).</summary>
[XSharp.Serialization.Serializable]
public sealed class KurageilShotControl
{
    public KurageilShot Kind { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public int Angle { get; private set; }
    public int Pose { get; private set; }
    public bool Done { get; private set; }
    public int Timer { get; private set; }
    private int flight, turn, interval;
    private bool returning, right;
    private FixedSingle startX;

    public void Start(KurageilShot kind, bool rightPort, Vector origin, int index, int aim)
    {
        Kind = kind;
        right = rightPort;
        switch (kind)
        {
            case KurageilShot.Homing:
                // $06:D435..D458. The bottom port counts from five to zero.
                ReadOnlySpan<int> directions = [10, 8, 6, 22, 24, 26];
                ReadOnlySpan<int> poses = [9, 8, 7, 15, 0, 1];
                Origin = origin + (index < 3 ? 12 : -12, -5 * (index % 3));
                Angle = directions[index];
                Velocity = BlastHornetControl.VelocityFor(Angle);
                Pose = 62 + poses[index];
                Timer = 112;
                break;
            case KurageilShot.Spiral:
                ReadOnlySpan<int> angles = [14, 3, 24, 3, 14, 24];
                // $3C:BD19..BD4B. Both tables use the same half. The
                // right cannon has bit 6 set and opens toward the center.
                ReadOnlySpan<(int X, int Y)> offsets =
                    [(-12, -15), (-20, -15), (-16, -7), (12, -15), (20, -15), (16, -8)];
                int muzzle = index + (right ? 0 : 3);
                Origin = origin + offsets[muzzle];
                startX = Origin.X;
                Angle = angles[muzzle];
                flight = aim;
                Pose = 18; // $3F:AD9A, selector 6 of assembly $A0.
                Timer = 48;
                break;
            case KurageilShot.Returning:
                Origin = origin + (right ? 62 : -60, -16);
                Angle = aim;
                Velocity = BlastHornetControl.VelocityFor(aim) * 2;
                Pose = 19 + 27;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind));
        }
    }

    public void Advance(Vector player, byte clock, Func<Vector, bool> solid) =>
        AdvanceOnMap(player, clock, (x, y) => solid(new(x, y)) ? CollisionData.SOLID : CollisionData.NONE);

    public void AdvanceOnMap(Vector player, byte clock, Func<int, int, CollisionData> materialAt)
    {
        if (Done) return;
        Origin += Velocity;
        switch (Kind)
        {
            case KurageilShot.Homing:
                if (materialAt(Origin.X.Floor(), Origin.Y.Floor()).IsSolid()) { Done = true; return; }
                if (Timer == 0) break;
                if ((clock & 3) == 0)
                {
                    int delta = (BlastHornetControl.Aim(Origin, player) - Angle) & 31;
                    if (delta != 0)
                    {
                        Angle = (Angle + (delta > 16 ? -1 : 1)) & 31;
                        Velocity = BlastHornetControl.VelocityFor(Angle);
                        Pose = 62 + ((4 + Angle / 2) & 15);
                    }
                }
                Timer--;
                break;
            case KurageilShot.Spiral:
                // The 48th stationary update arms the shot. The first
                // rotating step and straight step both occur on the next tick.
                if (interval == 0)
                {
                    if (--Timer == 0)
                    {
                        Timer = 32;
                        turn = interval = 1;
                        Velocity = BlastHornetControl.VelocityFor(Angle) / 2;
                    }
                    break;
                }
                if (System.Math.Abs((Origin.X - Velocity.X).Floor() - startX.Floor()) >= 384) { Done = true; break; }
                Origin += BlastHornetControl.VelocityFor(flight);
                if (--turn == 0)
                {
                    Angle = (Angle + 1) & 31;
                    Velocity = BlastHornetControl.VelocityFor(Angle) / 2;
                    if (--Timer == 0)
                    {
                        Timer = 32;
                        interval = System.Math.Min(interval + 2, 127);
                    }
                    turn = interval;
                }
                break;
            case KurageilShot.Returning:
                if (Timer > 0) { Done = --Timer == 0; break; }
                if (!returning)
                {
                    flight++;
                    // $06:D42B has separate combat (10,10) and terrain
                    // (8,8) radii. Keep the fractional position on contact.
                    var hit = X3FlatTerrain.Probe(Origin, Velocity, 8, 8, 0, false, materialAt);
                    if (hit.Flags != 0)
                    {
                        Origin = hit.Position;
                        returning = true;
                        Velocity = -Velocity;
                    }
                }
                else if (--flight == 0)
                {
                    // Native $FFC0 is stored up-positive. Docking moves down.
                    Velocity = new(FixedSingle.FromSubpixels(right ? -192 : 192), FixedSingle.FromSubpixels(64));
                    Timer = 40;
                }
                break;
        }
    }
}
