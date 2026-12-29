using XSharp.Bosses.X2;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Kind = XSharp.Bosses.X2.SergesProjectileControl.Kind;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(Kind.Mine, 0x25, 3, -5, 3)]
    [InlineData(Kind.Mine, 0x25, 3, 5, -3)]
    [InlineData(Kind.Radial, 0x26, 0, 5, -3)]
    [InlineData(Kind.Opening, 0x27, 0, -5, 3)]
    public void X2HunterOnlyAnInitializedMineTracksMagnetMine(Kind role, int selector, int receiver, int dx, int dy)
    {
        if (!X2HunterScene.Available && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return;
        using var graphics = new StageGraphics(engine);
        var (room, _, _) = PrepareHunterVisit(X2Hunter.Serges, true);
        VisitHunterRoom(4);
        var body = Assert.IsType<Serges>(room.Delegate);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1318, 64, 8).Pool;
        var fraction = new Vector(FixedSingle.FromSubpixels(157), FixedSingle.FromSubpixels(43));
        Assert.True(pool.TryAllocate(7000, out _));
        pool.Release(7000, fraction);
        Assert.True(SergesProjectile.Launch(body, role, angle: 160, anchor: 2));
        engine.CompleteGameplaySpawns();
        var shot = Assert.Single(engine.Entities.OfType<SergesProjectile>().Where(e => e.Alive));
        Assert.Equal(0x1318, shot.NativeSlot);
        Assert.Equal(selector, shot.NativeProjectileId);
        Assert.Equal<byte?>(0, shot.ShieldResponse);
        Assert.Equal(fraction, shot.Origin - shot.PixelOrigin);
        var origin = shot.Control.Origin;
        var delta = new Vector(dx, dy);
        shot.OnWeaponDisplacement(delta);
        Assert.Equal(origin, shot.Control.Origin);
        VisitHunterRoom();
        Assert.Equal<byte?>((byte)receiver, shot.ShieldResponse);
        Assert.Equal(fraction, shot.Origin - shot.PixelOrigin);
        origin = shot.Origin;
        var velocity = shot.Control.Velocity;
        var state = shot.Control.State;
        if (receiver != 0) shot.Origin += delta;
        shot.OnWeaponDisplacement(delta);
        var shift = receiver != 0 ? delta : default;
        Assert.Equal(origin + shift, shot.Control.Origin);
        Assert.Equal(shot.Origin, shot.Control.Origin);
        Assert.Equal(velocity, shot.Control.Velocity);
        Assert.Equal(state, shot.Control.State);
        Assert.Equal(fraction, shot.Control.Origin - shot.Control.Origin.RoundToFloor());
        VisitHunterRoom();
        Assert.Equal(shot.Control.Origin, shot.Origin);
    }
}
