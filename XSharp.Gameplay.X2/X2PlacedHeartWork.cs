using static XSharp.Gameplay.X2.X2ItemSlotWork;

namespace XSharp.Gameplay.X2;

/// <summary>Player health and heart ownership before an X2 item dispatch.</summary>
public readonly record struct X2HeartInventory(byte Health, byte Capacity, byte Owned, bool PickupBlocked = false);

/// <summary>
/// X2 USA $00:F603, heart placement through removal at $01:E525.
/// A submitted sprite survives the collection call. PausesActors reports the
/// seven gates set for the rest of the current dispatch.
/// </summary>
public readonly partial record struct X2PlacedHeartWork(int HandlerMasterCycles, X2Cx4SpriteRecord? Sprite, byte Owned)
{
    public bool ReleasePlacement { get; init; }
    public byte? Acquisition { get; init; }
    public bool PausesActors { get; init; }
    /// <summary>Whether $1F28 was already set when this item was reached.</summary>
    public bool HeldOnEntry { get; init; }
    public X2HeartHudChange HudChange { get; init; }

    /// <summary>The grant writes HP with bit 7, cleared by the next HUD pass.</summary>
    public X2HeartInventory? Award { get; init; }

    public byte? SoundRequest => Award.HasValue ? (byte)0x15 : PausesActors && !HeldOnEntry ? (byte)0x19 : null;

    // $01:E363 reads the live resource, then combines its attributes
    // with the stage entry at $06:AF78. This is independent of X's flags.
    public static (byte TilePage, byte Attributes) Graphics(X2ObjectGraphicsLoader loader, ReadOnlySpan<byte> bank06)
    {
        ArgumentNullException.ThrowIfNull(loader);
        if (bank06.Length != 0x8000 || (uint)loader.Stage > 255)
            throw new ArgumentException("Supply an active stage and a full bank 06.");
        return (loader.TilePage(0x36), (byte)(loader.Attributes(0x36) | bank06[0x2F78 + loader.Stage]));
    }

    // Only the Moth entrance has a reviewed $06:AF78 stage modifier.
    internal static (byte TilePage, byte Attributes) EntryGraphics(X2ObjectGraphicsLoader loader) =>
        loader.Stage == 1 ? (loader.TilePage(0x36), (byte)(loader.Attributes(0x36) | 0x20))
        : throw new NotSupportedException("Unknown X2 heart palette modifier.");

    /// <summary>Supply the old camera, early player pose and a complete 48-byte item slot.</summary>
    public static X2PlacedHeartWork Visit(Span<byte> slot, ReadOnlySpan<byte> bank2F,
        ushort cameraX, ushort cameraY, X2PlayerDispatchState player, X2HeartInventory inventory,
        Func<ushort, ushort, byte> readTile, (byte TilePage, byte Attributes) graphics)
    {
        if (bank2F.Length != 0x8000)
            throw new ArgumentException("Supply a full X2 animation bank.", nameof(bank2F));
        return VisitEntry(slot, cameraX, cameraY, player, inventory, readTile, graphics, bank2F);
    }

    internal static X2PlacedHeartWork VisitEntry(Span<byte> slot, ushort cameraX, ushort cameraY,
        X2PlayerDispatchState player, X2HeartInventory inventory, Func<ushort, ushort, byte> readTile,
        (byte TilePage, byte Attributes) graphics, ReadOnlySpan<byte> bank2F = default)
    {
        if (slot.Length != 48)
            throw new ArgumentException("Supply a full X2 item slot.", nameof(slot));
        if (slot[0] is not (1 or 129) || slot[10] != 0x0B || Word(slot, 12) == 0)
            throw new NotSupportedException("Expected a linked X2 heart.");
        ArgumentNullException.ThrowIfNull(readTile);
        if (slot[0] == 129)
            return ContinueGrant(slot, inventory, cameraX, cameraY);

        Span<byte> item = stackalloc byte[48];
        slot.CopyTo(item);
        var (x, y) = Begin(item);
        int clocks = 76; // $01:E345..E347
        bool queued = false, acquired = false;
        byte? acquisition = null;
        byte owned = inventory.Owned;
        bool pause = false, releasePlacement = false;
        if (item[1] == 4)
        {
            // $E525 clears the shared acquisition byte on the final visit.
            acquisition = 0;
            Release(item);
            clocks += 32 + 32 + 202;
        }
        else if (item[1] == 0 && item[2] == 0 && item[3] == 0)
        {
            if ((item[11] & owned) != 0)
            {
                Release(item);
                clocks += 78 + 32 + 202;
            }
            else
            {
                // $E35B retains fractions, both velocities and the floor bit.
                item[1] = 2;
                item[0x12] = item[0x28] = 0;
                item[0x18] = graphics.TilePage;
                item[0x11] = item[0x2F] = graphics.Attributes;
                Put(item, 0x20, 0xE66D);
                clocks += 594;
                queued = Submit(item, cameraX, cameraY, ref clocks);
                item[22] = 0x38;
                clocks += 62 + 62;
                Animate(item, X2ActorAnimationWork.Set(bank2F, 0x38, 0, ref clocks));
            }
        }
        else
        {
            if (item[1] != 2 || item[0x28] != 0 || item[22] != 0x38 || Word(item, 32) != 0xE66D)
                throw new NotSupportedException("Expected an active X2 heart with its ordinary box.");
            bool outsideX = unchecked((ushort)(x - cameraX + 64)) >= 384;
            if (outsideX || unchecked((ushort)(y - cameraY + 64)) >= 352)
            {
                // $E39B uses $DB4B, so the placement can return.
                releasePlacement = true;
                Release(item);
                clocks += (outsideX ? 326 : 474) + 16 + 32 + 252 + 202;
            }
            else
            {
                clocks += 474 + 22 + 246 + 76;
                (queued, bool checkPickup) = Advance(item, cameraX, cameraY, readTile, ref clocks);
                if (checkPickup)
                {
                    acquired = TouchesPlayer(item, player, inventory, ref clocks);
                    if (!acquired)
                    {
                        var previous = new X2PlayerAnimationState(item[19], item[15], item[23], Word(item, 20));
                        clocks += 22 + 62;
                        Animate(item, X2ActorAnimationWork.Advance(previous, bank2F, ref clocks));
                    }
                }
            }
        }

        if (acquired)
        {
            // $E452..E470 sets the mask before testing maximum capacity.
            item[2] = 6;
            item[3] = 0;
            acquisition = 6;
            owned |= item[11];
            clocks += 16 + 132 + 76;
            if (inventory.Capacity >= 32)
            {
                item[1] = 4;
                clocks += 250;
            }
            else
            {
                pause = true;
                item[3] = 2;
                item[0] |= 0x80;
                item[0x26] = 4;
                item[0x27] = 80;
                clocks += 210 + 424 + 550 + 62 + 528;
            }
        }

        item.CopyTo(slot);
        // Removal tail-calls $DB5C. The active paths return by RTL.
        int total = X2MainActorWorkPlanner.LongHandler(clocks + (item[0] == 0 ? 0 : 44));
        return new(total, queued ? new(0x38, (byte)(item[23] & 127), item[17], Word(item, 8))
            { X = Word(item, 5), TilePage = item[24] } : null, owned)
        {
            ReleasePlacement = releasePlacement, Acquisition = acquisition, PausesActors = pause
        };
    }

    private static (bool Queued, bool CheckPickup) Advance(Span<byte> item, ushort cameraX, ushort cameraY,
        Func<ushort, ushort, byte> readTile, ref int clocks)
    {
        bool queued = false;
        if (item[2] == 0 && item[3] == 0)
        {
            item[3] = 1;
            item.Slice(26, 4).Clear();
            Put(item, 30, 55);
            clocks += 286;
            return (false, false);
        }
        if (item[2] == 0 && item[3] == 1 && Word(item, 28) == 0)
        {
            if ((item[43] & 8) != 0)
                clocks += 226;
            else
            {
                clocks += 114 + 152;
                Fall(item, ref clocks);
                queued = Submit(item, cameraX, cameraY, ref clocks);
            }
            item[2] = 2;
            Put(item, 28, 0);
            return (queued, false);
        }
        if (item[2] is not (2 or 4) || item[3] != 1)
            throw new NotSupportedException("Unreviewed X2 heart phase.");
        bool supported = item[2] == 4;
        if (!supported)
        {
            // $E3F6 consumes the previous floor bit before this movement.
            // A hit on this probe affects the next call.
            clocks += 68;
            if ((item[43] & 4) != 0)
            {
                item[0x2F] = 0;
                item[2] = 4;
                clocks += 70;
            }
            Fall(item, ref clocks);
            clocks += 128;
            queued = Submit(item, cameraX, cameraY, ref clocks);
        }

        ResolveFloor(item, readTile, ref clocks);
        if (!supported)
            return (queued, true);
        if ((item[43] & 4) == 0)
        {
            item[2] = 2;
            Put(item, 28, 0);
            clocks += 62 + 106;
            return (false, false);
        }
        clocks += 68;
        return (Submit(item, cameraX, cameraY, ref clocks), true);
    }

    private static void ResolveFloor(Span<byte> item, Func<ushort, ushort, byte> readTile, ref int clocks)
    {
        ushort x = Word(item, 5), y = Word(item, 8);
        byte dx = 0, tile = 0;
        byte Sample(ushort sx, ushort sy)
        {
            dx = unchecked((byte)(sx - x));
            return tile = readTile(sx, sy);
        }
        var floor = X2ActorFloorWork.Measure(x, y, 6, 8, (item[17] & 64) != 0, Word(item, 36) == y,
            Word(item, 28) == 0, item[0x2F], Sample);
        item[0x29] = dx;
        item[0x2A] = 8;
        item[0x2B] = floor.Landed ? (byte)4 : (byte)0;
        item[0x2E] = tile;
        if (floor.Landed)
            item[0x2F] = 0;
        Put(item, 8, floor.Y);
        clocks += 62 + 292 + floor.IntrinsicMasterCycles;
    }

    private static bool TouchesPlayer(ReadOnlySpan<byte> item, X2PlayerDispatchState player,
        X2HeartInventory inventory, ref int clocks)
    {
        // $01:D40B masks the health flag and checks $1F1D first.
        clocks += 62;
        if ((inventory.Health & 127) == 0 || inventory.PickupBlocked)
        {
            clocks += (inventory.Health & 127) == 0 ? 130 : 178;
            return false;
        }
        var receiver = new X2ContactBox(Word(item, 5), Word(item, 8), 0, 0, 6, 8, (item[17] & 64) != 0);
        var target = X2ContactBox.Player((ushort)(player.Motion.XRaw >> 8), (ushort)(player.Motion.YRaw >> 8),
            player.Descriptor20, player.Flags11);
        clocks += 220 + receiver.Probe(target, false, out bool hit) + (hit ? 98 : 104);
        return hit;
    }
}
