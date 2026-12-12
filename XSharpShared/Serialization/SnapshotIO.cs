using System;
using System.IO;

namespace XSharp.Serialization;

public static class SnapshotIO
{
    public static void Restore(ReadOnlyMemory<byte> state, Func<byte[]> capture, Action<ReadOnlyMemory<byte>> restore)
    {
        byte[] rollback = capture();
        try { restore(state); }
        catch (Exception original)
        {
            try { restore(rollback); }
            catch (Exception recovery)
            {
                throw new AggregateException("Snapshot restoration and rollback both failed.", original, recovery);
            }
            throw;
        }
    }

    public static void Save(string path, Action<Stream> write)
    {
        string fullPath = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
        string temporary = fullPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = File.Create(temporary))
            {
                write(stream);
                stream.Flush(true);
            }
            File.Move(temporary, fullPath, true);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }
}
