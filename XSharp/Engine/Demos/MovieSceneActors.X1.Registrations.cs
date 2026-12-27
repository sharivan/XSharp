using System;
using System.Buffers.Binary;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;

namespace XSharp.Engine.Demos;

internal static partial class MovieSceneActors
{
    // Registrations outside the native actor scheduler retain their own roles.
    // No support object is allowed to create an address claim here.
    private static object X1Registration(Entity actor) => actor switch
    {
        SnesObjectPoolController pool when pool.BelongsToGame(OriginalGame.X1) => X1VacantStorage(pool),
        Checkpoint point => new
        {
            point.Point, current = ReferenceEquals(BaseEngine.Engine?.CurrentCheckpoint, point)
        },
        BossDoorSprite panel => new { doorIndex = panel.Door?.Index },
        BossDoor door => new { door.Locked, foregroundPanels = door.ClosingMaps != null },
        BackgroundFollow background => new
        {
            background.Enabled, background.BackgroundVisible, mode = background.Mode.ToString(),
            scroll = new[] { background.BackgroundCameraPosition.X.RawValue, background.BackgroundCameraPosition.Y.RawValue },
            offset = new[] { background.Offset.X.RawValue, background.Offset.Y.RawValue }
        },
        MapPatch patch => new { patch.Enabled },
        MenuHUD menu => new { interfaceEntity = BaseEngine.Engine?.IsInterfaceEntity(menu), menu.Enabled },
        PlayerHealthHUD health => X1Meter(health),
        WeaponEnergyHUD energy => X1Meter(energy),
        _ => null
    };

    private static object X1Meter(HealthHUD meter) => new
    {
        capacity = meter.Capacity.RawValue, value = meter.Value.RawValue
    };

    private static object X1VacantStorage(SnesObjectPoolController controller)
    {
        // The ordinary Pool getter may allocate on first read. Snapshot only
        // existing native storage. Active records have separate actor fields.
        var pool = InitializedPool(controller);
        if (pool is not { UsesNativeSlots: true } || controller.SlotSize < 16 ||
            (controller.SlotSize & 1) != 0 || controller.Capacity < 1 ||
            controller.StartAddress < 0 ||
            controller.StartAddress + (long)controller.SlotSize * controller.Capacity > 8192)
            return null;

        var vacantWords = new ushort[controller.Capacity][];
        for (int index = 0; index < vacantWords.Length; index++)
        {
            ReadOnlySpan<byte> retained = pool.VacantRecord(index);
            if (retained.IsEmpty)
                continue; // A nonzero status/phase word blocks allocation even when status alone is zero.
            if (retained.Length != controller.SlotSize)
                return null;
            var words = new ushort[retained.Length / 2];
            for (int i = 0; i < words.Length; i++)
                words[i] = BinaryPrimitives.ReadUInt16LittleEndian(retained[(i * 2)..]);
            vacantWords[index] = words;
        }

        return new { controller.StartAddress, controller.SlotSize, controller.Capacity, vacantWords };
    }
}
