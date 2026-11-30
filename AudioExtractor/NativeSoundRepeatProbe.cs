using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace XSharp.Tools.Audio;

public sealed record NativeSoundRepeatMetrics(bool BaselineStable, bool RepeatedEqualsSingle,
    int SinglePcmFrames, int RepeatedPcmFrames, int RepeatStartPcmFrame, int? FirstDifferentPcmFrame,
    int SingleAudibleStart, int SingleAudibleEndExclusive, int SingleAudibleFrames, string Observation,
    string SinglePcmSha256, string RepeatedPcmSha256, string ControlPcmSha256);

public sealed record NativeSoundRepeatReport(string Game, string RomSha1, string Context, int Command,
    int[] Banks, string CoreSha256, string CoreName, string CoreVersion, int SampleRate, double Fps,
    int RepeatEvery, int RepeatCount, int RenderFrames, string CanonicalStateSha256,
    NativeSoundRepeatMetrics Metrics, string Scope);

/// <summary>Read-only repeat-command research against the original SPC driver. Captures
/// one cue, a repeat train, then one cue again from the same canonical state. This does
/// not guess a voice-priority rule from a single isolated recording.</summary>
public static class NativeSoundRepeatProbe
{
    public static NativeSoundRepeatReport Run(AudioRom rom, string corePath, string context,
        byte command, int repeatEvery = 8, int repeatCount = 8, int renderFrames = 180)
    {
        ArgumentNullException.ThrowIfNull(rom);
        if (repeatEvery < 1 || repeatCount is < 2 or > 256 || renderFrames is < 2 or > 3600 ||
            (long) (repeatCount - 1) * repeatEvery >= renderFrames)
            throw new ArgumentOutOfRangeException(nameof(repeatEvery), "All requested repeats must fit in the capture.");
        var selected = rom.Catalog().EffectContexts.SingleOrDefault(c => c.Name.Equals(context, StringComparison.OrdinalIgnoreCase) ||
                c.Aliases.Contains(context, StringComparer.OrdinalIgnoreCase))
            ?? throw new ArgumentException("Unknown canonical effect context; consult --catalog.", nameof(context));
        if (!selected.Ids.Contains(command))
            throw new ArgumentException("The context has no program for this command.", nameof(command));
        using var core = new SnesCore(corePath, rom.HarnessImage(null));
        for (int i = 0; i < 240; i++)
            core.Run();
        int peak = 0;
        core.Audio = data => { foreach (short sample in data) peak = Math.Max(peak, Math.Abs((int) sample)); };
        for (int i = 0; i < 60; i++)
            core.Run();
        core.Audio = null;
        if (peak > 8)
            throw new InvalidDataException("The native audio baseline is not quiet.");
        byte[] baseline = core.Save();
        var common = rom.ReadBank(1).Concat(rom.ReadBank(2));
        int resourceStart = rom.ReadBank((byte) (rom.Game == "x1" ? 0x10 : 0x11))[0].Target;
        byte[] state = SnesAudioState.WithResources(baseline, common,
            selected.Banks.SelectMany(bank => rom.ReadBank(checked((byte) bank))), resourceStart);

        var single = Capture(false);
        var repeated = Capture(true);
        var control = Capture(false);
        var metrics = Analyze(single.Pcm, repeated.Pcm, control.Pcm, single.RepeatStart / 2);
        return new(rom.Game, rom.Sha1, selected.Name, command, selected.Banks, AudioExport.Hash(corePath), core.Name,
            core.Version, core.SampleRate, core.Fps, repeatEvery, repeatCount, renderFrames,
            Convert.ToHexString(SHA256.HashData(state)), metrics,
            "Canonical headless Snes9x single/repeated/control PCM comparison. No ROM or asset writes. " +
            "An isolated result does not establish mixed-music voice arbitration, panning, or a general restart/ignore policy.");

        (short[] Pcm, int RepeatStart) Capture(bool repeat)
        {
            core.Restore(state);
            var samples = new List<short>();
            core.Audio = samples.AddRange;
            int repeatStart = 0;
            try
            {
                for (int frame = 0; frame < renderFrames; frame++)
                {
                    if (frame == repeatEvery)
                        repeatStart = samples.Count;
                    if (frame == 0 || repeat && frame % repeatEvery == 0 && frame / repeatEvery < repeatCount)
                        rom.Enqueue(core, command);
                    core.Run();
                }
            }
            finally { core.Audio = null; }
            return (samples.ToArray(), repeatStart);
        }
    }

    /// <summary>Compares untrimmed interleaved PCM16 stereo and reports evidence, not an inferred driver policy.</summary>
    public static NativeSoundRepeatMetrics Analyze(short[] single, short[] repeated, short[] control, int repeatStartPcmFrame)
    {
        ArgumentNullException.ThrowIfNull(single);
        ArgumentNullException.ThrowIfNull(repeated);
        ArgumentNullException.ThrowIfNull(control);
        if (single.Length % 2 != 0 || repeated.Length % 2 != 0 || control.Length % 2 != 0 ||
            repeatStartPcmFrame < 0 || repeatStartPcmFrame > single.Length / 2)
            throw new ArgumentException("Expected stereo PCM and an in-range repeat point.");
        bool stable = single.AsSpan().SequenceEqual(control);
        int offset = 0, shared = Math.Min(single.Length, repeated.Length);
        while (offset < shared && single[offset] == repeated[offset])
            offset++;
        int? first = offset < shared || single.Length != repeated.Length ? offset / 2 : null;
        var audible = WaveFile.AudibleRange(single);
        int start = audible.Length == 0 ? 0 : audible.Start;
        int end = start + audible.Length;
        string observation = !stable ? "unstable-control-baseline" : first == null ? "no-observed-change"
            : first < repeatStartPcmFrame ? "difference-before-first-repeat"
            : audible.Length == 0 ? "change-with-silent-single"
            : first < end ? "changes-during-single-audible-tail" : "no-change-before-single-audible-tail-ends";
        return new(stable, first == null, single.Length / 2, repeated.Length / 2, repeatStartPcmFrame, first,
            start, end, audible.Length, observation, Hash(single), Hash(repeated), Hash(control));
    }

    private static string Hash(short[] pcm)
    {
        return Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pcm.AsSpan())));
    }
}
