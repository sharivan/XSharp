using System.Security.Cryptography;
namespace XSharp.Tools.Audio;

public sealed partial record AudioRom(string Game, string Sha1, byte[] Image, int EnqueueOffset, int WriteIndex, int ReadIndex, int Queue)
{
    static readonly Dictionary<string, string> Revisions = new(StringComparer.OrdinalIgnoreCase)
    {
        ["449A00631208FBCC8D58209E66D0D488674B7FB1"] = "x1",
        ["C65216760BA99178100A10D98457CF11496C2097"] = "x1",
        ["637079014421563283CDED6AEAA0604597B2E33C"] = "x2",
        ["B226F7EC59283B05C1E276E2F433893F45027CAC"] = "x3"
    };
    public static AudioRom Read(byte[] file)
    {
        byte[] image = file.Length % 32768 == 512 ? file[512..] : (byte[]) file.Clone();
        string hash = Convert.ToHexString(SHA1.HashData(image));
        if (!Revisions.TryGetValue(hash, out var game))
            throw new InvalidDataException($"Unsupported ROM SHA1 {hash}.");
        int offset = FindQueueRoutine(image);
        int write = image[offset + 10] | image[offset + 11] << 8;
        int queue = image[offset + 13] | image[offset + 14] << 8;
        if (write >= 0x2000 || queue >= 0x2000 || queue + 0x31 != write)
            throw new InvalidDataException("Unexpected sound queue layout.");
        return new(game, hash, image, offset, write, write + 1, queue);
    }
    public static int FindQueueRoutine(ReadOnlySpan<byte> image)
    {
        ReadOnlySpan<byte> prefix = [0xDA, 0x5A, 0x08, 0xE2, 0x10, 0xA0, 0, 0xE2, 0x31, 0xAE];
        int found = -1;
        for (int p = 0; p <= image.Length - 31; p++)
        {
            if (!image.Slice(p, 10).SequenceEqual(prefix))
                continue;
            if (image[p + 12] != 0x9D || image[p + 15] != 0x98 || image[p + 16] != 0x9D || !image.Slice(p + 19, 5).SequenceEqual(new byte[] { 0xE8, 0xE8, 0x8A, 0x29, 0x1E }) || image[p + 24] != 0x8D || !image.Slice(p + 27, 4).SequenceEqual(new byte[] { 0x28, 0x7A, 0xFA, 0x6B }))
                continue;
            if (image[p + 10] != image[p + 25] || image[p + 11] != image[p + 26] || (image[p + 13] | image[p + 14] << 8) + 1 != (image[p + 17] | image[p + 18] << 8))
                continue;
            if (found >= 0)
                throw new InvalidDataException("Ambiguous sound queue signature.");
            found = p;
        }
        return found >= 0 ? found : throw new InvalidDataException("Native sound queue routine not found.");
    }
    public byte[] HarnessImage(byte? song, byte[]? extraBanks = null)
    {

        var result = (byte[]) Image.Clone();
        int Find(string hex)
        {
            int at = Image.AsSpan(0, 0x8000).IndexOf(Convert.FromHexString(hex));
            return at >= 0 ? at : throw new InvalidDataException("Audio bootstrap signature absent.");
        }
        int init = Find("A200A9");
        int task = BitConverter.ToUInt16(Image, init + 3) & 0x7FFF;
        int upload = Find("8402C23029FF0085000A6500AA");
        int music = Find("E230A8B9");
        int wait = Find("DA5A08C220E210A90201");
        if (task + 64 >= upload || Image[task] != 0xA0)
            throw new InvalidDataException("Unexpected bootstrap bounds.");
        var code = new List<byte>();
        void Emit(params byte[] b) => code.AddRange(b);
        void Call(int offset) => Emit(0x20, (byte) offset, (byte) ((offset >> 8) | 0x80));
        Emit(0xE2, 0x30, 0xA9, 0, 0xA0, 0);
        Call(upload);
        Emit(0xA9, 1, 0xA0, 0xF9);
        Call(upload);
        Emit(0xA9, 2, 0xA0, 0xF9);
        Call(upload);
        foreach (byte bank in extraBanks ?? Array.Empty<byte>())
        {
            ValidateBank(bank, upload);
            Emit(0xA9, bank, 0xA0, 0xF9);
            Call(upload);
        }
        if (song.HasValue)
        {
            if (song.Value < 16 || song.Value > (Game == "x1" ? 48 : 49))
                throw new ArgumentOutOfRangeException(nameof(song));
            Emit(0xA9, song.Value);
            Call(music);
        }
        Call(wait);
        Emit(0x80, 0xFB);
        if (code.Count > upload - task || code.Count > 128)
            throw new InvalidDataException("Bootstrap too large.");
        code.ToArray().CopyTo(result, task);
        return result;
    }
    void ValidateBank(byte bank, int upload)
    {
        ReadBank(bank, upload);
    }

    public IReadOnlyList<AudioBankBlock> ReadBank(byte bank, int? uploadOffset = null)
    {
        int upload = uploadOffset ?? Image.AsSpan(0, 0x8000).IndexOf(Convert.FromHexString("8402C23029FF0085000A6500AA"));
        if (upload < 0)
            throw new InvalidDataException("SPC uploader signature absent.");
        int directory = Image[upload + 14] | Image[upload + 15] << 8 | Image[upload + 16] << 16;
        int Offset(int a) => ((a & 0x7F0000) >> 1) | (a & 0x7FFF);
        int p = Offset(directory) + bank * 3;
        if (p + 3 > Image.Length)
            throw new InvalidDataException("Bank directory out of bounds.");
        // The uploader adds the relative bank byte to its directory bank. Both
        // $09 and $89 are LoROM aliases; mask after the 8-bit bank addition.
        int block = (((directory >> 16) + Image[p + 2]) & 0x7F) * 32768 + (BitConverter.ToUInt16(Image, p) & 32767);
        var blocks = new List<AudioBankBlock>();
        for (int i = 0; i < 128; i++)
        {
            if (block < 0 || block + 4 > Image.Length)
                break;
            int n = BitConverter.ToUInt16(Image, block), target = BitConverter.ToUInt16(Image, block + 2);
            block += 4;
            if (n == 0 && blocks.Count > 0)
                return blocks;
            if (n == 0)
                break;
            if (n + target > 65536 || block + n > Image.Length)
                break;
            blocks.Add(new(target, block, Image.AsSpan(block, n).ToArray()));
            block += n;
        }
        throw new InvalidDataException($"Invalid SPC bank {bank:X2}.");
    }
    public void Enqueue(SnesCore core, byte command, byte parameter = 0)
    {
        int index = core.ReadRam(WriteIndex) & 0x1E;
        core.WriteRam(Queue + index, command);
        core.WriteRam(Queue + index + 1, parameter);
        core.WriteRam(WriteIndex, (byte) ((index + 2) & 0x1E));
    }
}

public sealed record AudioBankBlock(int Target, int FileOffset, byte[] Data);
