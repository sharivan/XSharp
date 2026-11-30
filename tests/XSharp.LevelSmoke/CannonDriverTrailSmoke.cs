using System.Reflection;
using System.Text;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class CannonDriverTrailSmoke
{
    internal static int Run(BaseEngine engine, string? capture)
    {
        var dispatcher = CannonDriverFragmentSmoke.PrepareScene(engine);
        var spawn = typeof(X2ActorDispatcher).GetMethod("SpawnCannonDriverTrail", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int cached = Cached();
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        // Emit during the actor phase, as the real projectile does; the later
        // small-object phase must initialize without advancing the new effect.
        EntityEvent? emit = null;
        emit = source =>
        {
            source.ThinkEvent -= emit;
            Require((bool) spawn.Invoke(dispatcher, new object[] { new Vector(4832, 1950), Direction.LEFT })!, "Firing smoke allocation failed.");
        };
        SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).ThinkEvent += emit;
        BaseEngine.RunSingleFrame();
        var trail = Trails().Single();
        Vector anchor = trail.Origin;
        Require(!trail.Visible && trail.CurrentAnimation.CurrentFrame == 3, "Firing smoke advanced or drew during initialization.");
        for (int i = 0; i < 8; i++)
        {
            BaseEngine.RunSingleFrame();
            Require(Trails().Single().Origin == anchor, "Firing smoke followed another entity or moved.");
        }
        trail = Trails().Single();
        Require(trail.Visible && trail.CurrentAnimation.CurrentFrame == 4, "Firing smoke selected the wrong frame or failed to draw.");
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
        Require(expected.SequenceEqual(Observe()), "Firing smoke position, frame, draw, cleanup or RNG changed after restore.");
        Require(Trails().Length == 0, "Firing smoke outlived its native removal phase.");
        Require(sounds.Count == 0, "Silent firing smoke emitted a sound.");
        Require(Cached() == cached, "Firing smoke loaded assets outside precache.");
        Console.WriteLine($"Cannon Driver stationary firing smoke: native init/frame/draw/cleanup, silence, cache and snapshot replay passed (native slots: {engine.UseOriginalObjectSlots}).");
        return 0;

        Sprite[] Trails() => engine.Entities.OfType<Sprite>().Where(e => e.Alive && !e.MarkedToRemove && e.GetType().Name == "CannonDriverTrail").ToArray();
        int Cached() => ((System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        string[] Observe()
        {
            var rows = new List<string>();
            for (int i = 0; i < 24; i++)
            {
                BaseEngine.RunSingleFrame();
                var effects = Trails();
                Require(effects.All(e => e.Origin == anchor && e.CurrentAnimation.CurrentFrame is >= 3 and <= 7), "Firing smoke moved or used a body pose.");
                rows.Add(engine.RNG.Value + ":" + string.Join(';', effects.Select(e => $"{e.Origin}:{e.CurrentAnimation.CurrentFrame}:{e.Visible}")));
            }
            return rows.ToArray();
        }
    }
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
