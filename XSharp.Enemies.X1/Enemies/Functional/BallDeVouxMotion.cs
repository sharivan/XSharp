using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal readonly record struct BallDeVouxTerrainQuery(Vector Previous, Vector Moved,
    short Upward, byte Gravity, byte Airborne, X1TerrainCollider Collider, bool Mirrored);

/// <summary>Direct adaptation of X1 $82:D22B..D518. Animation frame-entry events
/// perform discrete displacements; there is no generic hop timer or projectile AI.</summary>
[XSharp.Serialization.Serializable]
internal sealed class BallDeVouxMotion
{
    internal Vector Origin
    {
        get; private set;
    }
    internal Direction Facing
    {
        get; private set;
    }
    internal byte Mode
    {
        get; private set;
    }
    internal byte Phase
    {
        get; private set;
    }
    internal short Horizontal
    {
        get; private set;
    }
    internal short Upward
    {
        get; private set;
    }
    internal byte Gravity
    {
        get; private set;
    }
    internal byte Drag
    {
        get; private set;
    }
    internal byte Airborne
    {
        get; private set;
    }
    internal bool SelfDestruct
    {
        get; private set;
    }
    internal bool RequestsAttackContact
    {
        get; private set;
    }
    internal byte DamageSelector => Mode == 6 ? (byte) 1 : (byte) 3;
    internal int ColliderAddress => Mode == 6 ? 0x86CD52 : 0x86CD48;
    internal NativeSpriteAnimation Animation { get; } = new();
    private bool framePending;
    private static OriginalAnimationMetadata Data => BallDeVoux.Data.Art.OriginalAnimation;

    internal BallDeVouxMotion(Vector origin, byte subtype, ushort playerX)
        : this(BallDeVoux.DecodeEntry(subtype), origin, playerX) { }

    internal BallDeVouxMotion(BallDeVouxEntry entry, Vector origin, ushort playerX)
    {
        Origin = origin;
        Facing = entry != BallDeVouxEntry.FallingLeft && playerX >= unchecked((ushort) origin.X.Floor()) ? Direction.RIGHT : Direction.LEFT;
        Mode = 2;
        Gravity = 48;
        Airborne = 255;
        Set(2);
        if (entry == BallDeVouxEntry.RollingTowardPlayer)
        {
            Mode = 6;
            Airborne = 0;
            Set(0);
        }
    }
    internal void Advance(Func<BallDeVouxTerrainQuery, X1TerrainResult> resolve, Func<Vector, byte> tile)
    {
        RequestsAttackContact = false;
        if (SelfDestruct)
            return;
        Vector previous = Origin;
        byte contact = 0;
        switch (Mode)
        {
            case 2:
                if (Phase == 0)
                {
                    Animate();
                    Move(true, false);
                    Resolve();
                    // D29F is LDA #$001C, not LDA $1C. Its signed comparison
                    // always skips the apparent -5 terminal-speed assignment.
                    if ((contact & 4) == 0)
                        break;
                    CheckEmbedded();
                    Phase = 2;
                    if (Upward < -640)
                    {
                        Upward = 512;
                        Phase = 0;
                        break;
                    }
                    Airborne = 0;
                    Horizontal = Facing == Direction.RIGHT ? (short) 384 : (short) -384;
                    Upward = 0;
                    Gravity = 0;
                    Drag = 6;
                }
                else
                {
                    Move(true, true);
                    Resolve();
                    if ((contact & 3) != 0)
                    {
                        Horizontal = unchecked((short) -Horizontal);
                        Flip();
                    }
                    if ((contact & 4) != 0)
                    {
                        if (Horizontal == 0)
                        {
                            Mode = 4;
                            Phase = 0;
                            Set(1);
                            framePending = false;
                        }
                        Animate();
                    }
                    else
                    {
                        Upward = 0;
                        Gravity = 48;
                        Phase = 0;
                    }
                }
                break;
            case 4:
                if (Phase == 0)
                {
                    Phase = 1;
                    if (Probe(0x86CD6C, 0x86CD73, 0) < 0x34 || Probe(0x86CD6C, 0x86CD73, 1) < 0x34)
                        Flip();
                }
                Animate();
                if (framePending)
                {
                    framePending = false;
                    int action = Animation.Flags & 15;
                    if (action != 0)
                    {
                        Horizontal = unchecked((short) ((sbyte) Read(0x86CD5F + action) * 256 * (Facing == Direction.RIGHT ? 1 : -1)));
                        Upward = unchecked((short) ((sbyte) Read(0x86CD65 + action) * 256));
                        Move(false, false);
                        Resolve();
                        CheckEmbedded();
                    }
                    RequestsAttackContact = (Animation.Flags & 64) != 0;
                    if ((Animation.Flags & 128) != 0)
                    {
                        Mode = 6;
                        Phase = 0;
                        Airborne = 0;
                        Set(0);
                        framePending = false;
                        break;
                    }
                }
                byte below = Probe(0x86CD6C, 0x86CD73, Animation.Flags & 15);
                if (below == 0 || below is >= 13 and < 52)
                    Fall(2);
                break;
            case 6:
                if (Phase == 2)
                {
                    Set(3);
                    Phase = 4;
                    break;
                }
                if (Phase == 4)
                {
                    Animate();
                    if ((Animation.Flags & 128) != 0)
                    {
                        Flip();
                        Phase = 0;
                        Set(0);
                        framePending = false;
                    }
                    break;
                }
                Animate();
                if (framePending)
                {
                    framePending = false;
                    Horizontal = unchecked((short) ((Animation.Flags & 127) * 256 * (Facing == Direction.RIGHT ? 1 : -1)));
                    Origin = Add(Origin, Horizontal, 0);
                }
                Resolve();
                if ((contact & 4) == 0)
                {
                    Fall(4);
                    break;
                }
                if ((contact & 3) == 0)
                {
                    byte ahead = tile(Origin.RoundToFloor() + (Facing == Direction.RIGHT ? 16 : -16, 56));
                    if (ahead != 0 && ahead != 14)
                        break;
                }
                if (tile(Origin.RoundToFloor() + (0, 16)) >= 52 || tile(Origin.RoundToFloor() + (0, 32)) >= 52)
                    SelfDestruct = true;
                else
                    Phase = 2;
                break;
            default:
                throw new InvalidOperationException("Invalid Ball de Voux native mode.");
        }

        void Resolve()
        {
            int p = ColliderAddress + 5;
            var r = resolve(new(previous, Origin, Upward, Gravity, Airborne,
                new((sbyte) Read(p), (sbyte) Read(p + 1), Read(p + 2), Read(p + 3), Read(p + 4)), Facing == Direction.RIGHT));
            Origin = r.Origin;
            contact = r.Contact;
            Airborne = r.Airborne;
            Gravity = r.Gravity;
        }
        void Move(bool gravity, bool drag)
        {
            if (gravity)
                Upward = unchecked((short) (Upward - Gravity));
            if (drag)
                Horizontal = unchecked((short) (Horizontal + (Facing == Direction.RIGHT ? -Drag : Drag)));
            Origin = Add(Origin, Horizontal, Upward);
        }
        void CheckEmbedded()
        {
            if (tile(Origin.RoundToFloor()) >= 52)
                SelfDestruct = true;
        }
        byte Probe(int xTable, int yTable, int index) => tile(Origin.RoundToFloor() +
            ((sbyte) Read(xTable + index) * (Facing == Direction.RIGHT ? 1 : -1), (sbyte) Read(yTable + index)));
    }
    private void Fall(int selector)
    {
        Mode = 2;
        Phase = 0;
        Horizontal = Upward = 0;
        Gravity = 48;
        if (selector == 4)
            Airborne = 255;
        Set(selector);
    }
    private void Flip()
    {
        Facing = Facing.Oposite();
    }

    private static byte Read(int address)
    {
        return (byte) Data.Read(address, true);
    }

    private void Set(int selector)
    {
        Animation.Set(Data.Table, selector, Data.Read);
        framePending = true;
    }
    private void Animate()
    {
        bool next = Animation.Remaining == 1;
        Animation.Advance(Data.Table & 0xFF0000, Data.Read);
        if (next)
            framePending = true;
    }
    private static Vector Add(Vector origin, short horizontal, short upward)
    {
        return (FixedSingle.FromRawValue(unchecked(((origin.X.RawValue >> 8) + horizontal) << 8)),
         FixedSingle.FromRawValue(unchecked(((origin.Y.RawValue >> 8) - upward) << 8)));
    }
}
