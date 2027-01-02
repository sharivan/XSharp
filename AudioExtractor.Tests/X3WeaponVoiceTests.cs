using XSharp.Tools.Audio;
using Xunit;

namespace AudioExtractor.Tests;

// A libretro core has process-wide callbacks. Keep this probe separate from other audio tests.
[CollectionDefinition("X3 weapon audio", DisableParallelization = true)]
public sealed class WeaponAudioCollection { }

[Collection("X3 weapon audio")]
public sealed class X3WeaponVoiceTests
{
    private static string? Rom => Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3");
    private static string Core => Environment.GetEnvironmentVariable("XSHARP_TEST_AUDIO_CORE") ??
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "XSharp", "AudioExtractor", "core", "snes9x_libretro.dll");

    private sealed class OriginalDriverAttribute : FactAttribute
    {
        public OriginalDriverAttribute()
        {
            if (!File.Exists(Rom) || !File.Exists(Core))
                Skip = "Set XSHARP_TEST_ROM_X3 and XSHARP_TEST_AUDIO_CORE to the local X3 image and a supported core.";
        }
    }

    [OriginalDriver]
    public void CommonEffectsIncludeBothBladeVoicesAndAChargeStopCommand()
    {
        var rom = AudioRom.Read(File.ReadAllBytes(Rom!));
        Assert.Equal("x3", rom.Game);
        using var core = SnesCore.ForEffectProbe(Core, rom, []);
        for (int i = 0; i < 300; i++) core.Run();
        var baseline = core.Save();
        Assert.Equal(0, Measure().Length);
        Assert.Equal(0, Measure(3).Length);
        Assert.True(Measure(2).Length > core.SampleRate);
        Assert.InRange(Measure(2, 3, 12).Length, core.SampleRate / 6, core.SampleRate / 4);

        // Check the common bank without exporting samples or opening an output device.
        foreach (byte command in new byte[] { 1, 4, 5, 0x38, 0x39, 0x3B, 0x3C, 0x3D, 0x3E, 0x40,
            0x42, 0x43, 0x44, 0x45, 0x46, 0x47, 0x48, 0x54 })
            Assert.True(Measure(command).Length > 0, $"Silent X3 command {command:X2}");
        var launch = Measure(0x4F);
        var blade = Measure(0x3F);
        var pair = Measure(0x4F, 0x3F);
        Assert.True(launch.Length > 0 && blade.Length > 0);
        Assert.True(pair.Start < blade.Start);
        Assert.True(pair.Start + pair.Length > launch.Start + launch.Length);

        (int Start, int Length) Measure(byte first = 0, byte second = 0, int delay = 0)
        {
            core.Restore(baseline);
            var samples = new List<short>();
            core.Audio = samples.AddRange;
            try
            {
                if (first != 0) rom.Enqueue(core, first);
                for (int frame = 0; frame < 90; frame++)
                {
                    if (frame == delay && second != 0) rom.Enqueue(core, second);
                    core.Run();
                }
                return WaveFile.AudibleRange(samples.ToArray());
            }
            finally { core.Audio = null; }
        }
    }
}
