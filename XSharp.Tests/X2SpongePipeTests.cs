using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class PipeStorm : Entity, IX2WeatherSource
    {
        public PipeStorm() { }
        public byte? AppliedWeather => 3;
        public bool MovesAir => true;
        public void RestoreWeather(ReadOnlySpan<byte> lowRam, byte logicCounter) => throw new NotSupportedException();
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    [Theory]
    [InlineData(true, 134, true)]
    [InlineData(false, 134, true)]
    [InlineData(true, 218, false)]
    [InlineData(false, 218, false)]
    public void X2WindChangesWhichFootTouchesTheBrokenPipe(bool early, int x, bool supported)
    {
        // Top 592 translated by (1760, 400). The opening spans X=128..223.
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((112, 192), CollisionData.SOLID);
        layout.AddMap((224, 192), CollisionData.SOLID);
        var player = X2FallingAtStep(false, x * 256, 175 * 256, 0, -192, Keys.NONE);
        TickStorm(player, early);
        Assert.Equal(supported, player.Landed);
        Assert.Equal(x - 0.5, player.Origin.X.DoubleValue);
        Assert.Equal(supported ? 175 : 176, player.Origin.Y.Floor());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StormCannotTurnTheSideOfTheLedgeIntoAFloor(bool early)
    {
        var layout = engine.World.ForegroundLayout;
        for (int y = 160; y <= 192; y += 16)
            layout.AddMap((112, y), CollisionData.SOLID);
        var player = X2FallingAtStep(false, 134 * 256, 175 * 256, 0, -192, Keys.NONE);
        TickStorm(player, early);
        Assert.Equal(134.5, player.Origin.X.DoubleValue);
        Assert.Equal(176, player.Origin.Y.Floor());
        Assert.False(player.Landed);
    }

    private void TickStorm(Player player, bool early)
    {
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var field = typeof(BaseEngine).GetField("precacheActions", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var actions = (Dictionary<string, PrecacheAction>)field.GetValue(engine)!;
        foreach (var type in new[] { typeof(PipeStorm), typeof(X2WeatherHelper) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        PipeStorm owner = engine.Entities.Create<PipeStorm>();
        X2WeatherHelper helper = engine.Entities.Create<X2WeatherHelper>();
        owner.Alive = helper.Alive = true;
        owner.CameraEventSlotAddress = 0x1878;
        helper.Bind(owner, owner.CameraEventSlotAddress);
        Set("aliveEntities", new EntitySet<Entity> { player, owner, helper });
        engine.UpdatePlayerPhysicsBeforeActors = early;
        helper.PreThink();
        player.PreThink();
        engine.AdvanceEntityControllers(false);
        engine.CompleteEntityPostThink(player);
        bool landed = player.Landed;
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(landed, player.Landed);
    }
}
