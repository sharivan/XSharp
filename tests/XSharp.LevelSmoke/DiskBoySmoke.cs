using System.Reflection;
using System.Text;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;

internal static class DiskBoySmoke
{
    internal static int Run(BaseEngine engine, string? capture)
    {
        Require(engine.PlayerBuster.SourceGame == XSharp.Engine.Content.OriginalGame.X2, "Select the X2 buster profile for the source-damage smoke.");
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.StopMoving();
        // Cross the 704 column containing the (720,896) marker. A jump
        // directly to 560 can skip its admission after the initial scan.
        engine.Camera.LeftTop = (447, 760);
        engine.Player.NoClip = true;
        engine.Player.MakeInvincible();
        engine.Player.Origin = (550, 911);
        for (int i = 0; i < 3; i++) BaseEngine.RunSingleFrame();
        engine.Camera.LeftTop = (448, 760);
        BaseEngine.RunSingleFrame();
        engine.Camera.LeftTop = (560, 760);
        for (int i = 0; i < 20; i++)
            BaseEngine.RunSingleFrame();
        DiskBoy08 Body() => engine.Entities.OfType<DiskBoy08>().Single(a => a.Alive && !a.MarkedToRemove);
        var body = Body();
        body.KillOnOffscreen = false;
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = body.BigHealthDropOdd = body.BigAmmoDropOdd = body.LifeUpDropOdd = 0;
        body.NothingDropOdd = 100;
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        int cached = Cached();
        WaitForShield();
        engine.Player.Origin = (660, body.PixelOrigin.Y + 16);
        engine.Player.Direction = Direction.RIGHT;
        engine.Player.ShootLemon();
        for (int i = 0; i < 20; i++)
            BaseEngine.RunSingleFrame();
        Require(sounds.Any(r => r.Command == 0x2A), "Normal fire did not reflect from the separate shield.");
        Require(body.Health == 16, "The reflected shot passed through the shield into the body.");
        engine.Player.Origin = (550, 911);
        WaitForShield();
        engine.Player.Origin = (660, body.PixelOrigin.Y + 16);
        engine.Player.Direction = Direction.RIGHT;
        engine.Player.ShootSemiCharged();
        for (int i = 0; i < 40 && body.OriginalState.ShieldCondition != 0; i++)
            BaseEngine.RunSingleFrame();
        Require(body.Alive && body.OriginalState.ShieldCondition == 0, "The source-indexed charged shot did not break the shield.");
        Require(sounds.Count(r => r.Command == 0x3E) == 1, "The shield break cue was absent or duplicated.");
        Capture();
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(writer);
        var expected = Observe();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require(expected.SequenceEqual(Observe()), "Linked shield recovery, disk, RNG or sound state changed after restore.");
        body = Body();
        Require(body.OriginalState.ShieldCondition == 1, "The shield did not finish reattaching.");
        engine.Player.Origin = (660, 911);
        bool diskSeen = false, landing = false;
        for (int i = 0; i < 600 && (!diskSeen || !landing); i++)
        {
            BaseEngine.RunSingleFrame();
            diskSeen |= Disks().Any(d => d.CurrentAnimation.CurrentFrame is 22 or 23);
            landing |= sounds.Any(r => r.Command == 9 && r.Source == typeof(DiskBoy08).FullName);
        }
        Require(diskSeen && landing, "The native body did not throw its own disc and complete a vertical hop.");
        int explosions = sounds.Count(r => r.Command == 0x23 && r.Source == typeof(X2EnemyExplosion).FullName);
        body.Break();
        BaseEngine.RunSingleFrame();
        var parts = engine.Entities.OfType<Sprite>().Where(e => e.Alive && e.GetType().Name == "DiskBoyFragment").ToArray();
        Require(parts.Length == 9 && parts.All(p => p.SpriteSheetName == DiskBoy08.Data.Key), "Death fragments used incorrect art or count.");
        Require(sounds.Count(r => r.Command == 0x23 && r.Source == typeof(X2EnemyExplosion).FullName) == explosions + 1, "Body death duplicated the native explosion.");
        Require(!engine.Entities.Any(e => e.Alive && !e.MarkedToRemove && e.GetType().Name == "DiskBoyShield"), "Body death left an orphaned shield.");
        for (int i = 0; i < 120; i++)
            BaseEngine.RunSingleFrame();
        Require(Disks().Length == 0, "A disc outlived its native lifetime.");
        Require(Cached() == cached, "Gameplay loaded an asset outside precache.");
        Console.WriteLine("Disk Boy source damage/reflection, linked shield break/return, own disc art, vertical hops, death fragments, cached cues, cleanup and 180-frame RNG/state replay passed.");
        return 0;

        void WaitForShield()
        {
            for (int i = 0; i < 150; i++)
            {
                if (Body().OriginalState is { State: 2, Step: 2, Timer: > 30, ShieldCondition: 1, ShieldVisible: true })
                    return;
                BaseEngine.RunSingleFrame();
            }
            throw new InvalidOperationException("Disk Boy did not expose its held shield while waiting.");
        }
        Sprite[] Disks() => engine.Entities.OfType<Sprite>().Where(e => e.Alive && !e.MarkedToRemove && e.GetType().Name == "DiskBoyProjectile").ToArray();
        int Cached() => ((System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        string[] Observe()
        {
            var frames = new List<string>();
            for (int i = 0; i < 180; i++)
            {
                int start = sounds.Count;
                BaseEngine.RunSingleFrame();
                var current = Body();
                foreach (var shield in engine.Entities.OfType<Sprite>().Where(e => e.Alive && !e.MarkedToRemove && e.GetType().Name == "DiskBoyShield"))
                    Require(shield.CurrentAnimation.CurrentFrame is >= 16 and <= 21 &&
                        shield.CurrentAnimation.CurrentFrameBoundingBox.Width <= 32 && shield.CurrentAnimation.CurrentFrameBoundingBox.Height <= 32,
                        "The separate shield selected a body pose instead of its own art.");
                frames.Add($"{current.Origin}:{current.Velocity}:{current.OriginalState}:{engine.RNG.Value}:" +
                    string.Join(';', engine.Entities.OfType<Sprite>().Where(e => e.Alive && !e.MarkedToRemove && e.GetType().Name is "DiskBoyShield" or "DiskBoyProjectile")
                        .Select(e => $"{e.GetType().Name}:{e.Origin}:{e.Velocity}:{e.CurrentAnimation.CurrentFrame}")) + ":" +
                    string.Join(',', sounds.Skip(start).Select(s => $"{s.Source}/{s.Command}")));
            }
            return frames.ToArray();
        }
        void Capture()
        {
            if (capture == null)
                return;
            Directory.CreateDirectory(Path.GetDirectoryName(capture)!);
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
    }
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
