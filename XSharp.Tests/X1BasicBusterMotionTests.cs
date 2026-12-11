using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void NativeX1NormalShotInitializesAtTheCompletedIntegerGunWithoutMovingOrAccelerating(bool right)
    {
        engine.PlayerBuster = BusterProfile.X1Strict;
        PrepareBusterSheet();
        Player owner = Target(); owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        owner.Origin = (165.78125, 1183);
        BusterLemon shot = (BusterLemon)engine.ShootLemon(owner, (192.3125, 1180), false, 34).Target;
        shot.CreateResources(); shot.NotifySpawn(); shot.PostSpawn();
        shot.CheckTouchingEntities = false; shot.KillOnOffscreen = false;
        shot.PreThink(); shot.DoFrame(); shot.PostThink();
        Assert.Equal(new Vector(right ? 192 : 138, 1179), shot.Origin);
        Assert.Equal(new Vector(right ? 4 : -4, 0), shot.Velocity);
    }

    [Theory]
    [InlineData("x1", true)]
    [InlineData("x1", false)]
    [InlineData("x1-strict", true)]
    [InlineData("x1-strict", false)]
    public void X1NormalBusterMatchesNativeCapturedDisplacementBeforeStoredVelocityClamp(string profile, bool right)
    {
        engine.PlayerBuster = BusterProfile.FromName(profile);
        PrepareBusterSheet();
        Player owner = Target();
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        BusterLemon shot = (BusterLemon)engine.ShootLemon(owner, (417.25, 1149), false).Target;
        shot.CreateResources(); shot.NotifySpawn(); shot.PostSpawn();
        shot.CheckTouchingEntities = false;
        shot.KillOnOffscreen = false;
        using var evidence = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/X1/basic-buster-projectiles.json")));
        var rows = evidence.RootElement.GetProperty("rows").EnumerateArray()
            .Where(r => r.GetProperty("weaponId").GetInt32() == 0 && r.GetProperty("slot").GetString() == "1268").ToArray();
        int sign = right ? 1 : -1;
        shot.Origin = (sign * rows[0].GetProperty("x").GetDouble(), 1149);
        shot.Velocity = (sign * rows[0].GetProperty("vx").GetDouble(), 0);
        foreach (var row in rows.Skip(1))
        {
            shot.PreThink(); shot.DoFrame(); shot.PostThink();
            Assert.Equal((FixedSingle)(sign * row.GetProperty("x").GetDouble()), shot.Origin.X);
            Assert.Equal((FixedSingle)(sign * row.GetProperty("vx").GetDouble()), shot.Velocity.X);
            Assert.Equal((FixedSingle)1149, shot.Origin.Y);
        }
    }

    [Theory]
    [InlineData("custom", false)]
    [InlineData("x2", false)]
    [InlineData("x1", true)]
    [InlineData("x1-strict", true)]
    public void UnmodifiedBusterVariantsRetainTheirExistingClampBeforeMovement(string profile, bool dash)
    {
        engine.PlayerBuster = BusterProfile.FromName(profile);
        PrepareBusterSheet();
        Player owner = Target(); owner.Direction = Direction.RIGHT;
        BusterLemon shot = (BusterLemon)engine.ShootLemon(owner, (120, 100), dash).Target;
        shot.CreateResources(); shot.NotifySpawn(); shot.PostSpawn();
        shot.CheckTouchingEntities = false;
        shot.KillOnOffscreen = false;
        shot.Velocity = (6, 0);
        shot.PreThink(); shot.DoFrame(); shot.PostThink();
        Assert.Equal((FixedSingle)126, shot.Origin.X);
        Assert.Equal((FixedSingle)6, shot.Velocity.X);
    }
}
