namespace XSharp.Tools.Audio;

/// <summary>Runs the original X1 SPC driver with the capsule's CPU command schedule.
/// This measures the real APU accumulator; it does not substitute XSharp's fade control.</summary>
public static class NativeCapsuleFadeProbe
{
    public sealed record Sample(int Frame, int Direction, int Step, int Accumulator, int EffectiveLevel);
    public sealed record Report(string Game, string RomSha1, string CoreName, string CoreVersion, string CoreSha256,
        int SampleRate, double Fps, int DirectionAddress, Sample[] Samples, int FadeInFrame, int EffectStopFrame,
        int FirstFullVolumeFrame, string Scope);
    public static Report Run(AudioRom rom, string corePath)
    {
        if (rom.Game != "x1") throw new ArgumentException("This capsule command schedule was reviewed for X1 only.");
        using var core = new SnesCore(corePath, rom.HarnessImage(16));
        for (int frame = 0; frame < 300; frame++) core.Run();
        byte[] baseline = core.Save();
        int ram = SnesAudioState.FindSoundBlock(baseline);
        int handler = baseline.AsSpan(ram, 65536).IndexOf(Convert.FromHexString("CDFF2F02CD013E"));
        if (handler < 0) throw new InvalidDataException("Original fade handler signature not found.");
        int direction = baseline[ram + handler + 7];
        var samples = new List<Sample>();
        const int fadeIn = 300, stopEffect = 318;
        for (int frame = 0; frame < 350; frame++)
        {
            if (frame == 0) rom.Enqueue(core, 0xF6, 2);
            if (frame == 150) rom.Enqueue(core, 0xAE);
            if (frame == fadeIn) rom.Enqueue(core, 0xF5, 0x10);
            if (frame == stopEffect) rom.Enqueue(core, 0xF1);
            core.Run();
            byte[] state = core.Save(); int at = SnesAudioState.FindSoundBlock(state) + direction;
            int d = state[at], step = state[at + 1] | state[at + 2] << 8, accumulated = state[at + 3] | state[at + 4] << 8;
            int level = d == 0 ? 65535 : d == 1 ? 65535 - accumulated : accumulated;
            samples.Add(new(frame, d, step, accumulated, level));
        }
        var ramp = samples.Where(s => s.Frame >= fadeIn && s.Frame < stopEffect).ToArray();
        if (samples[299].EffectiveLevel != 0 || ramp.Select(s => s.EffectiveLevel).Distinct().Count() < 5 ||
            ramp.Zip(ramp.Skip(1)).Any(pair => pair.Second.EffectiveLevel < pair.First.EffectiveLevel))
            throw new InvalidDataException("The original driver did not produce the expected gradual music return.");
        int full = ramp.FirstOrDefault(s => s.Direction == 0 && s.EffectiveLevel == 65535)?.Frame ?? -1;
        if (full < 0) throw new InvalidDataException("The music fade did not complete before the effect-stop marker.");
        return new(rom.Game, rom.Sha1, core.Name, core.Version, AudioExport.Hash(corePath), core.SampleRate, core.Fps,
            direction, samples.ToArray(), fadeIn, stopEffect, full,
            "Muted headless Snes9x execution of the original X1 SPC driver and F6/02, AE, F5/10, F1 commands. " +
            "350 consecutive APU snapshots; no gameplay/CPU scene timing or audible mixed-output equivalence is claimed.");
    }
}
