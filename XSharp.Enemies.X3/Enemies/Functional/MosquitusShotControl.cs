using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>$08:B199. The returning shot, three floor programs and
/// the third program's children all share projectile ID $28.</summary>
[XSharp.Serialization.Serializable]
public sealed class MosquitusShotControl
{
    public const int Scripts = 0x3FA1B9;
    private NativeSpriteAnimation pose = new();
    private int interval, limit, window, presses, repeat;
    private Vector heldPlayer;
    private bool changed;
    public MosquitusAttack Kind { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public int Step { get; private set; }
    public int Angle { get; private set; }
    public int Timer { get; private set; }
    public int CellType { get; private set; }
    public int Image => pose.Frame;
    public int Remaining => pose.Remaining;
    public int Flags => pose.Flags;
    public int Script => pose.ScriptAddress;
    public bool Returning => Kind == MosquitusAttack.Returning && Step != 0;
    public bool Submitted { get; private set; }
    public bool Touching { get; private set; }
    public bool Retiring { get; private set; }
    public bool Restore { get; private set; }
    public bool CreateDrops { get; private set; }
    public bool Holding => Kind == MosquitusAttack.Drop && Step == 6;
    public Vector HeldPlayer => heldPlayer;
    public int Damage => Kind switch
    {
        MosquitusAttack.Returning => 8,
        MosquitusAttack.Drop => Step == 2 ? 2 : 0,
        _ => 4
    };
    public Box Region => Kind switch
    {
        MosquitusAttack.Returning => new(-8, -8, 16, 16),
        MosquitusAttack.FirstPair => new((0, -16), (-18, -18), (18, 18)),
        MosquitusAttack.SecondPair => (pose.Flags & 15) switch
        {
            2 => new((0, -12), (-18, -12), (18, 12)),
            4 => new((0, -20), (-18, -20), (18, 20)),
            6 => new((0, -32), (-18, -32), (18, 32)),
            _ => Box.EMPTY_BOX
        },
        MosquitusAttack.ThirdPair => new((0, -8), (-18, -10), (18, 10)),
        _ => Step == 2 ? new(-9, -9, 18, 18) : new((0, -6), (-12, -7), (12, 7))
    };

    private void Aim(int angle) => Velocity = X3Aim32.Velocity(angle) * 2;

    public void Start(Vector anchor, Vector fraction, MosquitusAttack kind, bool right,
        int turnDelay, int type, Func<int, bool, int> read)
    {
        Kind = kind;
        Origin = anchor.RoundToFloor() + fraction;
        if (Kind == MosquitusAttack.Returning)
        {
            Origin += (right ? -24 : 24, 4);
            Angle = right ? 12 : 20;
            Timer = interval = turnDelay;
            Aim(Angle);
            pose.Set(MosquitusControl.Scripts, 8, read);
            return;
        }
        if (Kind == MosquitusAttack.ThirdPair) Origin += (0, 2);
        Timer = 30;
        repeat = 10;
        CellType = type;
    }

    public void StartDrop(Vector anchor, Vector fraction, int ordinal, byte random,
        Func<int, bool, int> read)
    {
        Kind = MosquitusAttack.Drop;
        Origin = anchor.RoundToFloor() + (0, -10) + fraction;
        ReadOnlySpan<int> speed = [1, 0, -1, -3];
        int rise = ordinal is 0 or 3 ? 4 : 6;
        Velocity = (FixedSingle.FromSubpixels((speed[ordinal] << 8) + random),
            FixedSingle.FromSubpixels(-((rise << 8) + random)));
        Step = 2;
        pose.Set(Scripts, 3, read);
        Submit(read);
    }

    private void Submit(Func<int, bool, int> read)
    {
        Submitted = true;
        pose.Advance(0x3F0000, read);
    }

    // $08:B295 advances before turning. Contact and the 256th pass
    // instead aim at the owner. The return pass turns before movement.
    public bool Fly(Vector player, Vector owner, MosquitusControl.ResolveTerrain resolve,
        Func<Vector, bool> trigger, Func<Vector, bool> reachesOwner, Func<int, bool, int> read)
    {
        Touching = true;
        if (!Returning)
        {
            limit = (byte)(limit - 1);
            int contact = 0;
            if (limit != 0)
            {
                (Origin, contact) = resolve(Origin + Velocity, Velocity);
            }
            if (limit == 0 || contact != 0 || trigger(Origin))
            {
                Step = 2;
                Timer = 8;
                Aim(X3Aim32.Select(Origin, owner));
            }
            else if (--Timer == 0)
            {
                int distance = (X3Aim32.Select(Origin, player) - Angle) & 31;
                Timer = distance == 0 ? 2 * interval : interval;
                if (distance != 0)
                {
                    Angle = (Angle + (distance <= 16 ? 1 : -1)) & 31;
                    Aim(Angle);
                }
            }
        }
        else
        {
            if (--Timer == 0)
            {
                Timer = 8;
                Aim(X3Aim32.Select(Origin, owner));
            }
            Origin += Velocity;
            Retiring = reachesOwner(Origin);
        }
        Submit(read);
        return Retiring;
    }

    public void AdvanceCell(Func<int, bool, int> read)
    {
        CreateDrops = Touching = Submitted = false;
        switch (Kind)
        {
            case MosquitusAttack.FirstPair:
                if (Step == 0)
                {
                    if (--Timer == 0)
                    {
                        Step = 1;
                        pose.Set(Scripts, 0, read);
                    }
                    return;
                }
                if ((Flags & 128) != 0)
                {
                    if (--repeat == 0)
                    {
                        Restore = Retiring = true;
                        return;
                    }
                    Timer = 30;
                    Step = 0;
                }
                Touching = true;
                Submit(read);
                break;

            case MosquitusAttack.SecondPair:
                if (Step == 0)
                {
                    if (--Timer == 0)
                    {
                        Step = 2;
                        Timer = 120;
                        changed = false;
                        CellType = 0;
                        pose.Set(Scripts, 1, read);
                    }
                }
                else if (Step == 2)
                {
                    if (!changed)
                    {
                        if ((Flags & 128) != 0)
                        {
                            changed = true;
                            CellType = 1;
                            pose.Set(Scripts, 7, read);
                        }
                    }
                    else if (--Timer == 0)
                    {
                        repeat--;
                        Step = 4;
                        pose.Set(Scripts, 8, read);
                    }
                    Submit(read);
                }
                else
                {
                    if ((Flags & 128) != 0)
                    {
                        if (repeat == 0) Restore = Retiring = true;
                        else
                        {
                            Timer = 30;
                            Step = 0;
                            break;
                        }
                    }
                    Submit(read);
                }
                Touching = (Flags & 15) != 0;
                break;

            case MosquitusAttack.ThirdPair:
                if (Step == 0)
                {
                    Timer = 400;
                    Step = 2;
                    pose.Set(Scripts, 2, read);
                }
                else if (Step == 2)
                {
                    Timer--;
                    CreateDrops = (Timer & 255) == 0;
                    if (Timer == 0)
                    {
                        Step = 4;
                        pose.Set(Scripts, 4, read);
                    }
                }
                else if ((Flags & 128) != 0) Restore = Retiring = true;
                Touching = true;
                Submit(read);
                break;
        }
    }

    public void AdvanceDrop(bool input, MosquitusControl.ResolveTerrain resolve,
        Func<Vector, bool> capture, Vector player, Func<int, bool, int> read)
    {
        Touching = false;
        switch (Step)
        {
            case 2:
                Velocity += (0, FixedSingle.FromSubpixels(64));
                var (position, flags) = resolve(Origin + Velocity, Velocity);
                Origin = position;
                if ((flags & 3) != 0) Velocity = (0, Velocity.Y);
                if ((flags & 4) != 0)
                {
                    Step = 4;
                    Origin += (0, 8);
                    Timer = 180;
                    window = 30;
                    presses = 0;
                    pose.Set(Scripts, 5, read);
                }
                Touching = true;
                break;
            case 4:
                if (--Timer == 0) Vanish(read);
                else if (capture(Origin))
                {
                    Step = 6;
                    heldPlayer = player.RoundToFloor();
                }
                break;
            case 6:
                if (--Timer == 0) Vanish(read);
                else
                {
                    if (input) presses++;
                    if (--window == 0)
                    {
                        if (presses >= 8) Vanish(read);
                        presses = 0;
                        window = 30;
                    }
                }
                break;
            case 8:
                if ((Flags & 128) != 0) Retiring = true;
                break;
        }
        Submit(read);
    }

    private void Vanish(Func<int, bool, int> read)
    {
        Step = 8;
        pose.Set(Scripts, 6, read);
    }
}
