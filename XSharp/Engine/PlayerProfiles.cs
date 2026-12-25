using System;
using XSharp.Engine.Content;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private bool profileEnvironmentConfigured;
    private PlayerProfile playerProfile = XSharp.Engine.Players.PlayerProfile.Custom;

    internal bool TryPlayPlayerJumpSound(bool wallJump)
    {
        if (PlayerProfile.SourceGame is not { } game)
            return false;
        // X1 state06/10 queue06; state14 queues08 for dash. X2/X3 use08 for jump.
        byte command = game == OriginalGame.X1 ? (byte) 0x06 : (byte) 0x08;
        return PlayNativeSound(game, command, wallJump ? "Player wall jump" : "Player ground jump", "Player", channelIndex: 0);
    }
    // Directly constructed engines historically expose these three components
    // before launch. Invalid names are reported once by the ordered launch pass.
    private static T InitialProfile<T>(string name, Func<string, T> parse) where T : class
    {
        string value = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrWhiteSpace(value)) return null;
        try { return parse(value); }
        catch (ArgumentException) { return null; }
    }

    private void ConfigurePlayerProfileEnvironment()
    {
        if (profileEnvironmentConfigured)
            return;
        // Read these before host configuration without constructing the console.
        // Hosts can still choose their own defaults for sv_cheats and the demo.
        foreach (var variable in CreateProfileVariables(launch: true))
        {
            string name = variable.EnvironmentVariable;
            string value = Environment.GetEnvironmentVariable(name);
            if (value == null)
            {
                name = variable.FallbackEnvironmentVariable;
                value = Environment.GetEnvironmentVariable(name);
            }
            if (string.IsNullOrWhiteSpace(value)) continue;
            try { variable.Setter(value); }
            catch (ArgumentException error)
            {
                // Queue the diagnostic until the host has set its console defaults.
                LogWarning($"{name}: {error.Message}");
            }
        }
        profileEnvironmentConfigured = true;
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
        ArgumentNullException.ThrowIfNull(value);
        value.Validate();
        if (LevelAssetsPrecached && !loadingLevel && assetPrecacheScopes == 0)
            throw new InvalidOperationException("Select the player profile before loading the level.");
        PlayerBuster = value.Buster;
        CommonAudio = value.Audio;
        if (value.Physics != null)
            PlayerPhysics = value.Physics;
        // Native menu state restores separately, including a menu from another family.
        // Older saves did not encode this default and must retain the host's presentation.
        if (applyPauseMenu)
            PauseMenu = value.PauseMenu;
        // The equipment itself lives in the saved session. Restore the rules
        // of its player bundle, preserving an independent host armor policy.
        if (applyPauseMenu || PlayerArmor == playerProfile.Armor)
            PlayerArmor = value.Armor;
        playerProfile = value;
    }
}
