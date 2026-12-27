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
    public const string PowerOnMovieSha256 = "4284ddfa18a9059375a9d37cc7da4d8ea7477bba942af43ee8b3e1f8607c196f";

    private readonly FileStream capture;
    public DemoMovie Movie { get; }
    public byte[] Ram { get; } = new byte[8192];
    public int Frame { get; private set; } = -1;
    public Keys Input => Frame > 0 ? Movie[Frame - 1] : Keys.NONE;
    public ushort Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(Ram.AsSpan(address));

    public static int Joy(Keys keys) =>
        (keys.HasJump() ? 0x8000 : 0) | (keys.HasShot() ? 0x4000 : 0) |
        (keys.HasSelect() ? 0x2000 : 0) | (keys.HasStart() ? 0x1000 : 0) |
        (keys.HasUp() ? 0x800 : 0) | (keys.HasDown() ? 0x400 : 0) |
        (keys.HasLeft() ? 0x200 : 0) | (keys.HasRight() ? 0x100 : 0) |
        (keys.HasDash() ? 0x80 : 0) | (keys.HasWeapon() ? 0x40 : 0) |
        (keys.HasLeftWeaponSwitch() ? 0x20 : 0) | (keys.HasRightWeaponSwitch() ? 0x10 : 0);

    private X2OpeningCapture(DemoMovie movie, FileStream capture)
    {
        Movie = movie;
        this.capture = capture;
    }

    public static X2OpeningCapture OpenPowerOn(string movieSha256)
    {
        using var receipts = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(
            AppContext.BaseDirectory, "Fixtures", "movie-wram-receipts.json")));
        var receipt = Assert.Single(receipts.RootElement.GetProperty("movies").EnumerateArray(),
            row => row.GetProperty("movieSha256").GetString() == movieSha256);
        Assert.Equal("x2", receipt.GetProperty("game").GetString());
        Assert.False(receipt.GetProperty("startsFromSavestate").GetBoolean());
        Assert.Equal(7600, receipt.GetProperty("inputs").GetInt32());
        Assert.Equal(7601, receipt.GetProperty("states").GetInt32());
        return Open(receipt.GetProperty("core").GetString()!,
            receipt.GetProperty("romSha1").GetString()!,
            (movieSha256, receipt.GetProperty("sceneSha256").GetString()!),
            receipt.GetProperty("emuVersion").GetString()!);
    }

    public static X2OpeningCapture Open(string core, string revision,
        (string Movie, string Scene)? expectedHashes = null, string? expectedVersion = null)
    {
        string directory = Environment.GetEnvironmentVariable(Root)!;
        using var metadata = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(directory, "metadata.json")));
        var root = metadata.RootElement;
        var scene = root.GetProperty("scene_memory");
        using var source = File.OpenRead(Path.Combine(directory, "source.bk2"));
        byte[] movieHash = SHA256.HashData(source);
        Assert.Equal(Convert.FromHexString(root.GetProperty("movie_sha256").GetString()!), movieHash);
        if (expectedHashes is { } expectedMovie)
            Assert.Equal(Convert.FromHexString(expectedMovie.Movie), movieHash);
        source.Position = 0;
        var movie = Bk2MovieFile.Read(source);
        Assert.Equal(DemoSource.BizHawk, movie.Source);
        Assert.Equal(DemoStart.PowerOn, movie.Start);
        Assert.Equal(core, movie.Core);
        if (expectedVersion != null)
            Assert.Equal(expectedVersion, movie.Headers["emuVersion"]);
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
            byte[] sceneHash = SHA256.HashData(capture);
            Assert.Equal(Convert.FromHexString(scene.GetProperty("sha256").GetString()!), sceneHash);
            if (expectedHashes is { } expectedScene)
                Assert.Equal(Convert.FromHexString(expectedScene.Scene), sceneHash);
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
