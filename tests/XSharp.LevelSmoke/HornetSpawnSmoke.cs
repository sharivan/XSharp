using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;

internal static class HornetSpawnSmoke
{
    internal static int RunRoof(BaseEngine engine)
    {
        for (int i = 0; i < 300; i++)
            BaseEngine.RunSingleFrame();
        var player = engine.Player;
        if (engine.CurrentGame != OriginalGame.X3 || player.Physics is not MegaManX3PhysicsProfile)
            throw new InvalidOperationException("Use Blast Hornet and the X3 physics profile.");

        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;
        engine.Camera.SetOrigin((3410, 1224), false);
        player.GodMode = true;
        // X3 $04:C17B probes the center first, even when stationary. $04:C627/C63F
        // use (local X + 1) >> 1. Include the 02/01 seam and the flat deck.
        foreach (var (x, foot) in new[] { (3340, 1217), (3338, 1218), (3343, 1215), (3344, 1215),
            (3350, 1212), (3372, 1201), (3398, 1188), (3420, 1183) })
        {
            player.NoClip = true;
            player.Origin = (x, 1140);
            BaseEngine.RunSingleFrame();
            player.NoClip = false;
            for (int i = 0; i < 40; i++)
                BaseEngine.RunSingleFrame();
            var resting = player.Origin;
            for (int i = 0; i < 10; i++)
            {
                BaseEngine.RunSingleFrame();
                if (!player.Standing || !player.Landed || player.Velocity != XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR ||
                    player.Origin != resting || player.Origin.X != x || player.CollisionBox.Bottom.Floor() != foot)
                    throw new InvalidOperationException($"Expected stationary support at {x}/{foot}, got {player.Origin}, bottom {player.CollisionBox.Bottom}, {player.State}, velocity {player.Velocity}.");
            }
        }
        Console.WriteLine("Hornet roof passed eight stationary landing probes.");
        return 0;
    }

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
