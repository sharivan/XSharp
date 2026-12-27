using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(6)]
    public void X2LemonDispatchActorTraceObservesTheProductionShotWithoutAdvancingIt(int id)
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId);
        Assert.True(engine.TrySelectWeapon(null!));
        player.SetFiringPose(PlayerState.FALL, Direction.LEFT, 0);
        if (id == 6) player.SetAirSpeed(player.Physics.DashSpeed);
        if (id == 1) player.ShootSemiCharged();
        else if (id == 3) player.ShootCharged();
        else player.ShootLemon();
        var shot = Assert.Single(engine.Entities.OfType<BusterWeapon>());
        Assert.Null(MovieSceneActors.Describe(OriginalGame.X2, shot));
        CompleteX2LaunchMotion(player, shot);
        Assert.True(engine.X2WeaponPool().Pool.TryGetOwnedSlot(shot.Index, out var slot));
        var before = shot.Origin;
        for (int pass = 0; pass < 2; pass++)
        {
            var details = JsonSerializer.SerializeToElement(MovieSceneActors.Describe(OriginalGame.X2, shot),
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            Assert.Equal(id, details.GetProperty("dispatch").GetInt32());
            Assert.False(details.GetProperty("facingRight").GetBoolean());
            var state = details.GetProperty("controller");
            Assert.Equal(2, state.GetProperty("routine").GetInt32());
            Assert.Equal(8, state.GetProperty("poseIndex").GetInt32());
            Assert.Equal(id == 3 ? 0 : 2, state.GetProperty("animationRemaining").GetInt32());
            Assert.Equal(before, shot.Origin);
            Assert.True(engine.X2WeaponPool().Pool.TryGetOwnedSlot(shot.Index, out var current));
            Assert.Equal(slot.Address, current.Address);
        }
        Assert.Null(MovieSceneActors.Describe(OriginalGame.X2, new BusterLemon()));
    }
}
