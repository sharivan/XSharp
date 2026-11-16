using System;
using System.Collections.Generic;
using System.IO;
using XSharp.Engine.Content;

namespace XSharp.Engine.Sound;

/// <summary>A native command and its semantic call site. IDs are scoped to game and SPC bank context.</summary>
public sealed record NativeSoundRequest(OriginalGame Game, byte Command, string Action,
    string Context, string Source, long Frame, bool Deduplicate = false);

/// <summary>Reads extracted manifests without a ROM. Missing optional assets remain silent.</summary>
internal sealed class NativeSoundPlayback(BaseEngine engine)
{
    private readonly Dictionary<string, AudioAssetManifest> manifests = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, long> lastCommands = new();
    private readonly Dictionary<int, long> channelAges = new();
    private long age;

    internal bool Play(NativeSoundRequest request)
    {
        string relative = Path.Combine("Native", request.Game.ToString(), "Sfx", request.Context, "manifest.json");
        string path = Path.GetFullPath(Path.Combine(engine.SoundAssetsDirectory, relative));
        if (!File.Exists(path)) return false;
        if (!manifests.TryGetValue(path, out var manifest)) manifests[path] = manifest = AudioAssetManifest.Load(path);
        if (!manifest.Entries.ContainsKey(request.Command)) return false;
        string key = $"{path}:{request.Command}";
        if (request.Deduplicate && lastCommands.TryGetValue(key, out long frame) && frame == request.Frame) return true;
        string name = $"Native/{request.Game}/{request.Context}/{request.Command:X2}";
        engine.CacheManifestSound(name, manifest.GetEntry(request.Command));
        // Existing enemy/spare channels preserve the save-state channel count.
        // Reuse drained outputs first, protecting queued finite tails.
        int chosen = -1;
        foreach (int index in new[] { 4, 6, 7 })
        {
            var channel = engine.GetSoundChannelByIndex(index);
            if (channel == null) continue;
            if (!channel.OutputPending) { chosen = index; break; }
            if (chosen < 0 || channelAges.GetValueOrDefault(index) < channelAges.GetValueOrDefault(chosen)) chosen = index;
        }
        if (chosen < 0) return false;
        engine.PlaySound(chosen, name);
        channelAges[chosen] = ++age;
        lastCommands[key] = request.Frame;
        return true;
    }
}
