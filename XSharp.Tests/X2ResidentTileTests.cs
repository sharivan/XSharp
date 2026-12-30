using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ResidentTileTests
{
    private const int Stage = 6;
    private const ushort Word = 0x7F60;
    private const int Tile = 0x1F6;

    [Fact]
    public void TheLastCompleteWriteWinsOnlyAfterAnAcknowledgedNmi()
    {
        var loader = new X2ObjectGraphicsLoader();
        Upload(loader, 0x21, 0x7D60, [64, 0, 4, 0x82], 1088);
        Assert.Null(At(loader, Tile));
        Assert.Throws<ArgumentOutOfRangeException>(() => loader.ServiceNormalNmi(new SnesNtscCpuClock(), [0]));
        Assert.Null(At(loader, Tile));
        loader = Restore(loader);
        Assert.Null(At(loader, Tile));
        loader.ServiceNormalNmi(new SnesNtscCpuClock());
        Assert.Equal(((byte)0x21, 0x400), At(loader, Tile));
        Assert.Equal(((byte)0x21, 0x420), At(loader, Tile + 1));
        Assert.Null(((IX2ObjectGraphicsTask)loader).ResidentTile(12, Tile));
        loader = Restore(loader);
        Assert.Equal(((byte)0x21, 0x400), At(loader, Tile));
        loader.Queue.Append([new(0x80, Word + 8, 0x2F8000, 16)]);
        Assert.Equal(((byte)0x21, 0x400), At(loader, Tile));
        loader.Queue.Acknowledge();
        Assert.Null(At(loader, Tile));
        Assert.Equal(((byte)0x21, 0x420), At(loader, Tile + 1));
    }

    [Fact]
    public void RewritingOnlyHalfATileInvalidatesTheOldResourceAndLeavesItsNeighbor()
    {
        var loader = new X2ObjectGraphicsLoader();
        Upload(loader, 7, Word, [4, 0x80], 64);
        loader.Queue.Acknowledge();
        Assert.Equal(((byte)7, 0), At(loader, Tile));
        Upload(loader, 9, Word, [1, 0x80], 16);
        Assert.Equal(((byte)7, 0), At(loader, Tile));
        loader.Queue.Acknowledge();
        Assert.Null(At(loader, Tile));
        Assert.Equal(((byte)7, 32), At(loader, Tile + 1));
        Upload(loader, 11, Word, [2, 0, 2, 0x80], 64);
        loader.Queue.Acknowledge();
        Assert.Equal(((byte)11, 32), At(loader, Tile));
        loader.Request(12, 1);
        Assert.Null(((IX2ObjectGraphicsTask)loader).ResidentTile(12, Tile));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheFirstPageDoesNotAliasTheSecondAndExternalWritesKeepQueueOrder(bool overwrite)
    {
        var loader = new X2ObjectGraphicsLoader();
        Upload(loader, 3, Word - 0x1000, [2, 0x80], 32);
        loader.Queue.Acknowledge();
        Assert.Equal(((byte)3, 0), At(loader, Tile - 0x100));
        Assert.Null(At(loader, Tile));
        X2SpriteTileTransfer outside = new(0x80, Word, 0x2F8000, 32);
        if (!overwrite) loader.Queue.Append([outside]);
        Upload(loader, 0, Word, [2, 0x80], 32);
        if (overwrite) loader.Queue.Append([outside]);
        loader.Queue.Acknowledge();
        if (overwrite) Assert.Null(At(loader, Tile));
        else Assert.Equal(((byte)0, 0), At(loader, Tile));
        Assert.Equal(((byte)3, 0), At(loader, Tile - 0x100));
        Assert.Null(At(loader, -1));
        Assert.Null(At(loader, 512));
    }

    [Fact]
    public void AnUploadOfStaleDecoderBytesCannotEstablishOwnership()
    {
        var loader = new X2ObjectGraphicsLoader();
        Upload(loader, 1, Word, [2, 0x80], 32);
        loader.Queue.Acknowledge();
        Assert.Equal(((byte)1, 0), At(loader, Tile));
        Upload(loader, 2, Word, [2, 0x80], 16);
        loader.Queue.Acknowledge();
        Assert.Null(At(loader, Tile));
    }

    private static (byte Resource, int Offset)? At(IX2ObjectGraphicsTask task, int tile)
        => task.ResidentTile(Stage, tile);

    private static void Upload(X2ObjectGraphicsLoader loader, byte resource, ushort destination, byte[] script, ushort size)
    {
        var job = new X2ObjectGraphicsJob(new(resource, destination, 0, 0x48),
            new(0x018000, size), new byte[size / 8 * 9], script, default);
        loader.Request(Stage, 1);
        for (int i = 0; i < 200; i++)
        {
            if (!loader.DisplaySignalPending) loader.PostDisplaySignal();
            var work = loader.VisitPrepared([job], 0);
            loader.DispatchDecoder();
            while (loader.DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses)
            {
                if (loader.DecoderBoundary == X2GraphicsDispatchBoundary.ReadSignal) loader.PostDisplaySignal();
                loader.AdvanceDecoder();
            }
            if (work.UploadCompleted) return;
        }
        Assert.Fail("The literal test resource did not reach the object queue.");
    }

    private static X2ObjectGraphicsLoader Restore(X2ObjectGraphicsLoader loader)
    {
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream) { MemberMetadata = true };
        serializer.WriteObject(loader);
        stream.Position = 0;
        return (X2ObjectGraphicsLoader)serializer.ReadObject();
    }
}
