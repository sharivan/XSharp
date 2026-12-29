using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, false, true)]
    [InlineData(false, true, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(true, true, true)]
    public void CarrierCargoOccludesOnlyTheRearSupport(bool rock, bool right, bool slots)
    {
        PrepareEventSpawning();
        if (slots) EnableX3ProjectileSlots(1);
        if (rock) PrepareCarrierRockArt();
        var definition = Prepare(typeof(GansekiCarrier));
        Prepare(typeof(GansekiMine));
        var shot = typeof(GansekiCarrierShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shot.AssemblyQualifiedName!] = new(shot) { Called = true };
        Floor();
        Target().Origin = (right ? 200 : 56, 100);
        var carrier = (GansekiCarrier)ContentEnemyRegistration.Create(engine, definition, (ushort)(rock ? 1 : 0), (128, 80));
        if (!carrier.Spawning) carrier.Spawn();
        engine.CompleteGameplaySpawns();
        carrier.KillOnOffscreen = false;
        Sprite cargo = rock ? Assert.Single(engine.Entities.OfType<GansekiCarrierRock>())
                            : Assert.Single(engine.Entities.OfType<GansekiMine>());
        var rear = Assert.Single(engine.Entities.OfType<GansekiCarrierAttachment>());
        var exhaust = Assert.Single(engine.Entities.OfType<GansekiCarrierExhaust>());
        Sprite[] parts = [rear, exhaust, cargo, carrier];
        var drawn = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        for (int tick = 0; tick < 3; tick++)
        {
            StepGansekiCarrier(rear);
            StepGansekiCarrier(carrier);
            StepGansekiCarrier(cargo);
            StepGansekiCarrier(exhaust);
            drawn.Clear();
            engine.ObserveMovieDrawQueues(drawn);
            Assert.Equal(parts, parts.OrderBy(sprite => drawn[sprite].Order).ToArray());
            Assert.Equal(new byte?[] { 8, 6, 6, 4 }, parts.Select(sprite => sprite.ReleasedQueue).ToArray());
            Assert.Equal(carrier.Direction, rear.Direction);
            Assert.All(parts, part =>
            {
                Assert.Equal(carrier.Layer, drawn[part].Layer);
                Assert.Equal(part.Priority, drawn[part].Order);
                Assert.Equal((byte)2, part.OriginalObjectPriority);
            });
        }
    }
}
