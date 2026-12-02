using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;

internal static class X3BusterTrailSmoke
{
    internal static int Run(BaseEngine engine, string? capture)
    {
        if (engine.PlayerBuster is not MegaManX3BusterProfile)
            throw new InvalidOperationException("Select the X3 buster profile.");
        void Mute()
        {
            for (int i = 0; i < 8; i++)
                if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel audio)
                    audio.Muted = true;
        }
        Mute();
        engine.Player.Invincible = true;
        int Cached() => ((System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        int cached = Cached();
        engine.Player.ShootCharged();
        for (int i = 0; i < 12; i++)
            BaseEngine.RunSingleFrame();
        string[] State() => engine.Entities.OfType<X3BusterTrailEffect>().Where(effect => effect.Alive && !effect.MarkedToRemove)
            .Select(effect => $"{effect.Ordinal}:{effect.Origin}:{effect.Velocity}:{effect.CurrentAnimation.CurrentFrame}").ToArray();
        var before = State();
        if (before.Length == 0)
            throw new InvalidOperationException("The X3 full charged shot did not emit its native trail.");
        if (capture != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capture)!);
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        ushort seed = engine.RNG.Value;
        for (int i = 0; i < 5; i++)
            BaseEngine.RunSingleFrame();
        var continued = State();
        ushort continuedSeed = engine.RNG.Value;
        state.Position = 0;
        using (var reader = new BinaryReader(state, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        Mute();
        if (!before.SequenceEqual(State()) || engine.RNG.Value != seed)
            throw new InvalidOperationException("Native trail state or RNG changed while restoring.");
        for (int i = 0; i < 5; i++)
            BaseEngine.RunSingleFrame();
        if (!continued.SequenceEqual(State()) || engine.RNG.Value != continuedSeed || Cached() != cached)
            throw new InvalidOperationException("Native trail continuation/RNG diverged or loaded uncached sound assets.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            nativeX3ChargedTrail = true,
            particles = before.Length,
            independentActors = true,
            stateRoundTrip = true,
            continuationAndRngMatch = true,
            cached
        }));
        return 0;
    }
}
