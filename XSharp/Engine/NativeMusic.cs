using System;
using System.IO;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>Raised synchronously at the original music request, before
    /// the controller resumes. Also available to hosts without audio.</summary>
    public event Action<OriginalGame, byte> NativeMusicRequested;

    private static string MusicName(OriginalGame game, byte command) => $"Native/{game}/Music/{command:X2}";

    public void PrecacheNativeMusic(OriginalGame game, params ReadOnlySpan<byte> commands)
    {
        string relative = Path.Combine("Native", game.ToString(), "Music", "manifest.json");
        RequireAssetPrecache(relative);
        if (WaveStreamUtil == null || !SoundAssetExists(relative))
            return;
        var manifest = AudioAssetManifest.Load(Path.Combine(SoundAssetsDirectory, relative), OpenSoundAssetFile);
        foreach (byte command in commands)
        {
            // A distribution may include only the music needed by its own map.
            if (manifest.Entries.TryGetValue(command, out var entry))
                CacheManifestSound(MusicName(game, command), entry);
        }
    }

    public bool PlayNativeMusic(OriginalGame game, byte command)
    {
        NativeMusicRequested?.Invoke(game, command);
        return PlayPreparedNativeMusic(game, command);
    }

    private bool PlayPreparedNativeMusic(OriginalGame game, byte command)
    {
        if (WaveStreamUtil == null || soundChannels == null || soundChannels.Count <= 3)
            return false;
        var name = MusicName(game, command);
        if (!precachedSoundsByName.ContainsKey(name))
            return false;
        PlayOST(name);
        return true;
    }
}
