using System.Runtime.InteropServices;
using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0x51, 0, 1792, 1263)]
    [InlineData(0x51, 1, 3232, 815)]
    [InlineData(0x51, 2, 4704, 895)]
    [InlineData(0x51, 3, 4960, 751)]
    [InlineData(0x53, 0, 2992, 908)]
    public void CrystalRoomActivatesEveryPlacedBlockAndTheMiniboss(ushort id, ushort pattern, int x, int y)
    {
        PrepareX2CameraPool(true);
        if (id == 0x51) PrepareCrystalBlock();
        else PrepareFacingSprite<MagnaQuartz>(MagnaQuartz.SheetName, "Original", 25);
        var package = X2EncounterTerrain("06", new Box(x - 32, y - 32, 64, 64));
        var row = package.Entries["events/native.json"].EnumerateArray().Single(e =>
            e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetUInt16() == id &&
            e.GetProperty("subtype").GetUInt16() == pattern);
        Vector anchor = (row.GetProperty("x").GetInt32(), row.GetProperty("y").GetInt32());
        Assert.Equal(new Vector(x, y), anchor);
        Target().Origin = anchor - (48, 0);
        engine.Camera.SetOrigin(anchor, false);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, id, engine, pattern, anchor, out var actor));
        Assert.Equal(anchor, actor.Origin);
        Assert.True(actor.SpawnOnNear);
    }

    [Theory]
    [InlineData("IceBlock", 1, 37, 5, 0, "3A4CCC23A7BEBAEEB841801322D3FEEF58941E6201BDA3038456D7A8AD1B4CE5")]
    [InlineData("WheelGatorBarrier", 1, 24, 1, 0, "3E8E77BCB60C65CB52F42BECD71FEE0711112DEC77EEED03D62B66DE9D076188")]
    [InlineData("CrystalBlock", 1, 47, 5, 0, "6AE7FFFA9631FE2F3EB5F0B779D171E566EB128AE44DCA53C3442FA72F19BA1D")]
    [InlineData("MagnaQuartz", 2, 66, 25, 0, "50E920D9DC2952C977D250AC77D3F918669991B3E194AEBBFE731420D0171434")]
    [InlineData("MagnaQuartz", 2, 66, 25, 1, "CBA85B3414F52C22AD72831B166CA3261A1BF82B20A919A22EF57B37D8AA433C")]
    public void CrystalRoomArtMatchesEveryPosePivotAndColor(string bank, int rows, int tiles,
        int count, int row, string expected)
    {
        using var stream = GetType().Assembly.GetManifestResourceStream($"Objects/X2/{bank}.bin");
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        var palettes = Enumerable.Range(0, rows).Select(_ => NativeObjectArt.ReadColors(reader)).ToArray();
        var art = NativeObjectArt.ReadGroup(reader, "Original", count, reader.ReadBytes(tiles * 32), palettes[row], 96);
        Assert.Equal(stream.Length, stream.Position);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var frame in art.Frames)
        {
            int[] bounds = [frame.X, frame.Y, frame.Width, frame.Height];
            hash.AppendData(MemoryMarshal.AsBytes(bounds.AsSpan()));
            hash.AppendData(MemoryMarshal.AsBytes(frame.Pixels.AsSpan()));
        }
        Assert.Equal(expected, Convert.ToHexString(hash.GetHashAndReset()));
    }
}
