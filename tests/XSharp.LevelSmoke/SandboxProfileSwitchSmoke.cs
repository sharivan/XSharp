using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;

internal static class SandboxProfileSwitchSmoke
{
    internal static int Run(BaseEngine engine, string original, string nextLevel, bool environment)
    {
        void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        var playerProfile = engine.PlayerProfile;
        var physics = engine.PlayerPhysics;
        var buster = engine.PlayerBuster;
        var audioProfile = engine.CommonAudio;
        var armorProfile = engine.PlayerArmor;
        var menu = engine.PauseMenu;
        string Observe() => JsonSerializer.Serialize(new { Equipment = engine.PlayerArmorEquipment, engine.PlayerHasZSaber,
            Dash = engine.CanPlayerDash, Inventory = engine.GameManager.CaptureState() });
        Require(engine.CurrentGame == OriginalGame.X3 && engine.PlayerHasZSaber && engine.CanPlayerDash,
            "Expected an X3 startup with Z-Saber and boots.");
        if (environment)
            Require(playerProfile.Name == "x3" && physics.Name == "x3" && buster.SourceGame == OriginalGame.X3 &&
                engine.PlayerArmorEquipment.Arms?.Game == OriginalGame.X3 &&
                engine.PlayerArmorEquipment.Legs is { Game: OriginalGame.X3, Enhanced: true } &&
                engine.Console.Variables["player_armor_legs"].String == "x3:enhanced" &&
                engine.Console.Variables["player_z_saber"].Bool,
                "The sandbox did not apply the explicit X3 launch settings.");
        string before = Observe();
        engine.PlayerGodMode = true;
        foreach (string path in new[] { nextLevel, original })
        {
            // Same engine entry point used by SandboxLevelSelector.LoadLevel.
            engine.LoadLevelPackage(path);
            for (int i = 0; i < 8; i++)
                if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel audio) audio.Muted = true;
            for (int tick = 0; tick < 420; tick++) BaseEngine.RunSingleFrame();
            Require(before == Observe(), "Changing maps replaced profiles, equipment, inventory or Z-Saber.");
            Require(engine.PlayerProfile == playerProfile && engine.PlayerPhysics == physics && engine.PlayerBuster == buster &&
                engine.CommonAudio == audioProfile && engine.PlayerArmor == armorProfile && engine.PauseMenu == menu,
                "Changing maps replaced an independently selected profile.");
            Require(engine.Player.Physics == engine.PlayerPhysics, "Respawn used another physics profile.");
        }
        void WaitForPlayer()
        {
            // Player.Physics is captured in OnSpawn, after the stage introduction.
            for (int tick = 0; tick < 600 && !engine.Player.Alive; tick++) BaseEngine.RunSingleFrame();
            Require(engine.Player.Alive, "Timed out waiting for the new player.");
            BaseEngine.RunSingleFrame();
            Require(engine.Player.Physics == engine.PlayerPhysics, "Spawn did not capture the requested physics.");
        }
        var console = engine.Console;
        Require(console.Variables["player_profile"].String == playerProfile.Name &&
            console.Variables["player_physics"].String == physics.Name &&
            console.Variables["player_buster"].String == buster.Name &&
            console.Variables["pause_menu"].String == menu.Name &&
            console.Variables["common_audio"].String == audioProfile.Name,
            "Profile convars do not describe the active host profiles.");
        console.Enqueue("sv_cheats 1; player_profile x1-strict; player_buster x2; common_audio x3; pause_menu x2");
        console.Flush();
        Require(engine.PlayerProfile == playerProfile && engine.Player.Physics == physics && engine.PlayerBuster == buster &&
            console.Variables["player_profile"].String == "x1-strict" && console.Variables["player_buster"].String == "x2",
            "The change was lost or affected an already spawned player.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        console.Enqueue("player_profile x2");
        console.Flush();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        Require(engine.PlayerProfile == playerProfile && engine.Player.Physics == physics && engine.PlayerBuster == buster &&
            console.Variables["player_profile"].String == "x1-strict" && console.Variables["player_buster"].String == "x2",
            "Restoring a save confused pending and active player settings.");
        engine.LoadLevelPackage(nextLevel);
        WaitForPlayer();
        Require(engine.PlayerProfile.Name == "x1-strict" && engine.Player.Physics.Name == "x1-strict" &&
            engine.PlayerBuster.Name == "x2" && engine.CommonAudio.Name == "x3" && engine.PauseMenu.Name == "x2" &&
            !engine.CanPlayerDash && engine.PlayerHasZSaber && engine.PlayerArmorEquipment.Legs?.Game == OriginalGame.X3,
            $"Mixed profile mismatch: {engine.PlayerProfile.Name}, {engine.Player.Physics.Name}, {engine.PlayerBuster.Name}, " +
            $"{engine.CommonAudio.Name}, {engine.PauseMenu.Name}, dash={engine.CanPlayerDash}, saber={engine.PlayerHasZSaber}, legs={engine.PlayerArmorEquipment.Legs}.");
        var strictArmor = engine.PlayerArmor;
        var strictEquipment = engine.PlayerArmorEquipment;
        using var strictSave = new MemoryStream();
        using (var writer = new BinaryWriter(strictSave, System.Text.Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        console.Enqueue("player_profile x3; restart");
        console.Flush();
        WaitForPlayer();
        Require(engine.PlayerProfile.Name == "x3" && engine.Player.Physics.Name == "x3" && engine.PlayerBuster.Name == "x3" &&
            engine.CommonAudio.Name == "x3" && engine.PauseMenu.Name == "x3" && engine.CanPlayerDash && engine.PlayerHasZSaber,
            "A console restart failed to apply the requested X3 bundle in X1.");
        strictSave.Position = 0;
        using (var reader = new BinaryReader(strictSave, System.Text.Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        Require(engine.PlayerProfile.Name == "x1-strict" && engine.PlayerArmor == strictArmor &&
            engine.PlayerArmorEquipment == strictEquipment && !engine.CanPlayerDash &&
            engine.PlayerBuster.Name == "x2" && engine.PauseMenu.Name == "x2",
            $"Restored {engine.PlayerProfile.Name} with armor {engine.PlayerArmor}, legs={engine.PlayerArmorEquipment.Legs}, dash={engine.CanPlayerDash}.");
        // A default Custom bundle has no component envelope. The player
        // envelope must still survive a different profile at restore time.
        console.Enqueue("player_profile custom; player_physics x2; restart");
        console.Flush();
        WaitForPlayer();
        Require(engine.PlayerProfile.Name == "custom" && engine.Player.Physics.Name == "x2" &&
            engine.PlayerBuster.Name == "custom" && engine.CommonAudio.Name == "custom",
            "Custom profile setup failed.");
        var customArmor = engine.PlayerArmor;
        var customEquipment = engine.PlayerArmorEquipment;
        using var customSave = new MemoryStream();
        using (var writer = new BinaryWriter(customSave, System.Text.Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        console.Enqueue("player_profile x3; restart");
        console.Flush();
        WaitForPlayer();
        Require(engine.PlayerProfile.Name == "x3" && engine.Player.Physics.Name == "x3", "X3 switch failed.");
        customSave.Position = 0;
        using (var reader = new BinaryReader(customSave, System.Text.Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        Require(engine.PlayerProfile.Name == "custom" && engine.Player.Physics.Name == "x2" &&
            engine.PlayerPhysics.Name == "x2" && engine.PlayerArmor == customArmor &&
            engine.PlayerArmorEquipment == customEquipment && engine.PlayerBuster.Name == "custom" &&
            engine.CommonAudio.Name == "custom" && engine.Console.Variables["player_profile"].String == "custom",
            "Loading a Custom save inherited a later profile.");
        Console.WriteLine(JsonSerializer.Serialize(new { sandboxProfileSwitch = true, route = "X3 -> X1 -> X3",
            restoredCustomBundle = true,
            playerPhysicsBusterAudioArmorMenuPreserved = true, equipmentAndZSaberPreserved = true,
            dashPreserved = true, explicitMixedOverride = true, pendingSave = true, restoredStrictArmor = true, restart = true, muted = true, noRom = engine.ROMPath == null }));
        return 0;
    }
}
