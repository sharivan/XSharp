using XSharp.Enemies.Common.Native;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X2.WireSpongeControl;
using Child = XSharp.Bosses.X2.WireSpongeControl.Child;

namespace XSharp.Bosses.X2;

/// <summary>X2 projectile $10/08,0A,0E and its small-slot children $1F/08,0A,0C.
/// Motion uses 1/256 pixel units, with positive vertical velocity upward.</summary>
[XSharp.Serialization.Serializable]
public sealed class WireSpongeProjectile
{
    public readonly record struct Input(int PlayerX, int PlayerY, int CameraX, int CameraY, byte Clock,
        Body Owner, Func<byte> NextRandom, Func<int, int, CollisionData> MaterialAt,
        Func<bool>? TryAllocateSegment = null);

    public readonly record struct Part(int X, int Y, int Animation, bool FacingRight, bool Flipped);

    private enum Phase { Start, Flying, Sprouting, Rooted, Effect, Removed, Burst }
    private Phase phase;
    private int angle;
    private int boltOffset;
    private readonly int[] linkX = new int[3], linkY = new int[3], linkAngle = new int[3];

    public Child Role { get; }
    internal void Displace(int dx, int dy)
    {
        XRaw = (XRaw + (dx << 8)) & 0xFFFFFF;
        YRaw = (YRaw + (dy << 8)) & 0xFFFFFF;
    }

    public int XRaw { get; private set; }
    public int YRaw { get; private set; }
    public int X => unchecked((short)(XRaw >> 8));
    public int Y => unchecked((short)(YRaw >> 8));
    public int VelocityX { get; private set; }
    public int VelocityY { get; private set; }
    public bool FacingRight { get; private set; }
    public bool Flipped { get; private set; }
    public bool Active => phase is not (Phase.Removed or Phase.Burst);
    public bool BurstRequested => phase == Phase.Burst;
    public bool CountsAsSeed => Active && Role == Child.Seed;
    public bool Visible { get; private set; }
    public bool Dark { get; private set; }
    public int PaletteOffset => Role switch
    {
        Child.Aura => 4,
        Child.Lightning or Child.Storm => Dark ? 2 : 4,
        _ => 0
    };
    public int Animation { get; private set; }
    public int AnimationAge { get; private set; }
    public int SegmentCount { get; private set; }
    public byte Health { get; private set; }
    public bool CheckPlayerContact { get; private set; }
    public bool CheckWeapons => phase == Phase.Rooted && Visible;
    public int Receiver => CheckWeapons ? 3 : 0;
    public int ContactDamage => CheckPlayerContact ? 2 : 0;
    public Box Hitbox => Role switch
    {
        Child.Seed => SeedBox,
        Child.Storm or Child.Lightning => BoltBox(boltOffset),
        _ => Box.EMPTY_BOX
    };

    private static Box SeedBox => new(Vector.NULL_VECTOR, new Vector(-4, -4), new Vector(4, 4));

    // $06:DF4C. The script flag is a byte displacement into ten four-byte descriptors.
    private static Box BoltBox(int offset)
    {
        int y = -112 + 4 * offset;
        int halfHeight = 96 - System.Math.Abs(80 - 4 * offset);
        return new Box(Vector.NULL_VECTOR, new Vector(-8, y - halfHeight), new Vector(8, y + halfHeight));
    }

    public WireSpongeProjectile(Body.Spawn spawn, Body owner)
    {
        Role = spawn.Role;
        XRaw = spawn.X << 8;
        YRaw = (spawn.Y ?? owner.Y) << 8;
        FacingRight = owner.FacingRight;
        Animation = Role switch
        {
            Child.Seed => 0x26,
            Child.Storm or Child.Lightning => 0x24,
            Child.Flash => 0x25,
            Child.Aura => 0x28,
            _ => throw new ArgumentOutOfRangeException(nameof(spawn))
        };
    }

    /// <summary>Returns the requested sound command, or zero. Apply player and weapon contacts afterwards.</summary>
    public byte Advance(Input input)
    {
        if (!Active) return 0;
        CheckPlayerContact = false;
        Visible = true;
        if (Role == Child.Seed)
            return Seed(input);

        phase = Phase.Effect;
        if (Role == Child.Aura)
        {
            // The last decrement to zero keeps the boost flag for one more update.
            if ((input.Owner.BoostTime == 0 && input.Owner.ContactDamage != 7) || input.Owner.State >= Body.Phase.Defeat)
            {
                Cancel();
                return 0;
            }
            XRaw = input.Owner.X << 8;
            YRaw = input.Owner.Y << 8;
        }
        else if (WireSpongeAnimation.Terminal(Animation, AnimationAge))
        {
            Cancel();
            return 0;
        }
        else if (Role is Child.Storm or Child.Lightning)
        {
            Health = 1;
            Dark = (AnimationAge & 1) != 0;
            boltOffset = WireSpongeAnimation.Flags(Animation, AnimationAge);
            CheckPlayerContact = true;
        }
        AnimationAge = WireSpongeAnimation.Advance(Animation, AnimationAge);
        return 0;
    }

    private byte Seed(Input input)
    {
        if (input.Owner.State >= Body.Phase.Defeat)
        {
            Cancel();
            return 0;
        }
        byte cue = 0;
        if (phase == Phase.Start)
        {
            (VelocityX, VelocityY) = Aim(input.PlayerX - X, input.PlayerY - Y);
            Health = 5;
            phase = Phase.Flying;
            cue = 0x73;
        }
        if (phase == Phase.Flying)
        {
            VelocityY -= 64;
            XRaw = (XRaw + VelocityX) & 0xFFFFFF;
            YRaw = (YRaw - VelocityY) & 0xFFFFFF;
            VelocityY = System.Math.Max(VelocityY, -0x800);
            var contact = WireSpongeTerrain.ResolveProjectile(XRaw, YRaw, VelocityX, VelocityY, SeedBox, 2,
                false, input.MaterialAt);
            if (contact.CorrectedX is ushort x) XRaw = (x << 8) | (XRaw & 255);
            if (contact.CorrectedY is ushort y) YRaw = (y << 8) | (YRaw & 255);
            if (contact.Ceiling)
                VelocityY = 0;
            else if (contact.Floor || contact.Wall)
            {
                angle = contact.Floor ? 0 : VelocityX < 0 ? 4 : 12;
                phase = Phase.Sprouting;
            }
        }
        else if (phase == Phase.Sprouting)
        {
            // $03:DB13, $03:F009. This update allocates the chain without a body contact.
            Visible = false;
            while (SegmentCount < 3 && (input.TryAllocateSegment?.Invoke() ?? true))
            {
                linkX[SegmentCount] = X;
                linkY[SegmentCount] = Y;
                linkAngle[SegmentCount++] = angle;
            }
            if (SegmentCount == 0) Cancel();
            else phase = Phase.Rooted;
            return 0;
        }
        else
        {
            Grow(input);
        }
        // $03:DAFA and $03:DC0F sample the charge signal after motion,
        // before player and weapon contact. The support links only retire.
        if (input.Owner.State is Body.Phase.Charge or Body.Phase.Charging)
            Burst();
        else CheckPlayerContact = true;
        return cue;
    }

    // $03:DB51 and $03:F087. The tip reads the preceding small-slot state.
    // Each linked sprite then turns relative to its support, ending at a fixed base.
    private void Grow(Input input)
    {
        angle = Turn(angle, linkAngle[0], X, Y, input);
        var tip = PartAt(angle, linkAngle[0], linkX[0], linkY[0], true);
        XRaw = ((tip.X & 65535) << 8) | (XRaw & 255);
        YRaw = ((tip.Y & 65535) << 8) | (YRaw & 255);
        Animation = tip.Animation;
        FacingRight = tip.FacingRight;
        Flipped = tip.Flipped;
        for (int i = 0; i + 1 < SegmentCount; i++)
        {
            linkAngle[i] = Turn(linkAngle[i], linkAngle[i + 1], linkX[i], linkY[i], input);
            var part = PartAt(linkAngle[i], linkAngle[i + 1], linkX[i + 1], linkY[i + 1], false);
            linkX[i] = part.X;
            linkY[i] = part.Y;
        }
    }

    private static int Turn(int current, int support, int x, int y, Input input)
    {
        int target = NativeAim32.Select((ushort)x, (ushort)y, (ushort)input.PlayerX, (ushort)input.PlayerY, Octant) >> 1;
        int delta = (support - target) & 15;
        return delta == 0 ? current : (support + (delta < 8 ? -1 : 1)) & 15;
    }

    private static byte Octant(int index)
    {
        int value = index & 7;
        if ((index & 8) != 0) value = 8 - value;
        if ((index & 16) != 0) value = 16 - value;
        return (byte)(((index & 32) == 0 ? value : -value) & 31);
    }

    // $06:DF78 and $06:EA59. Facing left and right have asymmetric anchor offsets.
    private static ReadOnlySpan<sbyte> Offsets =>
    [
         0, 4, 0, 4, -1, 3,-1, 3, -2, 2,-2, 2, -3, 1,-3, 1,
        -4, 0,-4, 0, -3,-1,-3,-1, -2,-2,-2,-2, -1,-3,-1,-3,
         0,-4, 0,-4,  2,-3, 0,-3,  3,-2, 1,-2,  4,-1, 2,-1,
         5, 0, 3, 0,  4, 1, 2, 1,  3, 2, 1, 2,  2, 3, 0, 3
    ];

    private static Part PartAt(int direction, int support, int x, int y, bool tip)
    {
        x -= Offsets[4 * direction] + Offsets[4 * support + 2];
        y -= Offsets[4 * direction + 1] + Offsets[4 * support + 3];
        return SpriteAt(direction, x, y, tip);
    }

    private static Part SpriteAt(int direction, int x, int y, bool tip) =>
        new(x, y, (tip ? 0x2F : 0x2A) + 4 - System.Math.Abs(4 - (direction & 7)),
            direction >= 9, direction is >= 5 and <= 12);

    public Part Segment(int index)
    {
        if ((uint)index >= SegmentCount) throw new ArgumentOutOfRangeException(nameof(index));
        return SpriteAt(linkAngle[index], linkX[index], linkY[index], false);
    }

    // $04:81C1. The same quadrant search as Scrambler, with launch speed $0600.
    public static (int Horizontal, int Upward) Aim(int dx, int dy)
    {
        static (int X, int Y) Launch(int angle)
        {
            double radians = (64 + angle) * (System.Math.PI / 256);
            return ((int)(8192 * System.Math.Cos(radians)) * 48 >> 8,
                (int)(8192 * System.Math.Sin(radians)) * 48 >> 8);
        }

        bool FallsShort(int angle)
        {
            var (x, y) = Launch(angle);
            int delta = System.Math.Abs(System.Math.Max(dy, -255));
            int height = ((delta & 255) << 8) | (delta >> 8);
            int speed = y, steps = 0;
            for (int distance = speed; distance < height; distance += speed)
            {
                steps++;
                speed += dy > 0 ? 64 : -64;
                if (speed < 0 || speed >= 8192) return false;
            }
            int frames = 2 * (y / 64) + (dy > 0 ? steps : -steps);
            return (x * frames >> 8) < System.Math.Abs(dx);
        }

        int angle = 0;
        if (!FallsShort(0))
        {
            angle = 32;
            for (int step = 16; step > 0; step >>= 1)
                angle += FallsShort(angle) ? -step : step;
        }
        var (horizontal, upward) = Launch(angle);
        return (dx < 0 ? -horizontal : horizontal, upward);
    }

    public static byte Response(int column)
    {
        ReadOnlySpan<byte> row = // $06:F4C8
        [
            3, 5, 10, 8, 48, 4, 5, 0x80, 2, 15, 25, 4, 5, 5, 5, 48,
            3, 5, 30, 50, 1, 1, 5, 1, 15, 16, 32, 15, 5, 10, 15, 30,
            30, 10, 30, 1, 7, 127
        ];
        return (uint)column < row.Length ? row[column] : (byte)0;
    }

    public void AcceptHit(int healthAfterHit)
    {
        if (!CheckWeapons) return;
        Health = (byte)(healthAfterHit & 127);
        if (Health == 0) Burst();
    }

    private void Burst()
    {
        Cancel();
        phase = Phase.Burst;
    }

    public void Cancel()
    {
        phase = Phase.Removed;
        SegmentCount = 0;
        CheckPlayerContact = Visible = false;
    }
}
