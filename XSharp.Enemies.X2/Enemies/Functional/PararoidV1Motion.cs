using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 USA $01:BBF9..BDE0: four vertical arcs and a 25-update horizontal charge.
/// Coordinates and speeds use the original 24.8 and signed 8.8 representations.</summary>
[XSharp.Serialization.Serializable]
internal sealed class PararoidV1Motion
{
    internal Vector Origin
    {
        get; private set;
    }
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    internal NativeSpriteAnimation Animation { get; } = new();
    internal Direction Facing
    {
        get; private set;
    }
    internal byte State { get; private set; } = 2;
    internal byte Phase
    {
        get; private set;
    }
    internal byte Step
    {
        get; private set;
    }
    internal byte TurnTimer { get; private set; } = 1;
    internal byte AttackTimer { get; private set; } = 1;
    internal byte Gravity { get; private set; } = 128;
    internal int Age
    {
        get; private set;
    }
    private short horizontal, upward = -640;
    private int anchorY;
    private byte savedPhase, savedStep;
    private bool charging;

    internal PararoidV1Motion(Vector origin, bool startFacingRight)
    {
        // $01:BC25 clears only the vertical fraction.
        Origin = (origin.X, origin.Y.Floor());
        anchorY = Origin.Y.Floor();
        Facing = startFacingRight ? Direction.RIGHT : Direction.LEFT;
        horizontal = (short) (Facing.GetHorizontalSignal() * 128);
        Set(11);
    }

    internal void Advance(Vector player, bool entryCarry = false)
    {
        Age++;
        if (State == 4)
        {
            if (!charging)
            {
                charging = true;
                AttackTimer = 25;
                horizontal = (short) (Facing.GetHorizontalSignal() * 1280);
                Set(12);
            }
            // $00:D9E3 changes X only: the vertical arc and its speed are suspended.
            Origin += (FixedSingle.FromSubpixels(horizontal), 0);
            if (--AttackTimer == 0)
            {
                horizontal = (short) (Facing.GetHorizontalSignal() * 128);
                AttackTimer = 10;
                Phase = savedPhase;
                Step = savedStep;
                State = 2;
                charging = false;
            }
        }
        else
        {
            bool carry = MoveArc(entryCarry);
            if (--TurnTimer == 0)
            {
                TurnTimer = 21;
                // $01:BC6B branches on the result sign, but $01:BC88 consumes the unsigned no-borrow flag.
                int playerX = player.X.Floor(), bodyX = Origin.X.Floor();
                int delta = unchecked((short) (playerX - bodyX));
                carry = unchecked((ushort) playerX >= (ushort) bodyX);
                Facing = delta < 0 ? Direction.LEFT : Direction.RIGHT;
                horizontal = (short) (Facing.GetHorizontalSignal() * 128);
            }
            if (--AttackTimer == 0)
            {
                AttackTimer = 10;
                // $01:BC88 is ADC, not ADD: retain the preceding comparison's carry.
                int dy = unchecked((short) (Origin.Y.Floor() + 6 + (carry ? 1 : 0) - player.Y.Floor()));
                byte dx = unchecked((byte) (player.X.Floor() - Origin.X.Floor()));
                bool ahead = Facing == Direction.RIGHT ? dx < 56 : dx >= 200;
                if (System.Math.Abs(dy) < 24 && ahead)
                {
                    savedPhase = Phase;
                    savedStep = Step;
                    State = 4;
                }
            }
        }
        var data = PararoidV1.Data.Art.OriginalAnimation;
        Animation.Advance(data.Table & 0xFF0000, data.Read);
    }

    private bool MoveArc(bool entryCarry)
    {
        if (Step == 0)
        {
            Step = 2;
            Gravity = Phase is 0 or 6 ? (byte) 128 : (byte) 32;
            if (Phase == 4)
                upward = 640;
        }
        upward = unchecked((short) (upward + (Phase < 4 ? Gravity : -Gravity)));
        Origin += Velocity;
        // $01:BD17/$01:BD76 use the sign of the word difference for the arc and leave CMP carry for ADC.
        int y = Origin.Y.Floor();
        bool atOrAboveAnchor = unchecked((short) (anchorY - y)) >= 0;
        bool carry = Phase is 2 or 6 ? unchecked((ushort) anchorY >= (ushort) y) : entryCarry;
        bool finished = Phase switch
        {
            0 => upward >= 0,
            2 => atOrAboveAnchor,
            4 => upward < 0,
            6 => !atOrAboveAnchor,
            _ => throw new InvalidOperationException("Invalid native Pararoid flight phase.")
        };
        if (finished)
        {
            Phase = (byte) ((Phase + 2) & 6);
            Step = 0;
            Set(Phase is 2 or 4 ? 10 : 11);
        }
        return carry;
    }

    private void Set(int selector)
    {
        var data = PararoidV1.Data.Art.OriginalAnimation;
        Animation.Set(data.Table, selector, data.Read);
    }
}
