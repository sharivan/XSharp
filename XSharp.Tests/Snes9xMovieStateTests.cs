using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;

using Xunit;

namespace XSharp.Tests;

public class Snes9xMovieStateTests
{
    private const string X1Usa = "449A00631208FBCC8D58209E66D0D488674B7FB1";
    private const int Flags = 0x1BE1;
    private const int Data = 0x36B6;

    private static DemoMovie Import(byte[] compressed, string core = "Snes9x", string sha = X1Usa)
    {
        using var memory = new MemoryStream();
        using (var archive = new ZipArchive(memory, ZipArchiveMode.Create, true))
        {
            void Write(string name, string text)
            {
                using var stream = archive.CreateEntry(name).Open();
                stream.Write(Encoding.UTF8.GetBytes(text));
            }

            Write("Header.txt", $"MovieVersion BizHawk v2.0.0\nPlatform SNES\nCore {core}\nSHA1 {sha}\nStartsFromSavestate True\n");
            Write("Input Log.txt", "[Input]\nLogKey:#Reset|Power|#P1 B|\n|..|B|\n[/Input]\n");
            using var entry = archive.CreateEntry("Core.bin.zst").Open();
            entry.Write(compressed);
        }
        memory.Position = 0;
        return Bk2MovieFile.Read(memory);
    }

    // Three 4 KiB pages straddle the 8 KiB window. The invisible page is
    // flagged dirty but contributes no payload. No game data is required.
    private static byte[] State(int previous, out byte[] ram)
    {
        var state = new byte[Data + (previous + 3) * 4096 + 165];
        "ActivatedWaterboxHost_v1"u8.CopyTo(state);
        "ElfLoader"u8.CopyTo(state.AsSpan(0x9F));
        Convert.FromHexString("B2DF5E15A1C8C6B84E1C370DF0BCB298F78D3EA87FDABA551488C31A65ECA7FA").CopyTo(state, 0xA8);
        "ActivatedMemoryBlock"u8.CopyTo(state.AsSpan(0xC8));
        Convert.FromHexString("9BDDE5672C185B2F1ABBB1531CB54587D4AB00618A181840847F58D70362F955").CopyTo(state, 0xDC);
        BinaryPrimitives.WriteInt64LittleEndian(state.AsSpan(0xFC), 0x36F00000000);
        BinaryPrimitives.WriteInt64LittleEndian(state.AsSpan(0x104), 0x1AD5000);
        state.AsSpan(0x10C + 0x317, 0x443 - 0x317).Fill(2);
        state.AsSpan(Flags + 0x317, previous + 1).Fill(1);
        state.AsSpan(Flags + 0x440, 3).Fill(1);
        "GuestThreadSet"u8.CopyTo(state.AsSpan(^165));
        "GuestThreadSet"u8.CopyTo(state.AsSpan(^87));
        ram = new byte[8192];
        new Random(470).NextBytes(ram);
        ram[0x1F7A] = 8;
        ram[0xBA9] = 2;
        ram[0xBAA] = 0;
        ram[0x1F9A] = 16;
        ram.CopyTo(state, Data + previous * 4096 + 0x88C);
        return state;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(12)]
    [InlineData(13)]
    [InlineData(28)]
    public void DirtyPagesBeforeRamMoveThePayloadWithoutChangingPlayerState(int previous)
    {
        var data = State(previous, out var ram);
        using var codec = new ZstdSharp.Compressor();
        var movie = Import(codec.Wrap(data).ToArray());
        Assert.Equal(DemoSource.BizHawk, movie.Source);
        Assert.Equal(DemoStart.CoreState, movie.Start);
        Assert.Equal(OriginalGame.X1, movie.BizHawk.Game);
        Assert.Equal(8, movie.BizHawk.Stage);
        Assert.Equal(ram, movie.BizHawk.LowRam.ToArray());
        Assert.Equal(Keys.JUMP, movie[0]);
    }

    [Theory]
    [InlineData(0xA8)]
    [InlineData(0xDC)]
    [InlineData(0xFC)]
    [InlineData(0x104)]
    [InlineData(Flags + 0x440)]
    [InlineData(Flags + 0x441)]
    [InlineData(Flags + 0x442)]
    [InlineData(Flags + 0x319)]
    [InlineData(0x10C + 0x441)]
    [InlineData(Flags + 0x330)]
    [InlineData(Data + 13 * 4096 + 0x88C + 0xBA9)]
    [InlineData(-165)]
    [InlineData(-87)]
    [InlineData(-1)]
    public void UnsupportedOrIncompleteLayoutsKeepInputsAvailable(int offset)
    {
        var data = State(13, out _);
        if (offset == -1) data = data[..^90];
        else if (offset < 0) data[data.Length + offset] ^= 1;
        else if (offset == Flags + 0x319) data[offset] = 2;
        else data[offset] ^= 1;
        using var codec = new ZstdSharp.Compressor();
        var movie = Import(codec.Wrap(data).ToArray());
        Assert.Null(movie.BizHawk);
        Assert.Equal(Keys.JUMP, movie[0]);
    }

    [Fact]
    public void CoreAndRevisionAreCheckedBeforeUsingSnes9xOffsets()
    {
        using var codec = new ZstdSharp.Compressor();
        var data = codec.Wrap(State(13, out _)).ToArray();
        Assert.Null(Import(data, core: "BSNESv115+").BizHawk);
        Assert.Null(Import(data, sha: "C65216760BA99178100A10D98457CF11496C2097").BizHawk);
        Assert.Null(Import(data, sha: "637079014421563283CDED6AEAA0604597B2E33C").BizHawk);
    }

    private static string CapturePath => Environment.GetEnvironmentVariable("XSHARP_TEST_X1_SNES9X_CAPTURE");

    private sealed class CaptureFactAttribute : FactAttribute
    {
        public CaptureFactAttribute()
        {
            if (string.IsNullOrEmpty(CapturePath))
                Skip = "Set XSHARP_TEST_X1_SNES9X_CAPTURE to the paired X1 camera capture directory.";
        }
    }

    [CaptureFact]
    public void LocalSnes9xStartsMatchEveryByteOfIndependentLowRam()
    {
        var root = CapturePath;
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "manifest.json")));
        var meta = manifest.RootElement;
        Assert.Equal(X1Usa, meta.GetProperty("romSha1").GetString());
        Assert.Equal("Snes9x", meta.GetProperty("core").GetString());
        foreach (var name in new[] { "before", "opened", "closed", "input-Down-2208", "input-Down-2222",
            "input-Down-2250", "input-L-2292", "input-Left-2264", "input-R-2306", "input-Right-2236", "input-Up-2278" })
        {
            string file = name + "-WRAM.bin";
            var ram = File.ReadAllBytes(Path.Combine(root, file));
            Assert.Equal(meta.GetProperty("files").GetProperty(file).GetString(), Convert.ToHexString(SHA256.HashData(ram)));
            using var state = ZipFile.OpenRead(Path.Combine(root, name + ".State"));
            using var compressed = new MemoryStream();
            using (var core = state.GetEntry("Core.bin.zst")!.Open()) core.CopyTo(compressed);
            var start = Import(compressed.ToArray()).BizHawk;
            Assert.NotNull(start);
            Assert.Equal(ram[..8192], start.LowRam.ToArray());
            Assert.True(start.PlayerInitialized);
            Assert.Equal(8, start.Stage);
            Assert.Equal(16, start.HealthCapacity);
        }
    }
}
