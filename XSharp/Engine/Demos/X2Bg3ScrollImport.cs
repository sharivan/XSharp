using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // $01:8AA0. An initialized $3E stays in the small pool even when
    // $1F29 skips the dispatch or $1F3F inhibits both BG3 writes.
    private void RestoreX2Bg3ScrollSlot(ReadOnlySpan<byte> ram)
    {
        if (!UseOriginalObjectSlots || CurrentStage != 4 || ram.Length != 8192 || ram[0x1FAD] != CurrentStage)
            return;

        ushort owner = 0;
        for (ushort address = 0x1818; address < 0x1D18; address += 32)
        {
            var row = ram.Slice(address, 32);
            // $08:DEBC checks the full word and selector, including an
            // occupied record whose low byte alone would skip dispatch.
            if (BinaryPrimitives.ReadUInt16LittleEndian(row) == 0 || row[10] != 0x3E)
                continue;
            if (owner != 0 || row[0] != 1 || row[1] != 1 || row[11] != 0 ||
                !TryMatchX2Placement(row, 1, out int x, out int y) ||
                BinaryPrimitives.ReadUInt16LittleEndian(row[5..]) != x ||
                BinaryPrimitives.ReadUInt16LittleEndian(row[8..]) != y)
                return;
            owner = address;
        }

        if (owner == 0 || Entities.OfType<X2Bg3ScrollSlot>().Any(e =>
            (e.Alive || e.Spawning) && !e.MarkedToRemove && !IsInterfaceEntity(e)))
            return;
        var slots = SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40);
        if (!slots.Pool.UsesNativeSlots || !slots.Pool.IsVacant((owner - 0x1818) / 32) ||
            !Entities.TryCreate<X2Bg3ScrollSlot>(out var created))
            return;

        var marker = created.Target;
        var record = ram.Slice(owner, 32);
        slots.Pool.RestoreVacantRecords(ram);
        if (!slots.TryRestoreUntilDeath(marker, owner, record))
            throw new InvalidOperationException("The X2 BG3 slot changed ownership during import.");
        marker.Origin = (Coordinate(record[4..]), Coordinate(record[7..]));
        SpawnImportedActor(marker);
    }
}

// This logical owner preserves dispatch order and stale subpixels for
// later allocations. BG3 rendering and the display gates belong to the host.
internal sealed class X2Bg3ScrollSlot : Entity, IMovieActorState
{
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (CameraEventSlotAddress - 0x1818) / 32;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    object IMovieActorState.DescribeMovieActor() => new { dispatch = 0x3E };

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.CurrentGame != OriginalGame.X2 || Engine.CurrentStage != 4)
            Kill();
    }
}
