using XSharp.Enemies.X1;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

internal sealed partial class BeeBladerDeck
{
    // Check the live owner before writing. An unassigned or already
    // released deck must neither create a pool nor alter a replacement.
    private ContentObjectSlotPool? OwnedStagePool()
    {
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X1)
            return null;
        foreach (var bank in Engine.Entities.OfType<SnesObjectPoolController>())
            if (bank.StartAddress == 0x1628 && bank.SlotSize == 48 && bank.Capacity == 16 &&
                bank.Pool.UsesNativeSlots && bank.Pool.TryGetOwnedSlot(Index, out _))
                return bank.Pool;
        return null;
    }

    private void RetainPrevious(ContentObjectSlotPool pool, Vector previous)
    {
        pool.WriteRetainedWord(Index, 0x22, unchecked((ushort)previous.X.Floor()));
        pool.WriteRetainedWord(Index, 0x24, unchecked((ushort)previous.Y.Floor()));
    }

    private void InitializeSlot()
    {
        if (OwnedStagePool() is not { } pool)
            return;
        // $80:D43D snapshots the preceding integer position before
        // $82:E5E1 changes it. The assembly uses a single static image.
        RetainPrevious(pool, Origin);
        pool.WriteRetainedByte(Index, 0x11, 0x2C);
        pool.WriteRetainedByte(Index, 0x12, 4);
        pool.WriteRetainedByte(Index, 0x13, 8);
        pool.WriteRetainedWord(Index, 0x14, 0xB72D);
        pool.WriteRetainedWord(Index, 0x16, 0x8027);
        pool.WriteRetainedByte(Index, 0x18, 0);
        pool.WriteRetainedWord(Index, 0x1A, 0);
        pool.WriteRetainedWord(Index, 0x1C, 0);
        pool.WriteRetainedByte(Index, 0x1E, 56);
        pool.WriteRetainedWord(Index, 0x20, 0xDA27);
        pool.WriteRetainedByte(Index, 0x26, 0x7F);
        pool.WriteRetainedByte(Index, 0x27, 1);
        pool.WriteRetainedByte(Index, 0x28, 0x18);
        pool.WriteRetainedByte(Index, 0x2C, 0);
    }

    // $82:E66B reaches $84:91BE before the landing patch. The deck has
    // no lateral displacement. Its floor sweep checks the center, then
    // the two edges at +/-111, with a bottom offset of 23. Use the actual
    // uncorrected step and the previous occupant's grounding byte.
    internal static void RetainLandingProbe(ContentObjectSlotPool pool, int index, Vector previous,
        int step, int speed, int gravity, Func<X1TerrainSample, byte> terrain)
    {
        var moved = previous + new Vector(0, FixedSingle.FromSubpixels(step));
        var result = X1EnemyTerrain.Resolve(moved, (ushort)previous.X.Floor(), (ushort)previous.Y.Floor(),
            unchecked((short)-speed), (byte)gravity, pool.ReadRetainedByte(index, 0x2F), false,
            new(0, 0, 111, 23, 0), terrain);
        pool.WriteRetainedByte(index, 0x29, unchecked((byte)result.ProbeOffsetX));
        pool.WriteRetainedByte(index, 0x2A, unchecked((byte)result.ProbeOffsetY));
        pool.WriteRetainedByte(index, 0x2B, result.Contact);
        // No horizontal probe ran, so +2D still belongs to the prior owner.
        pool.WriteRetainedByte(index, 0x2E, result.Below);
        pool.WriteRetainedByte(index, 0x2F, result.Airborne);
    }

    protected override void OnDeath()
    {
        if (Alive && prepared && FrameCounter >= 2 && OwnedStagePool() is { } pool)
        {
            // $82:E62A decrements the patch timer once. $82:E66B clears
            // the full gravity word on reaching the terminal fall speed.
            pool.WriteRetainedByte(Index, 0x28, 0x17);
            if (gravity == 0)
                pool.WriteRetainedWord(Index, 0x1E, 0);
            RetainPrevious(pool, LastOrigin);
        }
        // The existing stage release writes the final position and speeds.
        base.OnDeath();
    }
}
