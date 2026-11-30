using System.Reflection;
using System.Text;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Serialization;

internal static class CannonDriverFragmentSmoke
{
    internal static int Run(BaseEngine engine, string? capture)
    {
        var dispatcher = PrepareScene(engine);
        var spawn = typeof(X2ActorDispatcher).GetMethod("SpawnCannonDriverFragment", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int cached = Cached();
        for (byte subtype = 0x8B; subtype <= 0x92; subtype++)
            Require((bool) spawn.Invoke(dispatcher, new object[] { new XSharp.Math.Fixed.Geometry.Vector(4832, 1950), Direction.LEFT, subtype })!, "Piece allocation failed.");
        BaseEngine.RunSingleFrame();
        Require(Pieces().Length == 8, "The small-object phase did not initialize all eight pieces.");
        for (int i = 0; i < 6; i++)
            BaseEngine.RunSingleFrame();
        foreach (var piece in Pieces())
        {
            Require(piece.SpriteSheetName == CannonDriver.Data.Key && piece.CurrentAnimationName == "Original", "A piece used another actor's sprite sheet.");
            Require(piece.CurrentAnimation.CurrentFrame is >= 18 and <= 25, "A piece selected a body or projectile pose.");
        }
        Require(Pieces().Any(p => p.Visible), "No introductory piece became visible.");
        if (!engine.UseOriginalObjectSlots)
            Require(Pieces().All(p => p.Visible), "Unlimited content inherited native slot flicker.");
        if (capture != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capture)!);
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(writer);
        var expected = Observe();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require(expected.SequenceEqual(Observe()), "Piece motion, art, draw phase or RNG changed after restore.");
        Require(Pieces().Length == 0, "A piece survived beyond its native offscreen cleanup.");
        Require(Cached() == cached, "Piece gameplay loaded an asset outside precache.");
        Console.WriteLine($"Cannon Driver eight-piece art, small-object initialization, cleanup, unchanged cache and 120-update state/RNG replay passed (native slots: {engine.UseOriginalObjectSlots}).");
        return 0;

        Sprite[] Pieces() => engine.Entities.OfType<Sprite>().Where(e => e.Alive && !e.MarkedToRemove && e.GetType().Name == "CannonDriverFragment").OrderBy(e => e.Index).ToArray();
        int Cached() => ((System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        string[] Observe()
        {
            var rows = new List<string>();
            var retained = new Dictionary<ushort, (ushort X, ushort Y)>();
            for (int i = 0; i < 120; i++)
            {
                if (engine.UseOriginalObjectSlots)
                    foreach (var piece in Pieces())
                    {
                        var slot = (SnesObjectSlot) piece.GetType().GetField("slot", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(piece)!;
                        retained[slot.Address] = (unchecked((ushort) (piece.Velocity.X.RawValue >> 8)), unchecked((ushort) -(piece.Velocity.Y.RawValue >> 8)));
                    }
                BaseEngine.RunSingleFrame();
                rows.Add(engine.RNG.Value + ":" + string.Join(';', Pieces().Select(p => $"{p.Index}:{p.Origin}:{p.Velocity}:{p.CurrentAnimation.CurrentFrame}:{p.Visible}")));
            }
            if (engine.UseOriginalObjectSlots)
            {
                // Inspect an independent data-only pool copy, leaving live ownership untouched.
                using var bytes = new MemoryStream();
                using var serializer = new BinarySerializer(bytes);
                serializer.WriteObject(SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool);
                rows.Add(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes.ToArray())));
                bytes.Position = 0;
                var copy = (ContentObjectSlotPool) serializer.ReadObject();
                int checkedSlots = 0;
                for (int owner = 1_000_000; copy.TryAllocate(owner, out var slot); owner++)
                    if (retained.TryGetValue(slot.Address, out var velocity))
                    {
                        Require(copy.ReadRetainedWord(owner, 0x1A) == velocity.X && copy.ReadRetainedWord(owner, 0x1C) == velocity.Y,
                            "Piece cleanup lost its native retained velocity.");
                        checkedSlots++;
                    }
                Require(checkedSlots == 8, "A piece did not release its native slot.");
            }
            return rows.ToArray();
        }
    }
    internal static X2ActorDispatcher PrepareScene(BaseEngine engine)
    {
        engine.Player.NoClip = true;
        engine.Player.MakeInvincible();
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.StopMoving();
        engine.Camera.LeftTop = (4704, 1840);
        engine.Player.Origin = (4600, 1950);
        foreach (var enemy in engine.Entities.OfType<ContentEnemy>().Where(e => e.Alive).ToArray())
            enemy.Kill();
        BaseEngine.RunSingleFrame();
        var dispatcher = engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault(e => !e.MarkedToRemove) ?? engine.Entities.Create<X2ActorDispatcher>().Target;
        if (!dispatcher.Alive && !dispatcher.Spawning)
            dispatcher.Spawn();
        BaseEngine.RunSingleFrame();
        // Camera streaming can initialize the placed body after the first pass.
        // Keep this component capture free of an unrelated idle body behind the pieces.
        foreach (var enemy in engine.Entities.OfType<ContentEnemy>().Where(e => e.Alive).ToArray())
        {
            enemy.Respawnable = false;
            enemy.Kill();
        }
        BaseEngine.RunSingleFrame();
        return dispatcher;
    }
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
