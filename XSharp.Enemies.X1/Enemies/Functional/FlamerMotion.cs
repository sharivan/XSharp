using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 $83:E018..E0E9. Integer history slots33/35/37/39 belong to the
/// body, so independently animated flame segments retain the source bend/delay.</summary>
[XSharp.Serialization.Serializable]
internal sealed class FlamerMotion
{
    internal Vector Origin
    {
        get; private set;
    }
    internal Direction Facing
    {
        get; private set;
    }
    internal byte Mode { get; private set; } = 2;
    internal byte Wait { get; private set; } = 3;
    internal NativeSpriteAnimation Animation { get; } = new();
    // Preserve the original byte and its named snapshot identity at the same positional offset.
    [XSharp.Serialization.SnapshotMember("XSharp.Enemies.X1.FlamerMotion, XSharp.Enemies.X1/subtype")]
    private readonly byte carrierFlag;
    private readonly ushort[] history;
    internal FlamerMotion(Vector origin, Direction facing, byte subtype = 0)
        : this(origin, facing, Flamer.IsMounted(subtype)) { }

    internal FlamerMotion(Vector origin, Direction facing, bool followsCarrier)
    {
        Origin = origin;
        Facing = facing;
        carrierFlag = followsCarrier ? (byte) 0x80 : (byte) 0;
        ushort y = unchecked((ushort) origin.Y.Floor());
        history = [y, y, y, y];
        Set(0);
    }
    internal ushort History(int index)
    {
        return history[index];
    }

    internal void Advance(Vector origin, Vector player, Func<byte, byte, Direction, bool> emit, Vector? carrier = null)
    {
        Origin = origin;
        if (Mode == 2)
        {
            Facing = unchecked((ushort) player.X.Floor()) >= unchecked((ushort) origin.X.Floor()) ? Direction.RIGHT : Direction.LEFT;
            if (Wait != 0)
                Wait--;
            else if (Distance(origin.X.Floor(), player.X.Floor()) < 96 && Distance(origin.Y.Floor(), player.Y.Floor()) < 32 &&
                emit(1, 15, Facing))
            {
                Mode = 4;
                Wait = 80;
                Set(1);
            }
        }
        else if (Mode == 4 && --Wait == 0)
        {
            Mode = 2;
            Wait = 60;
            Set(0);
        }

        // $E088 follows the carrier after the attack gate, retaining coordinate fractions.
        if (carrierFlag != 0 && carrier is { } host)
            Origin = (origin.X - origin.X.Floor() + host.X.Floor(), origin.Y - origin.Y.Floor() + host.Y.Floor() - 19);
        for (int i = 3; i > 0; i--)
            history[i] = history[i - 1];
        history[0] = unchecked((ushort) Origin.Y.Floor());
        AdvanceAnimation(Animation);
    }
    private static int Distance(int a, int b)
    {
        // $83:E025..E047 uses the borrow from subtracting unsigned coordinate words.
        return System.Math.Abs(unchecked((ushort) a) - unchecked((ushort) b));
    }
    private void Set(int selector)
    {
        SetAnimation(Animation, selector);
    }

    internal static void SetAnimation(NativeSpriteAnimation animation, int selector)
    {
        var data = Flamer.Data.Art.OriginalAnimation;
        animation.Set(data.Table, selector, data.Read);
    }
    internal static void AdvanceAnimation(NativeSpriteAnimation animation)
    {
        var data = Flamer.Data.Art.OriginalAnimation;
        animation.Advance(data.Table & 0xFF0000, data.Read);
    }
}

/// <summary>X1 $83:E0EA..E1BB: extend, allocate the next link, hold, fade silently.
/// These are object38 subtypes1..4, not a generic beam or a body-copy projectile.</summary>
[XSharp.Serialization.Serializable]
internal sealed class FlamerFlameMotion
{
    internal byte Part
    {
        get;
    }
    internal byte Distance
    {
        get; private set;
    }
    internal byte Mode { get; private set; } = 6;
    internal byte Wait
    {
        get; private set;
    }
    internal Direction Facing
    {
        get;
    }
    internal Vector Origin
    {
        get; private set;
    }
    internal bool Finished
    {
        get; private set;
    }
    internal bool ContactActive { get; private set; } = true;
    internal NativeSpriteAnimation Animation { get; } = new();
    internal FlamerFlameMotion(byte part, byte inheritedDistance, Direction facing)
    {
        if (part is < 1 or > 4)
            throw new ArgumentOutOfRangeException(nameof(part));
        Part = part;
        Distance = part == 1 ? (byte) 15 : inheritedDistance;
        Facing = facing;
        Wait = part == 1 ? (byte) 1 : (byte) 16;
        FlamerMotion.SetAnimation(Animation, 2);
    }
    internal void Advance(FlamerMotion? owner, bool ownerAlive, Func<byte, byte, Direction, bool> emit)
    {
        if (Finished)
            return;
        if (Mode == 10)
        {
            ContactActive = false;
            FlamerMotion.AdvanceAnimation(Animation);
            Finished = (Animation.Flags & 128) != 0;
            return;
        }
        if (Mode == 6)
            Distance = unchecked((byte) (Distance + 1));
        if (owner != null)
        {
            int x = unchecked((ushort) (owner.Origin.X.Floor() + (Facing == Direction.RIGHT ? Distance + 8 : -Distance - 8)));
            Origin = (x, unchecked((ushort) (owner.History(Part - 1) - 3)));
        }
        if (Mode == 6 && --Wait == 0)
        {
            if (Part < 4)
                emit((byte) (Part + 1), Distance, Facing);
            Wait = (byte) ((4 - Part) * 16 + 30);
            Mode = 8;
        }
        else if (Mode == 8)
            Wait--;
        if (!ownerAlive || Wait == 0)
        {
            Mode = 10;
            FlamerMotion.SetAnimation(Animation, 3);
        }
        // The transition update still runs $E15F contact; mode10 stops it next update.
        FlamerMotion.AdvanceAnimation(Animation);
    }
}
