using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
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
        var console = engine.Console;
        string[] neonOptions = ["sv_x2_neon_jump", "sv_x3_neon_jump_horizontal", "sv_x3_neon_jump_up",
            "sv_x3_saber_neon_horizontal", "sv_x3_saber_neon_up"];
        // Opposite directions for the arm and saber make a swapped gate observable.
        const string initialNeon = "01001", changedNeon = "01101";
        void CheckNeon(string stage, string expected = initialNeon)
        {
            string actual = string.Concat(neonOptions.Select(name => console.Variables[name].String));
            Require(actual == expected, $"Neon Jump {stage}: expected {expected}, observed {actual}.");
        }
        void SetNeon(string values)
        {
            for (int i = 0; i < neonOptions.Length; i++)
                console.Enqueue($"{neonOptions[i]} {values[i]}");
            console.Flush();
            CheckNeon("after console changes", values);
        }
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
        SetNeon(initialNeon);
        string before = Observe();
        engine.PlayerGodMode = true;
        foreach (string path in new[] { nextLevel, original })
        {
            // Same engine entry point used by SandboxLevelSelector.LoadLevel.
            engine.LoadLevelPackage(path);
            for (int i = 0; i < 8; i++)
                if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel audio) audio.Muted = true;
            for (int tick = 0; tick < 420; tick++) BaseEngine.RunSingleFrame();
            CheckNeon($"after loading {path}");
            Require(before == Observe(), "Changing maps replaced profiles, equipment, inventory or Z-Saber.");
            Require(engine.PlayerProfile == playerProfile && engine.PlayerPhysics == physics && engine.PlayerBuster == buster &&
                engine.CommonAudio == audioProfile && engine.PlayerArmor == armorProfile && engine.PauseMenu == menu,
                "Changing maps replaced an independently selected profile.");
            Require(engine.Player.Physics == engine.PlayerPhysics, "Respawn used another physics profile.");
        }
        // The selector requires an idle demo. Record and replay on the same map and physics profile.
        string movie = Path.Combine(Path.GetTempPath(), $"xsharp-neon-{Guid.NewGuid():N}.bk2");
        try
        {
            const string change = "sv_x3_neon_jump_up 1";
            engine.Demo.StartRecording(movie);
            BaseEngine.RunSingleFrame();
            CheckNeon("at recording tick 0");
            console.Enqueue(change);
            BaseEngine.RunSingleFrame();
            CheckNeon("at recording tick 1", changedNeon);
            var recorded = engine.Demo.StopRecording();
            Require(recorded.FrameCount == 2 && recorded.ConsoleCommands.Contains(new DemoConsoleCommand(1, change)),
                "The Neon Jump change was missing from the second demo input.");

            SetNeon("10110"); // Invert all five values before loading the original snapshot.
            engine.Demo.StartPlayback(movie);
            CheckNeon("at playback start");
            BaseEngine.RunSingleFrame();
            CheckNeon("at playback tick 0");
            Require(engine.Demo.Position == 1, "Playback did not consume the first input.");
            BaseEngine.RunSingleFrame();
            CheckNeon("at playback tick 1", changedNeon);
            Require(engine.Demo.Mode == DemoMode.Completed, "Playback did not stop at the second input.");
        }
        finally
        {
            if (engine.Demo.Mode is DemoMode.Playback or DemoMode.Completed) engine.Demo.StopPlayback();
            File.Delete(movie);
        }
        SetNeon(initialNeon);
        void WaitForPlayer()
        {
            // Player.Physics is captured in OnSpawn, after the stage introduction.
            for (int tick = 0; tick < 600 && !engine.Player.Alive; tick++) BaseEngine.RunSingleFrame();
            Require(engine.Player.Alive, "Timed out waiting for the new player.");
            BaseEngine.RunSingleFrame();
            Require(engine.Player.Physics == engine.PlayerPhysics, "Spawn did not capture the requested physics.");
            CheckNeon($"after switching to {engine.PlayerProfile.Name}");
        }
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
            restoredCustomBundle = true, neonMapAndProfileSwitch = true, neonDemoReplay = true,
            playerPhysicsBusterAudioArmorMenuPreserved = true, equipmentAndZSaberPreserved = true,
            dashPreserved = true, explicitMixedOverride = true, pendingSave = true, restoredStrictArmor = true, restart = true, muted = true, noRom = engine.ROMPath == null }));
        return 0;
    }
}
