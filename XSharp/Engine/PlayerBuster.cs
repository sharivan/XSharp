using System;
using XSharp.Engine.Content;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private BusterProfile playerBuster = BusterProfile.FromName(Environment.GetEnvironmentVariable("XSHARP_BUSTER"));
    /// <summary>Choose before loading a level; shots never load assets or change profile in flight.</summary>
    public BusterProfile PlayerBuster
    {
        get => playerBuster;
        set
        {
            ArgumentNullException.ThrowIfNull(value); value.Validate();
            if (LevelAssetsPrecached && !loadingLevel && assetPrecacheScopes == 0)
                throw new InvalidOperationException("Select the buster profile before loading the level.");
            playerBuster = value;
        }
    }
    public bool PlayBusterShot(PlayerWeaponKind kind, string source)
    {
        if (!Enum.IsDefined(kind)) throw new ArgumentOutOfRangeException(nameof(kind));
        bool played = PlayerBuster.SourceGame is {} game &&
            PlayNativeSound(game, PlayerBuster.ShotCommand(kind), "Buster " + kind, source, channelIndex: 1);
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
