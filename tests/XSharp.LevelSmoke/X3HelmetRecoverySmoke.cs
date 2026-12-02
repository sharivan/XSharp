using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Sound;

internal static class X3HelmetRecoverySmoke
{
    internal static int Run(BaseEngine engine, string? capture)
    {
        void Mute()
        {
            for (int i = 0; i < 8; i++)
                if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel audio)
                    audio.Muted = true;
        }
        int Cached() => ((System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        Mute();
        engine.Player.Invincible = true;
        engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X3, true));
        engine.Player.Health = engine.HealthCapacity - 1;
        int cached = Cached();
        int ticks = 0;
        while (engine.Player.Health < engine.HealthCapacity && ticks < 340)
        {
            BaseEngine.RunSingleFrame();
            ticks++;
        }
        if (ticks != 308)
            throw new InvalidOperationException($"Helmet recovery took {ticks} updates, expected308.");
        for (int i = 0; i < 8; i++)
            BaseEngine.RunSingleFrame();
        string[] State() => engine.Entities.OfType<X3HelmetRecoveryFlashEffect>().Where(e => e.Alive && !e.MarkedToRemove)
            .Select(e => $"{e.Origin}:{e.Visible}:{e.CurrentAnimation.CurrentFrame}").ToArray();
        var before = State();
        if (before.Length != 1)
            throw new InvalidOperationException("Missing native recovery flash.");
        if (capture != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capture)!);
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        for (int i = 0; i < 5; i++)
            BaseEngine.RunSingleFrame();
        var continued = State();
        state.Position = 0;
        using (var reader = new BinaryReader(state, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        Mute();
        if (!before.SequenceEqual(State()))
            throw new InvalidOperationException("Recovery flash changed while restoring state.");
        for (int i = 0; i < 5; i++)
            BaseEngine.RunSingleFrame();
        if (!continued.SequenceEqual(State()) || Cached() != cached)
            throw new InvalidOperationException("Recovery continuation diverged or loaded uncached audio.");
        for (int i = 0; i < 18; i++)
            BaseEngine.RunSingleFrame();
        if (State().Length != 0)
            throw new InvalidOperationException("Recovery flash did not retire.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            nativeX3HelmetRecovery = true,
            firstPointUpdates = ticks,
            nativeFlash = true,
            stateRoundTrip = true,
            continuationMatches = true,
            cached,
            noRom = engine.ROMPath == null
        }));
        return 0;
    }
}
