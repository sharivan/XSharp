using System;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private NativeSoundPlayback nativeSoundPlayback;
    /// <summary>Simulation-side audit hook, including device-free hosts and absent optional assets.</summary>
    public event Action<NativeSoundRequest> NativeSoundRequested;

    public bool HasNativeSoundAssets(OriginalGame game, string context = "Common")
        => System.IO.File.Exists(System.IO.Path.Combine(SoundAssetsDirectory, "Native", game.ToString(), "Sfx", context, "manifest.json"));

    public bool PlayNativeSound(OriginalGame game, byte command, string action, string source,
        string context = "Common", bool deduplicate = false)
    {
        var request = new NativeSoundRequest(game, command, action, context, source, FrameCounter, deduplicate);
        NativeSoundRequested?.Invoke(request);
        if (WaveStreamUtil == null || soundChannels == null || soundChannels.Count < 8) return false;
        nativeSoundPlayback ??= new(this);
        return nativeSoundPlayback.Play(request);
    }
}
