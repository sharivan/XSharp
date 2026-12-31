using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, 0x32, false)]
    [InlineData(false, 0x33, true)]
    [InlineData(false, 0x3B, true)]
    [InlineData(true, 0x3B, true)]
    [InlineData(true, 0xB2, true)]
    [InlineData(true, 0xB3, false)]
    public void X3DrillWallProbeUsesTheGunFacingAndTheMaterialByte(bool right, int material, bool contact)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.TornadoFangWeaponId);
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var shot = Assert.Single(FangShots());
        Assert.False(player.WallSliding);
        var gun = new Vector(160.75, 124.25);
        engine.World.ForegroundLayout.AddMap((right ? 144 : 160, 96), (CollisionData)material);
        Assert.Equal(contact, shot.ProbeDrillWall(gun, right, 14));
        Assert.False(shot.ProbeDrillWall(gun, !right, 14));
        Assert.False(shot.ProbeDrillWall(gun, right, 13));
        Assert.False(shot.ProbeDrillWall(gun, right, 15));
        Assert.False(shot.ProbeDrillWall((0, 1), right, 14));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3DrillDeploymentRefreshesTheTimerOnlyAfterTheSlotAttaches(bool held)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.TornadoFangWeaponId);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        player.RestoreNativeBusterCharge(new(140, 8, 1, 1, 12, 1, 1));
        player.PushKeys(Keys.SHOT);
        TickOnlyWeaponInput(player, held ? Keys.SHOT : Keys.NONE);
        var shot = Assert.Single(FangShots());
        int Timer() => Consts.SHOT_DURATION - (int)typeof(Player)
            .GetField("shotFrameCounter", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(player)!;
        Assert.Equal(15, Timer());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(held, shot.ChargedState.Attached);
        Assert.Equal(held ? 1 : 0, shot.ChargedState.Age);
        Assert.Equal(held ? 16 : 15, Timer());
        if (held) return;

        Assert.False(shot.Visible);
        Assert.False(shot.MarkedToRemove);
        Assert.True(engine.X3WeaponPool().Pool.TryGetOwnedSlot(shot.Index, out _));
        AdvanceSpecialSlot(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.False(engine.X3WeaponPool().Pool.TryGetOwnedSlot(shot.Index, out _));
    }
}
