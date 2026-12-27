using System.Buffers.Binary;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(1, 1591, 854)]
    [InlineData(165, -21, -36)]
    public void X2MothEnemySlotDiskBoyLeavesBandAndShieldCoordinatesUntilFirstLiveVisit(
        int oldBand, int oldX, int oldY)
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(DiskBoy08));
        Target().Origin = (-200, 100);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        var ram = new byte[8192];
        ram[0xD18 + 0x34] = (byte)oldBand;
        ram[0xD58 + 4] = 64;
        ram[0xD58 + 7] = 160;
        BinaryPrimitives.WriteInt16LittleEndian(ram.AsSpan(0xD58 + 5), (short)oldX);
        BinaryPrimitives.WriteInt16LittleEndian(ram.AsSpan(0xD58 + 8), (short)oldY);
        dispatcher.ImportInitialEnemyPool(ram);
        var body = (DiskBoy08)Spawn(typeof(DiskBoy08));
        CompleteDiskSpawns();
        var shield = Assert.Single(engine.Entities.OfType<DiskBoyShield>());
        TickPlatformSprite(body);
        TickPlatformSprite(shield);
        Assert.Equal(oldBand, body.NativeControl.Motion.ProximityBand);
        Assert.False(shield.Visible);
        Assert.Equal(new Vector(oldX + 0.25, oldY + 0.625), shield.Origin);

        TickDisk();
        Assert.Equal(0, body.NativeControl.Motion.ProximityBand);
        Assert.Equal(new Vector(100.25, 100.625), shield.Origin);
        body.Kill();
        var replacement = (DiskBoy08)Spawn(typeof(DiskBoy08));
        CompleteDiskSpawns();
        Assert.Equal(0, replacement.NativeControl.Motion.ProximityBand);
        var next = Assert.Single(engine.Entities.OfType<DiskBoyShield>().Where(s => !s.MarkedToRemove));
        Assert.Equal(shield.Origin, next.Origin);
    }

    [Theory]
    [InlineData(typeof(HangedReploid))]
    [InlineData(typeof(GarakutaRobot))]
    public void X2MothEnemySlotCameraRetirementKeepsBodyUntilTheNextDispatch(Type type)
    {
        PrepareX2CameraPool(true);
        var definition = Prepare(type);
        Target().Origin = (220, 100);
        Assert.True(engine.Content.TryCreate(engine.CurrentGame, (ushort)definition.Art.EventId,
            engine, 0, (100, 100), out var placement));
        var body = Assert.IsAssignableFrom<Sprite>(placement);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        engine.CompleteGameplaySpawns();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(body.Spawning);
        int Mode() => X2MovieActor(body, dispatcher).GetProperty("controller").GetProperty("mode").GetInt32();
        Assert.Equal(0, Mode());
        engine.CompleteGameplaySpawns();
        Assert.True(body.Alive && !body.Spawning && !body.MarkedToRemove);
        Assert.Equal(100, dispatcher.LinkedEnemyPriority(body));
        body.KillOnOffscreen = true;
        TickPlatformSprite(body);
        TickPlatformSprite(body);
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(body.Alive && !body.MarkedToRemove);
        Assert.Equal(100, dispatcher.LinkedEnemyPriority(body));
        var control = Assert.Single(engine.Entities.OfType<IEntityUpdateOwner>()
            .Where(c => c.UpdateOwner == body && c is HangedReploidControl or GarakutaRobotControl));
        Assert.False(((Entity)control).MarkedToRemove);
        Assert.Equal(2, Mode());
        var before = body.Origin;
        var support = body is HangedReploid hanger ? HangedReploidSupport.Find(hanger) : null;
        if (body is HangedReploid)
            Assert.NotNull(support);
        engine.Camera.SetOrigin(384, 128, false);
        TickPlatformSprite(body);
        Assert.True(body.Alive && !body.MarkedToRemove);
        Assert.Equal(4, Mode());
        Assert.Equal(100, dispatcher.LinkedEnemyPriority(body));
        Assert.False(body.CheckTouchingEntities || body.Visible);
        if (support != null)
        {
            Assert.True(support.MarkedToRemove);
            Assert.Equal(before.X + 1, body.Origin.X); // The sway precedes the test.
        }
        else
            Assert.Equal(before, body.Origin); // The robot tests before moving.

        engine.Camera.SetOrigin(128, 128, false);
        TickPlatformSprite(body);
        Assert.True(body.MarkedToRemove && body.KilledOnOffscreen);
        Assert.Equal(0, dispatcher.LinkedEnemyPriority(body));
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
    }
}
