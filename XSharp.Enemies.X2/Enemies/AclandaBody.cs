using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Entities.Enemies;

internal enum AclandaAttack : byte
{
    Waiting = 0,
    BodyShot = 2,
    DoubleBodyShot = 4,
    HeadShot = 6
}

/// <summary>A request for original projectile dispatch 0x29 in the small projectile pool.</summary>
internal readonly record struct AclandaBodyShot(AclandaProjectileKind Kind, int OffsetX, int OffsetY);

/// <summary>
/// Device-free translation of X2 USA $29:AF31..B10F. Damage, object allocation,
/// head control and rendering are deliberately supplied by the owning actor.
/// </summary>
[Serializable]
internal sealed class AclandaBody
{
    // DBR is $06 at this point, so this is $06:DA72, not $29:DA72.
    private static readonly byte[] AttackChoices =
    [
        2, 2, 2, 4, 4, 4, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6,
        2, 2, 2, 2, 4, 4, 4, 4, 4, 6, 6, 6, 6, 6, 6, 6
    ];

    internal AclandaAttack Attack
    {
        get; private set;
    }
    internal byte Substate
    {
        get; private set;
    }
    internal byte Timer
    {
        get; private set;
    }
    internal bool HeadLost
    {
        get; private set;
    }
    internal AclandaAnimation Animation { get; private set; } = new();

    internal void Reset()
    {
        Attack = AclandaAttack.Waiting;
        Substate = 0;
        Timer = 30;
        HeadLost = false;
        Animation.Set(0);
    }

    internal void LoseHead()
    {
        HeadLost = true;
    }

    // $29:B318..B32D is executed by the head after it fires.
    internal void FinishHeadAttack()
    {
        Wait();
    }

    internal AclandaBodyShot? Step(int integerX, int playerIntegerX, bool facingRight, Func<ushort> drawRandom)
    {
        switch (Attack)
        {
            case AclandaAttack.Waiting:
                if (--Timer != 0)
                    return null;
                Timer = 30;
                // $08:F625 uses the sign of the 16-bit subtraction; equality faces left.
                short difference = unchecked((short) (integerX - playerIntegerX));
                if (facingRight ? difference >= 0 : difference < 0)
                    return null;
                if (HeadLost)
                    Attack = AclandaAttack.DoubleBodyShot;
                else
                {
                    int distance = difference < 0 ? -difference : difference;
                    int index = (drawRandom() & 15) + (distance < 150 ? 16 : 0);
                    Attack = (AclandaAttack) AttackChoices[index];
                }
                Substate = 0;
                return null;

            case AclandaAttack.BodyShot:
                return StepBodyShot(facingRight);

            case AclandaAttack.DoubleBodyShot:
                return StepDoubleBodyShot(facingRight);

            case AclandaAttack.HeadShot:
                if (HeadLost)
                    Wait();
                return null;

            default:
                throw new InvalidOperationException("Invalid Aclanda attack state.");
        }
    }

    private AclandaBodyShot? StepBodyShot(bool facingRight)
    {
        AclandaBodyShot? shot = null;
        switch (Substate)
        {
            case 0:
                Animation.Set(1);
                Substate = 2;
                break;
            case 2 when Animation.EndMarker:
                Substate = 4;
                Animation.Set(0);
                Timer = 60;
                shot = Shot(AclandaProjectileKind.NarrowBody, 22, facingRight);
                break;
            case 4:
                if (--Timer == 0)
                {
                    Wait();
                    Animation.Set(0);
                    shot = Shot(AclandaProjectileKind.NarrowBody, 10, facingRight);
                }
                break;
        }
        Animation.Advance();
        return shot;
    }

    private AclandaBodyShot? StepDoubleBodyShot(bool facingRight)
    {
        AclandaBodyShot? shot = null;
        switch (Substate)
        {
            case 0:
                Animation.Set(1);
                Substate = 2;
                break;
            case 2 when Animation.EndMarker:
                Animation.Set(5);
                Substate = 4;
                break;
            case 4 when Animation.EndMarker:
                Animation.Set(6);
                Substate = 6;
                Timer = 60;
                shot = Shot(AclandaProjectileKind.WideBody, 22, facingRight);
                break;
            case 6:
                if (--Timer == 0)
                {
                    Substate = 8;
                    Timer = 30;
                    shot = Shot(AclandaProjectileKind.WideBody, 10, facingRight);
                }
                break;
            case 8:
                if (--Timer == 0)
                    Wait();
                break;
        }
        // Unlike the single-shot path, $29:B0A7/B0F2 retain animation 6.
        Animation.Advance();
        return shot;
    }

    private static AclandaBodyShot Shot(AclandaProjectileKind kind, int distance, bool facingRight)
    {
        return new(kind, facingRight ? distance : -distance, -12);
    }

    private void Wait()
    {
        Attack = AclandaAttack.Waiting;
        Substate = 0;
        Timer = 30;
    }
}
