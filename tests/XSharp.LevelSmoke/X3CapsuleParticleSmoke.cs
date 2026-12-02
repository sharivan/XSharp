using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class X3CapsuleParticleSmoke
{
    private static void Require(bool test, string message) { if (!test) throw new InvalidOperationException(message); }
    internal static int Run(BaseEngine engine, string? capture)
    {
        void Mute() { for (int i = 0; i < 8; i++) if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel channel) channel.Muted = true; }
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine).GetField(name,
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        Mute(); engine.Player.NoClip = engine.Player.InputLocked = engine.Player.Invincible = true;
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds");
        var created = new List<X3ArmorCapsuleParticleEffect>();
        for (byte growth = 1; growth <= 7; growth++)
            foreach (bool enhanced in new[] { false, true })
            {
                var effect = engine.Entities.Create<X3ArmorCapsuleParticleEffect>(new
                {
                    Origin = engine.Camera.Center + new Vector(-96 + growth * 24, enhanced ? -40 : 20),
                    Enhanced = enhanced, GrowthStage = growth, Direction = Direction.RIGHT
                }).Target;
                effect.Spawn(); created.Add(effect);
            }
        BaseEngine.RunSingleFrame();
        Require(created.All(e => e.Alive && e.ControlState?.Phase == X3ArmorCapsuleParticleControl.Phase.Moving &&
            e.CurrentAnimation.CurrentFrame == 12), "Prepared particles did not initialize on image12.");
        var indices = created.Select(e => e.Index).ToHashSet();
        string Observe() => JsonSerializer.Serialize(engine.Entities.OfType<X3ArmorCapsuleParticleEffect>()
            .Where(e => indices.Contains(e.Index)).Select(e => new { e.Index, x = (double)e.Origin.X,
                y = (double)e.Origin.Y, e.Visible, e.MarkedToRemove, e.ControlState }));
        string before = Observe();
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
        for (int i = 0; i < 3; i++) BaseEngine.RunSingleFrame();
        string after = Observe(); ushort randomAfter = engine.RNG.Value;
        snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
        Mute(); Require(before == Observe(), "Particle position/control changed on full-state restore.");
        for (int i = 0; i < 3; i++) BaseEngine.RunSingleFrame();
        Require(after == Observe() && randomAfter == engine.RNG.Value, "Particle or RNG continuation diverged after full-state restore.");
        if (capture != null)
        {
            using var target = ((DX9Engine)engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(target, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        for (int i = 0; i < 180; i++) BaseEngine.RunSingleFrame();
        Require(!engine.Entities.OfType<X3ArmorCapsuleParticleEffect>().Any(e => e.Alive && !e.MarkedToRemove), "Particle did not retire.");
        Require(sheets == Cached("spriteSheets") && sounds == Cached("precachedSounds"), "Particle loaded assets during gameplay.");
        Require(engine.ROMPath == null, "Particle acquired a runtime ROM dependency.");
        Console.WriteLine(JsonSerializer.Serialize(new { nativeX3Particle = true, cases = created.Count,
            binaryStateAndRngContinuation = true, noLateAssets = true, noRom = true, muted = true,
            scope = "Hosted scene39 particles; world capsule, scene-pool occupancy and palette pulse are separate integration work." }));
        return 0;
    }
}
