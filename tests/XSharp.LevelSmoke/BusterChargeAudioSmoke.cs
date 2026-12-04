using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using Keys = XSharp.Engine.Keys;

internal static class BusterChargeAudioSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        var maximum = typeof(Player).GetProperty("BusterChargeAtMaximum", hidden)!;
        var capture = typeof(BaseEngine).GetMethod("CaptureBusterChargeSoundRuntime", hidden)!;
        var refresh = typeof(BaseEngine).GetMethod("RefreshBusterChargeSoundGain", hidden)!;
        void Require(bool ok, string text) { if (!ok) throw new InvalidOperationException(text); }
        void Tick(Keys keys) { input(engine.Demo.Mode == DemoMode.Playback ? Keys.NONE : keys); BaseEngine.RunSingleFrame(); }
        SoundChannel Channel() => engine.GetSoundChannelByIndex(2);
        bool Ready() => (bool)maximum.GetValue(engine.Player)!;
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine).GetField(name, hidden)!.GetValue(engine)!).Count;
        foreach (var pair in new[] { ("snd_buster_charge_volume", "0.4"), ("snd_buster_charge_full_mode", "1"),
            ("snd_buster_charge_full_volume", "0.25"), ("snd_buster_charge_fade_time", "0.5") })
            engine.Console.Variables[pair.Item1].Set(pair.Item2);
        engine.PlayerGodMode = true;
        int sounds = Cached("precachedSounds"), sheets = Cached("spriteSheets");
        int held = 0;
        while (!Ready() && held++ < 300) Tick(Keys.SHOT);
        Require(Ready() && Channel().Playing, "Charge did not reach its available maximum with an active cue.");
        Require(System.Math.Abs(Channel().CueGain - .4f) < .00001f, "The maximum-charge fade started at the wrong gain.");
        for (int i = 0; i < 12; i++) Tick(Keys.SHOT);
        Require(System.Math.Abs(Channel().CueGain - .28f) < .00001f, "The twelve-update fade has the wrong gain.");
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, true)) engine.Serialize(writer);
        var expected = Trace(); Restore();
        Require(expected.SequenceEqual(Trace()), "Charge envelope full-state continuation diverged.");
        Restore();
        string movie = Path.Combine(Path.GetTempPath(), "xsharp-charge-audio-" + Guid.NewGuid().ToString("N") + ".bk2");
        try
        {
            engine.Demo.StartRecording(movie); expected = Trace(); var recorded = engine.Demo.StopRecording();
            Require(recorded.FrameCount == 45, "Charge sound movie did not record every update.");
            engine.Demo.StartPlayback(movie);
            Require(expected.SequenceEqual(Trace()), "Charge envelope BK2 continuation diverged.");
            engine.Demo.StopPlayback();
        }
        finally { if (File.Exists(movie)) File.Delete(movie); }
        engine.Console.Variables["snd_buster_charge_full_mode"].Set("2");
        engine.Console.Variables["snd_buster_charge_fade_time"].Set("0");
        refresh.Invoke(engine, null);
        Require(Channel().CueGain == 0 && Channel().Playing, "Fade-silent mode did not keep its silent cursor.");
        engine.Console.Variables["snd_buster_charge_full_mode"].Set("0");
        refresh.Invoke(engine, null);
        Require(Channel().CueGain == .4f, "Keep-volume mode did not restore the configured gain.");
        engine.Console.Variables["snd_buster_charge_volume"].Set("0.2"); refresh.Invoke(engine, null);
        Require(Channel().CueGain == .2f, "Live volume setting was not applied to the owned cue.");
        Tick(Keys.NONE);
        Require(!Channel().Playing, "Releasing the charge did not stop its cue.");
        engine.PlaySound(2, "X Regular Shot"); refresh.Invoke(engine, null);
        Require(Channel().CueGain == 1, "A replacement cue inherited charge attenuation.");
        Require(sounds == Cached("precachedSounds") && sheets == Cached("spriteSheets"), "Charge mix loaded late assets.");
        Console.WriteLine(JsonSerializer.Serialize(new { busterChargeAudio = true, profile = engine.PlayerBuster.Name,
            heldUntilMaximum = held, fullStateUpdates = 45, bk2Updates = 45, noLateAssets = true,
            muted = true, noRom = engine.ROMPath == null, modes = 3, replacementUnaffected = true }));
        return 0;

        string[] Trace()
        {
            var rows = new List<string>();
            for (int frame = 0; frame < 45; frame++)
            {
                Tick(Keys.SHOT);
                for (int i = 0; i < 8; i++) Require(engine.GetSoundChannelByIndex(i) is NAudioSoundChannel
                    { Muted: true, OutputVolume: 0 }, "A charge sound test channel became audible.");
                rows.Add(JsonSerializer.Serialize(new { engine.FrameCounter, Seed = engine.RNG.Value,
                    Ready = Ready(), Channel().CueGain, Envelope = capture.Invoke(engine, null) }));
            }
            return rows.ToArray();
        }
        void Restore()
        {
            state.Position = 0;
            using var reader = new BinaryReader(state, Encoding.UTF8, true); engine.Deserialize(reader);
        }
    }
}
