using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace XSharp.Tools.Audio;

public sealed record NativeMusicCursor(int Frame, int Channel, int Cursor, int Volume);
public sealed record NativeMusicGoto(int HeaderEntry, int Channel, int SourceAddress, int[] Frames,
    int[] DestinationCursors, int[] Volumes, int[] FrameIntervals);
public sealed record NativeMusicLoopReport(string Game, string RomSha1, int Preset, string CoreName,
    string CoreVersion, string CoreSha256, double Fps, int RenderFrames, string CanonicalStateSha256,
    bool ControlStable, MusicSequence Sequence, NativeMusicGoto[] ObservedGotos, string Scope,
    NativeMusicBoundary? Boundary = null);
public sealed record NativeMusicBoundary(int SampleRate, int LeadingTrimFrames, long LoopStart, long EndExclusive,
    string PcmSha256, int WrappedStep, int UninterruptedStep, int RestartError);

/// <summary>Samples original music cursors in headless Snes9x. Backward GOTO
/// observations can disprove a proposed short joint loop; frame sampling cannot
/// establish exact instruction/tick timing or a shortest audible/DSP recurrence.</summary>
public static class NativeMusicLoopProbe
{
    public static NativeMusicLoopReport Run(AudioRom rom, string corePath, byte preset, int renderFrames = 5500)
    {
        ArgumentNullException.ThrowIfNull(rom);
        if (renderFrames is < 2 or > 36000)
            throw new ArgumentOutOfRangeException(nameof(renderFrames));
        var song = rom.Catalog().Songs.Single(s => s.Id == preset);
        var sequence = MusicSequence.Read(rom, preset);
        if (sequence.Silent) throw new ArgumentException("Select an audible native music preset.", nameof(preset));
        using var core = new SnesCore(corePath, rom.HarnessImage(null));
        for (int i = 0; i < 240; i++) core.Run();
        int peak = 0;
        core.Audio = data => { foreach (short sample in data) peak = Math.Max(peak, Math.Abs((int) sample)); };
        for (int i = 0; i < 60; i++) core.Run();
        core.Audio = null;
        if (peak > 8) throw new InvalidDataException("The native audio baseline is not quiet.");
        int header = rom.Game == "x1" ? 0xDB0 : 0xDD0;
        byte[] state = SnesAudioState.WithResources(core.Save(), rom.ReadBank(1).Concat(rom.ReadBank(2)),
            song.CaptureBanks(rom.Game).SelectMany(b => rom.ReadBank(b)).Concat(rom.ReadBank((byte)song.Sequence)), header);
        byte[] resourceRam = state.AsSpan(SnesAudioState.FindSoundBlock(state), 65536).ToArray();
        var observed = Capture(out var boundary);
        var control = Capture(out var secondBoundary);
        return new(rom.Game, rom.Sha1, preset, core.Name, core.Version, AudioExport.Hash(corePath), core.Fps,
            renderFrames, Convert.ToHexString(SHA256.HashData(state)), observed.SequenceEqual(control) && boundary == secondBoundary, sequence,
            Analyze(observed, resourceRam, header),
            "Muted original SPC driver; two captures from the same quiet resource-overlaid state. " +
            "One snapshot per SNES frame, changed cursors only. Header entries0..7 map to channels7..0. " +
            "Only observed backward GOTO transitions are listed; short/intermediate events may be missed. " +
            "Intervals are frame-quantized, not exact sequence ticks, audible equivalence or gameplay parity. " +
            "Boundary is available only for a captured full loop plus its next stereo frame. " +
            "Steps are peak absolute PCM16 channel differences.", boundary);

        List<NativeMusicCursor> Capture(out NativeMusicBoundary? measured)
        {
            core.Restore(state);
            rom.Enqueue(core, 0xFB);
            var samples = new List<NativeMusicCursor>();
            var pcm = new List<short>();
            // Bound storage by the same two-second allowance as the exporter.
            // Short cursor probes of long songs need no PCM buffer at all.
            long end = sequence.FrameAt(sequence.EndTicks, core.SampleRate);
            if (sequence.PeriodTicks > 0 && end <= Math.Ceiling(renderFrames * core.SampleRate / core.Fps))
                core.Audio = chunk =>
                {
                    if (pcm.Count / 2 <= end + 2 * core.SampleRate)
                        pcm.AddRange(chunk);
                };
            int[] previous = Enumerable.Repeat(-1, 8).ToArray();
            for (int frame = 0; frame < renderFrames; frame++)
            {
                core.Run();
                byte[] snapshot = core.Save();
                int at = SnesAudioState.FindSoundBlock(snapshot);
                for (int channel = 0; channel < 8; channel++)
                {
                    // Reviewed music cursor arrays are $00/$08 and volume $0228
                    // in the supported X1/X2/X3 SPC drivers (SFX uses other slots).
                    int cursor = snapshot[at + channel] | snapshot[at + 8 + channel] << 8;
                    if (cursor == previous[channel]) continue;
                    previous[channel] = cursor;
                    samples.Add(new(frame, channel, cursor, snapshot[at + 0x228 + channel]));
                }
            }
            core.Audio = null;
            measured = MeasureBoundary(sequence, core.SampleRate, CollectionsMarshal.AsSpan(pcm));
            return samples;
        }
    }

    public static NativeMusicBoundary? MeasureBoundary(MusicSequence sequence, int rate, ReadOnlySpan<short> samples)
    {
        if (rate <= 0) throw new ArgumentOutOfRangeException(nameof(rate));
        var (first, length) = WaveFile.AudibleRange(samples);
        if (sequence.PeriodTicks <= 0 || length == 0) return null;
        int origin = sequence.CaptureOrigin(first, rate);
        long start = sequence.FrameAt(sequence.IntroTicks, rate);
        long end = sequence.FrameAt(sequence.EndTicks, rate);
        if (end <= start || end >= samples.Length / 2 - origin) return null;
        var aligned = samples[(origin * 2)..];
        int loop = (int)start * 2, next = (int)end * 2;
        return new(rate, origin, start, end,
            Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(aligned[..next]))),
            Step(aligned, next - 2, loop), Step(aligned, next - 2, next), Step(aligned, loop, next));

        static int Step(ReadOnlySpan<short> pcm, int a, int b) =>
            Math.Max(Math.Abs(pcm[a] - pcm[b]), Math.Abs(pcm[a + 1] - pcm[b + 1]));
    }

    /// <summary>Groups sampled backward native $16 GOTO edges, without treating
    /// finite-repeat backedges as complete musical loops. Input is frame ordered.</summary>
    public static NativeMusicGoto[] Analyze(IEnumerable<NativeMusicCursor> samples, byte[] resourceRam, int header)
    {
        ArgumentNullException.ThrowIfNull(samples);
        ArgumentNullException.ThrowIfNull(resourceRam);
        if (resourceRam.Length != 65536 || header is < 0x100 or > 65520)
            throw new ArgumentException("Expected a complete SPC RAM image and valid resource header.");
        var previous = new NativeMusicCursor?[8];
        var edges = new List<(int Source, NativeMusicCursor Sample)>();
        int lastFrame = -1;
        foreach (var sample in samples)
        {
            if (sample.Frame < lastFrame || sample.Frame < 0 || sample.Channel is < 0 or > 7 ||
                sample.Cursor is < 0 or > 65535 || sample.Volume is < 0 or > 255)
                throw new ArgumentException("Invalid or unordered native cursor samples.", nameof(samples));
            lastFrame = sample.Frame;
            var before = previous[sample.Channel];
            if (before != null && before.Cursor >= header && sample.Cursor >= header &&
                sample.Cursor < before.Cursor && resourceRam[before.Cursor] == 0x16)
                edges.Add((before.Cursor, sample));
            previous[sample.Channel] = sample;
        }
        return edges.GroupBy(e => (e.Sample.Channel, e.Source)).OrderByDescending(g => g.Key.Channel)
            .ThenBy(g => g.Key.Source).Select(g =>
            {
                int[] frames = g.Select(e => e.Sample.Frame).ToArray();
                return new NativeMusicGoto(7 - g.Key.Channel, g.Key.Channel, g.Key.Source, frames,
                    g.Select(e => e.Sample.Cursor).ToArray(), g.Select(e => e.Sample.Volume).ToArray(),
                    frames.Zip(frames.Skip(1), (a, b) => b - a).ToArray());
            }).ToArray();
    }
}
