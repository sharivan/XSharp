using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private Dictionary<string, string> soundStatePathAliases;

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
