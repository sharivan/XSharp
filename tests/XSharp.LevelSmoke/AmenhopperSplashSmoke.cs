using System.Reflection;
using System.Text;
using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class AmenhopperSplashSmoke
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
    internal static int Run(BaseEngine engine, string? capture)
    {
        engine.Player.NoClip = true;
        engine.Player.MakeInvincible();
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.StopMoving();
        foreach (var enemy in engine.Entities.OfType<ContentEnemy>().Where(e => e.Alive).ToArray())
        {
            enemy.Respawnable = false;
            enemy.Kill();
        }
        BaseEngine.RunSingleFrame();
        int cached = Cached();
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var type = typeof(XSharp.Enemies.X1.Amenhopper).Assembly.GetType("XSharp.Enemies.X1.AmenhopperSplash")!;
        var emit = type.GetMethod("Emit", BindingFlags.Static | BindingFlags.NonPublic)!;
        Vector origin = engine.Camera.LeftTop + (128, 144);
        Require((bool) emit.Invoke(null, new object[] { origin, (byte) 0 })!, "Splash allocation failed.");
        BaseEngine.RunSingleFrame();
        var effect = Live().Single();
        var motion = type.GetProperty("Motion", Hidden)!.GetValue(effect)!;
        var animation = motion.GetType().GetProperty("Animation", Hidden)!.GetValue(motion)!;
        Require((byte) animation.GetType().GetProperty("Remaining")!.GetValue(animation)! == 3, "Splash initializer failed to advance exactly once.");
        Require(effect.Visible && effect.CurrentAnimationName == "Original" && effect.CurrentAnimation.CurrentFrame == 0, "Splash did not initialize/draw its source frame.");
        Require(effect.SpriteSheetName == type.FullName && effect.PaletteName == type.FullName, "Splash reused the parent sprite sheet/palette.");
        var slot = (SnesObjectSlot) type.GetField("slot", Hidden)!.GetValue(effect)!;
        bool native = engine.UseOriginalObjectSlots && engine.CurrentGame == OriginalGame.X1;
        Require((slot.Address != 0) == native, "Cross-game/default effect acquired an incompatible original pool.");
        type.GetProperty("WaterOffset", Hidden)!.SetValue(effect, (byte) 255);
        BaseEngine.RunSingleFrame();
        Require(effect.Origin == origin && effect.CurrentAnimation.Offset == new Vector(0, -1), "Signed water draw offset moved world coordinates or wrapped downward.");
        type.GetProperty("WaterOffset", Hidden)!.SetValue(effect, (byte) 0);
        for (int i = 0; i < 12; i++)
            BaseEngine.RunSingleFrame();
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
        Require(expected.SequenceEqual(Observe()), "Splash animation/offset/removal or RNG diverged after restore.");
        Require(Live().Length == 0 && cues.Count == 0, "Splash outlived its source animation or emitted a native cue.");
        if (native)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
            Require(pool.TryAllocate(1_000_000, out var reused) && reused.Address == slot.Address, "Splash did not release its original small slot.");
            Require(pool.ReadRetainedByte(1_000_000, 0x19) == 0, "Splash animation removal retained a nonzero water offset.");
            pool.Release(1_000_000, origin);
            var holders = new List<int>();
            for (int id = 1_000_001; pool.TryAllocate(id, out _); id++)
                holders.Add(id);
            Require(holders.Count == 31, "Wrong X1 small-pool capacity.");
            Require(!(bool) emit.Invoke(null, new object[] { origin, (byte) 0 })!, "Full native effect pool accepted another splash.");
            foreach (int id in holders)
                pool.Release(id, origin);
        }
        Require((bool) emit.Invoke(null, new object[] { engine.Camera.LeftTop + (-40, 144), (byte) 0 })!, "Offscreen splash allocation failed.");
        BaseEngine.RunSingleFrame();
        Require(Live().Length == 0, "Failed native draw window did not remove the splash.");
        Require(Cached() == cached, "Splash gameplay loaded an asset outside level precache.");
        Console.WriteLine($"Amenhopper splash: own native art/palette, same-update initialization, signed draw offset, silence, cleanup, cache and state/RNG replay passed (native slots: {native}).");
        return 0;

        Sprite[] Live() => engine.Entities.OfType<Sprite>().Where(e => e.Alive && !e.MarkedToRemove && e.GetType() == type).ToArray();
        int Cached() => ((System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", Hidden)!.GetValue(engine)!).Count;
        string[] Observe()
        {
            var rows = new List<string>();
            for (int i = 0; i < 35; i++)
            {
                BaseEngine.RunSingleFrame();
                Require(Live().Length == (i < 27 ? 1 : 0), "Splash engine lifetime differs from the native42 updates.");
                rows.Add(engine.RNG.Value + ":" + string.Join(';', Live().Select(s => $"{s.Origin}:{s.CurrentAnimation.CurrentFrame}:{s.CurrentAnimation.Offset}:{s.Visible}")));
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
