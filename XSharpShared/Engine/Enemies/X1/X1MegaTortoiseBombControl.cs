using System;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X1;

/// <summary>X1 projectile $25. $83:AD88 samples X when the projectile
/// dispatcher initializes the slot, one visit after the body reserved it.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1MegaTortoiseBombControl
{
    private bool right;
    private byte airborne;
    public Vector Origin { get; private set; }
    public short Horizontal { get; private set; }
    public short Upward { get; private set; }
    public Vector Velocity => new(FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    public byte Phase { get; private set; }
    public byte Subphase { get; private set; }
    public X1MegaTortoiseClock Animation { get; } = new();

    public void Initialize(Vector origin, int playerX, bool right)
    {
        Origin = origin;
        this.right = right;
        Horizontal = unchecked((short)((playerX - origin.X.Floor()) << 3));
        Upward = 0x606;
        Phase = 2;
        Subphase = airborne = 0;
        Animation.Select(5);
    }

    public void Detonate()
    {
        Phase = 4;
        Subphase = 0;
    }

    // True asks the caller to release this slot and attempt enemy $4A.
    // $83:AE36 performs that transfer one visit after the impact.
    public bool Advance(Func<X1TerrainSample, byte> sample)
    {
        if (Phase == 4) return true;
        if (Subphase == 4)
        {
            var previous = Origin;
            Origin += Velocity;
            Animation.Advance();
            // $86:C3BB has an independent terrain descriptor at +05.
            var result = X1EnemyTerrain.Resolve(Origin, (ushort)previous.X.Floor(), (ushort)previous.Y.Floor(),
                Upward, 0x44, airborne, right, new(0, 0, 3, 3, 3), sample);
            Origin = result.Origin;
            airborne = result.Airborne;
            if ((result.Contact & 4) != 0) Detonate();
        }
        else if (Subphase == 2 && (Animation.Flags & 128) != 0)
        {
            // $83:ADF0 tests the old marker. This visit applies the
            // three-pixel adjustment without advancing the trajectory.
            Horizontal = 0;
            Upward = -384;
            Origin -= (0, 3);
            Subphase = 4;
            Animation.Select(6);
        }
        else
        {
            // $82:81E8 subtracts gravity before both coordinate writes.
            Upward = unchecked((short)(Upward - 0x44));
            Origin += Velocity;
            if (Subphase == 2) Animation.Advance();
            else if (Upward < 0)
            {
                Subphase = 2;
                Animation.Select(4);
            }
        }
        return false;
    }
}
