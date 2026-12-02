using System.Text;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using Keys = XSharp.Engine.Keys;

internal static class PararoidR5Smoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, string? capturePath)
    {
        // Zero is a fixed point of the verified X2 generator: exercise forced-shot
        // choice 0 rather than accepting whichever action the startup happens to select.
        engine.RNG.UpdateSeed(0);
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.StopMoving();
        engine.Camera.LeftTop = (3920, 1536);
        engine.Player.NoClip = true;
        engine.Player.SetStandState(Direction.LEFT);
        engine.Player.Origin = (4048, 1696);
        input(Keys.NONE);
        for (int i = 0; i < 12; i++)
            BaseEngine.RunSingleFrame();
        var body = engine.Entities.OfType<PararoidR5>().First(actor => actor.Alive && actor.Attached);
        foreach (var other in engine.Entities.OfType<PararoidR5>().Where(actor => actor != body && actor.Alive).ToArray())
            other.Kill();
        body.KillOnOffscreen = false;
        Require(!engine.Player.InputLocked, "R-5 acquired the global player input lock.");
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, true))
            engine.Serialize(writer);
        var expected = Observe();
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require(Observe().SequenceEqual(expected), "R-5 capture/input interference diverged after restoring state.");
        if (capturePath != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capturePath)!);
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capturePath, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        Console.WriteLine("Pararoid R-5 imported art, capture without input lock, physical-input escape and 180-frame replay passed.");
        return 0;
        string[] Observe()
        {
            var frames = new List<string>();
            bool escaped = false, forcedShot = false, lemon = false;
            for (int i = 0; i < 180; i++)
            {
                // Allow the native attachment preparation to finish before mashing
                // escape; otherwise X can detach before the first forced action.
                input(i >= 80 && i % 2 == 0 ? Keys.JUMP : Keys.NONE);
                BaseEngine.RunSingleFrame();
                var actor = engine.Entities.OfType<PararoidR5>().First(candidate => candidate.Alive);
                Require(!engine.Player.InputLocked, "Capture locked the player's input.");
                escaped |= !actor.Attached;
                forcedShot |= engine.Player.PressedShot && !engine.Player.PressingShot;
                lemon |= engine.Entities.OfType<BusterLemon>().Any(shot => shot.Alive);
                frames.Add($"{actor.Origin}:{actor.Velocity}:{actor.Attached}:{actor.CurrentAnimation.CurrentFrame}:{engine.Player.Origin}:{engine.Player.Keys}:{engine.Player.PressedJump}:{engine.Player.PressedShot}");
            }
            Require(escaped, "Repeated physical action presses did not release the player.");
            Require(forcedShot && lemon, $"The forced fresh shot press did not fire a real buster projectile without a held shot button (press={forcedShot}, projectile={lemon}).");
            return frames.ToArray();
        }
    }
    private static void Require(bool value, string message)
    {
        if (!value)
            throw new InvalidOperationException(message);
    }
}
