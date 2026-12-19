using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

internal static class BossSnapshot
{
    // Exercise both readers on the same live state, then drive the named save forward.
    internal static T Restore<T>(T body)
    {
        byte[] legacy = Write(body, named: false);
        T positional = Read<T>(legacy, named: false);
        T restored = Read<T>(Write(body, named: true), named: true);
        Assert.Equal(legacy, Write(positional, named: false));
        Assert.Equal(legacy, Write(restored, named: false));
        Assert.NotSame(body, restored);
        return restored;
    }

    internal static T Restore<T>(T body, bool named) where T : class
    {
        var restored = Read<T>(Write(body, named), named);
        Assert.NotSame(body, restored);
        return restored;
    }

    private static byte[] Write<T>(T body, bool named)
    {
        using var data = new MemoryStream();
        using var writer = new EngineBinarySerializer(data);
        if (named)
            writer.WriteSnapshotHeader();
        writer.WriteObject(body);
        writer.WriteInt(0x78563412);
        return data.ToArray();
    }

    private static T Read<T>(byte[] data, bool named)
    {
        using var stream = new MemoryStream(data);
        using var reader = new EngineBinarySerializer(stream);
        Assert.Equal(named, reader.ReadSnapshotHeader());
        var body = Assert.IsType<T>(reader.ReadObject());
        reader.Resolve();
        Assert.Equal(0x78563412, reader.ReadInt());
        Assert.Equal(stream.Length, stream.Position);
        return body;
    }
}
