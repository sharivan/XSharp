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
    internal void PlayCollectionSound(CollectionAudioAction action)
    {
        var cue = CommonAudio.ResolveCollection(action, CurrentGame);
        string description = action switch
        {
            CollectionAudioAction.HealthFill => "Health recovery tick",
            CollectionAudioAction.WeaponEnergyFill => "Weapon energy recovery tick",
            CollectionAudioAction.ExtraLife => "Extra life pickup",
            CollectionAudioAction.HeartTank => "Heart tank pickup",
            CollectionAudioAction.SubTank => "Sub-tank pickup",
            CollectionAudioAction.SubTankFill => "Sub-tank reserve fill",
            CollectionAudioAction.SubTankFull => "Sub-tank fully charged",
            _ => throw new ArgumentOutOfRangeException(nameof(action))
        };
        // Reserve cues can arrive on the same update. Let the finite-effects pool give each cue a voice.
        bool reserve = action is CollectionAudioAction.SubTankFill or CollectionAudioAction.SubTankFull;
        if (PlayNativeSound(cue.Game, cue.Command, description, typeof(BaseEngine).FullName, cue.Context, channelIndex: reserve ? null : 0)
            || WaveStreamUtil == null) return;

        string fallback = action switch
        {
            CollectionAudioAction.HealthFill or CollectionAudioAction.WeaponEnergyFill or CollectionAudioAction.SubTankFill => "X Life Gain",
            CollectionAudioAction.ExtraLife => "X Extra Life",
            _ => "X Sub Tank-Heart Powerup"
        };
        PlaySound(action == CollectionAudioAction.SubTankFull ? 4 : 0, fallback, action == CollectionAudioAction.ExtraLife);
    }
}
