using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(285, true)]
    [InlineData(287, true)]
    [InlineData(288, false)]
    [InlineData(290, false)]
    public void X3ShatterChecksTheCurrentCameraBeforeMotionAndReleasesItsLastFractions(
        int distanceFromTop, bool advance)
    {
        var (body, effects) = PrepareTreadPool("X3", 1, true);
        var pool = effects.Pool;
        Assert.True(pool.TryAllocate(body.Index, out var initial));
        pool.Release(body.Index, (0.5, 0.8125));
        body.Origin = (96, 224);
        engine.Camera.SetOrigin((128, 192), false);

        // The first two draws select +$0180 X and +$0580 upward Y.
        engine.RNG.UpdateSeed(0x0163);
        CaterkillerFragment.Emit(body);
        var piece = Assert.Single(engine.Entities.OfType<CaterkillerFragment>());
        engine.spawnedEntities.Remove(piece);
        FinishSpawn(piece);
        Assert.Equal(new Vector(96.5, 224.8125), piece.Origin);
        Assert.Equal(new Vector(1.5, -5.5), piece.Velocity);

        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        void Visit()
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            TickRecoveryActor(piece);
        }

        for (int i = 0; i < 72; i++)
            Visit();
        Assert.Equal(new Vector(204.5, 321.5625), piece.Origin);
        Assert.Equal(new Vector(1.5, 8), piece.Velocity);
        Assert.True(pool.TryGetOwnedSlot(piece.Index, out var occupied));
        Assert.Equal(initial.Address, occupied.Address);

        // $02:FDC6 calls $02:D58A on the old integer position. Y = 287
        // can cross the edge this visit. Y = 288 releases without moving.
        int top = piece.Origin.Y.Floor() - distanceFromTop;
        engine.Camera.SetOrigin((128, top + 128), false);
        Assert.Equal(top, engine.Camera.Top.Floor());
        Visit();
        var retained = advance ? new Vector(206, 329.75) : new Vector(204.5, 321.5625);
        Assert.Equal(retained, piece.Origin);
        Assert.Equal(advance, pool.TryGetOwnedSlot(piece.Index, out _));
        if (advance)
            Visit();

        Assert.True(piece.MarkedToRemove);
        Assert.False(pool.TryGetOwnedSlot(piece.Index, out _));
        Assert.Equal(retained, piece.Origin);
        Assert.Equal(1, pool.FreeCount);
        // The actor can still be queued for removal when a new owner takes the slot.
        var tread = StartTread(body);
        Assert.True(pool.TryGetOwnedSlot(tread.Index, out var reused));
        Assert.Equal(initial.Address, reused.Address);
        Assert.Equal(advance ? new Vector(96, 224.75) : new Vector(96.5, 224.5625), tread.Origin);
    }
}
