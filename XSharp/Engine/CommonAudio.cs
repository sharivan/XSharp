using System;
using XSharp.Engine.Content;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public CommonAudioProfile CommonAudio
    {
        get;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            value.Validate();
            if (LevelAssetsPrecached && !loadingLevel && assetPrecacheScopes == 0)
                throw new InvalidOperationException("Select common audio before loading the level.");
            field = value;
        }
    } = InitialProfile("XSHARP_COMMON_AUDIO", CommonAudioProfile.FromName) ?? CommonAudioProfile.Custom;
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
        // Protect the same pickup as the legacy player sound. Footsteps and
        // landing sounds reuse channel zero on subsequent updates.
        if (PlayNativeSoundRequest(new Sound.NativeSoundRequest(cue.Game, cue.Command, description,
            cue.Context, typeof(BaseEngine).FullName, FrameCounter)
            {
                ChannelIndex = reserve ? null : 0,
                IgnoreUpdatesUntilPlayed = action == CollectionAudioAction.ExtraLife
            })
            || WaveStreamUtil == null)
            return;

        string fallback = action switch
        {
            CollectionAudioAction.HealthFill or CollectionAudioAction.WeaponEnergyFill or CollectionAudioAction.SubTankFill => "X Life Gain",
            CollectionAudioAction.ExtraLife => "X Extra Life",
            _ => "X Sub Tank-Heart Powerup"
        };
        PlaySound(action == CollectionAudioAction.SubTankFull ? 4 : 0, fallback, action == CollectionAudioAction.ExtraLife);
    }
}
