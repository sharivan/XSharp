using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Entities.Enemies;

internal readonly record struct AclandaProjectileStep(bool Alive, bool CheckPlayerContact, bool Visible, byte? SoundCommand = null);

/// <summary>Projectile 29, subtypes 0/2/4, X2 USA $29:CA69..CCD5.</summary>
[Serializable]
internal sealed class AclandaProjectileControl
{
    internal AclandaProjectileKind Kind
    {
        get; private set;
    }
    internal byte Routine
    {
        get; private set;
    }
    internal byte Timer
    {
        get; private set;
    }
    internal byte FlashRemaining
    {
        get; private set;
    }
    internal void Displace(Vector delta) => Origin += delta;

    internal Vector Origin
    {
        get; private set;
    }
    internal short VelocityX
    {
        get; private set;
    }
    internal short VelocityY
    {
        get; private set;
    }
    internal AclandaAnimation Animation { get; private set; } = new();

    internal void Initialize(AclandaProjectileKind kind, Vector origin, bool right, Vector launchVelocity)
    {
        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind));
        Kind = kind;
        Origin = origin;
        Routine = 2;
        FlashRemaining = 0;
        if (kind == AclandaProjectileKind.BallisticHead)
        {
            VelocityX = (short) (launchVelocity.X.RawValue >> 8);
            VelocityY = (short) -(launchVelocity.Y.RawValue >> 8);
            Timer = 0;
            Animation.Set(16);
        }
        else
        {
            VelocityX = (short) (right ? 1152 : -1152);
            VelocityY = 0;
            Timer = 30;
            Animation.Set(kind == AclandaProjectileKind.NarrowBody ? (byte) 2 : (byte) 7);
        }
    }

    internal AclandaProjectileStep Step(bool parentAlive, int cameraX, int cameraY, byte logicCounter)
    {
        if (Kind == AclandaProjectileKind.BallisticHead)
        {
            VelocityY = unchecked((short) (VelocityY - 64));
            Move();
            Animation.Advance();
            return new(InBounds(cameraX, cameraY), true, true);
        }
        if (Routine == 2)
        {
            if (!parentAlive)
                return new(false, false, false);
            Timer = unchecked((byte) (Timer - 1));
            if (Timer == 0)
            {
                Routine = 4;
                Animation.Set(Kind == AclandaProjectileKind.NarrowBody ? (byte) 3 : (byte) 8);
                Move();
            }
            Animation.Advance();
            return new(true, false, (Timer & 1) != 0);
        }
        if (Routine == 4)
        {
            byte? sound = null;
            if (Animation.EndMarker)
            {
                sound = 0x2E; // $29CB0E / $29CBF7, only when expansion finishes.
                Routine = 6;
                Animation.Set(Kind == AclandaProjectileKind.NarrowBody ? (byte) 4 : (byte) 9);
                Move();
                Move();
                if (Kind == AclandaProjectileKind.WideBody)
                    Move();
                else
                {
                    Timer = 42;
                    FlashRemaining = 16;
                }
            }
            Animation.Advance();
            return new(true, false, true, sound);
        }
        if (Routine == 6 && Kind == AclandaProjectileKind.WideBody)
        {
            if (Animation.EndMarker)
            {
                Routine = 8;
                Animation.Set(10);
                Timer = 42;
                FlashRemaining = 16;
            }
            Move();
            Animation.Advance();
            return new(InBounds(cameraX, cameraY), true, true);
        }
        Move();
        Animation.Advance();
        if (!InBounds(cameraX, cameraY))
            return new(false, true, false);
        if ((Timer & 128) != 0)
        {
            Timer = 0;
            FlashRemaining = unchecked((byte) (FlashRemaining - 1));
            if (FlashRemaining == 0)
                return new(false, true, false);
        }
        bool visible = Timer != 0 || (logicCounter & 1) != 0;
        Timer = unchecked((byte) (Timer - 1));
        return new(true, true, visible);
    }

    private bool InBounds(int cameraX, int cameraY)
    {
        return unchecked((ushort) (Origin.X.Floor() - cameraX + 64)) < 384 &&
        unchecked((ushort) (Origin.Y.Floor() - cameraY + 64)) < 352;
    }

    private void Move()
    {
        Origin = new Vector(
            FixedSingle.FromSubpixels(((Origin.X.RawValue >> 8) + VelocityX) << 8 >> 8),
            FixedSingle.FromSubpixels(((Origin.Y.RawValue >> 8) - VelocityY) << 8 >> 8));
    }
}
