using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace XSharp.Engine.Levels;

/// <summary>Canonical source clip names shared by the exporter and level metadata reader.</summary>
public static class NativeStageMusic
{
    private static readonly Dictionary<(string Game, int Command), string> Names = BuildNames();

    public static string Stem(string game, int command)
    {
        string key = game.ToLowerInvariant();
        string prefix = $"{key}-music-{command:X2}";
        return Names.TryGetValue((key, command), out var name) ? $"{prefix}-{name}" : prefix;
    }

    private static Dictionary<(string Game, int Command), string> BuildNames()
    {
        // Scene names correspond to the requests on player lock and battle start
        // in the packaged boss controllers. Leave unidentified requests numeric.
        var names = new Dictionary<(string Game, int Command), string>
        {
            [("x1", 0x2E)] = "maverick-intro",
            [("x1", 0x1E)] = "maverick-battle",
            [("x2", 0x27)] = "maverick-intro",
            [("x2", 0x1A)] = "maverick-battle",
            [("x2", 0x26)] = "fortress-boss-intro",
            [("x2", 0x1B)] = "fortress-boss-battle",
            [("x3", 0x27)] = "maverick-intro",
            [("x3", 0x1A)] = "maverick-battle"
        };
        // Stage order at $86:88B0, $06:883A and $86:890B. Keep every use
        // of a shared command so the result is independent of export order.
        AddStages("x1", [0x11, 0x13, 0x12, 0x14, 0x15, 0x19, 0x18, 0x16, 0x17, 0x1A, 0x1B, 0x1C, 0x1D]);
        AddStages("x2", [0x19, 0x12, 0x14, 0x15, 0x16, 0x13, 0x1F, 0x17, 0x18, 0x29, 0x29, 0x22, 0x2C]);
        AddStages("x3", [0x12, 0x13, 0x14, 0x15, 0x16, 0x2B, 0x18, 0x1F, 0x19, 0x2C, 0x17, 0x17, 0x29, 0x1B]);
        return names;

        void AddStages(string game, ReadOnlySpan<byte> commands)
        {
            for (int stage = 0; stage < commands.Length; stage++)
            {
                string stem = NativeStageFiles.Stem(game, stage)
                    ?? throw new InvalidDataException($"Missing stage {game}/{stage:D2} in the native level catalog.");
                string label = Regex.Replace(stem.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
                var key = (game, (int)commands[stage]);
                names[key] = names.TryGetValue(key, out var previous) ? $"{previous}-{label}" : label;
            }
        }
    }
}
