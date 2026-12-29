using System;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

internal sealed partial class X2VerticalDoor
{
    [field: XSharp.Serialization.NamedSnapshotOnly] internal byte? HunterParameter { get; private set; }
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<BossDoor> hunterDoor;

    internal static void PlaceHunter(BaseEngine engine, Vector position, byte parameter)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.GameManager?.Context is not CampaignContext ||
            engine.Content.GetDefaultActorType(OriginalGame.X2, 0x36) == null ||
            !X2HunterRoomData.TryRead(engine.CurrentStage, out _)) return;
        if (!engine.UseOriginalObjectSlots)
        {
            CreateHunterPanel(engine, position, parameter, null);
            return;
        }
        var marker = engine.Entities.Create<X2VerticalDoor>(new { Origin = position }).Target;
        marker.HunterParameter = parameter;
        marker.StartsBossBattle = (parameter & 128) != 0;
        marker.KeepsSlotOffscreen = parameter == 0x87;
        marker.Place(respawnable: false);
    }

    private bool AdmitHunter()
    {
        if (HunterParameter is not byte parameter) return true;
        if (Engine.GameManager?.Context is not CampaignContext campaign ||
            !campaign.X2HunterRooms.AdmitsDoor(Engine.CurrentStage, campaign.ZeroParts)) return false;
        if (hunterDoor?.Target is { MarkedToRemove: false } door && (door.Alive || door.Spawning)) return true;
        hunterDoor = CreateHunterPanel(Engine, PixelOrigin, parameter, this);
        return hunterDoor is not null;
    }

    private static EntityReference<BossDoor> CreateHunterPanel(BaseEngine engine, Vector position,
        byte parameter, X2VerticalDoor owner)
    {
        if (engine.GameManager?.Context is not CampaignContext campaign ||
            !campaign.X2HunterRooms.AdmitsDoor(engine.CurrentStage, campaign.ZeroParts) ||
            !X2HunterRoomData.TryPanels(engine.CurrentStage, parameter, out var opening, out var closing))
            return null;

        // The authored terrain is already closed. Validate both columns
        // before allowing a temporary panel to cover an edited map.
        var layout = engine.World.ForegroundLayout;
        try
        {
            for (int i = 0; i < 6; i++)
            {
                var cell = position + (i / 3 * 16, (i % 3 - 1) * 16);
                if (!layout.BoundingBox.Contains(cell) ||
                    layout.GetMapFrom(cell) != engine.ResolveLevelMap("ForegroundTilemap", closing[i])) return null;
                _ = engine.ResolveLevelMap("ForegroundTilemap", opening[i]);
            }
        }
        catch (ArgumentOutOfRangeException) { return null; }

        // Parameter bit seven belongs to the Hunter entrance. The ordinary
        // stage boss is never the target of this crossing.
        var reference = engine.AddBossDoor(0, position);
        var door = reference.Target;
        door.FinalSound = (parameter & 128) != 0;
        door.OpeningMaps = opening;
        door.ClosingMaps = closing;
        if (owner != null) door.BindX2HunterDoor(owner);
        return reference;
    }
}
