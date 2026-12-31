using System.Buffers.Binary;
using XSharp.Engine.Collision;

namespace XSharp.Gameplay.X2;

/// <summary>
/// X2 USA $F5E0..F5E4, placed extra life through retirement. Supply a live
/// $1518-bank record, the pre-tracking viewport and X after his first
/// dispatch. Sprite is the $E9 submission after the handler returns.
/// </summary>
public readonly record struct X2PlacedLifeWork(int HandlerMasterCycles, X2Cx4SpriteRecord? Sprite)
{
    public static X2PlacedLifeWork Visit(Span<byte> slot, ReadOnlySpan<byte> bank2F,
        ushort cameraX, ushort cameraY, X2PlayerDispatchState player, byte life,
        Func<ushort, ushort, byte> readTile) => Visit(slot, bank2F, cameraX, cameraY, player, life, readTile, null);

    /// <summary>A non-null result means the item was consumed, even at the nine-life cap.</summary>
    public byte? UpdatedLives { get; init; }

    /// <summary>The $00:8549 request posted only for an actual increment.</summary>
    public byte? SoundRequest { get; init; }

    public static X2PlacedLifeWork Visit(Span<byte> slot, ReadOnlySpan<byte> bank2F,
        ushort cameraX, ushort cameraY, X2PlayerDispatchState player, byte life,
        Func<ushort, ushort, byte> readTile, byte? lives)
    {
        if (slot.Length != 48 || bank2F.Length != 0x8000)
            throw new ArgumentException("Supply a full X2 item slot and animation bank.");
        if (slot[0] != 1 || slot[10] != 4 || slot[11] != 0x80 || Word(slot, 12) == 0)
            throw new NotSupportedException("Expected a linked X2 extra life.");
        ArgumentNullException.ThrowIfNull(readTile);

        // Commit only a fully reviewed visit. $CFF1 copies both integer
        // coordinates and clears bit 7 of the draw gate before the JMP.
        Span<byte> item = stackalloc byte[48];
        slot.CopyTo(item);
        ushort x = Word(item, 5), y = Word(item, 8);
        Put(item, 0x22, x);
        Put(item, 0x24, y);
        item[14] &= 0x7F;
        // $D90E, $D913 and $DA89 select descriptor $E34D after dispatch.
        int clocks = 30 + 62 + 46 + 158 + 42 + 44;
        bool queued = false;
        byte? updatedLives = null;
        if (item[1] == 4)
        {
            // $01:DA68 jumps past the placement release to $00:DB5C.
            // Fraction, velocity and floor contact survive in this slot.
            item[..4].Clear();
            item.Slice(14, 2).Clear();
            clocks += 62 + 202;
        }
        else if (item[1] == 0 && item[2] == 0 && item[3] == 0)
        {
            clocks += 306; // $D91D
            item[1] = 2;
            item[0x12] = item[0x18] = item[0x28] = 0;
            item[0x26] = 0xFF;
            item[17] = item[0x2F] = (byte)((player.Flags11 & 0x30) | 2);
            queued = Submit(item, cameraX, cameraY, ref clocks);
            clocks += 62 + 62;
            item[22] = 0x11;
            Animate(item, X2ActorAnimationWork.Set(bank2F, 0x11, 0, ref clocks));
        }
        else
        {
            if (item[1] != 2 || item[0x28] != 0 || item[0x12] != 0 || (item[17] & 0x40) != 0 ||
                item[22] != 0x11 || Word(item, 32) != 0xE34D)
                throw new NotSupportedException("Unreviewed X2 extra life state.");
            if (unchecked((ushort)(x - cameraX + 64)) >= 384 || unchecked((ushort)(y - cameraY + 64)) >= 352)
                throw new NotSupportedException("X2 extra life retirement requires its placement owner.");
            clocks += 62 + 412 + 52 + 46; // $D945, $D813, dispatch at $D95B.
            if (item[2] == 0 && item[3] == 0)
            {
                clocks += 394; // $D964 clears both velocity words for a placement.
                item[3] = 1;
                item.Slice(26, 4).Clear();
                Put(item, 30, 55);
            }
            else if (item[2] == 0 && item[3] == 1 && Word(item, 28) == 0)
            {
                if ((item[43] & 8) != 0)
                    clocks += 226; // $D986 skips both movement and submission.
                else
                {
                    clocks += 114 + 152;
                    Fall(item, ref clocks);
                    queued = Submit(item, cameraX, cameraY, ref clocks);
                }
                item[2] = 2;
                Put(item, 28, 0);
            }
            else if (item[2] is 2 or 4 && item[3] == 1 && item[0x26] >= 60)
            {
                bool supported = item[2] == 4;
                if (!supported)
                {
                    clocks += 68;
                    if ((item[43] & 4) != 0)
                    {
                        // $D9C3 widens the floor probe before the final move.
                        item[0x2F] = 0;
                        item[2] = 4;
                        if (item[0x26] < 128)
                            throw new NotSupportedException("Expected a fresh X2 extra life timer.");
                        Put(item, 0x26, 0xF0);
                        clocks += 192;
                    }
                    Fall(item, ref clocks);
                    clocks += 196;
                    queued = Submit(item, cameraX, cameraY, ref clocks);
                }
                clocks += Floor(item, readTile);
                if (supported)
                {
                    clocks += 166; // $DA1B..DA49 skips the dynamic lifetime.
                    queued = Submit(item, cameraX, cameraY, ref clocks);
                }
                clocks += Contact(item, player, life, lives, supported, out updatedLives);
                if (updatedLives.HasValue)
                    item[1] = 4; // $DA84 keeps the already submitted sprite and skips animation.
                else
                {
                    var animation = new X2PlayerAnimationState(item[19], item[15], item[23], Word(item, 20));
                    clocks += 62;
                    Animate(item, X2ActorAnimationWork.Advance(animation, bank2F, ref clocks));
                }
            }
            else
                throw new NotSupportedException("Unreviewed X2 extra life phase.");
        }
        Put(item, 32, 0xE34D);
        item.CopyTo(slot);
        return new(X2MainActorWorkPlanner.LongHandler(clocks + 42),
            queued ? new(0x11, (byte)(item[23] & 127), (byte)(item[17] & 0xC0), Word(item, 8)) : null)
        {
            UpdatedLives = updatedLives,
            SoundRequest = updatedLives > lives ? (byte)0x1A : null
        };
    }

    private static bool Submit(Span<byte> item, ushort cameraX, ushort cameraY, ref int clocks)
    {
        // $D859 tests the narrow viewport before reading the priority.
        bool outsideX = unchecked((ushort)(Word(item, 5) - cameraX + 32)) >= 320;
        bool outsideY = unchecked((ushort)(Word(item, 8) - cameraY + 16)) >= 256;
        bool visible = !outsideX && !outsideY;
        clocks += 62 + (outsideX ? 294 : outsideY ? 458 : 842);
        item[14] = visible ? (byte)0x81 : (byte)0;
        return visible;
    }

    private static void Fall(Span<byte> item, ref int clocks)
    {
        int vy = unchecked((short)Word(item, 28)) - 55;
        if (Word(item, 26) != 0 || Word(item, 30) != 55 || vy is < -1280 or > -55)
            throw new NotSupportedException("Expected ordinary X2 extra life descent before the speed cap.");
        clocks += 62 + 1192; // $D919 applies gravity before integration.
        Put(item, 28, vy);
        int raw = item[7] - vy;
        item[7] = (byte)raw;
        Put(item, 8, Word(item, 8) + (raw >> 8));
    }

    private static int Floor(Span<byte> item, Func<ushort, ushort, byte> readTile)
    {
        // $E352 center (+1,-2), half height 9. $CDE2 adds four pixels
        // only after +2F clears. $D14E restores the original offset.
        int reach = item[0x2F] == 0 ? 4 : 0;
        ushort x = unchecked((ushort)(Word(item, 5) + 1)), y = Word(item, 8);
        ushort sample = unchecked((ushort)(y + 7 + reach));
        byte tile = readTile(x, sample);
        int material = tile & 63;
        int height;
        int handler;
        if (material is 0x13 or >= 0x33 and <= 0x36 or >= 0x3B and <= 0x3D)
        {
            handler = 514; // $D242, non-player branch.
            height = 0;
            item[0x2F] = 0;
        }
        else
        {
            if ((tile & 0x40) != 0 || !SnesSlopeSurface.TryGetHeight((CollisionData)tile, x & 15, out height)
                || (sample & 15) < height)
                throw new NotSupportedException("Expected a center floor hit without horizontal drift.");
            // $D1AA dispatches on the low six bits. Opposite slopes have
            // different arithmetic. The last of each group falls through.
            handler = material switch
            {
                1 => 668, 2 => 698, 3 => 602, 4 => 550,
                5 or 6 or 7 => 758, 8 => 736, 9 or 10 or 11 => 688, 12 => 666,
                _ => throw new NotSupportedException()
            };
        }
        item[0x29] = 1;
        item[0x2A] = 7;
        item[0x2B] = 4;
        item[0x2E] = tile;
        Put(item, 8, (sample & ~15) + height - 8);
        // $D386, $CD5E, $CE4C, $CD8D, $D14E, material and return.
        return 62 + 292 + 526 + 252 + 806 + 3512 + handler + 96
            + (reach == 0 ? 18 : 0) - (Word(item, 0x24) != y ? 76 : 0);
    }

    private static int Contact(ReadOnlySpan<byte> item, X2PlayerDispatchState player, byte life,
        byte? lives, bool supported, out byte? updatedLives)
    {
        updatedLives = null;
        if ((life & 0x7F) == 0)
            return 70;
        var receiver = new X2ContactBox(Word(item, 5), Word(item, 8), 1, -2, 6, 9, false);
        var target = X2ContactBox.Player((ushort)(player.Motion.XRaw >> 8), (ushort)(player.Motion.YRaw >> 8),
            player.Descriptor20, player.Flags11);
        int clocks = 110 + 62 + receiver.Probe(target, !lives.HasValue, out bool hit);
        if (!hit)
            return clocks + 44;

        // $D9FB and $DA4D converge at $DA6D via JMP and BRA respectively.
        // A counter over the cap is clamped without a sound request.
        byte count = lives!.Value;
        updatedLives = (byte)System.Math.Min(count + 1, 9);
        return clocks + (supported ? 60 : 62) + (count switch { < 9 => 676, 9 => 70, _ => 134 }) + 46;
    }

    private static void Animate(Span<byte> item, X2PlayerAnimationState state)
    {
        item[19] = state.Remaining;
        item[15] = state.Flags;
        item[23] = state.FrameFlags;
        Put(item, 20, state.ScriptAddress);
    }

    private static ushort Word(ReadOnlySpan<byte> item, int offset) =>
        BinaryPrimitives.ReadUInt16LittleEndian(item[offset..]);

    private static void Put(Span<byte> item, int offset, int value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(item[offset..], unchecked((ushort)value));
}
