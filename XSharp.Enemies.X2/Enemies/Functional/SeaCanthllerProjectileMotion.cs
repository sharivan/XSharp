using XSharp.Enemies.Common.Native;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

/// <summary>Sea Canthller projectiles 12 and 13 from $01:D070 and $03:DDB8.</summary>
[Serializable]
internal sealed class SeaCanthllerProjectileMotion
{
    private static readonly sbyte[] VolleyTurn = [1, -1, -2]; // $06:E026
    private static readonly byte[] VolleyPoses = [25, 24, 23, 22, 21, 22, 23, 24]; // $06:E029

    internal NativeSpriteAnimation Animation { get; } = new();
    internal void Displace(Vector delta) => Origin += delta;

    internal Vector Origin
    {
        get; private set;
    }
    internal Vector Velocity => (FixedSingle.FromSubpixels(velocityX), FixedSingle.FromSubpixels(-velocityUp));
    internal byte Heading
    {
        get; private set;
    }
    internal int Life { get; private set;
    }
    internal int SteeringTimer { get; private set;
    }
    internal bool Homing { get; private set;
    }
    internal bool IsVolley
    {
        get; private set;
    }

    private short velocityX, velocityUp;
    private int accelerationX, accelerationUp;
    private int turn;
    private bool loadedTurn;

    internal void Initialize(bool volley, int subtype, Vector origin, Vector parentVelocity)
    {
        Origin = origin;
        IsVolley = volley;
        velocityX = (short) (parentVelocity.X.RawValue >> 8);
        velocityUp = (short) (-parentVelocity.Y.RawValue >> 8);
        var art = SeaCanthller.Data.Art.OriginalAnimation;
        if (volley)
        {
            Life = 180;
            Heading = 64;
            turn = VolleyTurn[subtype];
            Animation.Set(art.Table, 23, art.Read);
        }
        else
        {
            accelerationX = 8;
            accelerationUp = 4;
            Animation.Set(art.Table, 12, art.Read);
        }
    }

    internal bool TickLifetime()
    {
        return !IsVolley || --Life != 0;
    }

    internal void MoveBubble()
    {
        // $00:D919/$00:D93A apply drag and integrate before the
        // projectile's own horizontal snap and upward-speed clamp.
        velocityX = (short) (velocityX + (velocityX < 0 ? accelerationX : -accelerationX));
        velocityUp -= (short) accelerationUp;
        Origin += Velocity;
        if ((velocityX >> 8) == 0)
        {
            velocityX = 0;
            accelerationX = 0;
        }
        if (velocityUp < -0x100)
        {
            velocityUp = -0x100;
            accelerationUp = 0;
        }
    }

    internal void AdvanceBubbleAnimation()
    {
        var art = SeaCanthller.Data.Art.OriginalAnimation;
        Animation.Advance(art.Table & 0xFF0000, art.Read);
    }

    internal void MoveVolley(Vector player)
    {
        byte previousHeading = Heading;
        if (Homing)
        {
            if (--SteeringTimer == 0)
            {
                SteeringTimer = 15;
                int x = player.X.Floor() - Origin.X.Floor();
                int up = Origin.Y.Floor() - player.Y.Floor();
                int target = X2Cx4Geometry.Heading(x, up) >> 1;
                int difference = unchecked((sbyte) (target - Heading));
                Heading = unchecked((byte) (Heading + System.Math.Clamp(difference, -32, 32)));
            }
        }
        else if (!loadedTurn)
        {
            loadedTurn = true;
        }
        else if (turn > 0 ? Heading >= 192 : Heading is >= 128 and < 192)
        {
            Homing = true;
            SteeringTimer = 15;
        }
        else
        {
            Heading = unchecked((byte) (Heading + turn));
        }

        if ((previousHeading & 0xF0) != (Heading & 0xF0))
        {
            var art = SeaCanthller.Data.Art.OriginalAnimation;
            Animation.Set(art.Table, VolleyPoses[(Heading >> 4) & 7], art.Read);
        }
        Vector movement = X2Cx4Geometry.Velocity(Heading * 2, 0x200);
        velocityX = (short) (movement.X.RawValue >> 8);
        velocityUp = (short) (-movement.Y.RawValue >> 8);
        Origin += movement;
    }
}
