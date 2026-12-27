using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Sound;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private Dictionary<string, string> soundStatePathAliases;

    internal void RestoreSoundChannels(EngineBinarySerializer serializer)
    {
        // Entities are loaded before channels. The active boss reference is
        // restored later, so inspect only the actors in the incoming factory.
        var retired = new HashSet<int>();
        foreach (var entity in Entities)
            if (entity is Boss { LegacyDefeatLoopChannel: int index })
                retired.Add(index);

        for (int i = 0; i < soundChannels.Count; i++)
            soundChannels[i].Deserialize(serializer, retired.Contains(i) ? IsLegacyDefeatLoop : null);
    }

    private bool IsLegacyDefeatLoop(ISoundStream stream)
    {
        // Match both original PCM boundaries, including the backend's rounding.
        // The same clip can be played once or looped over a different range.
        return stream.Source is { Stream: { } pcm } source && WaveStreamUtil != null &&
            source.Names.Contains("Boss Explosion") &&
            string.Equals(source.RelativePath?.Replace('\\', '/'), "X1/Boss Explosion.wav", StringComparison.OrdinalIgnoreCase) &&
            stream.LoopPoint >= 0 && stream.LoopPoint == WaveStreamUtil.TimeToBytePosition(pcm, 0.323) &&
            stream.StopPoint == WaveStreamUtil.TimeToBytePosition(pcm, 5.651);
    }

    private IDisposable BeginSoundStateRestore()
    {
        var previous = soundStatePathAliases;
        soundStatePathAliases = new(StringComparer.OrdinalIgnoreCase);
        return new SoundStateRestoreScope(this, previous);
    }

    private sealed class SoundStateRestoreScope(BaseEngine engine, Dictionary<string, string> previous) : IDisposable
    {
        public void Dispose()
        {
            engine.soundStatePathAliases = previous;
        }
    }

    // Older states serialize filenames, but native cache aliases retain game/context/command
    // identity across semantic renaming. Resolve while loading, never in a playback callback.
    private string ResolveSavedSoundPath(string savedPath, IEnumerable<string> names)
    {
        if (precachedSoundsByFileName.ContainsKey(savedPath))
            return savedPath;
        string[] path = savedPath.Replace('\\', '/').Split('/');
        if (path.Length < 5 || !path[0].Equals("Native", StringComparison.OrdinalIgnoreCase) ||
            !path[2].Equals("Sfx", StringComparison.OrdinalIgnoreCase))
            return savedPath;
        string resolved = null;
        foreach (string alias in names)
        {
            string[] parts = alias.Split('/');
            if (parts.Length != 4 || parts[0] != "Native" || !parts[1].Equals(path[1], StringComparison.OrdinalIgnoreCase) ||
                !Enum.TryParse<OriginalGame>(parts[1], true, out var game) || !Enum.IsDefined(game) ||
                !byte.TryParse(parts[3], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte command))
                continue;
            PrecacheNativeSoundContext(game, parts[2]);
            if (nativeSoundPlayback?.TryGetCommandName(game, parts[2], command, out string name) != true)
                continue;
            var sound = precachedSounds[precachedSoundsByName[name]];
            if (resolved != null && !resolved.Equals(sound.RelativePath, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Saved native audio aliases no longer resolve to one clip; regenerate a compatible asset collection.");
            resolved = sound.RelativePath;
        }
        if (resolved == null)
            return savedPath;
        soundStatePathAliases[savedPath] = resolved;
        return resolved;
    }

    internal PrecachedSound GetSoundForStatePath(string path)
    {
        if (soundStatePathAliases?.TryGetValue(path, out string current) == true)
            path = current;
        return precachedSounds[precachedSoundsByFileName[path]];
    }
}
