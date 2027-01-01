using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, 100, 100)]
    [InlineData(false, 82, 89)]
    [InlineData(true, 118, 115)]
    public void DrillDebrisUsesTheSavedReceiverEdgeAfterItsTargetMoves(bool ceiling, int launchY, int contactY)
    {
        var player = PrepareCrablasterHost();
        var body = SpawnCrablaster((120, 100), ceiling);
        var shot = engine.Entities.Create<X3TornadoFangWeapon>(new
        {
            PlayerOwner = player, InitialDirection = Direction.LEFT, Origin = new Vector(138, launchY)
        }).Target;
        shot.Spawn();
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.True(shot.CanHit(body));
        shot.Hit(body);
        Assert.Empty(engine.Entities.OfType<X3DrillDebris>());
        body.Origin += new Vector(-10, 25);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
        var debris = Assert.Single(engine.Entities.OfType<X3DrillDebris>());
        Assert.Equal(new Vector(138, contactY), debris.Origin);
        Assert.Equal(Direction.RIGHT, debris.InitialDirection);
    }
}
