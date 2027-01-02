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
                Skip = "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_AUDIO_CORE to the local X2 image and Snes9x or bsnes-mercury core.";
        }
    }

    // Effect commands only. Compare lengths from the same quiet state, with
    // successive phases to cover variation in SPC command timing. No output device.
    [OriginalDriver]
    public void BoardingCommandCutsTheTurnVoiceBeforeItCanSustain()
    {
        var rom = AudioRom.Read(File.ReadAllBytes(LocalRom!));
        Assert.Equal("x2", rom.Game);
        var context = rom.Catalog().EffectContexts.Single(c => c.Name == "Song-17" || c.Aliases.Contains("Song-17"));
        using var core = SnesCore.ForEffectProbe(LocalCore, rom, context.Banks.Select(b => (byte)b).ToArray());
        for (int i = 0; i < 300; i++) core.Run();
        var baseline = core.Save();
        Assert.Equal(0, Length());
        for (int phase = 0; phase < 19; phase++)
        {
            Assert.True(Length(0x75) > core.SampleRate);
            int board = Length(0x75, 3);
            Assert.InRange(board, 0, core.SampleRate / 60);
            if (phase < 5)
            {
                CheckMotor(0x76);
                CheckMotor(0x77);
            }
            core.Restore(baseline);
            core.Run();
            baseline = core.Save();
        }

        // From the first boarding command to the first ordinary drive
        // pulse there are 30 visits at phase zero. The next is 16 later.
        void CheckMotor(byte command)
        {
            int complete = MotorLength(true);
            int withoutTurn = MotorLength(false);
            Assert.InRange(complete, core.SampleRate * 29 / 60, core.SampleRate * 33 / 60);
            Assert.InRange(Math.Abs(complete - withoutTurn), 0, core.SampleRate / 1000);

            int MotorLength(bool turn)
            {
                core.Restore(baseline);
                if (turn) rom.Enqueue(core, 0x75);
                rom.Enqueue(core, 3);
                for (int i = 0; i < 30; i++) core.Run();
                var samples = new List<short>();
                core.Audio = samples.AddRange;
                try
                {
                    for (int i = 0; i < 32; i++)
                    {
                        if (i % 16 == 0) rom.Enqueue(core, command);
                        core.Run();
                    }
                    return WaveFile.AudibleRange(samples.ToArray()).Length;
                }
                finally { core.Audio = null; }
            }
        }

        int Length(params byte[] commands)
        {
            core.Restore(baseline);
            var samples = new List<short>();
            core.Audio = samples.AddRange;
            try
            {
                foreach (byte command in commands) rom.Enqueue(core, command);
                int read = core.ReadRam(rom.ReadIndex);
                for (int i = 0; i < 90; i++)
                {
                    core.Run();
                    if (i < commands.Length)
                        Assert.Equal((read + 2 * (i + 1)) & 31, core.ReadRam(rom.ReadIndex));
                }
                return WaveFile.AudibleRange(samples.ToArray()).Length;
            }
            finally { core.Audio = null; }
        }
    }
}
