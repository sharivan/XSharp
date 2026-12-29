using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3DopplerSnapshotTests
{
    private static readonly FieldInfo Stock = typeof(DopplerPad).GetField("stock",
        BindingFlags.Instance | BindingFlags.NonPublic)!;

    [Fact]
    public void ALoadedPadRetainsItsTripAndShotStockThroughTheHostSnapshot()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(12, 1);
        var engine = stage.Game;
        DopplerPad? Riding() => engine.Entities.OfType<DopplerPad>().SingleOrDefault(engine.Player.IsEncounterHeldBy);
        int t = 0;
        for (int pass = 0; pass < 650; pass++)
        {
            bool active = engine.Player is { Alive: true };
            var buttons = (t < 142 ? Keys.RIGHT : Keys.NONE) |
                (t is >= 92 and < 142 ? Keys.DASH : Keys.NONE) |
                (t is >= 94 and < 104 ? Keys.JUMP : Keys.NONE);
            stage.Tick(buttons);
            if (active) t++;
            if (engine.Player is { Alive: true, Visible: false } && Riding() != null) break;
        }

        // Use the hidden interval of a live transfer. Set nonzero stored
        // shots explicitly, so replacing the stock with default cannot pass.
        var pad = Assert.IsType<DopplerPad>(Riding());
        Assert.Equal(8, pad.Pad);
        Assert.False(engine.Player.Visible);
        var stock = new X3RoomStock(true, 2, 1, 0x80);
        Stock.SetValue(pad, stock);
        engine.DopplerCompletionMask = 0x12;
        var host = (IDemoStateHost)engine;
        var state = host.CaptureDemoState();
        var origin = engine.Player.Origin;
        var bounds = engine.CameraConstraintsBox;
        Stock.SetValue(pad, default(X3RoomStock));
        engine.DopplerCompletionMask = 0;
        stage.Tick();
        var next = engine.Player.Origin;
        // As in the Gator host test, the saved fade still has a delegate
        // bound to the in-memory test proxy. Resolve only that assembly.
        Assembly? ResolveHost(object? _, ResolveEventArgs e) =>
            e.Name == engine.GetType().Assembly.FullName ? engine.GetType().Assembly : null;
        AppDomain.CurrentDomain.AssemblyResolve += ResolveHost;
        try
        {
            host.RestoreDemoState(state);
        }
        finally
        {
            AppDomain.CurrentDomain.AssemblyResolve -= ResolveHost;
        }
        var restored = Assert.IsType<DopplerPad>(Riding());
        Assert.Equal(stock, Stock.GetValue(restored));
        Assert.Equal(8, restored.Pad);
        Assert.Equal(0x12, engine.DopplerCompletionMask);
        Assert.Equal(origin, engine.Player.Origin);
        Assert.Equal(bounds, engine.CameraConstraintsBox);
        Assert.False(engine.Player.Visible);
        stage.Tick();
        Assert.Equal(next, engine.Player.Origin);
        for (int i = 0; i < 24 && engine.CurrentCheckpoint.Point == 1; i++) stage.Tick();
        Assert.Equal(6, engine.CurrentCheckpoint.Point);
        Assert.Equal((byte?)8, engine.ActiveDopplerRematch?.Pad);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BothRoomSnapshotLayoutsPreserveStockAndLeaveTheFollowingRecordAligned(bool named)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(12, 1);
        var pad = stage.Game.Entities.OfType<DopplerPad>().Single(p => p.Pad == 7);
        var stock = new X3RoomStock(true, 1, 2, 0x80);
        Stock.SetValue(pad, stock);
        using var bytes = new MemoryStream();
        using var serializer = new EngineBinarySerializer(bytes);
        if (named) serializer.WriteSnapshotHeader();
        serializer.WriteObject(pad, ignoreItems: true);
        serializer.WriteInt(0x78563412);
        bytes.Position = 0;
        Assert.Equal(named, serializer.ReadSnapshotHeader());
        var copy = Assert.IsType<DopplerPad>(serializer.ReadObject(ignoreItems: true));
        Assert.Equal(7, copy.Pad);
        Assert.Equal(pad.Origin, copy.Origin);
        Assert.Equal(stock, Stock.GetValue(copy));
        Assert.Equal(0x78563412, serializer.ReadInt());
        Assert.Equal(bytes.Length, bytes.Position);
    }
}
