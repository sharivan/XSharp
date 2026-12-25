using System;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal void StartNativeChargeSound(OriginalGame game)
    {
        long previous = BusterChargeChannel?.PlaybackRevision ?? -1;
        if (!PlayNativeSoundRequest(new NativeSoundRequest(game, game == OriginalGame.X1 ? (byte)3 : (byte)2,
            "Buster charge", "Common", "Player", FrameCounter)
            { ChannelIndex = 2, CueGain = (float)Console.Variables["snd_buster_charge_volume"].Float }) && WaveStreamUtil != null)
            StartLegacyBusterChargeSound();
        if (BusterChargeChannel is { } channel && channel.PlaybackRevision != previous)
            BindBusterChargeSound();
    }

    internal void StopNativeChargeSound(OriginalGame game)
    {
        StopNativeSound(2, game, game == OriginalGame.X1 ? (byte) 3 : (byte) 2);
        if (WaveStreamUtil != null)
            StopSound(2, "X Charge");
        RefreshBusterChargeSoundGain();
    }

    /// <summary>Choose before loading a level; shots never load assets or change profile in flight.</summary>
    public BusterProfile PlayerBuster
    {
        get;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            value.Validate();
            if (LevelAssetsPrecached && !loadingLevel && assetPrecacheScopes == 0)
                throw new InvalidOperationException("Select the buster profile before loading the level.");
            field = value;
        }
    } = InitialProfile("XSHARP_BUSTER", BusterProfile.FromName) ?? BusterProfile.Custom;
    public bool PlayBusterShot(PlayerWeaponKind kind, string source)
    {
        return PlayBusterShot(PlayerBuster, kind, source);
    }

    internal bool PlayBusterShot(BusterProfile profile, PlayerWeaponKind kind, string source)
    {
        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind));
        bool played = profile.SourceGame is { } game &&
            PlayNativeSound(game, profile.ShotCommand(kind), "Buster " + kind, source, channelIndex: 1);
        if (!played && WaveStreamUtil != null)
            PlaySound(1, kind switch
            {
                PlayerWeaponKind.Lemon => "X Regular Shot",
                PlayerWeaponKind.SemiCharged => "X Semi Charged Shot",
                PlayerWeaponKind.Charged => "X Charge Shot",
                _ => throw new ArgumentOutOfRangeException(nameof(kind))
            });
        return played;
    }
}
