using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Entities.Enemies;

internal enum ScriverMode : byte
{
    Proximity = 2, Idle = 8, DrillWindup = 10, Drilling = 12, DrillRecovery = 14,
    Jump = 16, Landing = 18, Turn = 20, Airborne = 22
}

internal readonly record struct ScriverControlStep(bool Move, int OffsetX = 0, int OffsetY = 0);

/// <summary>
/// Original X2 USA $07:90AF..9327 control and animation. World sweeps, activation,
/// damage and lifecycle are supplied by the actor; this class never creates devices.
/// </summary>
[Serializable]
internal sealed class ScriverControl
{
    internal ScriverMode Mode
    {
        get; private set;
    }
    internal byte Substate
    {
        get; private set;
    }
    internal byte IdleTimer
    {
        get; private set;
    }
    internal byte FacingClock
    {
        get; private set;
    }
    internal byte CanFace
    {
        get; private set;
    }
    internal bool FacingRight
    {
        get; private set;
    }
    internal bool DrillTipContact
    {
        get; private set;
    }
    internal bool FollowFloor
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
    } // Native convention: positive upward, 8.8.
    internal ushort CollisionDefinition
    {
        get; private set;
    }
    internal ScriverAnimation Animation { get; private set; } = new();
    private ushort homeX;
    private bool pendingMotion;

    // $90F3 and $9177 call D813 only from proximity-wait and airborne
    // control. In particular, the jumping routine retains offscreen actors.
    internal bool ChecksCameraBounds => Mode == ScriverMode.Airborne || Mode == ScriverMode.Proximity && Substate == 0;

    internal void Reset(ushort integerX, bool right, bool waitForProximity)
    {
        homeX = integerX;
        FacingRight = right;
        VelocityX = 0;
        VelocityY = 0;
        Mode = waitForProximity ? ScriverMode.Proximity : ScriverMode.Jump;
        Substate = Mode == ScriverMode.Jump ? (byte) 4 : (byte) 0;
        IdleTimer = 0;
        FacingClock = 149;
        CanFace = 0;
        DrillTipContact = false;
        CollisionDefinition = 0xC16B;
        pendingMotion = false;
        FollowFloor = true;
        Animation.Set(0);
    }

    internal void ResetAfterLanding(ushort integerX, bool right, short landingSpeed)
    {
        Reset(integerX, right, false);
        VelocityY = landingSpeed;
        Mode = ScriverMode.Landing;
        Substate = 0;
        Animation.Set(6);
    }

    internal ScriverControlStep Step(int integerX, int integerY, int playerX, int playerY,
        bool playerAlive, Func<ushort, bool> touchesPlayer)
    {
        if (pendingMotion)
            throw new InvalidOperationException("Complete the previous world sweep before advancing the controller.");
        ScriverControlStep result = default;
        switch (Mode)
        {
            case ScriverMode.Landing:
            case ScriverMode.DrillRecovery:
                FollowFloor = true;
                DrillTipContact = false;
                Animation.Advance();
                if (Animation.EndMarker)
                {
                    Mode = ScriverMode.Idle;
                    CanFace = 8;
                    Animation.Set(0);
                }
                break;
            case ScriverMode.Idle:
                if (++IdleTimer == 30)
                {
                    IdleTimer = 0;
                    Mode = ScriverMode.Jump;
                    Substate = 0;
                    Animation.Set(5);
                }
                else if (playerAlive && touchesPlayer(0xC14D))
                {
                    Mode = ScriverMode.DrillWindup;
                    Animation.Set(2);
                }
                CollisionDefinition = 0xC16B;
                Animation.Advance();
                break;
            case ScriverMode.DrillWindup:
                Animation.Advance();
                if (Animation.EndMarker)
                {
                    Mode = ScriverMode.Drilling;
                    CanFace = 0;
                    CollisionDefinition = 0xC157;
                    Animation.Set(3);
                }
                break;
            case ScriverMode.Drilling:
                CollisionDefinition = 0xC161;
                DrillTipContact = playerAlive && touchesPlayer(0xC161);
                if (!playerAlive || !touchesPlayer(0xC14D))
                {
                    CollisionDefinition = 0xC16B;
                    Mode = ScriverMode.DrillRecovery;
                    Animation.Set(4);
                }
                else
                    CollisionDefinition = 0xC157;
                Animation.Advance();
                break;
            case ScriverMode.Proximity:
                if (Substate == 0 && (ushort) Abs16(integerX - playerX) < 96 && (ushort) Abs16(integerY - playerY) < 32)
                {
                    CollisionDefinition = 0xC16B;
                    Substate = 2;
                    Animation.Set(4);
                }
                Animation.Advance();
                if (Substate == 2 && Animation.EndMarker)
                {
                    Mode = ScriverMode.Jump;
                    Substate = 0;
                    CanFace++;
                    Animation.Set(5);
                }
                break;
            case ScriverMode.Turn:
                if (Substate == 0)
                {
                    Substate = 2;
                    Animation.Set(1);
                }
                Animation.Advance();
                if (Animation.EndMarker)
                {
                    Mode = ScriverMode.Idle;
                    Substate = 0;
                    CanFace++;
                    Animation.Set(0);
                }
                break;
            case ScriverMode.Jump:
                if (Substate == 0)
                {
                    short distance = unchecked((short) (integerX - homeX));
                    if (unchecked((short) (Abs16(distance) + 64 - 192)) >= 0 &&
                        (distance >= 0 ? FacingRight : !FacingRight))
                    {
                        Mode = ScriverMode.Turn;
                        Substate = 0;
                        CanFace++;
                        break;
                    }
                    CanFace = 0;
                    FollowFloor = false;
                    VelocityX = (short) (FacingRight ? 384 : -384);
                    VelocityY = 1280;
                    Substate = 2;
                }
                if (Substate == 2)
                {
                    // $92C9 doubles the flag byte and tests signed overflow, not animation completion.
                    if (((Animation.Flags >> 6) & 1) != ((Animation.Flags >> 7) & 1))
                    {
                        result = new(false, FacingRight ? 10 : -10, -6);
                        Substate = 4;
                    }
                    Animation.Advance();
                }
                else
                {
                    pendingMotion = true;
                    return new(true);
                }
                break;
            case ScriverMode.Airborne:
                FollowFloor = false;
                pendingMotion = true;
                return new(true);
            default:
                throw new InvalidOperationException("Unsupported Scriver controller state.");
        }
        UpdateFacing(integerX + result.OffsetX, playerX);
        return result;
    }

    /// <summary>Consumes a native-style sweep, preserving the incoming floor speed and collision mask.</summary>
    internal void CompleteMotion(int integerX, int playerX, short velocityX, short velocityY, byte contacts)
    {
        if (!pendingMotion)
            throw new InvalidOperationException("No Scriver world sweep is pending.");
        pendingMotion = false;
        VelocityX = velocityX;
        VelocityY = velocityY;
        if (Mode == ScriverMode.Jump)
        {
            if ((contacts & 8) != 0 || VelocityY < 0 || (contacts & 3) != 0)
            {
                if ((contacts & 3) != 0)
                    VelocityX = 0;
                VelocityY = 0;
                Mode = ScriverMode.Airborne;
                Substate = 0;
            }
            Animation.Advance();
        }
        else
        {
            if (VelocityY < -1536)
                VelocityY = -1536;
            if ((contacts & 4) != 0)
            {
                Mode = ScriverMode.Landing;
                Animation.Set(6);
            }
            else
            {
                if ((contacts & 3) != 0)
                    VelocityX = 0;
                Animation.Advance();
            }
        }
        UpdateFacing(integerX, playerX);
    }

    private void UpdateFacing(int integerX, int playerX)
    {
        FacingClock = unchecked((byte) (FacingClock + 1));
        if (FacingClock < 150)
            return;
        FacingClock--;
        if (CanFace == 0)
            return;
        FacingClock = 0;
        FacingRight = unchecked((short) (playerX - integerX)) >= 0;
    }

    private static short Abs16(int value)
    {
        short signed = unchecked((short) value);
        return unchecked((short) (signed < 0 ? -signed : signed));
    }
}
