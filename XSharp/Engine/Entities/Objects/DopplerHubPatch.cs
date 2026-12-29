using System;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>X3 Doppler III, type 1/$40. The camera placement updates the
/// foreground once from completed rooms, including pads outside the view.</summary>
public sealed class DopplerHubPatch : Entity
{
    private Vector[] pads;

    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? 200 : 200 + (CameraEventSlotAddress - 0x1818) / 32;

    internal static void PlaceNative(BaseEngine engine, Vector origin, Vector[] pads)
    {
        if (engine.CurrentGame != OriginalGame.X3 || engine.CurrentStage != 12 || pads.Length != 8) return;
        var marker = engine.Entities.Create<DopplerHubPatch>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
        marker.pads = pads;
        marker.Place(respawnable: false);
    }

    public override void Spawn()
    {
        if (Engine.CurrentGame != OriginalGame.X3 || Engine.CurrentStage != 12 ||
            Engine.IsInterfaceEntity(this) || Alive || Spawning || pads is not { Length: 8 }) return;
        if (Engine.UseOriginalObjectSlots)
        {
            var effects = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
            if (!effects.TryReserveUntilDeath(this, out var slot)) return;
            CameraEventSlotAddress = slot.Address;
            Origin = slot.ApplyFractions(ProximitySpawnOrigin);
        }
        base.Spawn();
    }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && CameraEventSlotAddress != 0) && base.RestorePropertyOnSpawn(name);

    protected override void OnThink()
    {
        base.OnThink();
        // $01:ED50 -> $02:C411, selector zero. The three runs advance
        // vertically. Resolve IDs against the current foreground layout.
        ReadOnlySpan<ushort> maps = [
            0x11, 0xDE, 0, 0, 0xEE,
            0x17, 0xFE, 0, 0, 0x10E,
            0x18, 0xFF, 0, 0, 0x10F
        ];
        var layout = Engine.World.ForegroundLayout;
        for (int index = 0; index < pads.Length; index++)
        {
            if ((Engine.DopplerCompletionMask & (1 << index)) == 0) continue;
            for (int cell = 0; cell < maps.Length; cell++)
            {
                var point = pads[index] + (16 * (cell / 5 - 1), 16 * (cell % 5 - 2)) + Consts.WORLD_OFFSET;
                if (layout.GetSceneFrom(point) != null)
                    layout.SetMapLocal(point, Engine.ResolveLevelMap("ForegroundTilemap", maps[cell]));
            }
        }
        Unplace();
        Kill();
    }
}
