using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class X1CapsuleParticleSmoke
{
    private static void Require(bool condition, string message)
    { if (!condition) throw new InvalidOperationException(message); }

    internal static int Run(BaseEngine engine, string? capture)
    {
        void Mute()
        { for (int i = 0; i < 8; i++) if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel channel) channel.Muted = true; }
        int Cached(string field) => ((System.Collections.ICollection)typeof(BaseEngine)
            .GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!).Count;
        Mute(); engine.Player.NoClip = false;
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds"), palettes = Cached("precachedPalettes");
        var scene = engine.Entities.Create<X1CapsulePlayerScene>().Target;
        scene.Spawn(); BaseEngine.RunSingleFrame(); scene.ApplyPaletteResource(0x164);
        var indices = new HashSet<int>();
        int randomCalls = 0;
        void RandomAdvanced(ushort before, ushort after) => randomCalls++;
        engine.RNG.Advanced += RandomAdvanced;
        for (byte growth = 0; growth < 8; growth++)
        {
            var effect = engine.Entities.Create<X1ArmorCapsuleParticleEffect>(new
            {
                Origin = engine.Camera.Center + new Vector(-84 + growth * 24, 20),
                GrowthStage = growth, Direction = Direction.RIGHT, SceneOwner = scene
            }).Target;
            effect.Spawn(); indices.Add(effect.Index);
        }
        BaseEngine.RunSingleFrame();
        engine.RNG.Advanced -= RandomAdvanced;
        IEnumerable<X1ArmorCapsuleParticleEffect> Particles() => engine.Entities.OfType<X1ArmorCapsuleParticleEffect>()
            .Where(e => indices.Contains(e.Index));
        // BaseEngine advances RNG once per gameplay update before actor passes.
        Require(randomCalls == 9, $"X1 initialization expected eight actor words plus one frame word, got {randomCalls}; states: " +
            string.Join(",", Particles().Select(e => $"{e.Index}:{e.ControlState?.Phase}")));
        Require(Particles().Count() == 8 && Particles().All(e => e.Alive && e.CurrentAnimation.CurrentFrame == 12 &&
            e.ControlState?.Phase == X1ArmorCapsuleParticleControl.Phase.Moving), "X1 particles did not initialize on image12.");
        Require(Particles().All(e => ReferenceEquals(e.Palette, engine.GetPaletteByName("X1/Capsule/Palette/C0/164"))),
            "X1 particles did not use their owner's pulse palette.");
        string Observe() => JsonSerializer.Serialize(Particles().Select(e => new
        { e.Index, X = (double)e.Origin.X, Y = (double)e.Origin.Y,
            e.Visible, e.MarkedToRemove, e.ControlState, Owner = e.SceneOwner?.Index }));
        string before = Observe(); int sceneId = scene.Index;
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
        for (int i = 0; i < 3; i++) BaseEngine.RunSingleFrame();
        string after = Observe(); ushort expectedRng = engine.RNG.Value;
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
        Mute(); scene = engine.Entities.OfType<X1CapsulePlayerScene>().Single(e => e.Index == sceneId);
        Require(before == Observe(), "X1 particle state or owner changed on binary restore.");
        for (int i = 0; i < 3; i++) BaseEngine.RunSingleFrame();
        Require(after == Observe() && expectedRng == engine.RNG.Value, "X1 particle/RNG continuation diverged after restore.");
        scene.ApplyPaletteResource(0x160); scene.RestorePlayerPalette();
        Require(Particles().All(e => ReferenceEquals(e.Palette, engine.GetPaletteByName("X1/Capsule/Palette/C0/160"))) &&
            scene.GetPlayerPaletteName(engine.Player) == null, "Beam palette did not remain independent of player palette ownership.");
        if (capture != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(capture))!);
            using var target = ((DX9Engine)engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(target, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        for (int i = 0; i < 180; i++) BaseEngine.RunSingleFrame();
        Require(!Particles().Any(e => e.Alive && !e.MarkedToRemove), "X1 particle did not retire.");
        scene.Release(); scene.Kill();
        Require(sheets == Cached("spriteSheets") && sounds == Cached("precachedSounds") && palettes == Cached("precachedPalettes"),
            "X1 particles loaded assets during gameplay.");
        Require(engine.ROMPath == null, "X1 particles acquired a runtime ROM dependency.");
        Console.WriteLine(JsonSerializer.Serialize(new { nativeX1Particle = true, cases = 8, randomCalls, frameRandomWords = 1,
            binaryStateAndRngContinuation = true, ownerPalette = true, noLateAssets = true, noRom = true, muted = true,
            scope = "Hosted small-pool37 particle presentation; emitter scheduling, original pool occupancy and placed world capsule are separate integration work." }));
        return 0;
    }
}
