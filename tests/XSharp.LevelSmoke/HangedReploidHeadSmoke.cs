using System.Text;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class HangedReploidHeadSmoke
{
    internal static int Run(BaseEngine engine, string? capturePath)
    {
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.StopMoving();
        // Cross the 352 admission column for the hanging actor at X=373.
        engine.Camera.LeftTop = (95, 760);
        engine.Player.NoClip = true;
        engine.Player.Origin = (325, 879);
        for (int i = 0; i < 3; i++) BaseEngine.RunSingleFrame();
        engine.Camera.LeftTop = (96, 760);
        BaseEngine.RunSingleFrame();
        engine.Camera.LeftTop = (256, 760);
        for (int i = 0; i < 30; i++)
            BaseEngine.RunSingleFrame();
        HangedReploid Body() => engine.Entities.OfType<HangedReploid>().Single(a => a.Alive && !a.MarkedToRemove);
        var body = Body();
        body.KillOnOffscreen = false;
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = body.BigHealthDropOdd = body.BigAmmoDropOdd = body.LifeUpDropOdd = 0;
        body.NothingDropOdd = 100;
        int cached = CachedSounds();
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        Hit(body.Origin + (0, 4));
        for (int i = 0; i < 4; i++)
            BaseEngine.RunSingleFrame();
        Require(body.HeadOnly && !body.Released && body.Health == 1, "A torso hit did not leave a one-HP hanging head.");
        var debris = engine.Entities.OfType<X2EnemyDebris>().Where(d => d.Alive && d.FragmentSubtype is >= 0x94 and <= 0x98).ToArray();
        Require(debris.Length == 5 && debris.All(d => d.SpriteSheetName == HangedReploid.Data.Key), "Body fragments used the wrong owner art or count.");
        engine.Player.Origin = (body.PixelOrigin.X - 34, 879);
        bool shot = false, impact = false;
        for (int i = 0; i < 180; i++)
        {
            BaseEngine.RunSingleFrame();
            shot |= Shots().Any(p => p.CurrentAnimation.CurrentFrame == 9 && p.Velocity == new Vector(-1, 2));
            impact |= cues.Any(r => r.Source?.EndsWith("HangedReploidProjectile") == true && r.Command == 0x41);
        }
        Require(shot && impact, "The native head shot or cached terrain-impact cue was absent.");
        Require(!engine.Entities.Any(e => e.Alive && e.GetType().Name == "EnemyShot"), "A generic owner-shaped projectile was emitted.");
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, true))
            engine.Serialize(writer);
        var expected = Observe();
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require(expected.SequenceEqual(Observe()), "Head/projectile/RNG/audio replay diverged after state restoration.");
        body = Body();
        if (capturePath != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capturePath)!);
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capturePath, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        int before = cues.Count(r => r.Source == typeof(X2EnemyExplosion).FullName && r.Command == 0x23);
        Hit(body.Origin + (0, -13));
        for (int i = 0; i < 3; i++)
            BaseEngine.RunSingleFrame();
        Require(!body.Alive || body.MarkedToRemove, $"A head hit did not destroy the surviving head: alive={body.Alive}, head={body.HeadOnly}, body={body.BodyOnly}, released={body.Released}, HP={body.Health}, invincible={body.Invincible}, ignore={body.IgnoreShots}, reflect={body.ReflectShots}.");
        Require(cues.Count(r => r.Source == typeof(X2EnemyExplosion).FullName && r.Command == 0x23) == before + 1, "Final head damage duplicated its explosion cue.");
        Require(CachedSounds() == cached, "Gameplay loaded an asset outside level precache.");
        Console.WriteLine("Hanged Reploid torso/head receivers, five original fragments, diagonal projectile, cached impact/explosion audio and 180-frame state replay passed.");
        return 0;

        Sprite[] Shots() => engine.Entities.OfType<Sprite>().Where(p => p.Alive && !p.MarkedToRemove && p.GetType().Name == "HangedReploidProjectile").ToArray();
        void Hit(Vector origin)
        {
            // Initialize away from actor contact so this receiver check never
            // reuses a shot already consumed by the ordinary collision pass.
            Vector previousOrigin = engine.Player.Origin;
            engine.Player.Origin = (280, 780);
            engine.Player.ShootLemon();
            BaseEngine.RunSingleFrame();
            engine.Player.Origin = previousOrigin;
            var lemon = engine.Entities.OfType<BusterLemon>().Last(s => s.Alive && !s.MarkedToRemove && s.Damage > 0);
            lemon.Origin = origin;
            Require(lemon.Damage > 0, "The test weapon was consumed before the explicit receiver check.");
            lemon.Hit(Body());
            lemon.Kill();
        }
        int CachedSounds() => ((System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        string[] Observe()
        {
            var frames = new List<string>();
            for (int i = 0; i < 180; i++)
            {
                int start = cues.Count;
                BaseEngine.RunSingleFrame();
                var current = Body();
                frames.Add($"{current.Origin}:{current.Direction}:{current.CurrentAnimation.CurrentFrame}:{engine.RNG.Value}:" +
                    string.Join(';', Shots().Select(p => $"{p.Origin}:{p.Velocity}:{p.CurrentAnimation.CurrentFrame}")) + ":" +
                    string.Join(',', cues.Skip(start).Select(r => $"{r.Source}/{r.Command}")));
            }
            return frames.ToArray();
        }
    }
    private static void Require(bool value, string message)
    {
        if (!value)
            throw new InvalidOperationException(message);
    }
}
