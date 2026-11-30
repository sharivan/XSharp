using System.Text;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;

internal static class GarakutaRobotSmoke
{
    internal static int Run(BaseEngine engine, string? capturePath)
    {
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.StopMoving();
        engine.Camera.LeftTop = (3744, 1536);
        engine.Player.NoClip = true;
        engine.Player.Origin = (3976, 1600);
        for (int i = 0; i < 16; i++)
            BaseEngine.RunSingleFrame();
        var body = engine.Entities.OfType<GarakutaRobot>().First(actor => actor.Alive);
        foreach (var other in engine.Entities.OfType<GarakutaRobot>().Where(a => a != body && a.Alive).ToArray())
            other.Kill();
        body.KillOnOffscreen = false;
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = body.BigHealthDropOdd = body.BigAmmoDropOdd = body.LifeUpDropOdd = 0;
        body.NothingDropOdd = 100;
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += r => { if (r.Source == typeof(GarakutaRobot).FullName || r.Source == typeof(X2EnemyExplosion).FullName) sounds.Add(r); };
        int cached = CachedSounds();
        engine.Player.ShootLemon();
        BaseEngine.RunSingleFrame();
        var shot = engine.Entities.OfType<BusterLemon>().Last(s => s.Alive);
        shot.Hurt(body, 1);
        shot.Kill();
        Require(body.Health == 5 && sounds.Count(r => r.Command == 0x20) == 1, "A nonlethal hit did not use X2's shared damage cue.");
        // Use the real public damage path after the shared hit invulnerability expires.
        for (int i = 0; i < 40; i++)
            BaseEngine.RunSingleFrame();
        engine.Player.Hurt(body, 100);
        Require(body.Alive && body.Health == 6 && body.OriginalState.Layer == 1, "First lethal hit killed the actor instead of exposing its second layer.");
        BaseEngine.RunSingleFrame();
        var fragments = engine.Entities.OfType<X2EnemyDebris>().Where(p => p.Alive && p.FragmentSubtype is 39 or 40).ToArray();
        Require(fragments.Length == 2 && fragments.All(p => p.SpriteSheetName == GarakutaRobot.Data.Key) &&
            fragments.Select(p => p.CurrentAnimation.CurrentFrame).Order().SequenceEqual(new[] { 9, 10 }),
            "Layer fragments did not reuse the four original Garakuta part frames.");
        for (int i = 0; i < 40; i++)
            BaseEngine.RunSingleFrame();
        engine.Player.Hurt(body, 100);
        Require(body.Alive && body.Health == 10 && body.OriginalState.Layer == 2, "Second lethal hit did not expose the ten-HP layer.");
        for (int i = 0; i < 100 && !body.OriginalState.Hidden; i++)
            BaseEngine.RunSingleFrame();
        Require(body.OriginalState.Hidden && body.Health == 127 && body.Invincible, "The split body did not enter its protected reconstruction state.");
        // The second projectile is allocated by the body after the projectile
        // dispatch pass and initializes at the start of the following update.
        BaseEngine.RunSingleFrame();
        var parts = Pieces();
        Require(parts.Length == 2 && parts.Select(p => p.CurrentAnimation.CurrentFrame).Order().SequenceEqual(new[] { 11, 12 }),
            $"The linked pieces did not use their own original sprite poses: {string.Join(',', parts.Select(p => p.CurrentAnimation.CurrentFrame))}.");
        Require(!engine.Entities.Any(e => e.Alive && e.GetType().Name == "EnemyShot"), "Garakuta fired generic enemy-shaped shots.");
        Capture();
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, true))
            engine.Serialize(writer);
        var expected = Observe();
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require(expected.SequenceEqual(Observe()), "Split/rebuild state or RNG diverged after restoring the state.");
        body = engine.Entities.OfType<GarakutaRobot>().Single(a => a.Alive);
        // Another repair may already have started during the 180-update replay.
        for (int i = 0; i < 180 && body.OriginalState.Hidden; i++)
            BaseEngine.RunSingleFrame();
        Require(!body.OriginalState.Hidden && body.OriginalState.Layer < 2 && body.Health == 6,
            $"Both returning pieces did not rebuild a previous body layer: {body.OriginalState}, HP={body.Health}.");
        Require(Pieces().Length == 0, "Rebuilt body left orphaned returning pieces.");
        int expectedExplosions = 2;
        while (body.OriginalState.Layer < 2)
        {
            engine.Player.Hurt(body, 100);
            expectedExplosions++;
            Require(body.Alive && body.Health == (body.OriginalState.Layer == 2 ? 10 : 6), "Rebuilt actor could not take damage again.");
            for (int i = 0; i < 40; i++)
                BaseEngine.RunSingleFrame();
        }
        engine.Player.Hurt(body, 100);
        Require(body.MarkedToRemove, "The third body layer did not reach final death.");
        expectedExplosions++;
        Require(sounds.Count(r => r.Command == 0x23) == expectedExplosions && sounds.All(r => r.Command is 0x20 or 0x23), "Shared layer damage/explosion cue count changed.");
        Require(CachedSounds() == cached, "Gameplay loaded audio outside level precache.");
        Console.WriteLine("Garakuta native art, damage cues, layered HP, returning pieces, reconstruction, terminal death, precache and 180-frame state replay passed.");
        return 0;

        Sprite[] Pieces() => engine.Entities.OfType<Sprite>().Where(e => e.Alive && !e.MarkedToRemove && e.GetType().Name == "GarakutaPiece").ToArray();
        int CachedSounds() => ((System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        string[] Observe()
        {
            var rows = new List<string>();
            bool rebuilt = false;
            for (int i = 0; i < 180; i++)
            {
                BaseEngine.RunSingleFrame();
                var actor = engine.Entities.OfType<GarakutaRobot>().Single(a => a.Alive);
                rebuilt |= !actor.OriginalState.Hidden && actor.OriginalState.Layer < 2;
                rows.Add($"{actor.Origin}:{actor.Velocity}:{actor.OriginalState}:{actor.CurrentAnimation.CurrentFrame}:{engine.RNG.Value}:" +
                    string.Join(';', Pieces().Select(p => $"{p.Origin}:{p.Velocity}:{p.CurrentAnimation.CurrentFrame}")));
            }
            Require(rebuilt, "The captured return cycle never reconstructed a body layer.");
            return rows.ToArray();
        }
        void Capture()
        {
            if (capturePath == null)
                return;
            Directory.CreateDirectory(Path.GetDirectoryName(capturePath)!);
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capturePath, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
    }
    private static void Require(bool value, string message)
    {
        if (!value)
            throw new InvalidOperationException(message);
    }
}
