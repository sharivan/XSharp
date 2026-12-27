using System;
using System.Text.Json;
using XSharp.Engine.Content;

namespace XSharp.Engine.IO;

/// <summary>Map palette writes shared by the stage loader and the device-free camera preview.</summary>
public readonly struct StagePaletteWrites
{
    private readonly OriginalGame game;
    private readonly int stage;
    public bool Enabled { get; }

    private StagePaletteWrites(OriginalGame game, int stage)
    {
        this.game = game;
        this.stage = stage;
        Enabled = true;
    }

    public static StagePaletteWrites Read(JsonElement level, bool hasNativeEvents)
    {
        if (!hasNativeEvents ||
            level.TryGetProperty("nativeControllers", out var enabled) && enabled.ValueKind != JsonValueKind.True ||
            !level.TryGetProperty("game", out var gameName) || gameName.ValueKind != JsonValueKind.String ||
            !Enum.TryParse<OriginalGame>(gameName.GetString(), true, out var game) ||
            !level.TryGetProperty("stageId", out var number) || number.ValueKind != JsonValueKind.Number || !number.TryGetUInt16(out var stage) ||
            !level.TryGetProperty("id", out var id) || id.ValueKind != JsonValueKind.String || id.GetString() != $"{game}/{stage:00}" ||
            !level.TryGetProperty("sourceSha1", out var sha) || sha.ValueKind != JsonValueKind.String ||
            !StagePaletteWriteMasks.IsSupported(game, sha.GetString()))
            return default;
        return new(game, stage);
    }

    /// <summary>Each bit selects one 16-color row. A known empty list succeeds with zero rows.</summary>
    public bool TryGetRows(int selector, bool alternate, out byte rows)
    {
        rows = 0;
        return Enabled && StagePaletteWriteMasks.TryGet(game, stage, selector, alternate, out rows);
    }
}
