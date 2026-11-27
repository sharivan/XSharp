using System;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private bool profileEnvironmentConfigured;
    private PlayerProfile playerProfile = XSharp.Engine.Players.PlayerProfile.Custom;

    internal bool TryPlayPlayerJumpSound(bool wallJump) =>
        PlayerProfile.SourceGame is { } game &&
        PlayNativeSound(game, 0x08, wallJump ? "Player wall jump" : "Player ground jump", "Player", channelIndex: 0);
    private void ConfigurePlayerProfileEnvironment()
    {
        if (profileEnvironmentConfigured) return;
        profileEnvironmentConfigured = true;
        string bundle = Environment.GetEnvironmentVariable("XSHARP_PLAYER");
        if (!string.IsNullOrWhiteSpace(bundle)) PlayerProfile = XSharp.Engine.Players.PlayerProfile.FromName(bundle);
        string buster = Environment.GetEnvironmentVariable("XSHARP_BUSTER");
        if (!string.IsNullOrWhiteSpace(buster)) PlayerBuster = BusterProfile.FromName(buster);
        string audio = Environment.GetEnvironmentVariable("XSHARP_COMMON_AUDIO");
        if (!string.IsNullOrWhiteSpace(audio)) CommonAudio = CommonAudioProfile.FromName(audio);
        string physics = Environment.GetEnvironmentVariable("XSHARP_PHYSICS");
        if (!string.IsNullOrWhiteSpace(physics)) PlayerPhysics = PlayerPhysicsProfile.FromName(physics);
        if (Environment.GetEnvironmentVariable("XSHARP_PAUSE_MENU") == "1")
            PauseMenu = LoadPauseMenuAsset("Profiles/Custom/pause-menu.json");
        else if (Environment.GetEnvironmentVariable("XSHARP_PAUSE_MENU") is { Length: > 0 } menu)
            PauseMenu = PauseMenuProfile.FromName(menu);
    }

    /// <summary>Applies the bundle before loading a level. The host may subsequently override
    /// physics, buster, common audio or pause menu independently during the same configuration phase.</summary>
    public PlayerProfile PlayerProfile
    {
        get => playerProfile;
        set => ApplyPlayerProfile(value, applyPauseMenu: true);
    }
    private void ApplyPlayerProfile(PlayerProfile value, bool applyPauseMenu)
    {
        ArgumentNullException.ThrowIfNull(value); value.Validate();
        if (LevelAssetsPrecached && !loadingLevel && assetPrecacheScopes == 0)
            throw new InvalidOperationException("Select the player profile before loading the level.");
        PlayerBuster = value.Buster;
        CommonAudio = value.Audio;
        if (value.Physics != null) PlayerPhysics = value.Physics;
        // Native menu state restores separately, including a menu from another family.
        // Older saves did not encode this default and must retain the host's presentation.
        if (applyPauseMenu) PauseMenu = value.PauseMenu;
        if (applyPauseMenu) PlayerArmor = value.Armor;
        playerProfile = value;
    }
}
