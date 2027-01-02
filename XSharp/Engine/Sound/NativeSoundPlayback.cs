using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Content;

namespace XSharp.Engine.Sound;

/// <summary>A native command and its semantic call site. IDs are scoped to game and SPC bank context.</summary>
public sealed record NativeSoundRequest(OriginalGame Game, byte Command, string Action,
    string Context, string Source, long Frame, bool Deduplicate = false)
{
    /// <summary>Optional host-owned channel for a sustained effect; null uses the shared enemy pool.</summary>
    public int? ChannelIndex
    {
        get; init;
    }
    /// <summary>Repeat a sustained cue until its owner stops it. Native manifest
    /// loop points take precedence; otherwise repeat the prepared clip.</summary>
    public bool Loop { get; init; }
    internal bool IgnoreUpdatesUntilPlayed { get; init; }
    public float CueGain { get; init; } = 1;
    /// <summary>Higher-priority command taking the same SPC voice on this visit.
    /// The superseded request is reported to observers only.</summary>
    public byte? SupersededBy { get; init; }
}

/// <summary>Prepares extracted banks while loading; playback performs no asset IO or decoding.</summary>
internal sealed class NativeSoundPlayback(BaseEngine engine)
{
    private readonly Dictionary<string, Dictionary<int, string>> contexts = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, long> lastCommands = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<int, (long Age, long Revision, string Key)> channelUse = new();
    private readonly Dictionary<OriginalGame, Dictionary<string, string>> contextAliases = new();
    private long age;

    internal (OriginalGame Game, string Context)[] GetKnownContexts()
    {
        var result = new List<(OriginalGame, string)>();
        foreach (string key in contexts.Keys)
        {
            int separator = key.IndexOf('/');
            result.Add((Enum.Parse<OriginalGame>(key[..separator]), key[(separator + 1)..]));
        }
        // Missing optional banks are declarations too: preserve their silent behavior on restore.
        return result.ToArray();
    }

    internal void InvalidateMissingContexts()
    {
        foreach (string key in contexts.Where(pair => pair.Value == null).Select(pair => pair.Key).ToArray())
            contexts.Remove(key);
        contextAliases.Clear();
    }

    internal bool HasContext(OriginalGame game, string context)
    {
        return contexts.TryGetValue($"{game}/{context}", out var commands) && commands != null;
    }

    internal bool TryGetCommandName(OriginalGame game, string context, int command, out string name)
    {
        name = null;
        return contexts.TryGetValue($"{game}/{context}", out var commands) && commands != null && commands.TryGetValue(command, out name);
    }

    internal bool Precache(OriginalGame game, string context)
    {
        if (!ValidContextName(context))
            throw new ArgumentException("A native sound context must be one directory name.", nameof(context));
        string key = $"{game}/{context}";
        if (contexts.TryGetValue(key, out var cached))
            return cached != null;
        engine.RequireAssetPrecache($"Native/{game}/Sfx/{context}");
        if (!contextAliases.TryGetValue(game, out var aliases))
        {
            string aliasPath = Path.Combine(engine.SoundAssetsDirectory, "Native", game.ToString(), "Sfx", "context-aliases.json");
            string aliasRelative = Path.GetRelativePath(engine.SoundAssetsDirectory, aliasPath);
            if (engine.SoundAssetExists(aliasRelative))
            {
                using var input = engine.OpenSoundAssetFile(aliasPath);
                aliases = ReadAliases(input);
            }
            else
                aliases = new(StringComparer.OrdinalIgnoreCase);
            contextAliases.Add(game, aliases);
        }
        if (aliases.TryGetValue(context, out string canonical))
        {
            bool available = Precache(game, canonical);
            contexts.Add(key, available ? contexts[$"{game}/{canonical}"] : null);
            return available;
        }
        string relative = Path.Combine("Native", game.ToString(), "Sfx", context, "manifest.json");
        string path = Path.GetFullPath(Path.Combine(engine.SoundAssetsDirectory, relative));
        if (!engine.SoundAssetExists(relative))
        {
            contexts.Add(key, null);
            return false;
        }
        var manifest = AudioAssetManifest.Load(path, engine.OpenSoundAssetFile);
        var commands = new Dictionary<int, string>();
        foreach (var (id, metadata) in manifest.Entries)
        {
            string name = $"Native/{game}/{context}/{id:X2}";
            engine.CacheManifestSound(name, metadata);
            commands.Add(id, name);
        }
        contexts.Add(key, commands);
        return true;
    }

    private static bool ValidContextName(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && name is not ("." or "..") &&
        !name.EndsWith('.') && !name.EndsWith(' ') && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 &&
        name.IndexOfAny(new[] { '/', '\\', ':' }) < 0;
    }

    private static Dictionary<string, string> ReadAliases(Stream input)
    {
        using var doc = JsonDocument.Parse(input);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("schema", out var schema) ||
            schema.ValueKind != JsonValueKind.Number || !schema.TryGetInt32(out int version) || version != 1 ||
            !root.TryGetProperty("aliases", out var entries) || entries.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("Invalid native sound context alias manifest.");
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in entries.EnumerateObject())
        {
            string target = entry.Value.ValueKind == JsonValueKind.String ? entry.Value.GetString() : null;
            if (!ValidContextName(entry.Name) || !ValidContextName(target) || !result.TryAdd(entry.Name, target))
                throw new InvalidDataException("Context aliases must contain unique directory names and canonical targets.");
        }
        foreach (string target in result.Values)
            if (result.ContainsKey(target))
                throw new InvalidDataException("Context aliases must refer directly to canonical contexts, without chains or cycles.");
        return result;
    }

    // Menu input advances while the gameplay frame number stays fixed.
    // Keep the active voice so a new press restarts it instead of stacking.
    internal void BeginPauseFrame() => lastCommands.Clear();

    internal void ResetEffectPlaybackHistory()
    {
        lastCommands.Clear(); channelUse.Clear(); age = 0;
    }

    internal bool Play(NativeSoundRequest request)
    {
        if (!contexts.TryGetValue($"{request.Game}/{request.Context}", out var commands))
        {
            engine.RequireAssetPrecache($"Native/{request.Game}/Sfx/{request.Context}");
            return false;
        }
        if (commands == null || !commands.TryGetValue(request.Command, out string name))
            return false;
        string key = $"{request.Game}:{request.Context}:{request.Command}:{request.ChannelIndex?.ToString() ?? "shared"}:{request.Loop}";
        if (request.Deduplicate && lastCommands.TryGetValue(key, out long frame) && frame == request.Frame)
            return true;
        // Each canonical effect addresses fixed SPC voice slots. A repeated command
        // retriggers that program instead of adding another copy of its entire mix.
        // The audit hook still receives every request, including simultaneous emitters.
        int chosen = request.ChannelIndex ?? -1;
        if (request.ChannelIndex == null)
        {
            int free = -1, oldest = -1;
            foreach (int index in new[] { 4, 6, 7 })
            {
                var channel = engine.GetSoundChannelByIndex(index);
                if (channel == null)
                    continue;
                if (!channel.OutputPending)
                {
                    if (free < 0) free = index;
                    continue;
                }
                var use = channelUse.GetValueOrDefault(index);
                if (!request.Loop && channel.Stream.Source is { Metadata.PreservesApuMix: true } active)
                {
                    // A restored stream gets a new revision. Its cache alias identifies
                    // the finite program without persisting host-side scheduling data.
                    bool current = use.Revision == channel.PlaybackRevision;
                    bool match = current ? StringComparer.OrdinalIgnoreCase.Equals(use.Key, key)
                        : channel.Stream.LoopPoint < 0 && active.Names.Contains(name);
                    if (match)
                    {
                        if (current && lastCommands.TryGetValue(key, out long previous) && previous == request.Frame)
                            return true;
                        chosen = index;
                        break;
                    }
                }
                if (oldest < 0 || use.Age < channelUse.GetValueOrDefault(oldest).Age)
                    oldest = index;
            }
            if (chosen < 0) chosen = free >= 0 ? free : oldest;
        }
        if (chosen < 0 || engine.GetSoundChannelByIndex(chosen) is not { } target)
            return false;
        long previousRevision = target.PlaybackRevision;
        engine.PlayNativePreparedSound(chosen, name, request.Loop, request.CueGain, request.IgnoreUpdatesUntilPlayed);
        if (target.PlaybackRevision == previousRevision)
            return true;
        channelUse[chosen] = (++age, target.PlaybackRevision, key);
        lastCommands[key] = request.Frame;
        return true;
    }
}
