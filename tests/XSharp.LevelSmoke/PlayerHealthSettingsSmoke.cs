using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Sound;

internal static class PlayerHealthSettingsSmoke
{
    internal static int Run(BaseEngine engine)
    {
        void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        void Run(string command) { engine.Console.Enqueue(command); engine.Console.Flush(); }
        for (int i = 0; i < 8; i++)
            if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel channel) channel.Muted = true;
        Require(engine.PlayerMaxHealthOverride == 32 && engine.HealthCapacity == 32 && engine.Player.Health == 32,
            "Startup environment did not supply32 maximum/current HP before spawn.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
        Run("sv_cheats 1; player_max_health 64");
        Require(engine.Player.Health == 64 && engine.HealthCapacity == 64, "Full health did not follow increased capacity.");
        engine.Player.Health = 20; Run("player_max_health 80");
        Require(engine.Player.Health == 20, "Capacity override healed an injured player.");
        Run("player_max_health 10");
        Require(engine.Player.Health == 10, "Reduced capacity did not clamp current HP.");
        Run("player_max_health 0");
        Require(engine.HealthCapacity == 16 && engine.PlayerMaxHealthOverride == 0, "Zero did not restore normal heart progression.");
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
        Require(engine.PlayerMaxHealthOverride == 32 && engine.HealthCapacity == 32 && engine.Player.Health == 32,
            "Binary state lost the health override/current HP.");
        engine.ReloadLevel();
        for (int i = 0; i < 420; i++) BaseEngine.RunSingleFrame();
        Require(engine.PlayerMaxHealthOverride == 32 && engine.HealthCapacity == 32 && engine.Player.Health == 32,
            "Checkpoint reload lost configured maximum HP.");
        Console.WriteLine(JsonSerializer.Serialize(new { playerMaxHealth = true, environmentBeforeSpawn = true,
            fullHealthFollowsCapacity = true, injuredHealthPreserved = true, healthClamped = true,
            automaticHeartProgression = true, binaryRestoration = true, checkpointReload = true, muted = true }));
        return 0;
    }
}
