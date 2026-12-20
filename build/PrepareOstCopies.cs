using System;
using System.IO;
using System.Linq;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

// Operates on a copy in obj. Neither an incremental build nor a hard-linked
// output may change the authored source or the files used by another host.
public sealed class PrepareOstCopies : Task
{
    [Required] public ITaskItem[] Tracks { get; set; }
    [Required] public string Cache { get; set; }
    [Output] public ITaskItem[] Prepared { get; set; }

    public override bool Execute()
    {
        Prepared = Tracks.Select(Prepare).ToArray();
        return true;
    }

    private ITaskItem Prepare(ITaskItem track)
    {
        var input = track.GetMetadata("FullPath");
        var data = File.ReadAllBytes(input);
        int start, end;
        if (!FindCover(data, out start, out end))
            return track;

        var copy = new byte[data.Length - (end - start)];
        Buffer.BlockCopy(data, 0, copy, 0, start);
        Buffer.BlockCopy(data, end, copy, start, data.Length - end);
        int size = ReadSize(data, 6) - (end - start);
        for (int i = 9; i >= 6; i--, size >>= 7)
            copy[i] = (byte)(size & 127);

        Directory.CreateDirectory(Cache);
        var output = Path.GetFullPath(Path.Combine(Cache, Path.GetFileName(input)));
        if (string.Equals(output, input, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("OST cache overlaps the source.");
        if (!File.Exists(output) || !File.ReadAllBytes(output).SequenceEqual(copy))
        {
            string temp = output + "." + Guid.NewGuid().ToString("N");
            try
            {
                File.WriteAllBytes(temp, copy);
                if (File.Exists(output))
                    File.Replace(temp, output, null);
                else
                    File.Move(temp, output);
            }
            finally { File.Delete(temp); }
        }
        return new TaskItem(track) { ItemSpec = output };
    }

    // The shipped OST uses plain ID3v2.4 tags. Keep every text frame, padding
    // and MPEG byte. Pass unfamiliar, flagged, malformed or multi-picture tags
    // through unchanged instead of attempting a general tag conversion.
    private static bool FindCover(byte[] data, out int start, out int end)
    {
        start = end = 0;
        if (data.Length < 10 || data[0] != 'I' || data[1] != 'D' || data[2] != '3' ||
            data[3] != 4 || data[4] != 0 || data[5] != 0)
            return false;
        int limit = ReadSize(data, 6) + 10;
        if (limit < 10 || limit >= data.Length)
            return false;
        int p = 10;
        while (p < limit && data[p] != 0)
        {
            if (limit - p < 10 || data[p + 8] != 0 || data[p + 9] != 0)
                return false;
            int size = ReadSize(data, p + 4);
            if (size <= 0 || size > limit - p - 10)
                return false;
            if (data[p] == 'A' && data[p + 1] == 'P' && data[p + 2] == 'I' && data[p + 3] == 'C')
            {
                if (start != 0)
                    return false;
                start = p;
                end = p + 10 + size;
            }
            p += 10 + size;
        }
        while (p < limit)
            if (data[p++] != 0)
                return false;
        return start != 0;
    }

    private static int ReadSize(byte[] data, int p)
    {
        int value = 0;
        for (int i = p; i < p + 4; i++)
        {
            if (data[i] > 127)
                return -1;
            value = (value << 7) | data[i];
        }
        return value;
    }
}
