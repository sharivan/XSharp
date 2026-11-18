using XSharp.Enemies.Common.Native;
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
    internal Vector Origin { get; private set; }
    internal Vector Velocity => (FixedSingle.FromSubpixels(velocityX), FixedSingle.FromSubpixels(-velocityUp));
    internal byte Heading => heading;
    internal int Life => life;
    internal int SteeringTimer => steeringTimer;
    internal bool Homing => homing;
    internal bool IsVolley { get; private set; }

    private short velocityX, velocityUp;
    private int life, steeringTimer;
    private int accelerationX, accelerationUp;
    private byte heading;
    private int turn;
    private bool loadedTurn;
    private bool homing;

    internal void Initialize(bool volley, int subtype, Vector origin, Vector parentVelocity)
    {
        Origin = origin;
        IsVolley = volley;
        velocityX = (short)(parentVelocity.X.RawValue >> 8);
        velocityUp = (short)(-parentVelocity.Y.RawValue >> 8);
        var art = SeaCanthller.Data.Art.OriginalAnimation;
        if (volley)
        {
            life = 180;
            heading = 64;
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

    internal bool TickLifetime() => !IsVolley || --life != 0;

    internal void MoveBubble()
    {
        // $00:D919/$00:D93A apply drag and integrate before the
        // projectile's own horizontal snap and upward-speed clamp.
        velocityX = (short)(velocityX + (velocityX < 0 ? accelerationX : -accelerationX));
        velocityUp -= (short)accelerationUp;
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
        byte previousHeading = heading;
        if (homing)
        {
            if (--steeringTimer == 0)
            {
                steeringTimer = 15;
                int x = player.X.Floor() - Origin.X.Floor();
                int up = Origin.Y.Floor() - player.Y.Floor();
                int target = X2Cx4Geometry.Heading(x, up) >> 1;
                int difference = unchecked((sbyte)(target - heading));
                heading = unchecked((byte)(heading + System.Math.Clamp(difference, -32, 32)));
            }
        }
        else if (!loadedTurn)
        {
            loadedTurn = true;
        }
        else if (turn > 0 ? heading >= 192 : heading is >= 128 and < 192)
        {
            homing = true;
            steeringTimer = 15;
        }
        else
        {
            heading = unchecked((byte)(heading + turn));
        }

        if ((previousHeading & 0xF0) != (heading & 0xF0))
        {
            var art = SeaCanthller.Data.Art.OriginalAnimation;
            Animation.Set(art.Table, VolleyPoses[(heading >> 4) & 7], art.Read);
        }
        Vector movement = X2Cx4Geometry.Velocity(heading * 2, 0x200);
        velocityX = (short)(movement.X.RawValue >> 8);
        velocityUp = (short)(-movement.Y.RawValue >> 8);
        Origin += movement;
    }
}
