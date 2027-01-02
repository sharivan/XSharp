using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal readonly record struct PararoidR5Target(Vector Origin, Direction Facing, byte Pose,
    bool Eligible, bool Overlap, Keys ActionPresses = Keys.NONE, bool DirectionReleased = false);

/// <summary>X2 USA $01:B449..B8E1. The host supplies terrain, player pose/input and RNG;
/// no device, ROM image or reference-frame correction belongs to this controller.</summary>
[XSharp.Serialization.Serializable]
internal sealed class PararoidR5Motion
{
    internal Vector Origin
    {
        get; private set;
    }
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    internal Direction Facing
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();
    internal byte Mode
    {
        get; private set;
    }
    internal byte Step
    {
        get; private set;
    }
    internal byte Substep
    {
        get; private set;
    }
    internal byte Escape
    {
        get; private set;
    }
    internal byte InputChoice
    {
        get; private set;
    }
    internal byte InputClock
    {
        get; private set;
    }
    internal byte CollisionPhase { get; private set; } = 1;
    internal byte Contact
    {
        get; private set;
    }
    internal bool Attached => Mode == 14;
    // $01:B487 checks +$33 independently of the attachment mode.
    internal bool ContactSuppressed { get; private set; }
    internal bool ExpandedCollider
    {
        get; private set;
    }
    internal int Age
    {
        get; private set;
    }
    internal Keys ForcedHeld
    {
        get; private set;
    }
    internal Keys ForcedPressed
    {
        get; private set;
    }
    private short horizontal, upward;

    internal PararoidR5Motion(Vector origin, ushort subtype)
    {
        Origin = origin.RoundToFloor();
        Facing = (subtype & 64) == 0 ? Direction.LEFT : Direction.RIGHT;
        Set(0);
    }

    internal void Advance(PararoidR5Target target, Func<ushort> random, Func<Vector, CollisionData> terrain)
    {
        Age++;
        switch (Mode)
        {
            case 0:
                Mode = 2;
                goto case 2;
            case 2:
                Step = Substep = 0; // $01:B4E4 also clears the interrupted escape hop.
                Move();
                Animate();
                if (!SuppressCollision(terrain))
                {
                    Resolve(terrain);
                    if ((Contact & 3) != 0)
                        horizontal = 0;
                    if ((Contact & 4) != 0)
                    {
                        Set(2);
                        Mode = 4;
                        break;
                    }
                }
                upward = System.Math.Max(upward, (short) -1280);
                TryAttach(target, random);
                break;
            case 4:
                Animate();
                if ((Animation.Flags & 128) != 0)
                {
                    ExpandedCollider = false;
                    Mode = 8;
                    Set(0);
                }
                break;
            case 8:
                // $01:B566..B56A branches on the 16-bit subtraction's sign, preserved by SEP.
                Facing = unchecked((short) (target.Origin.X.Floor() - Origin.X.Floor())) < 0 ? Direction.LEFT : Direction.RIGHT;
                Set(1);
                Mode = 10;
                Step = 0;
                Animate();
                break;
            case 10:
                if (Step == 0)
                {
                    horizontal = (short) (Facing.GetHorizontalSignal() * 320);
                    upward = (short) ((random() & 2) == 0 ? 1008 : 784);
                    Step = 2;
                    OpenJumpCollider();
                }
                else if (Step == 2)
                    OpenJumpCollider();
                else
                {
                    Move();
                    if (!SuppressCollision(terrain))
                    {
                        if (upward >= 0)
                            Resolve(terrain);
                        if (upward < 0 || (Contact & 8) != 0)
                        {
                            upward = 0;
                            Mode = 2;
                            Step = 0;
                        }
                        if ((Contact & 3) != 0)
                        {
                            // $01:B611..B617 clears 1A and 1D twice, not the two complete words.
                            horizontal = unchecked((short) (horizontal & 0xFF00));
                            upward = (short) (upward & 255);
                        }
                    }
                    TryAttach(target, random);
                }
                Animate();
                break;
            case 14:
                if (Step == 0)
                {
                    if ((Animation.Flags & 64) != 0)
                        Step = 2;
                }
                else
                    SetForcedInput();
                Follow(target);
                if (Escape >= 20)
                    BeginEscape();
                else
                {
                    // $01:B6A1 tests the direction transition, then action edges.
                    if (target.DirectionReleased)
                        Escape += 2;
                    if ((target.ActionPresses & (Keys.ACTION_KEYS | Keys.LWS | Keys.RWS)) != 0)
                        Escape++;
                    if (!target.Eligible || terrain(Origin) == CollisionData.LADDER)
                        BeginEscape();
                }
                Animate();
                break;
            case 16:
                EscapeMotion(terrain);
                Animate();
                break;
        }
    }

    private void TryAttach(PararoidR5Target target, Func<ushort> random)
    {
        ContactSuppressed = target.Eligible && target.Overlap; // $01:B8DA / B8DF
        if (!ContactSuppressed)
            return;
        InputChoice = (byte) (random() & 6);
        Escape = 0;
        Mode = 14;
        Step = 0;
        Set(7);
    }

    private void Follow(PararoidR5Target target)
    {
        var data = PararoidR5.Data.Art.OriginalAnimation;
        int pose = target.Pose & 127;
        int dx = unchecked((sbyte) data.Read(0x06C1C3 + pose * 2, true));
        int dy = unchecked((sbyte) data.Read(0x06C1C4 + pose * 2, true));
        if (target.Facing == Direction.RIGHT)
            dx = -dx;
        Origin = new Vector(target.Origin.X.Floor() + dx, target.Origin.Y.Floor() + dy) + (Origin - Origin.RoundToFloor());
        Facing = target.Facing;
    }

    private void SetForcedInput()
    {
        Keys key = InputChoice switch
        {
            0 => Keys.SHOT,
            2 or 6 => Keys.JUMP,
            4 => Keys.DASH,
            _ => Keys.NONE
        };
        ForcedHeld = key == Keys.SHOT ? Keys.NONE : key;
        ForcedPressed = key == Keys.SHOT || (InputClock & 7) == 0 ? key : Keys.NONE;
        if (key != Keys.SHOT)
            InputClock++;
    }

    private void BeginEscape()
    {
        Mode = 16;
        Step = 0;
    }

    private void EscapeMotion(Func<Vector, CollisionData> terrain)
    {
        if (Step == 0)
        {
            ForcedHeld = ForcedPressed = Keys.NONE;
            ExpandedCollider = true;
            CollisionPhase = 0;
            Facing = Facing.Oposite();
            Step = 2;
            Substep = 0;
        }
        if (Step == 2)
        {
            switch (Substep)
            {
                case 0:
                    horizontal = (short) (Facing.GetHorizontalSignal() * 320);
                    upward = 784;
                    Set(1);
                    Substep = 2;
                    goto case 2;
                case 2:
                    if ((Animation.Flags & 64) != 0)
                    {
                        // $01:B7B5 selects the centered terrain box again after each landing.
                        ExpandedCollider = true;
                        Substep = 4;
                    }
                    break;
                case 4:
                    Substep = 6;
                    break;
                case 6:
                    Move();
                    if (SuppressCollision(terrain))
                    {
                        upward = 0;
                        Step = 4;
                        Substep = 0;
                        break;
                    }
                    Resolve(terrain);
                    // $01:B7D3..B7E5 tests the ceiling, then walls, then vertical speed.
                    if ((Contact & 8) == 0 && (Contact & 3) != 0)
                        ResumeFalling();
                    else if ((Contact & 8) != 0 || upward < 0)
                    {
                        upward = 0;
                        Step = 4;
                        Substep = 0;
                    }
                    break;
            }
        }
        else if (Step == 4)
        {
            Move();
            if (!SuppressCollision(terrain))
            {
                Resolve(terrain);
                if ((Contact & 4) != 0)
                {
                    Set(2);
                    Step = 6;
                    Substep = 0;
                }
            }
            if ((Contact & 3) != 0)
                ResumeFalling();
            else
                upward = System.Math.Max(upward, (short) -1280);
        }
        else if (Step == 6 && (Animation.Flags & 128) != 0)
        {
            ContactSuppressed = false; // $01:B84E, first detached landing animation finished.
            ExpandedCollider = false;
            Step = 2;
            Substep = 0;
            Set(0);
        }
    }

    private void ResumeFalling()
    {
        upward = 0;
        Mode = 2;
        Step = 0;
    }
    private void OpenJumpCollider()
    {
        if ((Animation.Flags & 64) != 0)
        {
            ExpandedCollider = true;
            Step = 4;
        }
    }
    private void Move()
    {
        upward = unchecked((short) (upward - 48));
        Origin += Velocity;
    }

    private bool SuppressCollision(Func<Vector, CollisionData> terrain)
    {
        if (CollisionPhase == 1)
            return false;
        var before = Origin;
        Resolve(terrain);
        Origin = before;
        if (Contact != 0)
            return true;
        CollisionPhase++;
        return false;
    }

    private void Resolve(Func<Vector, CollisionData> terrain)
    {
        // The second descriptor at $06:C19E/C1A8 supplies the terrain shape.
        int offset = ExpandedCollider ? 0 : 4 * Facing.GetHorizontalSignal();
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        var fraction = Origin - Origin.RoundToFloor();
        Contact = 0;
        // Moving modes keep native field 2F nonzero: $08:CDF8 disables the
        // four-pixel floor tolerance used by ordinary grounded controllers.
        int foot = y + 5;
        if (upward <= 0 && (Solid(x + offset - 6, foot) || Solid(x + offset, foot) || Solid(x + offset + 6, foot)))
        {
            y = (foot & ~15) - 6;
            Contact |= 4;
        }
        int head = y - 5;
        if (upward > 0 && (Solid(x + offset - 6, head) || Solid(x + offset, head) || Solid(x + offset + 6, head)))
        {
            y = (head & ~15) + 21;
            Contact |= 8;
        }
        int sign = horizontal > 0 ? 1 : -1;
        int edge = x + offset + sign * 6;
        if (horizontal != 0 && (Solid(edge, y - 3) || Solid(edge, y) || Solid(edge, y + 3)))
        {
            x = (edge & ~15) + (sign < 0 ? 16 : -1) - offset - sign * 6;
            Contact |= (byte) (sign < 0 ? 1 : 2);
        }
        Origin = new Vector(x, y) + fraction;
        bool Solid(int px, int py) => terrain((px, py)).IsSolidBlock();
    }

    private void Set(int selector)
    {
        var data = PararoidR5.Data.Art.OriginalAnimation;
        Animation.Set(data.Table, selector, data.Read);
    }
    private void Animate()
    {
        var data = PararoidR5.Data.Art.OriginalAnimation;
        Animation.Advance(data.Table & 0xFF0000, data.Read);
    }
}
