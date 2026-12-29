using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3IntroAllocationTests
{
    [Fact]
    public void OrdinaryAllocationReusesThePlanesForTheCarrierBeforeReleasingControl()
    {
        using var stage = new PackagedStage(false, nativeCameraBounds: true);
        stage.LoadX3(0, 0);
        var engine = stage.Game;
        var planes = new HashSet<int>();
        int carrier = -1;
        bool released = false;
        for (int visit = 0; visit < 2300; visit++)
        {
            var prior = engine.Entities.OfType<X3IntroScene>().SingleOrDefault();
            stage.Tick(prior?.Flight?.Partner.State == X3IntroPartner.Phase.Talk ? Keys.SHOT : Keys.NONE);
            if (engine.Player?.Alive != true) continue;
            var scene = Assert.Single(engine.Entities.OfType<X3IntroScene>());
            Assert.NotNull(scene.Flight);
            foreach (var actor in engine.Entities.OfType<X3IntroActor>().Where(a => a.Alive && !a.MarkedToRemove))
            {
                if (actor.Actor == X3IntroActor.Role.Partner) Assert.Equal(0xCC8, actor.Address);
                else
                {
                    Assert.Equal(0, actor.Address);
                    if (actor.Actor == X3IntroActor.Role.Plane) planes.Add(actor.Index);
                    if (actor.Actor == X3IntroActor.Role.Carrier) carrier = actor.Index;
                }
            }
            if (scene.Flight.State != X3IntroControl.Phase.Done) continue;
            released = true;
            break;
        }
        Assert.True(released);
        Assert.NotEmpty(planes);
        Assert.Contains(carrier, planes);
        Assert.Equal(0, engine.CurrentCheckpoint.Point);
        Assert.Equal(new Vector(2560, 1024), engine.Camera.LeftTop);
        Assert.NotNull(engine.Player);
        Assert.Equal(new Vector(2656.5, 1199), engine.Player.Origin);
        Assert.False(engine.Player.InputLocked);
    }
}
