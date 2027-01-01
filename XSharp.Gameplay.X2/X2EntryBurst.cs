using System.Numerics;

namespace XSharp.Gameplay.X2;

/// <summary>The early enemy pass reserves the flash first and the
/// fragments on the following visit. Each fragment draws its own
/// velocity during the small-slot pass in physical slot order.</summary>
internal sealed class X2EntryBurst
{
    private readonly ushort x, y;
    private readonly Fragment[] pieces = new Fragment[6];
    private int count;
    private X2PlayerAnimationState? flash;
    private byte flags;

    internal int FlashSlot { get; private set; }
    internal X2Cx4SpriteRecord? Flash { get; private set; }
    internal X2PlayerAnimationState? FlashPose => flash;
    internal ReadOnlySpan<Fragment> Pieces => pieces.AsSpan(0, count);
    internal bool Finished => FlashSlot < 0 && count == 0;

    internal X2EntryBurst(X2NormalGameplayClock clock, X2EntryReploid body, ref ulong occupied, out int cost)
    {
        // $06:B096 row zero. The first random value precedes every slot
        // search, including visits on which there is no item to place.
        if ((byte)clock.NextRandom() >= 0xBF)
            throw new NotSupportedException("An X2 burst needs the item pass.");
        x = (ushort)(body.XRaw >> 8);
        y = (ushort)(body.YRaw >> 8);
        cost = X2ReploidWork.BeginBurst(x, (ushort)(clock.Player.Motion.XRaw >> 8), occupied, out int? slot);
        FlashSlot = slot ?? -1;
        if (FlashSlot >= 0) occupied |= 1UL << FlashSlot;
    }

    internal int ReleaseBody(ref ulong occupied)
    {
        int cost = X2ReploidWork.EndBurst(true, occupied, out ulong allocated);
        occupied |= allocated;
        while (allocated != 0)
        {
            int index = BitOperations.TrailingZeroCount(allocated);
            pieces[count] = new(index, (byte)(0x99 - count));
            ++count;
            allocated &= allocated - 1;
        }
        return cost;
    }

    internal int Visit(X2NormalGameplayClock clock, ref ulong occupied, Span<byte> fractionsX,
        Span<byte> fractionsY, Span<int> handlers, Span<X2Cx4SpriteRecord> chips, out int draws)
    {
        int visits = 0;
        draws = 0;
        Flash = null;
        if (FlashSlot >= 0)
        {
            if (!flash.HasValue) flags = (byte)((clock.Player.Flags11 & 0x30) | 4);
            var work = X2ReploidWork.VisitFlash(x, y, clock.CameraX, clock.CameraY, flags, flash, []);
            handlers[visits++] = work.HandlerMasterCycles;
            flash = work.Animation;
            Flash = work.Sprite?.InSmallSlot(FlashSlot);
            if (!Flash.HasValue)
            {
                occupied &= ~(1UL << FlashSlot);
                FlashSlot = -1;
            }
        }
        int retained = 0;
        for (int i = 0; i < count; ++i)
        {
            var piece = pieces[i];
            int slot = piece.Slot;
            if (piece.Pose.Remaining == 0)
                handlers[visits++] = piece.Initialize(clock, x, y, fractionsX[slot], fractionsY[slot]);
            else if (piece.Retirement(clock) is int retire)
            {
                handlers[visits++] = retire;
                occupied &= ~(1UL << slot);
                fractionsX[slot] = (byte)piece.XRaw;
                fractionsY[slot] = (byte)piece.YRaw;
                continue;
            }
            else
            {
                var work = piece.Advance(clock);
                handlers[visits++] = work.HandlerMasterCycles;
                if (work.Sprite is { } sprite) chips[draws++] = sprite;
            }
            pieces[retained++] = piece;
        }
        count = retained;
        return visits;
    }

    internal sealed class Fragment(int slot, byte subtype)
    {
        internal int Slot => slot;
        internal int XRaw { get; private set; }
        internal int YRaw { get; private set; }
        internal short SpeedX { get; private set; }
        internal short SpeedY { get; private set; }
        internal byte Counter { get; private set; }
        internal X2PlayerAnimationState Pose { get; private set; }

        internal int Initialize(X2NormalGameplayClock clock, ushort x, ushort y, byte fx, byte fy)
        {
            // $06:EE38/EE48. The second lookup always draws anew.
            ReadOnlySpan<short> horizontal = [-512, -256, 128, 384, -640, -384, 256, 512];
            ReadOnlySpan<short> vertical = [768, 1024, 1408, 640, 896, 1152, 1280, 512];
            SpeedX = horizontal[(clock.NextRandom() & 14) >> 1];
            SpeedY = vertical[(clock.NextRandom() & 14) >> 1];
            XRaw = (x << 8) | fx;
            YRaw = (y << 8) | fy;
            var work = X2ReploidWork.StartFragment(subtype, []);
            Pose = work.Animation;
            return work.HandlerMasterCycles;
        }

        internal int? Retirement(X2NormalGameplayClock clock) =>
            X2ReploidWork.FragmentRetirement((ushort)(XRaw >> 8), (ushort)(YRaw >> 8), clock.CameraX, clock.CameraY);

        internal X2ReploidWork Advance(X2NormalGameplayClock clock)
        {
            Counter = unchecked((byte)(Counter + 1));
            SpeedY = unchecked((short)(SpeedY - 48));
            XRaw = (XRaw + SpeedX) & 0xFFFFFF;
            YRaw = (YRaw - SpeedY) & 0xFFFFFF;
            var work = X2ReploidWork.Fragment((ushort)(0x1818 + slot * 32), Counter, XRaw, YRaw,
                SpeedX, SpeedY, false, clock.CameraX, clock.CameraY, Pose, []);
            Pose = work.Animation;
            return work;
        }
    }
}
