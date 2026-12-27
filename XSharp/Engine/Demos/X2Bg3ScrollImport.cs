using System;
using System.Buffers.Binary;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.IO;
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
        marker.RestoreScroll(BinaryPrimitives.ReadUInt16LittleEndian(ram[0xBD..]),
            BinaryPrimitives.ReadUInt16LittleEndian(ram[0xBF..]));
    }
}

// This logical owner preserves dispatch order and stale subpixels for
// later allocations. $01:8AB1 publishes both scroll words together.
internal sealed class X2Bg3ScrollSlot : Entity, IMovieActorState
{
    internal bool Initialized { get; private set; }
    internal Vector Scroll { get; private set; }
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0 ? 200 : 200 + (CameraEventSlotAddress - 0x1818) / 32;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    object IMovieActorState.DescribeMovieActor() => new { dispatch = 0x3E };

    internal static void PlaceNative(BaseEngine engine, LevelPackage package)
    {
        static int Field(JsonElement row, string name) =>
            row.TryGetProperty(name, out var item) && item.ValueKind == JsonValueKind.Number &&
            item.TryGetInt32(out int value) ? value : -1;
        int ordinal = 0;
        foreach (var row in package.Entries["events/native.json"].EnumerateArray())
        {
            int index = ordinal++;
            if (row.ValueKind != JsonValueKind.Object || Field(row, "index") != index ||
                Field(row, "type") != 1 || Field(row, "id") != 0x3E || Field(row, "subtype") != 0 ||
                Field(row, "match") != 0) continue;
            int x = Field(row, "x"), y = Field(row, "y");
            if ((uint)x > 0x1FFF || (uint)y > ushort.MaxValue) continue;
            engine.Entities.Create<X2Bg3ScrollSlot>(new { Origin = new Vector(x, y) }).Target.Place();
        }
    }

    internal void RestoreScroll(int x, int y)
    {
        Initialized = true;
        Scroll = new Vector(x, y);
    }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && CameraEventSlotAddress != 0) && base.RestorePropertyOnSpawn(name);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Initialized = false;
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.CurrentGame != OriginalGame.X2 || Engine.CurrentStage != 4)
        {
            Kill();
            return;
        }
        if (Engine.FreezingSprites || Engine.Paused) return;
        if (!Initialized)
        {
            // $08:DEB4 checks the other occupied headers only on setup.
            if (Engine.Entities.OfType<X2Bg3ScrollSlot>().Any(other => other != this &&
                (other.Alive || other.Spawning) && !other.MarkedToRemove && !Engine.IsInterfaceEntity(other)))
            {
                RetireForProximity();
                return;
            }
            Initialized = true;
        }
        if (Engine.Entities.OfType<X2CapsuleDialogueHUD>().Any(hud =>
            hud.Alive && !hud.MarkedToRemove && hud.DialogueSignals.Printing)) return;
        if (Engine.Camera is { } camera)
            Scroll = new Vector((camera.Left.Floor() & 0xFFFF) >> 1, (camera.Top.Floor() & 0xFFFF) >> 1);
    }
}
