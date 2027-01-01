using System.Buffers.Binary;
using System.Numerics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>
/// $29:CFDD. A steady upward field owns two child slots. The loose
/// fragments have their own lifetime, even after both children retire.
/// </summary>
internal sealed class X2SteadyMagneticField
{
    private readonly MagneticFieldControl control = new();
    private readonly Box bounds;
    internal X2MagneticFieldTask Owner { get; }
    internal int? GraphicsSlot { get; private set; }
    internal int? PaletteSlot { get; private set; }
    internal bool GraphicsActive => GraphicsSlot.HasValue && !graphicsReleased;
    private bool graphicsEnding, graphicsReleased;
    internal MagneticPolarity Applied => Owner.Retired ? MagneticPolarity.Off : control.Polarity;
    internal byte Delay => (byte)control.EmissionDelay;
    internal ulong Fragments { get; private set; }
    private readonly Scrap?[] pieces = new Scrap?[40];
    internal (ushort X, ushort Y, short Speed, short Target) Fragment(int slot) =>
        pieces[slot]?.State ?? throw new InvalidOperationException("Expected an active X2 magnetic fragment.");
    private X2PaletteUploadTask? palette;
    private readonly PaletteAnimationData? entryProgram;
    private X2EntryPalette? entryPalette;
    internal X2PaletteUploadTask? Palette => palette;
    // The graphics upload consumes the request bit. Retain the original
    // script cell for Advance and expose the flags left in the actor slot.
    internal X2PlayerAnimationState? Animation => firstGraphics || animation is not { } pose
        ? animation : pose with { FrameFlags = (byte)(pose.FrameFlags & 127) };
    private X2PlayerAnimationState? animation;
    private bool firstGraphics = true;
    private readonly X2SpriteGraphicsControl graphics = new();

    internal X2SteadyMagneticField(X2MagneticFieldTask owner, ReadOnlySpan<byte> bank06)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (bank06.Length != 32768 || owner.Subtype >= 4 || owner.Routine != 0 || owner.Retired)
            throw new ArgumentException("Expected a new X2 magnetic field placement and bank $06.");
        int index = 0x69D9 + 9 * owner.Subtype;
        if (bank06[index] != 0)
            throw new NotSupportedException("Alternating fields require a separate phase timer.");
        int left = Word(bank06, index + 1), top = Word(bank06, index + 5);
        int width = Word(bank06, index + 3) - left, height = Word(bank06, index + 7) - top;
        if (width <= 0 || height <= 0)
            throw new InvalidDataException("Invalid X2 magnetic field bounds.");
        bounds = new(left, top, width, height);
        Owner = owner;
        control.Reset(downward: false, initialDelay: 10);
    }

    internal X2SteadyMagneticField(X2MagneticFieldTask owner, Box area, PaletteAnimationData program)
    {
        if (owner.Subtype != 0 || owner.Routine != 0 || owner.Retired)
            throw new NotSupportedException("Expected the X2 steady upward field before its first visit.");
        Owner = owner;
        bounds = area;
        entryProgram = program;
        control.Reset(downward: false, initialDelay: 10);
    }

    private static ushort Word(ReadOnlySpan<byte> bank, int offset) =>
        BinaryPrimitives.ReadUInt16LittleEndian(bank[offset..]);

    // $01:ACB9. Actor $02/07 participates in the enemy scan. It updates
    // the stage tile queue and does not submit an OBJ.
    internal int VisitGraphics(ushort occupied, ushort cameraX, ReadOnlySpan<byte> image,
        X2GraphicsTransferQueue queue)
    {
        if (graphicsReleased || GraphicsSlot is not int slot || (occupied & (1 << slot)) == 0 || occupied >= 0x8000)
            throw new InvalidOperationException("Expected a reserved X2 field graphics slot.");
        if (graphicsEnding)
        {
            // $01:AD3C clears the actor on the next scan. The field
            // retains its pointer until it runs its own exit handler.
            graphicsReleased = true;
            return 518;
        }
        bool entry = image.IsEmpty && entryProgram != null;
        var table = entry ? default : image.Slice(6 * 32768, 32768);
        var scripts = entry ? default : image.Slice(0x2F * 32768, 32768);
        const int variant = 7;
        int work;
        if (animation is not { } pose)
        {
            // $ACC9 compares both header bytes and then ID and subtype.
            // Distinct owners of this field have already been excluded.
            work = 4726 - 1178 + 210 * (BitOperations.PopCount(occupied) - 1);
            animation = X2ActorAnimationWork.Set(scripts, entry ? (byte)0xB5 : table[0x3B05 + variant],
                entry ? (byte)0 : table[0x3B0D + variant], ref work);
            return work;
        }

        int region = 0x3B15 + variant * 4;
        if (!entry && cameraX < Word(table, region))
            throw new NotSupportedException("Unexpected lower bound in the X2 field graphics row.");
        if (cameraX >= (entry ? 8191 : Word(table, region + 2)))
        {
            graphicsEnding = true;
            return 544;
        }
        work = 942 - 232;
        animation = X2ActorAnimationWork.Advance(pose, scripts, ref work);
        if (!firstGraphics && pose.Remaining > 1)
            return work;
        IReadOnlyList<X2SpriteTileTransfer> transfers = entry
            ? [X2ObjectGraphicsLoader.MagneticPage(animation.Value.FrameFlags & 127)]
            : graphics.Step(animation.Value.FrameFlags, true, table[0x3AFD + variant],
                Word(table, 0x3B35 + variant * 2), 0, image.Slice(5 * 32768, 32768)).Transfers;
        firstGraphics = false;
        queue.Append(transfers);
        return work + 694 + 1060 * transfers.Count;
    }

    // $29:D25A uses X's coordinates. The horizontal lifetime margin
    // extends past the narrower interval where $D298 changes gravity.
    internal int VisitOwner(ref ulong occupied, ushort enemies, ushort x, ushort y,
        ReadOnlySpan<byte> bank06, X2GraphicsTransferQueue queue, Func<ushort> next, out byte? gravity)
    {
        gravity = null;
        ulong bit = 1UL << Owner.Slot;
        if (Owner.Retired || (occupied & bit) == 0 || occupied >> 40 != 0 || enemies >= 0x8000)
            throw new InvalidOperationException("Expected the linked X2 field and both slot masks.");
        if (Owner.Routine == 0)
            return entryProgram == null ? Owner.Visit(occupied, bit, x, y, bank06, queue)
                : Owner.VisitEntry(occupied, x, y, bounds, queue);
        if (!MagneticFieldControl.InRange(bounds, x, y))
        {
            int work = entryProgram == null ? Owner.Visit(occupied, bit, x, y, bank06, queue)
                : Owner.VisitEntry(occupied, x, y, bounds, queue);
            occupied &= ~bit;
            if (PaletteSlot is int paletteIndex)
            {
                occupied &= ~(1UL << paletteIndex);
                PaletteSlot = null;
                work += 124;
            }
            if (GraphicsSlot.HasValue)
            {
                GraphicsSlot = null;
                work += 124;
            }
            gravity = 64;
            return work;
        }

        bool entering = control.NextPolarity == MagneticPolarity.Off;
        bool emit = control.Step(false, 0, 0, 0, 0);
        if (entering)
        {
            // $29:D200 requests the palette, then the graphics actor.
            int color = BitOperations.TrailingZeroCount(~occupied);
            if (color == 40) return 8672 - 104;
            occupied |= 1UL << color;
            PaletteSlot = color;
            int actor = BitOperations.TrailingZeroCount(~(uint)enemies);
            if (actor == 15) return 3012 - 104 + 174 * color + 2052;
            GraphicsSlot = actor;
            return 3012 - 104 + 174 * (color + actor);
        }

        gravity = (byte)control.Gravity(bounds, x);
        int clocks = 1812 + (x < bounds.Left ? 0 : x >= bounds.Right ? 56 : 88);
        if (!emit) return clocks;
        // $29:D2C9 counts every occupied header and each other $1A.
        int debris = BitOperations.PopCount(Fragments);
        clocks += 128 * (BitOperations.PopCount(occupied) - 1) + 192 * debris;
        if (debris >= 32) return clocks + 7952;
        ushort sample = 0;
        var kind = control.Choose(() => sample = next());
        if (kind == MagneticDebris.Heavy)
            throw new NotSupportedException("A heavy X2 fragment needs the separate $1318 projectile pool.");
        if ((sample & 3) == 3) clocks += 10;
        int slot = BitOperations.TrailingZeroCount(~occupied);
        if (slot == 40) return clocks + 16196;

        // $D11C repeats the full RNG call. Rejecting a candidate above
        // the upper bound also executes the second comparison.
        int search = 0;
        int? spawn = MagneticFieldControl.ChooseX(bounds, x, () =>
        {
            ushort value = next();
            int at = x + 2 * (byte)value - 256;
            if (at < bounds.Left) search += 756;
            else if (at >= bounds.Right) search += 818;
            return value;
        });
        if (spawn is null)
            throw new InvalidOperationException("The X2 field generator repeated without a reachable position.");
        occupied |= 1UL << slot;
        Fragments |= 1UL << slot;
        pieces[slot] = new((ushort)spawn, bounds.Bottom.Floor(), kind);
        return clocks + 10894 + 174 * slot + search;
    }

    // The owner may allocate an earlier slot. Only slots still ahead
    // of the current scan run their initialization on the same visit.
    internal int VisitChildren(bool beforeOwner, ref ulong occupied, Span<byte> fractionsY,
        ushort cameraX, ushort cameraY, ushort playerX, ushort playerY, byte health,
        X2GraphicsTransferQueue queue, ReadOnlySpan<byte> image, Func<X2ActorGraphics> scrapPage,
        Func<ushort> next, Span<int> handlers, List<X2Cx4SpriteRecord> behind)
    {
        int count = 0;
        int end = beforeOwner ? Owner.Slot : 40;
        for (int slot = beforeOwner ? 0 : Owner.Slot + 1; slot < end; slot++)
        {
            if (slot == PaletteSlot)
            {
                if (palette == null)
                {
                    handlers[count++] = X2SmallObjectWorkPlanner.StartPalette(slot, occupied).IntrinsicMasterCycles;
                    if (entryProgram != null)
                        entryPalette = new(new((byte)slot, 0x1C, Owner.X, Owner.Y, 0),
                            new(0, 0, 4863, 8191), entryProgram);
                    palette = entryPalette?.Task ?? new(0x1C);
                }
                else if (entryPalette != null)
                    handlers[count++] = palette.Visit(queue, entryPalette, playerX, playerY, health).IntrinsicMasterCycles;
                else
                    handlers[count++] = palette.Visit(queue, image.Slice(5 * 32768, 32768),
                        image.Slice(6 * 32768, 32768), 1, playerX, playerY, health).IntrinsicMasterCycles;
            }
            if (pieces[slot] is not { } piece) continue;
            handlers[count++] = piece.Visit(bounds, Applied, cameraX, cameraY, ref fractionsY[slot],
                scrapPage, next, out var sprite);
            if (piece.Retired)
            {
                occupied &= ~(1UL << slot);
                Fragments &= ~(1UL << slot);
                pieces[slot] = null;
            }
            else if (sprite.HasValue)
                behind.Add(sprite.Value.InSmallSlot(slot));
        }
        return count;
    }

    // $04:D859 samples the speed on initialization. $04:D8B0 starts
    // acceleration and submission on the following visit.
    private sealed class Scrap(ushort x, int startY, MagneticDebris kind)
    {
        private readonly MagneticDebrisMotion motion = new();
        private X2ActorGraphics? page;
        private int y = startY;
        internal (ushort X, ushort Y, short Speed, short Target) State =>
            (x, (ushort)y, (short)motion.Speed, (short)motion.Target);
        internal bool Retired { get; private set; }

        internal int Visit(Box region, MagneticPolarity polarity, ushort cameraX, ushort cameraY,
            ref byte fraction, Func<X2ActorGraphics> resource, Func<ushort> next, out X2Cx4SpriteRecord? sprite)
        {
            sprite = null;
            if (page is null)
            {
                motion.Initialize(kind, true, next());
                page = resource();
                return 2734 - 104;
            }
            int clocks = 1946 - 104 + (polarity == MagneticPolarity.Up ? 108 : 0);
            if (motion.Speed >= motion.Target) clocks += 16;
            int raw = ((y << 8) | fraction) + motion.Step(polarity);
            y = (raw >> 8) & 0xFFFF;
            fraction = (byte)raw;
            if (motion.Outside(region, y))
            {
                Retired = true;
                return clocks - 102;
            }
            if (unchecked((ushort)(x - cameraX + 32)) >= 320) return clocks;
            if (unchecked((ushort)(y - cameraY + 16)) >= 256) return clocks + 164;
            sprite = page.Value.Pose(new(0x3B, (byte)kind, 0, (ushort)y) { X = x });
            return clocks + 548;
        }
    }
}
