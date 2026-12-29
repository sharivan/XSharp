using System.Linq;
using System.Text.Json;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.IO;

internal sealed partial class JsonLevelLoader
{
    private static readonly LevelResourceState DopplerRematchResources = new(2, 0, 0);
    private static readonly LevelResourceState DopplerStoryResources = new(16, 0, 2);

    internal static bool HasLegacyDopplerRooms(LevelPackage root)
    {
        if (root.Game != Content.OriginalGame.X3 || root.Stage != 12 || !root.NativeControllersEnabled ||
            !root.Entries.TryGetValue("level.json", out var level) ||
            !level.TryGetProperty("id", out var id) || id.ValueKind != JsonValueKind.String || id.GetString() != "X3/12" ||
            !level.TryGetProperty("sourceSha1", out var sha) || sha.ValueKind != JsonValueKind.String ||
            !StagePaletteWriteMasks.IsSupported(root.Game, sha.GetString()) ||
            !root.Entries.TryGetValue("checkpoints/checkpoints.json", out var points) || points.GetArrayLength() != 3 ||
            !root.Entries.ContainsKey("resources/index.json") ||
            !root.Entries.TryGetValue("events/native.json", out var events))
            return false;

        for (int pad = 1; pad <= 8; pad++)
        {
            var route = DopplerRoute.Select(pad)!.Value;
            if (!HasPlacedBody(root, route.Actor) ||
                events.EnumerateArray().Count(m => NumberIs(m, "type", 0) && NumberIs(m, "id", 13) &&
                    NumberIs(m, "subtype", pad)) != 1) return false;
        }
        return true;
    }

    private void AddDopplerRooms()
    {
        // X3 $06:AECC..AF8B. Five rematch rooms and the independent
        // checkpoint 7 scene. Buffalo alone has a second screen of travel.
        AddRoom(3, 3840, 1024);
        AddRoom(4, 3328, 1024);
        AddRoom(5, 3072, 1024);
        AddRoom(6, 2816, 1024);
        AddRoom(7, 2560, 1280);
        AddRoom(8, 3840, 768);

        void AddRoom(ushort point, int left, int top)
        {
            bool buffalo = point == 4;
            var bounds = new Box(left, top, buffalo ? 512 : 256, 224);
            Vector background = buffalo ? (1280, 512) : (256, 256);
            Vector force = buffalo ? (-384, 0) : (128, 0);
            checkpoints.Add(engine => engine.AddCheckpoint(point, bounds, (left + 48, top),
                (left, top), background, force, 0, 12));
            checkpointResources.Add(point == 7 ? DopplerStoryResources : DopplerRematchResources);
        }
    }
}
