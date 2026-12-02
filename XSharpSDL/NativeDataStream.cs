using System.Runtime.InteropServices;
using XSharp.Graphics;

namespace XSharp.Rendering;

public sealed unsafe class NativeDataStream : DataStream
{
    private readonly IntPtr pointer;
    private readonly UnmanagedMemoryStream stream;

    public NativeDataStream(IntPtr pointer, int length, bool canRead, bool canWrite)
    {
        if (!canRead && !canWrite)
            throw new ArgumentException("The stream must allow reading or writing.");
        this.pointer = pointer;
        stream = new UnmanagedMemoryStream((byte*) pointer, length, length,
            canRead ? canWrite ? FileAccess.ReadWrite : FileAccess.Read : FileAccess.Write);
    }

    public override bool CanRead => stream.CanRead;
    public override bool CanWrite => stream.CanWrite;
    public override bool CanSeek => stream.CanSeek;
    public override long Length => stream.Length;
    public override long Position
    {
        get => stream.Position; set => stream.Position = value;
    }
    public override IntPtr DataPointer => pointer;
    public override IntPtr PositionPointer => (IntPtr) stream.PositionPointer;
    public override long RemainingLength => Length - Position;
    public override void Flush()
    {
        stream.Flush();
    }

    public override long Seek(long offset, SeekOrigin origin)
    {
        return stream.Seek(offset, origin);
    }

    public override void SetLength(long value)
    {
        stream.SetLength(value);
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        return stream.Read(buffer, offset, count);
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        stream.Write(buffer, offset, count);
    }

    public override T Read<T>()
    {
        T value = default;
        stream.ReadExactly(MemoryMarshal.AsBytes(MemoryMarshal.CreateSpan(ref value, 1)));
        return value;
    }
    public override void Write<T>(T value)
    {
        stream.Write(MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref value, 1)));
    }

    public override void Read(IntPtr buffer, int offset, int count)
    {
        stream.ReadExactly(new Span<byte>((byte*) buffer + offset, count));
    }

    public override void Write(IntPtr buffer, int offset, int count)
    {
        stream.Write(new ReadOnlySpan<byte>((byte*) buffer + offset, count));
    }

    public override T[] ReadRange<T>(int count)
    {
        var result = new T[count];
        stream.ReadExactly(MemoryMarshal.AsBytes(result.AsSpan()));
        return result;
    }
    public override int ReadRange<T>(T[] buffer, int offset, int count)
    {
        var bytes = MemoryMarshal.AsBytes(buffer.AsSpan(offset, count));
        stream.ReadExactly(bytes);
        return bytes.Length;
    }
    public override void WriteRange(IntPtr source, long count)
    {
        if (count > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(count));
        Write(source, 0, checked((int) count));
    }
    public override void WriteRange<T>(T[] data, int offset, int count)
    {
        stream.Write(MemoryMarshal.AsBytes(data.AsSpan(offset, count)));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            stream.Dispose();
        base.Dispose(disposing);
    }
}
