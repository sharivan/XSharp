using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void CrystalImpactStartsOnTheRequestAndAdvancesOncePerAxis(bool originalSlots, bool restart)
    {
        PrepareX2CameraPool(originalSlots);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)6);
        var type = typeof(CrystalImpact);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        var camera = engine.Camera;
        engine.CameraConstraintsBox = new Box(0, 0, 1024, 1024);
        camera.SetOrigin(385, 384, false);
        var origin = camera.LeftTop;
        var previous = origin;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int visit = 0; visit <= 46; visit++)
        {
            clock.SetValue(engine, (long)visit);
            if (visit == 0 || restart && visit == 12)
                CrystalImpact.Request(false);
            if (visit == 5)
                CrystalImpact.Request(true);
            engine.AdvanceEntityControllers(false);
            // A second actor may renew the channel after its controller ran.
            if (restart && visit == 17)
                CrystalImpact.Request(true);
            camera.PostThink();

            int horizontal = restart && visit >= 12 ? visit - 12 : visit;
            int vertical = restart && visit >= 17 ? visit - 17 : visit - 5;
            var expected = origin + new Vector(Pulse(horizontal), Pulse(vertical));
            Assert.Equal(origin, camera.LeftTop);
            Assert.Equal(previous, camera.PreviousScroll);
            Assert.Equal(expected, engine.ObserveForegroundScroll());
            Assert.Equal(expected, camera.EventScroll);
            if (visit == 0)
                Assert.True(Assert.Single(engine.Entities.OfType<CrystalImpact>()).Alive);
            previous = expected;
        }

        // $00:E104 decrements before publication. The first and the
        // expiration visits are quiet. Fourteen positive steps remain.
        static int Pulse(int age) => age is >= 1 and <= 27 && (age & 1) != 0 ? 3 : 0;
    }
}
