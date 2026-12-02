using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using Keys = XSharp.Engine.Keys;

internal static class X2GigaCrushSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, string? capture)
    {
        var elapsed = System.Diagnostics.Stopwatch.StartNew();
        void Mute()
        {
            for (int i = 0; i < 8; i++)
                if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel audio)
                    audio.Muted = true;
        }
        Mute();
        engine.Player.Invincible = true;
        foreach (var part in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Legs, ArmorParts.Body })
            engine.EquipArmor(part, new(OriginalGame.X2));
        if (!engine.TrySelectWeapon(BaseEngine.GigaCrushWeaponId) || !engine.TrySetWeaponEnergy(BaseEngine.GigaCrushWeaponId, 7168))
            throw new InvalidOperationException("Equipped X2 body did not unlock the native resource.");
        X2GigaCrushControl.State Clock() => (X2GigaCrushControl.State) typeof(Player).GetProperty("GigaCrushState", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine.Player)!;
        string Window() => JsonSerializer.Serialize(((X2GigaWindowControl?) typeof(Player).GetProperty("GigaWindow", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine.Player))?.Snapshot);
        int Cached(string name) => ((System.Collections.ICollection) typeof(BaseEngine).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds");
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        input(Keys.SHOT);
        BaseEngine.RunSingleFrame();
        input(Keys.NONE);
        int updates = 0;
        while (!engine.FreezingSprites && updates++ < 60)
            BaseEngine.RunSingleFrame();
        if (!engine.Player.GigaCrushing || !engine.FreezingSprites || engine.GetWeaponEnergy(BaseEngine.GigaCrushWeaponId) != 0)
            throw new InvalidOperationException("Real Shoot did not enter and charge the Giga attack.");
        var blast = engine.Entities.OfType<X2GigaCrushWeapon>().Single();
        if (blast.OriginalControl.Initialized)
            throw new InvalidOperationException("Frozen blast initialized early.");
        while (Clock().Phase != 12 && updates++ < 180)
            BaseEngine.RunSingleFrame();
        for (int i = 0; i < 2; i++)
            BaseEngine.RunSingleFrame();
        string[] Particles() => engine.Entities.OfType<X2GigaAmbientEffect>().Where(effect => effect.Alive && !effect.MarkedToRemove)
            .Select(effect => $"{effect.Index}:{effect.Subtype}:{effect.Origin}:{effect.Velocity}:{effect.OriginalControl.Routine}:{effect.OriginalControl.Remaining}:{effect.Visible}").ToArray();
        var particles = Particles();
        if (particles.Length == 0)
            throw new InvalidOperationException("Native Giga stars were not emitted.");
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        var saved = Clock();
        string savedWindow = Window();
        ushort seed = engine.RNG.Value;
        for (int i = 0; i < 12; i++)
            BaseEngine.RunSingleFrame();
        var continued = Clock();
        string nextWindow = Window();
        ushort nextSeed = engine.RNG.Value;
        var continuedParticles = Particles();
        state.Position = 0;
        using (var reader = new BinaryReader(state, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        Mute();
        if (Clock() != saved || Window() != savedWindow || engine.RNG.Value != seed || !engine.FreezingSprites || !particles.SequenceEqual(Particles()))
            throw new InvalidOperationException("Giga state/freeze failed to round trip.");
        for (int i = 0; i < 12; i++)
            BaseEngine.RunSingleFrame();
        if (Clock() != continued || Window() != nextWindow || engine.RNG.Value != nextSeed || !continuedParticles.SequenceEqual(Particles()))
            throw new InvalidOperationException("Restored Giga continuation diverged.");
        if (capture != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capture)!);
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        while (engine.Player.GigaCrushing && updates++ < 320)
            BaseEngine.RunSingleFrame();
        blast = engine.Entities.OfType<X2GigaCrushWeapon>().Single();
        if (engine.Player.GigaCrushing || engine.FreezingSprites || !blast.OriginalControl.Initialized)
            throw new InvalidOperationException("Giga did not restore normal dispatch before releasing Player.");
        for (int i = 0; i < 130; i++)
            BaseEngine.RunSingleFrame();
        if (engine.Entities.OfType<X2GigaCrushWeapon>().Any(effect => effect.Alive && !effect.MarkedToRemove))
            throw new InvalidOperationException("The independent blast did not retire.");
        if (sheets != Cached("spriteSheets") || sounds != Cached("precachedSounds"))
            throw new InvalidOperationException("Giga loaded assets after precache.");
        if (!new byte[] { 0x56, 0x57 }.All(command => cues.Any(cue => cue.Command == command)))
            throw new InvalidOperationException("Missing native Giga sound cues.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            nativeGigaCrush = true,
            fullCost = true,
            delayedBlast = true,
            stateAndFreezeRoundTrip = true,
            continuedClockAndSeed = true,
            windowStateRoundTrip = true,
            noLateAssets = true,
            noRom = engine.ROMPath == null,
            muted = true,
            smokeSeconds = elapsed.Elapsed.TotalSeconds
        }));
        return 0;
    }
}
