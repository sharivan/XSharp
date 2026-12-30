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

    private const string X1VictoryCue = "Boss Defeated";
    private const string X1VictoryFile = "21 - Boss Defeated.mp3";
    private bool warnedMissingX1Victory;

    internal void PrecacheVictorySound()
    {
        if (CurrentGame is OriginalGame.X2 or OriginalGame.X3)
        {
            PrecacheNativeMusic(CurrentGame, 0x24);
            return;
        }

        try
        {
            PrecacheSound(X1VictoryCue, @"OST\X1\" + X1VictoryFile);
            warnedMissingX1Victory = false;
        }
        catch (FileNotFoundException missing) when (
            string.Equals(Path.GetFileName(missing.FileName?.Replace('\\', '/')), X1VictoryFile, StringComparison.OrdinalIgnoreCase))
        {
            // A missing decoder, malformed metadata or invalid audio must still reach the loader.
            WarnMissingX1Victory();
        }
    }

    public void PlayVictorySound()
    {
        // X2 $08:B198 and X3 $04:9E11 select the same command in
        // independent banks. A missing optional bank stays silent.
        if (CurrentGame is OriginalGame.X2 or OriginalGame.X3)
            PlayNativeMusic(CurrentGame, 0x24);
        else if (precachedSoundsByName.ContainsKey(X1VictoryCue))
            PlayOST(X1VictoryCue);
        else
            WarnMissingX1Victory();
    }

    private void WarnMissingX1Victory()
    {
        if (warnedMissingX1Victory) return;
        warnedMissingX1Victory = true;
        LogWarning($"Missing X1 victory cue '{X1VictoryCue}'. Stage exit will continue without it.", "Audio");
    }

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

    // The room worker fades the current track. A custom stage may
    // have configured its own source and loop for the return cue.
    public void ResumeStageMusic(OriginalGame game, byte command)
    {
        if (customLevel?.Game == game)
            customLevel.PlayMusic(this);
        else
            PlayNativeMusic(game, command);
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
