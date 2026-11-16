using System;
using System.Collections.Generic;
using System.IO;
using XSharp.Engine.Content;

namespace XSharp.Engine.Sound;

/// <summary>A native command and its semantic call site. IDs are scoped to game and SPC bank context.</summary>
public sealed record NativeSoundRequest(OriginalGame Game, byte Command, string Action,
    string Context, string Source, long Frame, bool Deduplicate = false)
{
    /// <summary>Optional host-owned channel for a sustained effect; null uses the shared enemy pool.</summary>
    public int? ChannelIndex { get; init; }
}

/// <summary>Prepares extracted banks while loading; playback performs no asset IO or decoding.</summary>
internal sealed class NativeSoundPlayback(BaseEngine engine)
{
    private readonly Dictionary<string, Dictionary<int, string>> contexts = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, long> lastCommands = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<int, long> channelAges = new();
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

    internal bool HasContext(OriginalGame game, string context)
        => contexts.TryGetValue($"{game}/{context}", out var commands) && commands != null;

    internal bool TryGetCommandName(OriginalGame game, string context, int command, out string name)
    {
        name = null;
        return contexts.TryGetValue($"{game}/{context}", out var commands) && commands != null && commands.TryGetValue(command, out name);
    }

    internal bool Precache(OriginalGame game, string context)
    {
        if (string.IsNullOrWhiteSpace(context) || context is "." or ".." || context.IndexOfAny(new[] { '/', '\\', ':' }) >= 0)
            throw new ArgumentException("A native sound context must be one directory name.", nameof(context));
        string key = $"{game}/{context}";
        if (contexts.TryGetValue(key, out var cached)) return cached != null;
        engine.RequireAssetPrecache($"Native/{game}/Sfx/{context}");
        string relative = Path.Combine("Native", game.ToString(), "Sfx", context, "manifest.json");
        string path = Path.GetFullPath(Path.Combine(engine.SoundAssetsDirectory, relative));
        if (!File.Exists(path)) { contexts.Add(key, null); return false; }
        var manifest = AudioAssetManifest.Load(path);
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

    internal bool Play(NativeSoundRequest request)
    {
        if (!contexts.TryGetValue($"{request.Game}/{request.Context}", out var commands))
        {
            engine.RequireAssetPrecache($"Native/{request.Game}/Sfx/{request.Context}");
            return false;
        }
        if (commands == null || !commands.TryGetValue(request.Command, out string name)) return false;
        string key = $"{request.Game}:{request.Context}:{request.Command}:{request.ChannelIndex?.ToString() ?? "shared"}";
        if (request.Deduplicate && lastCommands.TryGetValue(key, out long frame) && frame == request.Frame) return true;
        // Existing enemy/spare channels preserve the save-state channel count.
        // Reuse drained outputs first, protecting queued finite tails.
        int chosen = request.ChannelIndex ?? -1;
        if (request.ChannelIndex == null)
        {
            foreach (int index in new[] { 4, 6, 7 })
            {
                var channel = engine.GetSoundChannelByIndex(index);
                if (channel == null) continue;
                if (!channel.OutputPending) { chosen = index; break; }
                if (chosen < 0 || channelAges.GetValueOrDefault(index) < channelAges.GetValueOrDefault(chosen)) chosen = index;
            }
        }
        if (chosen < 0 || engine.GetSoundChannelByIndex(chosen) == null) return false;
        engine.PlaySound(chosen, name);
        channelAges[chosen] = ++age;
        lastCommands[key] = request.Frame;
        return true;
    }
}
