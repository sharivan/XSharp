using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Fixed.Physics;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Entities.Enemies;

internal readonly record struct AclandaHeadShot(int OffsetX, int OffsetY, Vector Velocity);

/// <summary>Device-free $29:B1DD..B32D head AI. Damage, parent validity and pool allocation are supplied by the actor.</summary>
[Serializable]
internal sealed class AclandaHead
{
    internal byte Attack
    {
        get; private set;
    }
    internal byte Substate
    {
        get; private set;
    }
    internal AclandaAnimation Animation { get; private set; } = new();
    internal void Reset()
    {
        Attack = 0;
        Substate = 0;
        Animation.Set(11);
    }
    internal AclandaHeadShot? Step(AclandaBody body, int integerX, int integerY, int playerX, int playerY, bool facingRight)
    {
        if (Attack == 0)
        {
            if (body.Attack == AclandaAttack.HeadShot)
            {
                Attack = 2;
                Substate = 0;
            }
            Animation.Advance();
            return null;
        }
        AclandaHeadShot? shot = null;
        switch (Substate)
        {
            case 0:
                Substate = 2;
                Animation.Set(13);
                goto case 2;
            case 2:
                if (Animation.EndMarker)
                {
                    short difference = unchecked((short) (integerX - playerX));
                    short distance = unchecked((short) (difference < 0 ? -difference : difference));
                    bool close = unchecked((short) (distance - 64)) < 0;
                    Substate = close ? (byte) 4 : (byte) 6;
                    Animation.Set(close ? (byte) 14 : (byte) 15);
                }
                break;
            case 4:
                if (Animation.EndMarker)
                {
                    shot = new(facingRight ? -7 : 7, -44, new(facingRight ? 4 : -4, 0));
                    Substate = 8;
                    Animation.Set(11);
                }
                break;
            case 6:
                if (Animation.EndMarker)
                {
                    int offset = facingRight ? -10 : 10;
                    shot = new(offset, -51, MovementUtil.GetObliqueLaunchVelocity(
                        new Vector(unchecked((ushort) (integerX + offset)), unchecked((ushort) (integerY - 51))),
                        new Vector(playerX, playerY), 5.5, 0.25, AclandaAimData.Coefficients));
                    Substate = 8;
                    Animation.Set(12);
                }
                break;
            case 8:
                body.FinishHeadAttack();
                Attack = 0;
                Substate = 0;
                return null; // Completion does not advance animation in $B318.
        }
        Animation.Advance();
        return shot;
    }
}
