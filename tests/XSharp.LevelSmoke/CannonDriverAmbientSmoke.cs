using System.Reflection;
using System.Text;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class CannonDriverAmbientSmoke
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
    internal static int Run(BaseEngine engine, string? capture)
    {
        var dispatcher = CannonDriverFragmentSmoke.PrepareScene(engine);
        var reserve = typeof(X2ActorDispatcher).GetMethod("ReserveCannonDriverAmbient", Hidden)!;
        var emit = typeof(CannonDriver).Assembly.GetType("XSharp.Enemies.X2.CannonDriverAmbient")!.GetMethod("Emit", Hidden)!;
        int cached = Cached();
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        EntityEvent? producer = null;
        producer = source =>
        {
            source.ThinkEvent -= producer;
            var effect = reserve.Invoke(dispatcher, null);
            Require(effect != null, "Ambient reservation failed.");
            emit.Invoke(effect, new object[] { new Vector(4832, 1950) });
        };
        SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).ThinkEvent += producer;
        BaseEngine.RunSingleFrame();
        var smoke = Smoke().Single();
        Vector origin = smoke.Origin;
        var slot = (SnesObjectSlot) smoke.GetType().GetField("slot", Hidden)!.GetValue(smoke)!;
        Require(!smoke.Visible && smoke.CurrentAnimation.CurrentFrame == 3, "Ambient effect advanced/drew during initialization.");
        for (int i = 0; i < 8; i++)
            BaseEngine.RunSingleFrame();
        Require(smoke.Origin == origin + (0, -12) && smoke.Visible && smoke.CurrentAnimation.CurrentFrame == 4, "Ambient smoke lost upward movement, own frame or draw.");
        Require(smoke.SpriteSheetName == "XSharp.Enemies.X2.CannonDriverAmbient" && smoke.PaletteName == smoke.SpriteSheetName, "Ambient smoke reused a body palette/sprite sheet.");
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
        Require(expected.SequenceEqual(Observe()), "Ambient smoke position, animation, draw, cleanup or RNG replay changed after restore.");
        Require(Smoke().Length == 0 && cues.Count == 0, "Ambient effect outlived its source lifetime or emitted a sound.");
        if (engine.UseOriginalObjectSlots)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
            Require(pool.TryAllocate(1_000_000, out var reused) && reused.Address == slot.Address, "Ambient smoke retained its small slot.");
            Require(pool.ReadRetainedWord(1_000_000, 0x1A) == 0 && pool.ReadRetainedWord(1_000_000, 0x1C) == 384, "Ambient cleanup lost retained native velocity.");
            pool.Release(1_000_000, origin + (0, -36));
        }
        Require(Cached() == cached, "Ambient gameplay loaded assets outside precache.");
        Console.WriteLine($"Cannon Driver ambient smoke: own graphics/palette, initialization, upward motion, draw, silence, cleanup/reuse, cache and snapshot replay passed (native slots: {engine.UseOriginalObjectSlots}).");
        return 0;
        Sprite[] Smoke() => engine.Entities.OfType<Sprite>().Where(e => e.Alive && !e.MarkedToRemove && e.GetType().Name == "CannonDriverAmbient").ToArray();
        int Cached() => ((System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", Hidden)!.GetValue(engine)!).Count;
        string[] Observe()
        {
            var rows = new List<string>();
            for (int i = 0; i < 30; i++)
            {
                BaseEngine.RunSingleFrame();
                var live = Smoke();
                Require(live.All(s => s.CurrentAnimation.CurrentFrame is 3 or 4 or 5 or 6 or 7 or 31), "Ambient selector used a foreign frame.");
                rows.Add(engine.RNG.Value + ":" + string.Join(';', live.Select(s => $"{s.Origin}:{s.Velocity}:{s.CurrentAnimation.CurrentFrame}:{s.Visible}")));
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
