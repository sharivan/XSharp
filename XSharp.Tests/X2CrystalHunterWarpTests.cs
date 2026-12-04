using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;
namespace XSharp.Tests;

public sealed class X2CrystalHunterWarpTests
{
    [Fact]
    public void Both224WordBuffersMatchEveryNativeTransitionBuild()
    {
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "CrystalHunter", "native-warp.json")));
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", source.RootElement.GetProperty("romSha1").GetString());
        var warp = new X2CrystalHunterWarpControl(); int count = 0;
        foreach (var row in source.RootElement.GetProperty("rows").EnumerateArray())
        {
            ushort camera = row.GetProperty("cameraY").GetUInt16();
            if (count == 0) warp.Begin(camera);
            warp.Step(camera); count++;
            Assert.Equal(row.GetProperty("pulseClock").GetInt32(), warp.PulseClock);
            Assert.Equal(row.GetProperty("spreadClock").GetInt32(), warp.SpreadClock);
            Assert.Equal(row.GetProperty("parity").GetByte(), warp.Parity);
            Assert.Equal(row.GetProperty("header")[0].GetByte() == 1, warp.Active);
            Assert.Equal(row.GetProperty("firstSha256").GetString(), Hash(warp.First));
            Assert.Equal(row.GetProperty("secondSha256").GetString(), Hash(warp.Second));
            Assert.Equal(row.GetProperty("routine").GetInt32() == 2 ? row.GetProperty("timer").GetInt32() : 0, warp.Remaining);
        }
        Assert.Equal(180, count); Assert.False(warp.Active);
    }

    [Fact]
    public void SaveStateRetainsBothBuffersAndTheAlternatingPublicationPhase()
    {
        var warp = new X2CrystalHunterWarpControl(); warp.Begin(784);
        for (int i = 0; i < 77; i++) warp.Step(784);
        using var bytes = new MemoryStream(); using var serializer = new BinarySerializer(bytes);
        serializer.WriteObject(warp); bytes.Position = 0;
        var restored = (X2CrystalHunterWarpControl)serializer.ReadObject();
        for (int i = 0; i < 110; i++)
        {
            warp.Step(784); restored.Step(784);
            Assert.Equal(warp.Parity, restored.Parity); Assert.Equal(warp.Remaining, restored.Remaining);
            Assert.Equal(warp.First.ToArray(), restored.First.ToArray());
            Assert.Equal(warp.Second.ToArray(), restored.Second.ToArray());
        }
    }

    [Fact]
    public void NativeOffsetShapeIsIndependentOfCameraOriginAndUsesAnInwardWave()
    {
        var normal = new X2CrystalHunterWarpControl(); var wrapped = new X2CrystalHunterWarpControl();
        normal.Begin(784); wrapped.Begin(65535);
        short[] a = new short[224], b = new short[224]; bool seen = false;
        for (int i = 0; i < 180; i++)
        {
            normal.Step(784); wrapped.Step(65535); normal.CopyOffsets(a); wrapped.CopyOffsets(b);
            Assert.Equal(a, b);
            for (int row = 0; row < 224; row++)
            {
                Assert.InRange(a[row], row < 112 ? 0 : -9, row < 112 ? 9 : 0);
                seen |= a[row] != 0;
            }
        }
        Assert.True(seen);
    }

    private static string Hash(ReadOnlySpan<ushort> words)
    {
        byte[] raw = new byte[words.Length * 2];
        for (int i = 0; i < words.Length; i++) BinaryPrimitives.WriteUInt16LittleEndian(raw.AsSpan(i * 2), words[i]);
        return Convert.ToHexString(SHA256.HashData(raw));
    }
}
