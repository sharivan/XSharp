using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// Factory $2A. Coordinates in 16.8, velocities in 8.8 (positive up).
[XSharp.Serialization.Serializable]
internal sealed class FactoryChuteMotion
{
    public Vector Origin { get; private set; }
    public bool Cargo { get; private set; }
    public bool FacingRight { get; private set; }
    public int Phase { get; private set; }
    public int Frame { get; private set; }
    public byte Material { get; private set; }
    public bool Compressed { get; private set; }
    public bool Shot { get; private set; }
    public bool Converted { get; private set; }
    public bool Landed { get; private set; }
    public short Upward { get; private set; } = -384;
    public short Horizontal { get; private set; }
    public int Palette => Phase == 10 && timer == 1 && age >= 7 ? 5 : 4;
    public bool Platform => (Cargo || Compressed) && Phase != 8;
    public int Descriptor => (Cargo ? 0xCE2A : 0xCE16) + (Compressed ? 10 : 0);

    private int age, timer = 1, charge, idle;
    private byte side;
    public FactoryChuteMotion(Vector origin, bool cargo)
    {
        Origin = origin;
        Cargo = cargo;
    }

    private void Fall(int acceleration)
    {
        Upward = unchecked((short)(Upward - acceleration));
        Origin += (FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    }

    private void Ground(Vector previous, byte gravity, byte airborne, Func<X1TerrainSample, byte> sample)
    {
        var box = Cargo ? new X1TerrainCollider(0, 3, 15, 19, 13) : new X1TerrainCollider(0, 4, 12, 11, 13);
        var solved = X1EnemyTerrain.Resolve(Origin, (ushort)previous.X.Floor(), (ushort)previous.Y.Floor(),
            Upward, gravity, airborne, FacingRight, box, sample, Material, side);
        Origin = solved.Origin;
        Material = solved.Below;
        side = solved.Side;
    }

    public void Advance(int playerX, Func<X1TerrainSample, byte> sample, Func<Vector, bool> press)
    {
        Shot = Converted = Landed = false;
        var previous = Origin;
        switch (Phase)
        {
            case 0:
                FacingRight = !Cargo && playerX >= Origin.X.Floor();
                Phase = 2;
                return;
            case 2:
                Fall(48);
                Ground(previous, 48, 0, sample);
                if (Material == 0)
                {
                    if (!Cargo && !Compressed && Frame != 0) TickIdle();
                    return;
                }
                if (!Cargo && !Compressed) Frame = 1;
                Ground(Origin, 48, 0, sample);
                if (EnterHazard()) return;
                Landed = true;
                Phase = 8;
                Upward = 768;
                return;
            case 8:
                Fall(192);
                Ground(previous, 192, 255, sample);
                if (Material == 0) return;
                Phase = Cargo || Compressed ? 6 : 4;
                age = 0;
                return;
            case 10:
                age++;
                if (timer > 1) timer--;
                Fall(16);
                return;
        }

        Ground(previous, 192, 0, sample);
        if (Material == 0)
        {
            Phase = 2;
            Upward = -384;
            Horizontal = 0;
            // $87:9F99 restores selector 1 on falling off the belt.
            if (!Cargo && !Compressed)
            {
                Frame = 1;
                idle = 0;
            }
            return;
        }
        if (EnterHazard()) return;
        if (!Compressed && press(Origin))
        {
            Converted = Compressed = true;
            age = 0;
            Phase = 6;
        }
        if (Compressed)
        {
            Frame = age switch
            {
                < 2 => Cargo ? 0 : 1,
                < 4 => Cargo ? 1 : 11,
                _ => (Cargo ? 2 : 12) + (age < 16 ? (age / 2) & 1 : 0)
            };
            age++;
            return;
        }
        if (Cargo) return;
        if (Phase == 4)
        {
            if (++age >= 53)
            {
                Phase = 6;
                Frame = 1;
                return;
            }
            if (age >= 40)
            {
                Horizontal = (short)(FacingRight ? 64 : -64);
                Origin += (FixedSingle.FromSubpixels(Horizontal), 0);
            }
            Frame = age switch { < 13 => 1, < 26 => 4, < 39 => 5, _ => 6 };
            return;
        }
        if (charge == 0 && --timer == 0)
        {
            FacingRight = playerX >= Origin.X.Floor();
            charge = 24;
        }
        if (charge != 0)
        {
            int tick = 24 - charge--;
            if (charge == 0)
            {
                Shot = true;
                timer = 80;
                idle = 0;
            }
            else
            {
                Frame = tick switch { < 4 => 3, < 18 => (tick & 2) == 0 ? 7 : 3, < 20 => 8, < 22 => 9, _ => 10 };
                return;
            }
        }
        TickIdle();
    }

    private void TickIdle() => Frame = 1 + (++idle % 30) / 10;

    private bool EnterHazard()
    {
        if (Material is not (0x33 or 0x3E or 0x3F)) return false;
        Phase = 10;
        Upward = -96;
        timer = 7;
        age = 0;
        return true;
    }
}
