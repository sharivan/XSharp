using XSharp.Tools.Audio;
using Xunit;

namespace AudioExtractor.Tests;

public sealed class RideChaserVoiceTests
{
    private static string? LocalRom => Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2");
    private static string LocalCore => Environment.GetEnvironmentVariable("XSHARP_TEST_AUDIO_CORE") ??
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "XSharp", "AudioExtractor", "core", "snes9x_libretro.dll");

    private sealed class OriginalDriverAttribute : FactAttribute
    {
        public OriginalDriverAttribute()
        {
            if (!File.Exists(LocalRom) || !File.Exists(LocalCore))
                Skip = "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_AUDIO_CORE to the local X2 image and Snes9x core.";
        }
    }

    // Effect commands only. Compare lengths from the same quiet state, with
    // a second phase to cover variation in SPC command timing. No output device.
    [OriginalDriver]
    public void BoardingCommandCutsTheTurnVoiceBeforeItCanSustain()
    {
        var rom = AudioRom.Read(File.ReadAllBytes(LocalRom!));
        Assert.Equal("x2", rom.Game);
        var context = rom.Catalog().EffectContexts.Single(c => c.Name == "Song-17" || c.Aliases.Contains("Song-17"));
        using var core = new SnesCore(LocalCore, rom.HarnessImage(null, context.Banks.Select(b => (byte)b).ToArray()));
        for (int i = 0; i < 300; i++) core.Run();
        var baseline = core.Save();
        for (int phase = 0; phase < 2; phase++)
        {
            Assert.Equal(0, Length());
            int turn = Length(0x75);
            Assert.True(turn > core.SampleRate);
            int board = Length(0x75, 3);
            Assert.InRange(board, 0, core.SampleRate / 30);
            Assert.InRange(Length(0x75, 3), 0, core.SampleRate / 30);
            core.Restore(baseline);
            core.Run();
            baseline = core.Save();
        }

        int Length(params byte[] commands)
        {
            core.Restore(baseline);
            var samples = new List<short>();
            core.Audio = samples.AddRange;
            try
            {
                foreach (byte command in commands) rom.Enqueue(core, command);
                for (int i = 0; i < 90; i++) core.Run();
                return WaveFile.AudibleRange(samples.ToArray()).Length;
            }
            finally { core.Audio = null; }
        }
    }
}
