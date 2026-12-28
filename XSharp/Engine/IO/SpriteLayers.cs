using System;
using System.IO;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;

namespace XSharp.Engine.IO;

/// <summary>World actor planes relative to the high-priority foreground tiles.
/// Sprite.Priority orders objects within the selected plane.</summary>
public enum SpriteLayerMode
{
    Automatic,
    BehindHighTiles,
    AboveHighTiles
}

public static class SpriteLayers
{
    public static SpriteLayerMode Parse(string name)
    {
        if (Enum.TryParse<SpriteLayerMode>(name, true, out var mode) &&
            string.Equals(name, mode.ToString(), StringComparison.OrdinalIgnoreCase) && Enum.IsDefined(mode))
            return mode;
        throw new InvalidDataException("Expected Automatic, BehindHighTiles or AboveHighTiles.");
    }

    internal static SpriteLayerMode Read(JsonElement settings, string key)
    {
        if (!settings.TryGetProperty(key, out var value)) return SpriteLayerMode.Automatic;
        if (value.ValueKind != JsonValueKind.String)
            throw new InvalidDataException($"Expected a sprite layer name for '{key}'.");
        return Parse(value.GetString());
    }

    internal static int Resolve(SpriteLayerMode mode, int automatic) => mode switch
    {
        SpriteLayerMode.Automatic => automatic,
        SpriteLayerMode.BehindHighTiles => 0,
        SpriteLayerMode.AboveHighTiles => 1,
        _ => throw new ArgumentOutOfRangeException(nameof(mode))
    };

    // X1 $81:81D4 reads $86:BAC2 directly into +$11. X2 $08:9577 and
    // X3 $04:8168 read $06:AF78 and $06:B3A2 into the player's +$A2.
    // Only the entries below select OBJ priority 3 instead of 2.
    internal static int PlayerDefault(OriginalGame game, ushort stage) =>
        (game, stage) is (OriginalGame.X1, 1) or (OriginalGame.X2, 5) ? 1 : 0;
}

public sealed partial class LevelPackage
{
    private SpriteLayerMode playerLayer;
    private SpriteLayerMode[] checkpointLayers = [];
    internal SpriteLayerMode ActorLayer { get; private set; }
    internal int NativePlayerLayer { get; private set; }

    private void ReadSpriteLayers(JsonElement level)
    {
        playerLayer = SpriteLayers.Read(level, "playerLayer");
        ActorLayer = SpriteLayers.Read(level, "actorLayer");
        if (StagePaletteWrites.Read(level, Entries.ContainsKey("events/native.json")).Enabled)
            NativePlayerLayer = SpriteLayers.PlayerDefault(Game, Stage);
        if (!Entries.TryGetValue("checkpoints/checkpoints.json", out var points)) return;
        Require(points.ValueKind == JsonValueKind.Array && points.GetArrayLength() <= 256, "Invalid checkpoint list.");
        checkpointLayers = new SpriteLayerMode[points.GetArrayLength()];
        int i = 0;
        foreach (var point in points.EnumerateArray())
            checkpointLayers[i++] = SpriteLayers.Read(point, "playerLayer");
    }

    internal SpriteLayerMode PlayerLayer(Checkpoint checkpoint)
    {
        if (checkpoint != null && checkpoint.Point < checkpointLayers.Length &&
            checkpointLayers[checkpoint.Point] != SpriteLayerMode.Automatic)
            return checkpointLayers[checkpoint.Point];
        return playerLayer;
    }
}
