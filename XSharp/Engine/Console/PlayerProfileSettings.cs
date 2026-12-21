using System;
using XSharp.CommandConsole;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>Enable only in hosts that mount all built-in player resources.</summary>
    public bool AllowPlayerProfileSwitching { get; set; }

    private ConVar[] profileVariables;
    private ProfileChange pendingProfiles;

    // Only record explicit changes. A component-only override must not rebuild
    // an authored bundle or replace a custom armor policy with its default.
    private sealed record ProfileChange(PlayerProfile Player = null, PlayerPhysicsProfile Physics = null,
        BusterProfile Buster = null, CommonAudioProfile Audio = null, PauseMenuProfile Menu = null, bool SetMenu = false);

    // Active objects travel in the engine save. Only the next load's explicit
    // selections need a separate, optional record in the console snapshot.
    private sealed record ProfileSelection(string Player, string Physics, string Buster, string Audio, string Menu)
    {
        public static ProfileSelection Capture(ProfileChange p) => p == null ? null : new(
            p.Player?.Name, p.Physics?.Name, p.Buster?.Name, p.Audio?.Name, p.SetMenu ? p.Menu?.Name ?? "none" : null);

        public ProfileChange Resolve() => new(
            Player == null ? null : PlayerProfile.FromName(Player),
            Physics == null ? null : PlayerPhysicsProfile.FromName(Physics),
            Buster == null ? null : BusterProfile.FromName(Buster),
            Audio == null ? null : CommonAudioProfile.FromName(Audio),
            Menu is null or "none" ? null : PauseMenuProfile.FromName(Menu), Menu != null);
    }

    private void ApplyPendingProfiles()
    {
        if (pendingProfiles is not { } change)
            return;
        pendingProfiles = null;
        if (change.Player != null) PlayerProfile = change.Player;
        if (change.Physics != null) PlayerPhysics = change.Physics;
        if (change.Buster != null) PlayerBuster = change.Buster;
        if (change.Audio != null) CommonAudio = change.Audio;
        if (change.SetMenu) PauseMenu = change.Menu;
    }

    private ConVar[] ProfileVariables => profileVariables ??= CreateProfileVariables(launch: false);

    private ConVar[] CreateProfileVariables(bool launch)
    {
        ConVar Setting(string name, string environment, string options, Func<string> read,
            Func<ProfileChange, string, ProfileChange> select) =>
            new(name, read(), options + " Changes in the Sandbox take effect on restart or the next map load.",
                flags: ConFlags.Cheat)
            {
                EnvironmentVariable = environment,
                FallbackEnvironmentVariable = "XSHARP_CVAR_" + name.ToUpperInvariant(),
                ResetOnCheatsDisabled = false,
                Getter = read,
                Setter = text =>
                {
                    // The save restores the actual profile objects, including custom
                    // profiles whose names are not built-in selection tokens.
                    if (restoringConsolePreferences || !launch && text == read())
                        return;
                    if (LevelAssetsPrecached && !AllowPlayerProfileSwitching)
                        throw new ConsoleCommandException("This host does not support changing profiles after level load.");
                    pendingProfiles = select(pendingProfiles ?? new(), text);
                    if (!LevelAssetsPrecached)
                        ApplyPendingProfiles();
                    else
                        Console.Print($"{name} = {read()} pending. Use restart or load another map to apply.");
                }
            };

        return
        [
            Setting("player_profile", "XSHARP_PLAYER", "Player bundle: custom, x1, x1-strict, x2 or x3.",
                () => (pendingProfiles?.Player ?? PlayerProfile).Name,
                (p, text) =>
                {
                    var bundle = PlayerProfile.FromName(text);
                    return new ProfileChange(bundle, bundle.Physics ?? p.Physics, bundle.Buster, bundle.Audio, bundle.PauseMenu, true);
                }),
            Setting("player_physics", "XSHARP_PHYSICS", "Physics: legacy, common, x1, x1-strict, x2 or x3.",
                () => (pendingProfiles?.Physics ?? PlayerPhysics).Name,
                (p, text) => p with { Physics = PlayerPhysicsProfile.FromName(text) }),
            Setting("player_buster", "XSHARP_BUSTER", "Buster: custom, x1, x1-strict, x2 or x3.",
                () => (pendingProfiles?.Buster ?? PlayerBuster).Name,
                (p, text) => p with { Buster = BusterProfile.FromName(text) }),
            Setting("common_audio", "XSHARP_COMMON_AUDIO", "Common sounds: custom, x1, x2 or x3.",
                () => (pendingProfiles?.Audio ?? CommonAudio).Name,
                (p, text) => p with { Audio = CommonAudioProfile.FromName(text) }),
            Setting("pause_menu", "XSHARP_PAUSE_MENU", "Pause menu: none, custom, x1, x2 or x3.",
                () => (pendingProfiles is { SetMenu: true } p ? p.Menu : PauseMenu)?.Name ?? "none",
                (p, text) => p with { SetMenu = true, Menu = text.Trim().ToLowerInvariant() switch
                {
                    "none" => null,
                    "1" when !LevelAssetsPrecached => LoadPauseMenuAsset("Profiles/Custom/pause-menu.json"),
                    _ => PauseMenuProfile.FromName(text)
                } })
        ];
    }
}
