using XSharp.Math.Fixed;
using Vector = XSharp.Math.Fixed.Geometry.Vector;

namespace XSharp.Bosses.X3;

/// <summary>X3 USA event $57. One Step per body dispatch. The host supplies room gates,
/// contact results, accepted damage and random draws in the original update order.</summary>
[XSharp.Serialization.Serializable]
public sealed class ToxicSeahorseControl
{
    public const byte EventId = 0x57;
    public const byte ProjectileId = 0x23;
    public enum Move : byte { Jump, Liquid = 2, Single = 4, Recovery = 6, Pair = 8, Stagger = 10 }

    public readonly record struct Input(int PlayerX, Vector Camera, bool Rematch = false, byte RematchSlot = 0,
        bool Cleared = false, bool RoomBusy = false, bool EntryReady = false, byte Contact = 0,
        Vector? ResolvedOrigin = null, int FreeProjectiles = 0, bool PaletteComplete = false,
        byte AcceptedDamage = 0, byte WeaponColumn = 0,
        Func<Vector, Vector, bool, ToxicSeahorseTerrain.Contact>? Terrain = null);

    /// <summary>Integer spawn point only. The host retains the allocated slot's fractional coordinates.</summary>
    public readonly record struct Shot(Vector Origin, bool FacingRight, bool Paired, bool Second);
    public struct Result
    {
        public bool Remove, BeginRoom, BeginFight, BeginDefeat;
        public bool ProbeTerrain, Allocate, LoadLiquidPalette, RestorePalette, PollPalette;
        public Shot? FirstShot, SecondShot;
        public byte? Sound, HitSound;
    }

    public Vector Origin { get; private set; }
    public Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    public bool FacingRight { get; private set; }
    public bool Removed { get; private set; }
    public byte Mode { get; private set; }
    public byte Action { get; private set; }
    public Move CurrentMove => (Move) Action;
    public byte Substep { get; private set; }
    public byte Timer { get; private set; }
    public byte JumpsLeft { get; private set; }
    public byte Health => (byte) (health & 0x7F);
    public byte ContactDamage { get; private set; }
    public byte Receiver { get; private set; }
    public byte FlashTime { get; private set; }
    public byte Animation { get; private set; }
    public byte FrameTime { get; private set; }
    public byte Pose => CurrentFrame.Pose;
    public byte Flags => CurrentFrame.Flags;

    private byte health, normalReceiver, flight, frameIndex;
    private short horizontal, upward;

    public bool Airborne => flight != 0;

    public ToxicSeahorseControl() { }
    public ToxicSeahorseControl(Vector placement) => Origin = placement;

    public Result Step(Input input, Func<byte> random,
        Func<ToxicSeahorseContact.ResolvedHit?>? weapons = null)
    {
        Result result = default;
        if (Removed || Mode == 4)
            return result;
        if (Mode == 0)
        {
            if (!Enter(input, random, ref result))
                return result;
        }
        else
        {
            // $13:E641 calls the flash helper before movement and checks hits afterwards.
            if (FlashTime != 0 && --FlashTime == 0)
                Receiver = normalReceiver;
            switch (CurrentMove)
            {
                case Move.Jump:
                    Jump(input, random, ref result);
                    break;
                case Move.Liquid:
                    Liquid(input, random, ref result);
                    break;
                case Move.Single:
                    Single(input, ref result);
                    break;
                case Move.Recovery:
                    if (--Timer == 0)
                    {
                        // $13:E8FE tests bit 4, including the clear bit at full health.
                        if ((health & 16) == 0 && (random() & 1) != 0)
                        {
                            ChangeMove(Move.Liquid);
                            SetAnimation(0);
                        }
                        else
                            ChooseJumps(random());
                    }
                    break;
                case Move.Pair:
                    Pair(input, ref result);
                    break;
                case Move.Stagger:
                    Stagger(input, ref result);
                    break;
            }
            if (weapons?.Invoke() is { } hit)
                input = input with { AcceptedDamage = hit.Damage, WeaponColumn = hit.Weapon };
            ResolveHit(input, ref result);
        }
        AdvanceAnimation();
        return result;
    }

    // $13:E4D1..E640. Only the placement's fractional bytes survive the camera placement.
    private bool Enter(Input input, Func<byte> random, ref Result result)
    {
        if (Action == 0)
        {
            if (input.Rematch ? input.RematchSlot != 7 : input.Cleared)
                Removed = result.Remove = true;
            else if (!input.Rematch || !input.RoomBusy)
            {
                result.BeginRoom = true;
                Action = 2;
            }
            return false;
        }
        if (Action == 2)
        {
            if (!input.EntryReady)
                return false;
            Face(input.PlayerX);
            Receiver = normalReceiver = 0x15;
            ContactDamage = 2;
            Origin = input.Camera.RoundToFloor() + (200, -32) + (Origin - Origin.RoundToFloor());
            upward = -768;
            Action = 4;
            Substep = 2;
            SetAnimation(4);
            return true;
        }
        switch (Substep)
        {
            case 2:
                Origin += Velocity;
                if (unchecked((short) (input.Camera.Y.Floor() + 152 - Origin.Y.Floor())) < 0 &&
                    (ResolveTerrain(input, ref result) & 4) != 0)
                {
                    Substep = 4;
                    Timer = 20;
                    SetAnimation(0x12);
                }
                break;
            case 4:
                if (Timer != 0)
                    Timer--;
                else
                {
                    SetAnimation(0x16);
                    Substep = 6;
                }
                break;
            case 6:
                if (EndMarker)
                {
                    Substep = 8;
                    Timer = 2;
                }
                break;
            case 8:
                if (--Timer != 0)
                    break;
                Timer = 2;
                if (Health < 32)
                {
                    health = (byte) ((Health + 1) | 0x80);
                    result.Sound = 0x15;
                }
                else
                {
                    Mode = 2;
                    ChooseJumps(random());
                    Timer = 30;
                    result.BeginFight = true;
                }
                break;
        }
        return true;
    }

    private void Face(int playerX) => FacingRight = unchecked((short) (playerX - Origin.X.Floor())) >= 0;

    private void ChangeMove(Move move)
    {
        Action = (byte) move;
        Substep = 0;
    }

    private void ChooseJumps(byte roll)
    {
        JumpsLeft = (byte) ((roll & 1) + 1);
        ChangeMove(Move.Jump);
    }

    private byte ResolveTerrain(Input input, ref Result result)
    {
        result.ProbeTerrain = true;
        if (input.Terrain != null)
        {
            var hit = input.Terrain(Origin, Velocity, Airborne);
            Origin = hit.Position;
            return hit.Flags;
        }
        if (input.ResolvedOrigin is Vector position)
            Origin = position;
        return input.Contact;
    }

    private byte MoveWithGravity(Input input, ref Result result)
    {
        upward = unchecked((short) (upward - 64));
        Origin += Velocity;
        return ResolveTerrain(input, ref result);
    }

    // $13:E6D4..E788. Both the takeoff and landing handlers read the previous update's script flags.
    private void Jump(Input input, Func<byte> random, ref Result result)
    {
        switch (Substep)
        {
            case 0:
                Face(input.PlayerX);
                upward = 7 * 256;
                horizontal = unchecked((short) ((input.PlayerX - Origin.X.Floor()) << 2));
                Substep = 2;
                SetAnimation(3);
                break;
            case 2:
                if (EndMarker)
                {
                    flight = 1;
                    Substep = 4;
                }
                break;
            case 4:
                byte contact = MoveWithGravity(input, ref result);
                if ((contact & 4) != 0)
                {
                    Substep = 6;
                    flight = 0;
                    result.Sound = 0x42;
                    SetAnimation(0x12);
                }
                else if ((contact & 3) != 0)
                    horizontal = 0;
                else if (upward < 0 && flight == 1)
                {
                    flight = 2;
                    SetAnimation(5);
                }
                break;
            case 6:
                if (!EndMarker)
                    break;
                Substep = 0;
                Face(input.PlayerX);
                if (--JumpsLeft != 0)
                    break;
                byte roll = (byte) (random() & 7);
                if (roll == 0)
                    ChooseJumps(roll);
                else
                {
                    ChangeMove(unchecked((sbyte) (health - 16)) < 0 ? Move.Pair : Move.Single);
                    Timer = 10;
                    SetAnimation(0);
                }
                break;
        }
    }

    // $13:E89F..E919, $13:E928..E959, $13:E9DC..EA66.
    private void Single(Input input, ref Result result)
    {
        switch (Substep)
        {
            case 0:
                if (--Timer != 0)
                    return;
                Substep = 2;
                Timer = 30;
                result.Allocate = true;
                if (input.FreeProjectiles > 0)
                    result.FirstShot = new Shot(Origin.RoundToFloor(), FacingRight, false, false);
                SetAnimation(6);
                break;
            case 2:
                if (--Timer != 0)
                    return;
                Substep = 4;
                SetAnimation(8);
                break;
            case 4:
                if (EndMarker)
                {
                    Timer = 30;
                    SetAnimation(7);
                    Substep = 6;
                }
                break;
            case 6:
                Recover();
                break;
        }
    }

    private void Pair(Input input, ref Result result)
    {
        switch (Substep)
        {
            case 0:
                if (--Timer == 0)
                {
                    Substep = 2;
                    SetAnimation(0x0D);
                }
                break;
            case 2:
                if ((Flags & 0x40) == 0)
                    return;
                result.Allocate = true;
                Vector point = Origin.RoundToFloor() + (FacingRight ? 32 : -32, -38);
                if (input.FreeProjectiles > 0)
                    result.FirstShot = new Shot(point, FacingRight, true, false);
                if (input.FreeProjectiles > 1)
                    result.SecondShot = new Shot(point, FacingRight, true, true);
                result.Sound = 0x74;
                Timer = 8;
                Substep = 4;
                break;
            case 4:
                Recover();
                break;
        }
    }

    private void Recover()
    {
        if (--Timer != 0)
            return;
        Timer = 120;
        ChangeMove(Move.Recovery);
        SetAnimation(1);
    }

    // $13:E789..E89E. The palette helper reports equality before changing any channel.
    private void Liquid(Input input, Func<byte> random, ref Result result)
    {
        switch (Substep)
        {
            case 0:
                result.LoadLiquidPalette = true;
                Timer = 4;
                Receiver = normalReceiver = 0x0D;
                ContactDamage = 4;
                Substep = 2;
                break;
            case 2:
            case 14:
                if (--Timer != 0)
                    return;
                Timer = 4;
                result.PollPalette = true;
                if (!input.PaletteComplete)
                    return;
                if (Substep == 2)
                {
                    Substep = 4;
                    result.Sound = 0x70;
                    SetAnimation(0x13);
                }
                else
                {
                    Receiver = normalReceiver = 0x15;
                    ContactDamage = 2;
                    ChooseJumps(random());
                }
                break;
            case 4:
                if (EndMarker)
                {
                    Substep = 6;
                    SetAnimation(0x15);
                }
                break;
            case 6:
                if (EndMarker)
                {
                    Substep = 8;
                    Origin += (0, 256);
                    Timer = 120;
                }
                break;
            case 8:
                if (--Timer != 0)
                    return;
                // $06:ECEA replaces only the integer X low byte, preserving page and fraction.
                ReadOnlySpan<byte> columns = [56, 56, 80, 104, 128, 152, 176, 200];
                Origin += (columns[random() & 7] - (Origin.X.Floor() & 255), -256);
                Substep = 10;
                result.Sound = 0x71;
                SetAnimation(0x11);
                break;
            case 10:
                if (EndMarker)
                {
                    Substep = 12;
                    SetAnimation(0x14);
                }
                break;
            case 12:
                if (EndMarker)
                {
                    result.RestorePalette = true;
                    Timer = 4;
                    Substep = 14;
                    SetAnimation(0);
                }
                break;
        }
    }

    // $13:E64E..E6AD receives the shared weapon pass result after the action.
    private void ResolveHit(Input input, ref Result result)
    {
        health = Health;
        if (input.AcceptedDamage == 0)
            return;
        if (input.AcceptedDamage >= health)
        {
            health = 0;
            Mode = 4;
            Action = Substep = JumpsLeft = 0;
            SetAnimation(2);
            result.BeginDefeat = true;
            return;
        }
        health = (byte) ((health - input.AcceptedDamage) | 0x80);
        if (CurrentMove == Move.Stagger)
            return;
        if (ToxicSeahorseContact.IsWeakness(input.WeaponColumn))
        {
            Timer = 60;
            ChangeMove(Move.Stagger);
            SetAnimation(2);
        }
        FlashTime = 60;
        Receiver = 1;
        result.HitSound = 0x21;
    }

    private void Stagger(Input input, ref Result result)
    {
        if (Substep == 0)
        {
            Timer = 50;
            if (flight != 0)
                horizontal = upward = 0;
            Substep = 2;
        }
        else if (flight != 0)
        {
            // $04:C622 clears $2F on floor correction. The grounded timer starts next update.
            if ((MoveWithGravity(input, ref result) & 4) != 0)
                flight = 0;
        }
        else if (--Timer == 0)
        {
            FlashTime = 60;
            ChooseJumps(0);
        }
    }

    // $3F:B75F, assembly $92. Only scripts selected by the body are represented.
    // RepeatFrom indexes the destination of the end marker's relative branch.
    private readonly record struct Frame(byte Duration, byte Pose, byte Flags = 0);
    private sealed record Script(int RepeatFrom, Frame[] Frames);
    private static readonly Dictionary<byte, Script> Scripts = new()
    {
        [0] = new(0, [new(225, 1, 0x80)]),
        [1] = new(0, [new(4, 2), new(4, 3), new(4, 41), new(4, 40), new(4, 39), new(4, 38), new(4, 37), new(4, 36, 0x80)]),
        [2] = new(0, [new(4, 4), new(4, 5, 0x80)]),
        [3] = new(2, [new(4, 22), new(4, 8), new(225, 8, 0x80)]),
        [4] = new(0, [new(225, 8, 0x80)]),
        [5] = new(0, [new(225, 9, 0x80)]),
        [6] = new(2, [new(5, 10), new(5, 11), new(5, 12, 0x80)]),
        [7] = new(0, [new(5, 14, 0x80)]),
        [8] = new(1, [new(5, 13), new(5, 14, 0x80)]),
        [0x0D] = new(2, [new(4, 17), new(4, 18, 0x40), new(255, 19, 0x80)]),
        [0x11] = new(0, [new(4, 25), new(4, 31), new(4, 30), new(4, 29), new(4, 28), new(4, 27), new(4, 26), new(4, 32, 0x80)]),
        [0x12] = new(0, [new(8, 7), new(5, 0), new(255, 0, 0x80)]),
        [0x13] = new(0, [new(5, 0), new(5, 6), new(5, 7, 0x80)]),
        [0x14] = new(0, [new(5, 7), new(5, 6), new(5, 0, 0x80)]),
        [0x15] = new(0, [new(5, 7), new(5, 32), new(5, 26), new(5, 27), new(5, 28), new(5, 29), new(5, 30), new(5, 31), new(5, 25, 0x80)]),
        [0x16] = new(11, [new(4, 0), new(2, 2), new(2, 3), new(2, 41), new(2, 40), new(2, 39), new(2, 38),
            new(2, 37), new(2, 36), new(4, 15), new(5, 16), new(5, 0, 0x80)])
    };

    private Frame CurrentFrame => Scripts[Animation].Frames[frameIndex];
    private bool EndMarker => (Flags & 0x80) != 0;

    private void SetAnimation(byte selector)
    {
        Animation = selector;
        frameIndex = 0;
        FrameTime = CurrentFrame.Duration;
    }

    private void AdvanceAnimation()
    {
        if (--FrameTime != 0)
            return;
        frameIndex = EndMarker ? (byte) Scripts[Animation].RepeatFrom : (byte) (frameIndex + 1);
        FrameTime = CurrentFrame.Duration;
    }
}
