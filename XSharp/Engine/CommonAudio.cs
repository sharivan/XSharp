using System;
using XSharp.Engine.Content;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private CommonAudioProfile commonAudio = CommonAudioProfile.FromName(Environment.GetEnvironmentVariable("XSHARP_COMMON_AUDIO"));
    public CommonAudioProfile CommonAudio
    {
        get => commonAudio;
        set
        {
            ArgumentNullException.ThrowIfNull(value); value.Validate();
            if (LevelAssetsPrecached && !loadingLevel && assetPrecacheScopes == 0)
                throw new InvalidOperationException("Select common audio before loading the level.");
            commonAudio = value;
        }
    }
    public bool HasCommonSound(CommonAudioAction action, OriginalGame sourceGame, byte? sourceCommand = null)
    {
        var cue = CommonAudio.Resolve(action, sourceGame, sourceCommand);
        return HasNativeSoundAssets(cue.Game, cue.Context);
    }
    public bool PlayCommonSound(CommonAudioAction action, OriginalGame sourceGame, string description, string source, byte? sourceCommand = null)
    {
        var cue = CommonAudio.Resolve(action, sourceGame, sourceCommand);
        return PlayNativeSound(cue.Game, cue.Command, description, source, cue.Context);
    }
}
