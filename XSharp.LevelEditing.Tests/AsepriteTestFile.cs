using System.IO.Compression;
using System.Text;

namespace XSharp.LevelEditing.Tests;

/// <summary>Small independent binary fixtures. Positions, sizes and linked frame numbers are explicit in the tests.</summary>
internal static class AsepriteTestFile
{
    public static byte[] Sprite(int width, int height, int depth, params byte[][] frames) => Block(w =>
    {
        w.Write((ushort) 0xA5E0);
        w.Write((ushort) frames.Length);
        w.Write((ushort) width);
        w.Write((ushort) height);
        w.Write((ushort) depth);
        w.Write(3);
        w.Write((ushort) 100);
        w.Write(new byte[108]);
        foreach (var frame in frames)
            w.Write(frame);
    });

    public static byte[] Frame(int duration, params byte[][] chunks) => Block(w =>
    {
        w.Write((ushort) 0xF1FA);
        w.Write((ushort) chunks.Length);
        w.Write((ushort) duration);
        w.Write((ushort) 0);
        w.Write(chunks.Length);
        foreach (var chunk in chunks)
            w.Write(chunk);
    });

    public static byte[] Layer(string name = "Layer", int flags = 1, int type = 0, int depth = 0, int opacity = 255, int blend = 0)
        => Chunk(0x2004, w =>
        {
            w.Write((ushort) flags);
            w.Write((ushort) type);
            w.Write((ushort) depth);
            w.Write(0);
            w.Write((ushort) blend);
            w.Write((byte) opacity);
            w.Write(new byte[3]);
            Text(w, name);
            if (type == 2)
                w.Write(0);
        });

    public static byte[] Cel(int layer, int width, int height, byte[] pixels, bool compressed = false,
        int x = 0, int y = 0, int opacity = 255, int z = 0) => Chunk(0x2005, w =>
    {
        CelHeader(w, layer, x, y, opacity, compressed ? 2 : 0, z);
        w.Write((ushort) width);
        w.Write((ushort) height);
        if (compressed)
        {
            using var zip = new ZLibStream(w.BaseStream, CompressionLevel.Fastest, leaveOpen: true);
            zip.Write(pixels);
        }
        else
            w.Write(pixels);
    });

    public static byte[] Linked(int layer, int frame, int x = 0, int y = 0, int opacity = 255, int z = 0) => Chunk(0x2005, w =>
    {
        CelHeader(w, layer, x, y, opacity, 1, z);
        w.Write((ushort) frame);
    });

    private static void CelHeader(BinaryWriter w, int layer, int x, int y, int opacity, int type, int z)
    {
        w.Write((ushort) layer);
        w.Write((short) x);
        w.Write((short) y);
        w.Write((byte) opacity);
        w.Write((ushort) type);
        w.Write((short) z);
        w.Write(new byte[5]);
    }

    public static byte[] Tags(params (string Name, int From, int To, int Direction, int Repeat)[] tags)
        => Chunk(0x2018, w =>
        {
            w.Write((ushort) tags.Length);
            w.Write(new byte[8]);
            foreach (var tag in tags)
            {
                w.Write((ushort) tag.From);
                w.Write((ushort) tag.To);
                w.Write((byte) tag.Direction);
                w.Write((ushort) tag.Repeat);
                w.Write(new byte[10]);
                Text(w, tag.Name);
            }
        });

    public static byte[] Pivot(string name, params (int Frame, int X, int Y, int Width, int Height, int PivotX, int PivotY)[] keys)
        => Chunk(0x2022, w =>
        {
            w.Write(keys.Length);
            w.Write(2);
            w.Write(0);
            Text(w, name);
            foreach (var key in keys)
            {
                w.Write(key.Frame);
                w.Write(key.X);
                w.Write(key.Y);
                w.Write(key.Width);
                w.Write(key.Height);
                w.Write(key.PivotX);
                w.Write(key.PivotY);
            }
        });

    public static byte[] Chunk(int type, Action<BinaryWriter> write) => Block(w =>
    {
        w.Write((ushort) type);
        write(w);
    });

    private static void Text(BinaryWriter w, string value)
    {
        var bytes = Encoding.UTF8.GetBytes(value);
        w.Write((ushort) bytes.Length);
        w.Write(bytes);
    }

    private static byte[] Block(Action<BinaryWriter> write)
    {
        using var data = new MemoryStream();
        using var w = new BinaryWriter(data);
        w.Write(0);
        write(w);
        data.Position = 0;
        w.Write((int) data.Length);
        return data.ToArray();
    }
}
