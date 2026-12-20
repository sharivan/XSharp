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
            Require(playerProfile.Name == "x3" && buster.SourceGame == OriginalGame.X3 &&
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
        Console.WriteLine(JsonSerializer.Serialize(new { sandboxProfileSwitch = true, route = "X3 -> X1 -> X3",
            playerPhysicsBusterAudioArmorMenuPreserved = true, equipmentAndZSaberPreserved = true,
            dashPreserved = true, muted = true, noRom = engine.ROMPath == null }));
        return 0;
    }
}
