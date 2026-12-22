using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0x00, 128, 8, false)]
    [InlineData(0x01, 96, 6, false)]
    [InlineData(0x02, 64, 4, false)]
    [InlineData(0x80, 128, 8, true)]
    [InlineData(0x81, 96, 6, true)]
    [InlineData(0x82, 64, 4, true)]
    [InlineData(0x83, 0, 0, true)]
    [InlineData(0x40, 0, 0, false)]
    public void X3PlacementTrapperKeepsRangeDurationAndVerticalFlipTogether(
        ushort source, int range, int duration, bool reversed)
    {
        Prepare(typeof(Trapper));
        Floor();
        engine.Content.RegisterModule(new X3EnemiesModule());
        var player = Target();
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x3D, engine, source, (128, 128), out var placed));
        var body = Assert.IsType<Trapper>(placed);
        Assert.Equal((ushort) 0, body.Subtype);
        Assert.Equal(range, body.DetectionRange);
        Assert.Equal(duration, body.AlarmDuration);
        body.Spawn();
        body.NotifySpawn();
        body.PostSpawn();
        Assert.Equal(reversed, body.UpsideDown);
        Assert.Equal(body.DefaultDirection, body.Direction);
        player.Origin = body.Origin + (0, reversed ? -48 : 48);
        AdvanceX3Trapper(body, 1);
        Assert.False(body.AlarmTriggered);
        AdvanceX3Trapper(body, 1);
        Assert.Equal(range != 0, body.AlarmTriggered);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(0x80, false)]
    [InlineData(0x81, true)]
    public void X3PlacementNotorBangerJumpsAfterTheVolleyOnlyWhenEnabled(ushort source, bool jumps)
    {
        Prepare(typeof(NotorBanger));
        Floor();
        Target();
        engine.Content.RegisterModule(new X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x08, engine, source, (100, 100), out var placed));
        var body = Assert.IsType<NotorBanger>(placed);
        Assert.Equal((ushort) 0, body.Subtype);
        Assert.Equal(jumps, body.JumpsAfterVolley);
        Assert.Equal((source & 128) != 0, body.WaitOffscreenInSameObjectSet);
        body.Spawn();
        body.NotifySpawn();
        body.PostSpawn();
        body.KillOnOffscreen = false;
        bool jumped = false;
        for (int tick = 0; tick < 360; tick++)
        {
            TickNotorBanger(body);
            if (body.Velocity.Y >= 0)
                continue;
            jumped = true;
            break;
        }
        Assert.True(engine.Entities.OfType<ContentEnemy>().Count(e => e != body) >= 3);
        Assert.Equal(jumps, jumped);
    }

    private static T ReadX3PlacementSnapshot<T>(T source, bool named) where T : ContentEnemy
    {
        using var stream = new MemoryStream();
        using var serializer = new EngineBinarySerializer(stream);
        if (named) serializer.WriteSnapshotHeader();
        serializer.WriteObject(source, ignoreItems: true);
        serializer.WriteInt(0x78563412);
        stream.Position = 0;
        Assert.Equal(named, serializer.ReadSnapshotHeader());
        var restored = Assert.IsType<T>(serializer.ReadObject(ignoreItems: true));
        Assert.Equal(0x78563412, serializer.ReadInt());
        return restored;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3LegacyPlacementConvertsBothStorageLocationsWithoutTeleporting(bool named)
    {
        var old = new Trapper();
        old.Initialize(new { Origin = new Vector(100, 100), Subtype = (ushort) 0x82 });
        old.Origin = (120, 144);
        var restored = ReadX3PlacementSnapshot(old, named);
        Assert.Equal(new Vector(120, 144), restored.Origin);
        Assert.True(restored.UpsideDown);
        Assert.Equal(64, restored.DetectionRange);
        Assert.Equal((ushort) 0, restored.Subtype);
        restored.ResetFromInitParams();
        Assert.Equal(new Vector(100, 100), restored.Origin);
        Assert.True(restored.UpsideDown);
        Assert.Equal((ushort) 0, restored.Subtype);
        Assert.Equal(4, ReadX3PlacementSnapshot(restored, named).AlarmDuration);

        var hopper = ReadX3PlacementSnapshot(new NotorBanger { Subtype = 0x81 }, named);
        Assert.True(hopper.WaitOffscreenInSameObjectSet);
        Assert.True(hopper.JumpsAfterVolley);
        Assert.Equal((ushort) 0, hopper.Subtype);
        hopper.ResetFromInitParams();
        var again = ReadX3PlacementSnapshot(hopper, named);
        Assert.True(again.JumpsAfterVolley);
        Assert.True(again.WaitOffscreenInSameObjectSet);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3LegacyPlacementPreservesExplicitFalseAndZero(bool named)
    {
        var old = new Trapper { Subtype = 0x81 };
        old.Initialize(new { DetectionRange = 0, UpsideDown = false });
        var restored = ReadX3PlacementSnapshot(old, named);
        Assert.Equal((ushort) 0, restored.Subtype);
        Assert.Equal(0, restored.DetectionRange);
        Assert.False(restored.UpsideDown);
        var hopper = new NotorBanger { Subtype = 1, JumpsAfterVolley = false };
        Assert.False(ReadX3PlacementSnapshot(hopper, named).JumpsAfterVolley);
    }
}
