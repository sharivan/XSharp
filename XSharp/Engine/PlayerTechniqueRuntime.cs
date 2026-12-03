using System;
using System.IO;
using System.Text.Json;
using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // Optional envelope preserves existing binary Player field order.
    private string CapturePlayerTechniqueRuntime() => Player is { } player && player.TechniqueSnapshot != default
        ? JsonSerializer.Serialize(player.TechniqueSnapshot) : null;
    private void RestorePlayerTechniqueRuntime(string json)
    {
        if (json == null) { Player?.RestoreTechniques(default); return; }
        if (Player == null) throw new InvalidDataException("Player technique state requires a player.");
        try { Player.RestoreTechniques(JsonSerializer.Deserialize<Player.TechniqueState>(json)); }
        catch (ArgumentException error) { throw new InvalidDataException("Invalid player technique state.", error); }
    }
}
