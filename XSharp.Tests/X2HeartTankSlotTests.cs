using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(20, 89)]
    [InlineData(31, 85)]
    [InlineData(32, 0)]
    public void X2HeartTankSlotRetiresOneItemVisitAfterRelease(int capacity, int release)
    {
        var (heart, slots) = PlaceX2Heart(0, 0);
        engine.HealthCapacity = capacity;
        for (int tick = 0; tick < 20; tick++) TickRecoveryActor(heart);
        engine.Player.Origin = heart.Origin;
        TickRecoveryActor(heart);
        Assert.True(heart.Collected);
        Assert.True(heart.Visible);
        Assert.False(heart.MarkedToRemove);
        Assert.False(slots.Pool.IsVacant(0));
        Assert.Equal(release > 0, engine.Freezing);

        Set("aliveEntities", new EntitySet<Entity> { heart });
        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if (fading.GetValue(engine) == null)
            fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
        var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int visit = 1; visit <= release + 1; visit++)
        {
            clock.SetValue(engine, (long)visit);
            engine.BeginEntityUpdateFrame();
            screen.Invoke(engine, null);
            if (!engine.Freezing) TickRecoveryActor(heart);
            Assert.False(heart.Visible);
            Assert.Equal(visit < release, engine.Freezing);
            Assert.Equal(visit > release, heart.MarkedToRemove);
            Assert.Equal(visit > release, slots.Pool.IsVacant(0));
            Assert.Equal(System.Math.Min(32, capacity + (visit < 84 ? 0 : visit < 88 ? 1 : 2)), engine.HealthCapacity);
        }
    }
}
