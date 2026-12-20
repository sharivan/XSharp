using System.Buffers.Binary;

namespace XSharp.Tools.Audio;

public sealed record MusicTempo(long Tick, int Value, int Voice);
/// <param name="Voice">Sequence header entry, not the reversed native SPC channel number.</param>
public sealed record MusicVoice(int Voice, long IntroTicks, long PeriodTicks, long EndTicks, long? FirstNoteTick,
    IReadOnlyList<MusicTempo> Tempos);
public sealed record MusicSequence(int Sequence, bool Silent, long IntroTicks, long PeriodTicks, long EndTicks,
    long FirstNoteTick, IReadOnlyList<MusicVoice> Voices, IReadOnlyList<MusicTempo> Tempos, string Status)
{
    // One sequencer update is two 256-sample S-DSP timer intervals. This is a
    // source-level musical boundary, not a recurrence of noise/echo/DSP state.
    public long FrameAt(long tick, int rate)
    {
        double frames = 0;
        long previous = 0;
        int tempo = 0;
        foreach (var change in Tempos.Where(t => t.Tick <= tick))
        {
            if (change.Tick > previous)
            {
                if (tempo == 0)
                    throw new InvalidDataException("Music has no initial tempo.");
                frames += (change.Tick - previous) * 131072.0 * rate / (32040.0 * tempo);
            }
            tempo = change.Value;
            previous = change.Tick;
        }
        if (tick > previous)
        {
            if (tempo == 0)
                throw new InvalidDataException("Music has no initial tempo.");
            frames += (tick - previous) * 131072.0 * rate / (32040.0 * tempo);
        }
        double quantum = 512.0 * rate / 32040;
        return checked((long) Math.Ceiling(Math.Ceiling(frames / quantum - 1e-9) * quantum));
    }

    public int CaptureOrigin(int firstAudibleFrame, int rate) =>
        (int)Math.Max(0, firstAudibleFrame - FrameAt(FirstNoteTick, rate));

    public static MusicSequence Read(AudioRom rom, int preset)
    {
        var song = rom.Catalog().Songs.Single(s => s.Id == preset);
        // $10 is a retained control/unused preset in these two reviewed ROMs;
        // unlike X1 it does not have a valid uploaded music bank.
        if (rom.Game != "x1" && song.Sequence == 0x10)
            return new(song.Sequence, true, 0, 0, 0, 0, [], [], "not-a-music-bank");
        var blocks = rom.ReadBank((byte) song.Sequence);
        int header = rom.Game == "x1" ? 0xDB0 : 0xDD0;
        if (blocks[0].Target != header)
            return new(song.Sequence, true, 0, 0, 0, 0, [], [], "not-a-music-bank");
        byte[] ram = new byte[65536];
        foreach (var block in blocks)
            block.Data.CopyTo(ram, block.Target);
        return Parse(ram, header, song.Sequence);
    }

    /// <summary>Reviewed Capcom effect header: one priority byte followed by
    /// eight big-endian sequence pointers. X2/X3 command5B is a complete looping
    /// musical sequence despite being addressed through the effect directory.</summary>
    public static MusicSequence ReadEffect(AudioRom rom, byte command, IEnumerable<byte> overlays)
    {
        byte[] ram = new byte[65536];
        foreach (byte bank in new byte[] { 0, 1, 2 }.Concat(overlays))
            foreach (var block in rom.ReadBank(bank)) block.Data.CopyTo(ram, block.Target);
        int directory = rom.ReadBank(1)[0].Target;
        if (command == 0 || command >= ram[directory]) throw new ArgumentOutOfRangeException(nameof(command));
        int pointer = BinaryPrimitives.ReadUInt16BigEndian(ram.AsSpan(directory + 2 + command * 2, 2));
        if (pointer == 0 || pointer + 17 > ram.Length) throw new InvalidDataException("Invalid effect sequence header.");
        return ParseEffect(ram, pointer, command);
    }
    /// <summary>Reviewed musical effects use source sequence boundaries rather
    /// than the short SFX duration cap. Other effects retain their own policy.</summary>
    public static bool IsMusicEffect(string game, byte command) => game == "x1" && command == 0xAE || game is "x2" or "x3" && command == 0x5B;
    public static MusicSequence ParseEffect(byte[] ram, int pointer, int command = 0)
    {
        if (ram.Length != 65536 || pointer < 1 || pointer + 17 > ram.Length)
            throw new InvalidDataException("Invalid effect sequence header.");
        return Parse(ram, pointer + 1, command);
    }

    public static MusicSequence Parse(byte[] ram, int header, int sequence = 0)
    {
        if (ram.Length != 65536 || header < 0 || header + 16 > ram.Length)
            throw new InvalidDataException("Invalid SPC sequence image.");
        int Word(int p) => p >= 0 && p + 1 < ram.Length ? BinaryPrimitives.ReadUInt16BigEndian(ram.AsSpan(p, 2))
            : throw new InvalidDataException("Sequence operand crosses SPC memory.");
        var voices = new List<MusicVoice>();
        for (int voice = 0; voice < 8; voice++)
        {
            int pc = Word(header + voice * 2);
            if (pc == 0)
                continue;
            long ticks = 0;
            int attributes = 0;
            var repeats = new byte[4];
            var visited = new Dictionary<(int, int, uint), long>();
            var tempos = new List<MusicTempo>();
            long? firstNote = null;
            bool finished = false;
            byte Next() => pc >= header && pc < 65536 ? ram[pc++] : throw new InvalidDataException("Music cursor outside resource memory.");
            for (int budget = 0; budget < 300000; budget++)
            {
                int site = pc;
                byte op = Next();
                if (op >= 0x20)
                {
                    uint counters = BinaryPrimitives.ReadUInt32LittleEndian(repeats);
                    // Native control-flow/rhythm recurrence. Timbre and DSP phase
                    // are deliberately not mistaken for additional song cycles.
                    var key = (site, attributes & 0x30, counters);
                    if (visited.TryGetValue(key, out long start))
                    {
                        if (ticks <= start)
                            throw new InvalidDataException("Zero-time music cycle.");
                        voices.Add(new(voice, start, ticks - start, ticks, firstNote, tempos));
                        finished = true;
                        break;
                    }
                    visited.Add(key, ticks);
                    int length = 192 >> (7 - (op >> 5));
                    if ((attributes & 0x10) != 0)
                    {
                        length = length < 128 && length % 2 == 0 ? length * 3 / 2 : 0;
                        attributes &= ~0x10;
                    }
                    else if ((attributes & 0x20) != 0)
                        length = length * 2 / 3;
                    if (length == 0)
                        throw new InvalidDataException("Invalid note duration.");
                    if ((op & 31) != 0)
                        firstNote ??= ticks;
                    ticks = checked(ticks + length);
                }
                else
                    switch (op)
                    {
                        case 0:
                            attributes ^= 0x20;
                            break;
                        case 1:
                            attributes ^= 0x40;
                            break;
                        case 2:
                            attributes |= 0x10;
                            break;
                        case 3:
                            attributes ^= 8;
                            break;
                        case 4:
                            attributes = (attributes & ~0x68) | Next();
                            break;
                        case 5:
                            int tempo = Word(pc);
                            pc += 2;
                            if (tempo == 0)
                                throw new InvalidDataException("Zero music tempo.");
                            tempos.Add(new(ticks, tempo, voice));
                            break;
                        case 9:
                            attributes = (attributes & ~7) | (Next() & 7);
                            break;
                        case >= 0xE and <= 0x11:
                        {
                            int slot = op - 0xE, count = Next(), destination = Word(pc);
                            pc += 2;
                            if (repeats[slot] == 0)
                            {
                                repeats[slot] = (byte) count;
                                pc = destination;
                            }
                            else if (--repeats[slot] != 0)
                                pc = destination;
                            break;
                        }
                        case >= 0x12 and <= 0x15:
                        {
                            int slot = op - 0x12, flags = Next(), destination = Word(pc);
                            pc += 2;
                            if (repeats[slot] == 1)
                            {
                                repeats[slot] = 0;
                                attributes = (attributes & ~0x68) | flags;
                                pc = destination;
                            }
                            break;
                        }
                        case 0x16:
                            pc = Word(pc);
                            break;
                        case 0x17:
                            voices.Add(new(voice, ticks, 0, ticks, firstNote, tempos));
                            finished = true;
                            break;
                        case 0x1A:
                        case 0x1B:
                            Next();
                            Next();
                            break;
                        case 0x1E:
                        case 0x1F:
                            // All supported drivers prefetch an operand for commands
                            // $04..$1F, even these handlers that immediately return.
                            Next();
                            break;
                        default:
                            Next();
                            break; // Fixed one-byte controller operands $06..$1D.
                    }
                if (finished)
                    break;
            }
            if (!finished)
                throw new InvalidDataException("Music event budget exceeded.");
        }
        bool silent = voices.All(v => v.FirstNoteTick == null);
        long intro = voices.Count == 0 ? 0 : voices.Max(v => v.IntroTicks);
        long period = 0;
        foreach (var voice in voices.Where(v => v.PeriodTicks > 0 && v.FirstNoteTick != null))
            period = period == 0 ? voice.PeriodTicks : checked(period / Gcd(period, voice.PeriodTicks) * voice.PeriodTicks);
        if (period > 10000000)
            throw new InvalidDataException("Compound music cycle exceeds analysis limit.");
        long end = period > 0 ? checked(intro + period) : intro;
        var changes = new List<MusicTempo>();
        foreach (var voice in voices)
            foreach (var change in voice.Tempos)
            {
                changes.Add(change);
                if (voice.PeriodTicks > 0 && change.Tick >= voice.IntroTicks && change.Tick < voice.EndTicks)
                    for (long tick = change.Tick + voice.PeriodTicks; tick < end; tick += voice.PeriodTicks)
                        changes.Add(change with
                        {
                            Tick = tick
                        });
            }
        // Header entries 0..7 initialize SPC channels 7..0. The native update
        // visits channels 7..0, so the LAST header entry wins a same-tick write.
        var ordered = changes.OrderBy(t => t.Tick).ThenBy(t => t.Voice)
            .GroupBy(t => t.Tick).Select(g => g.Last()).ToArray();
        return new(sequence, silent, intro, period, end, voices.Where(v => v.FirstNoteTick != null)
            .Select(v => v.FirstNoteTick!.Value).DefaultIfEmpty(0).Min(), voices, ordered,
            silent ? "silent" : period > 0 ? "looping" : "finite");
    }
    static long Gcd(long a, long b)
    {
        while (b != 0)
            (a, b) = (b, a % b);
        return a;
    }
}
