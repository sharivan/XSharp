using System.Runtime.InteropServices;
using System.Security.Cryptography;

using XSharp.Tools.Audio;
using Xunit;

namespace AudioExtractor.Tests;

// libretro shares process state between instances that load the same library.
[CollectionDefinition("X3 boss audio", DisableParallelization = true)]
public sealed class BossAudioCollection { }

[Collection("X3 boss audio")]
public sealed class X3BossMusicTests
{
    [Theory]
    [InlineData("x3", 0x22, true)]
    [InlineData("x3", 0x21, false)]
    [InlineData("x3", 0x23, false)]
    [InlineData("x1", 0x22, false)]
    [InlineData("x2", 0x22, false)]
    public void OnlyTheX3OfficerBattleRetainsThePreviousInstrumentBank(string game, int id, bool retained)
    {
        var song = new AudioSong(id, id, [0x4E, 0x4F, 0x50, 0x52]);
        byte[] expected = retained ? [0x51, 0x4E, 0x4F, 0x50, 0x52] : [0x4E, 0x4F, 0x50, 0x52];
        Assert.Equal(expected, song.CaptureBanks(game));
        Assert.Equal(new[] { 0x4E, 0x4F, 0x50, 0x52 }, song.Banks);
    }

    private static string? Image => Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3");
    private static string Core => Environment.GetEnvironmentVariable("XSHARP_TEST_AUDIO_CORE") ??
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "XSharp", "AudioExtractor", "core", "snes9x_libretro.dll");

    private sealed class OriginalAudioAttribute : FactAttribute
    {
        public OriginalAudioAttribute()
        {
            if (!File.Exists(Image) || !File.Exists(Core))
                Skip = "Supply the local X3 image and the reviewed Snes9x audio core.";
        }
    }

    [OriginalAudio]
    public void BothStageTransitionsAndTheExtractorHaveIdenticalStereoOutput()
    {
        var rom = AudioRom.Read(File.ReadAllBytes(Image!));
        var songs = rom.Catalog().Songs;
        var fight = songs.Single(s => s.Id == 0x22);
        Assert.Equal(0x22, fight.Sequence);
        Assert.Equal(new[] { 0x4E, 0x4F, 0x50, 0x52 }, fight.Banks);
        var track = MusicSequence.Read(rom, fight.Id);
        using var core = new SnesCore(Core, rom.HarnessImage(null));
        for (int i = 0; i < 300; i++) core.Run();
        var baseline = core.Save();
        var common = rom.ReadBank(1).Concat(rom.ReadBank(2)).ToArray();
        int threshold = rom.ReadBank(0x11)[0].Target;
        long length = track.FrameAt(track.EndTicks, core.SampleRate);
        int visits = (int)Math.Ceiling((length / (double)core.SampleRate + 2) * core.Fps);

        byte[] Digest(IEnumerable<byte> banks)
        {
            var resources = banks.Append((byte)fight.Sequence).SelectMany(id => rom.ReadBank(id));
            core.Restore(SnesAudioState.WithResources(baseline, common, resources, threshold));
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            core.Audio = pcm => hash.AppendData(MemoryMarshal.AsBytes(pcm.AsSpan()));
            rom.Enqueue(core, 0xFB);
            for (int i = 0; i < visits; i++) core.Run();
            core.Audio = null;
            return hash.GetHashAndReset();
        }

        byte[] Transition(int command)
        {
            var stage = songs.Single(s => s.Id == command);
            return Digest(stage.Banks.Append(stage.Sequence).Concat(fight.Banks).Select(b => (byte)b));
        }

        var doppler = Transition(0x17);
        Assert.Equal(doppler, Transition(0x2C));
        Assert.NotEqual(doppler, Digest(fight.Banks.Select(b => (byte)b)));
        Assert.Equal(doppler, Digest(fight.CaptureBanks(rom.Game)));
    }
}
