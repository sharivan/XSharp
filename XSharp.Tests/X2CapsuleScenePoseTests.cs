using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(true, 0, 80)]
    [InlineData(false, 27, 4)]
    public void X2CapsuleScenePoseAndFollowersUseTheOwnedWaitAndCelebrationInsteadOfTheIdleCell(
        bool grounded, byte image, byte duration)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        engine.PlayerProfile = PlayerProfile.X2;
        engine.UseOriginalObjectSlots = true;
        var ram = new byte[8192];
        ram[0xB08] = 2;
        ram[0xB09] = ram[0xB13] = ram[0xB16] = 1;
        ram[0xB18] = 0x5D;
        ram[0xB1E] = 0x5E;
        player.RestoreX2ArmorFollowers(ram, new ArmorLoadout { Body = new(OriginalGame.X2) });
        if (!grounded)
        {
            player.Origin -= (0, 32);
            player.Fall();
            player.ClearFloorContact();
        }
        Assert.Equal(grounded, player.HasFloorContact);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X2CapsulePlayerScene).AssemblyQualifiedName!] = new(typeof(X2CapsulePlayerScene)) { Called = true };
        var scene = engine.Entities.Create<X2CapsulePlayerScene>(new { PlayerOwner = player }).Target;
        scene.Spawn();
        scene.NotifySpawn();
        scene.PostSpawn();
        Assert.Null(player.X2ScenePresentation);
        scene.AdvancePlayerControl(player);
        Assert.Equal(new Player.X2SceneImage(image, duration), player.X2ScenePresentation);
        player.AdvanceX2ArmorFollowers();
        Assert.Equal((byte?)image, player.X2Followers.Body.Pose.Image);
        scene.RequestCelebration();
        Assert.Equal(new Player.X2SceneImage(image, duration), player.X2ScenePresentation);
        scene.AdvancePlayerControl(player);
        Assert.Equal(new Player.X2SceneImage(80, 8), player.X2ScenePresentation);
        player.AdvanceX2ArmorFollowers();
        Assert.Equal((byte?)80, player.X2Followers.Body.Pose.Image);
        Assert.False(player.X2Followers.Body.Pose.Pending);
        for (int visit = 0; visit < 8; visit++)
        {
            scene.AdvancePlayerControl(player);
            player.AdvanceX2ArmorFollowers();
        }
        Assert.Equal(new Player.X2SceneImage(80, 1, true), player.X2ScenePresentation);
        Assert.True(player.X2Followers.Body.Pose.Pending);
        var terminal = new X2CapsulePlayerAnimation();
        terminal.Restore(new(false, 3, 32, true));
        typeof(X2CapsulePlayerScene).GetField("celebration", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(scene, terminal);
        Assert.False(scene.ControlsPlayer(player));
        Assert.Equal(new Player.X2SceneImage(80, 32), player.X2ScenePresentation);
        scene.BeginWalkout();
        Assert.Null(player.X2ScenePresentation);
    }

    [Fact]
    public void X2CapsuleScenePoseReadsTheGigaControllerOnlyAfterItsFirstDispatch()
    {
        var player = PrepareGigaPlayer();
        Assert.True(engine.TrySelectWeapon(BaseEngine.GigaCrushWeaponId));
        Assert.True(engine.TrySetWeaponEnergy(BaseEngine.GigaCrushWeaponId, 7168));
        player.Tick(Keys.NONE);
        player.Tick(Keys.SHOT);
        Assert.True(player.GigaCrushing);
        Assert.Null(player.X2ScenePresentation);
        player.Tick(Keys.NONE);
        var before = player.GigaCrushState;
        Assert.Equal(new Player.X2SceneImage(99, 8), player.X2ScenePresentation);
        Assert.Equal(before, player.GigaCrushState);
    }
}
