using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

/// <summary>
/// Streams the external observation rows in order. The initial row precedes
/// the first BK2 input. No timing or input is derived from captured RAM.
/// </summary>
internal sealed class X2OpeningCapture : IDisposable
{
    public const string Root = "XSHARP_TEST_X2_OPENING";

    private readonly FileStream capture;
    public DemoMovie Movie { get; }
    public byte[] Ram { get; } = new byte[8192];
    public int Frame { get; private set; } = -1;
    public Keys Input => Frame > 0 ? Movie[Frame - 1] : Keys.NONE;
    public ushort Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(Ram.AsSpan(address));

    private X2OpeningCapture(DemoMovie movie, FileStream capture)
    {
        Movie = movie;
        this.capture = capture;
    }

    public static X2OpeningCapture Open(string core, string revision)
    {
        string directory = Environment.GetEnvironmentVariable(Root)!;
        using var metadata = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(directory, "metadata.json")));
        var root = metadata.RootElement;
        var scene = root.GetProperty("scene_memory");
        using var source = File.OpenRead(Path.Combine(directory, "source.bk2"));
        Assert.Equal(Convert.FromHexString(root.GetProperty("movie_sha256").GetString()!), SHA256.HashData(source));
        source.Position = 0;
        var movie = Bk2MovieFile.Read(source);
        Assert.Equal(DemoSource.BizHawk, movie.Source);
        Assert.Equal(DemoStart.PowerOn, movie.Start);
        Assert.Equal(core, movie.Core);
        Assert.Equal(revision, movie.Headers["SHA1"]);
        Assert.Equal("x2-usa-low-wram-v1", scene.GetProperty("layout").GetString());
        Assert.Equal(0, scene.GetProperty("first_frame").GetInt32());
        Assert.Equal(movie.FrameCount + 1, scene.GetProperty("frame_count").GetInt32());

        var capture = File.OpenRead(Path.Combine(directory, "scene-memory.bin"));
        try
        {
            var reader = new X2OpeningCapture(movie, capture);
            Assert.Equal(reader.Ram.Length, scene.GetProperty("bytes_per_frame").GetInt32());
            Assert.Equal((movie.FrameCount + 1L) * reader.Ram.Length, capture.Length);
            Assert.Equal(Convert.FromHexString(scene.GetProperty("sha256").GetString()!), SHA256.HashData(capture));
            capture.Position = 0;
            return reader;
        }
        catch
        {
            capture.Dispose();
            throw;
        }
    }

    public bool ReadNext()
    {
        if (Frame >= Movie.FrameCount)
            return false;
        capture.ReadExactly(Ram);
        Frame++;
        return true;
    }

    public void Dispose() => capture.Dispose();
}
