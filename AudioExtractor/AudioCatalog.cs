namespace XSharp.Tools.Audio;

public sealed record AudioSong(int Id, int Sequence, int[] Banks)
{
    /// <summary>Static uploads into a quiet baseline, before optional overrides and the sequence.</summary>
    public IEnumerable<byte> CaptureBanks(string game)
    {
        // X3 $22 never reloads the instrument at SPC $39B4/$3AD6/$B240.
        // Both routes ($17 Doppler I and $2C Vile) leave it resident.
        // Keep Banks itself equal to the ROM preset for catalog and SFX use.
        if (game == "x3" && Id == 0x22) yield return 0x51;
        foreach (int bank in Banks) yield return checked((byte)bank);
    }
}
public sealed record AudioEffectContext(string Name, int[] Banks, int[] Ids)
{
    /// <summary>Other native presets with exactly the same ordered resource uploads.</summary>
    public string[] Aliases { get; init; } = [];
}
public sealed record NativeAudioCatalog(string Game, string RomSha1, int EffectDirectory, int EffectCommandLimit,
    AudioSong[] Songs, AudioEffectContext[] EffectContexts, string Scope);

public sealed partial record AudioRom
{
    /// <summary>
    /// Enumerates the native song presets and effect overlays of the supported
    /// revisions. Contexts retain bank order because uploads can replace samples
    /// and effect programs; equal command numbers need not mean equal sounds.
    /// </summary>
    public NativeAudioCatalog Catalog()
    {
        int music = Image.AsSpan(0, 0x8000).IndexOf(Convert.FromHexString("E230A8B9"));
        if (music < 0)
            throw new InvalidDataException("Music dispatcher signature absent.");
        // The original task supplies DB=$86. Absolute-indexed operands below
        // address that bank, not the CPU program bank or the SPC bank directory.
        int map = 0x30000 + (BitConverter.ToUInt16(Image, music + 4) & 0x7FFF);
        int presets = 0x30000 + (BitConverter.ToUInt16(Image, music + 8) & 0x7FFF);
        var songs = new List<AudioSong>();
        for (int id = 16; id <= (Game == "x1" ? 48 : 49); id++)
        {
            int p = presets + Image[map + id];
            byte sequence = Image[p++];
            var banks = new List<byte>();
            while (p < Image.Length && Image[p] != 255 && banks.Count < 16)
                banks.Add(Image[p++]);
            if (p >= Image.Length || Image[p] != 255)
                throw new InvalidDataException("Unterminated native song preset.");
            foreach (byte bank in banks)
                ReadBank(bank);
            songs.Add(new(id, sequence, banks.Select(b => (int) b).ToArray()));
        }

        var common = ReadBank(1).First();
        int effectDirectory = common.Target;
        int limit = common.Data[0];
        if (limit < 2 || common.Data.Length < 2 + limit * 2)
            throw new InvalidDataException("Invalid native effect directory.");
        var contexts = new List<AudioEffectContext>();
        var seen = new Dictionary<string, int>();
        void AddContext(string name, byte[] banks)
        {
            string key = Convert.ToHexString(banks);
            if (seen.TryGetValue(key, out int canonical))
            {
                contexts[canonical] = contexts[canonical] with
                {
                    Aliases = [.. contexts[canonical].Aliases, name]
                };
                return;
            }
            seen.Add(key, contexts.Count);
            byte[] ram = new byte[65536];
            foreach (byte bank in new byte[] { 0, 1, 2 }.Concat(banks))
                foreach (var block in ReadBank(bank))
                    block.Data.CopyTo(ram, block.Target);
            var ids = Enumerable.Range(1, limit - 1).Where(id =>
                ram[effectDirectory + 2 + id * 2] != 0 || ram[effectDirectory + 3 + id * 2] != 0)
                .Select(id => (byte) id).ToArray();
            contexts.Add(new(name, banks.Select(b => (int) b).ToArray(), ids.Select(id => (int) id).ToArray()));
        }
        AddContext("Common", []);
        foreach (var song in songs)
            AddContext($"Song-{song.Id:X2}", song.Banks.Select(b => (byte) b).ToArray());

        // X2/X3 also load stage-specific effect scripts independently of music.
        // These banks replace the tail of the common pointer table and upload
        // programs at $3400. Enumerate every such native directory entry, even
        // overlays absent from the song presets (e.g. X2 $61..$63).
        if (Game != "x1")
        {
            byte[] instruments = songs.First(s => s.Id == 0x12).Banks.Where(b => b < 0x57).Select(b => (byte) b).ToArray();
            int last = Game == "x2" ? 0x63 : 0x61;
            for (byte bank = 0x57; bank <= last; bank++)
                AddContext($"Overlay-{bank:X2}", instruments.Append(bank).ToArray());
        }
        return new(Game, Sha1, effectDirectory, limit, songs.ToArray(), contexts.ToArray(),
            "Native song presets, common non-null effect commands and every reviewed stage effect overlay; rendered clips remain bounded recordings, not detected loops or hardware parity certification.");
    }
}
