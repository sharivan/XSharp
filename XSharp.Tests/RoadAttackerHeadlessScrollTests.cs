using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RoadAttackerUsesTheSamePreviousCarrierPulseWithAndWithoutAnEffectPass(bool readEffectScroll)
    {
        // The imported stopped pair and carrier pulse come from the same
        // TAScar / cars-before-Vile boundary. Only the pair is translated.
        var slots = PrepareStoppedRoadAttacker(out var ram);
        Assert.True(RoadAttacker.TryImportPair(engine, slots, ram, SpawnImportedActor));
        var car = Assert.Single(engine.Entities.OfType<RoadAttacker>());
        var shell = Assert.Single(engine.Entities.OfType<RoadAttackerBody>());
        var type = typeof(RoadAttackerCarrier);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var carrier = engine.Entities.Create<RoadAttackerCarrier>().Target;
        Assert.True(RoadAttackerCarrier.TryImportCarrier(engine, slots, CarrierRam(false), SpawnImportedActor));

        // TAScar 1017. The integer wheel and shell X is -31 from the
        // tracking view but -34 from the preceding foreground on a pulse.
        engine.Camera.SetOrigin((128 + 98, 112), false);
        engine.UpdatePlayerPhysicsBeforeActors = false;
        Assert.Equal(-31, car.Origin.X.Floor() - engine.Camera.Left.Floor());
        for (int visit = 1; visit <= 4; visit++)
        {
            bool submitted = visit % 2 == 0;
            var previous = new Vector(submitted ? 0 : 3, 0);
            Assert.Equal(previous, carrier.CameraShakeOffset);
            // Finish the preceding camera pass without rendering. A drawing
            // effect can sample the pulse here, but it need not exist.
            engine.AdvanceAfterCameraControllers(false);
            if (readEffectScroll)
                Assert.Equal(engine.Camera.LeftTop + previous, engine.EffectCameraLeftTop);

            foreach (var actor in Get<EntitySet<Entity>>("aliveEntities"))
                actor.PreThink();
            engine.AdvanceEntityControllers(false);
            foreach (var entity in new Entity[] { car, shell, carrier })
                entity.PostThink();

            Assert.Equal(new Vector(submitted ? 3 : 0, 0), carrier.CameraShakeOffset);
            Assert.Equal(submitted, car.Visible);
            Assert.Equal(submitted, shell.Visible);
            Assert.False(car.MarkedToRemove || shell.MarkedToRemove);
            Assert.Equal(visit <= 2 ? 2 : 3, shell.CurrentAnimation.CurrentFrame);
            Assert.Equal(12, slots.Pool.FreeCount);
        }
    }
}
