using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(15, 1)]
    [InlineData(255, 2)]
    public void X2CapsuleBodyOwnsTheLandingWithoutDroppingTheIntegratedFraction(int fraction, int depth)
    {
        var capsule = PrepareMothCapsule(true);
        engine.RestoreOpenX2Capsule(OpenMothCapsule(remaining: 8));
        engine.UpdatePlayerPhysicsBeforeActors = false;
        engine.UpdatePlayerWeaponsAfterPlayer = false;
        var player = engine.Player;

        void AfterPlayer()
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            capsule.PreThink();
            engine.AdvanceEntityControllers(false);
            capsule.PostThink();
        }

        player.Origin = (1593, 1162);
        AfterPlayer();
        Assert.False(capsule.Acquiring);
        player.Origin = (1596, 1163);
        AfterPlayer();
        Assert.True(capsule.Acquiring && player.InputLocked);

        // The two children still collide with other actors. The captured
        // player's swept contact would otherwise snap Y to the exact surface
        // before the integer body displacement gets to run.
        var excluded = new EntitySet<Sprite>();
        var body = (IPlayerSolidContactSource)capsule;
        body.AddResolvedSolids(player, excluded);
        Assert.Equal(2, excluded.Count);
        Assert.All(capsule.Childs.OfType<CapsuleSolid>(), part => Assert.Contains(part, excluded.AsEnumerable()));
        var other = engine.Entities.Create<Player>().Target;
        var ordinary = new EntitySet<Sprite>();
        body.AddResolvedSolids(other, ordinary);
        Assert.Empty(ordinary);

        // $08:A73E has integrated gravity. At +1 pixel the native foot
        // correction is -1 and the fraction in $09DF remains unchanged.
        var y = FixedSingle.FromSubpixels(1169 * 256 + fraction);
        player.Origin = (1600, y + depth);
        player.Velocity = (0, FixedSingle.FromSubpixels(448));
        AfterPlayer();
        Assert.Equal(new Vector(1600, y), player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(448), player.Velocity.Y);
        Assert.Equal(Direction.DOWN, body.GetPlayerSolidContact(player).BlockingSides);
        AfterPlayer();
        Assert.Equal(new Vector(1600, y), player.Origin);
    }
}

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X2CapsuleKeepsTheOutgoingFiringPoseUntilTheFirstWaitDispatch()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => Assert.Fail("Unexpected weapon dispatch."));
        player.Fall();
        player.ClearFloorContact();
        typeof(Player).GetProperty(nameof(Player.Shooting))!.SetValue(player, true);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X2CapsulePlayerScene).AssemblyQualifiedName!] = new(typeof(X2CapsulePlayerScene)) { Called = true };
        var scene = engine.Entities.Create<X2CapsulePlayerScene>(new { PlayerOwner = player }).Target;
        scene.Spawn();
        scene.RequestCaptureAt(1600);
        scene.NotifySpawn();
        scene.PostSpawn();
        Assert.True(player.Shooting);
        Assert.Equal(X2PlayerWaitControl.Phase.Pending, scene.WaitState!.Value.Phase);
        scene.AdvancePlayerControl(player);
        Assert.False(player.Shooting);
        Assert.Equal(X2PlayerWaitControl.Phase.Air, scene.WaitState!.Value.Phase);
        Assert.Equal(4, scene.WaitState!.Value.Remaining);
    }
}
