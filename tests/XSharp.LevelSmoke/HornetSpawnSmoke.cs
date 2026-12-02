using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;

internal static class HornetSpawnSmoke
{
    internal static int Run(BaseEngine engine, string? capture)
    {
        if (engine.CurrentGame != OriginalGame.X3 || engine.CurrentCheckpoint?.TeleportCollisionDelay != 18)
            throw new InvalidOperationException("Select the imported X3 Hornet initial checkpoint with its original18-update teleport timer.");
        for (int channel = 0; channel < 8; channel++)
            if (engine.GetSoundChannelByIndex(channel) is NAudioSoundChannel audio)
                audio.Muted = true;
        int updates = 0;
        do
        {
            BaseEngine.RunSingleFrame();
            updates++;
        }
        while (!(engine.Player.Alive && !engine.Player.PlayerSpawning && engine.Player.Landed) && updates < 420);
        for (int i = 0; i < 24 && !engine.Player.Standing; i++)
            BaseEngine.RunSingleFrame();
        if (!engine.Player.Alive || engine.Player.PlayerSpawning || !engine.Player.Landed ||
            engine.Player.Origin.X != 384 || engine.Player.CollisionBox.Bottom != 1199)
            throw new InvalidOperationException($"Hornet spawn failed: origin={engine.Player.Origin}, foot={engine.Player.CollisionBox.Bottom}, spawning={engine.Player.PlayerSpawning}, landed={engine.Player.Landed}.");
        if (capture != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capture)!);
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            hornetSpawn = true,
            updates,
            delay = 18,
            x = (double) engine.Player.Origin.X,
            y = (double) engine.Player.Origin.Y,
            foot = (double) engine.Player.CollisionBox.Bottom,
            landed = engine.Player.Landed,
            noRom = engine.ROMPath == null
        }));
        return 0;
    }
}
