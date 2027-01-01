using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3BusterOrderTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OrdinaryRequestsEnterTheFrontListBeforeTheSparkAndPlayer(bool slots)
    {
        using var stage = new PackagedStage(slots) { ProfileOverride = PlayerProfile.X3 };
        stage.LoadX3(5, 0, levelTest: true);
        var game = stage.Game;
        var player = game.Player;
        var spark = game.CreateX3SmallEffect<X3GroundDashSpark>(player.Origin);
        var dust = game.CreateX3SmallEffect<X3DashDust>(player.Origin);
        var half = Assert.IsType<NativeX3Buster>(game.ShootSemiCharged(player, player.Origin).Target);
        var dash = Assert.IsType<NativeX3Buster>(game.ShootLemon(player, player.Origin, true).Target);
        var lemon = Assert.IsType<NativeX3Buster>(game.ShootLemon(player, player.Origin, false).Target);
        var full = Assert.IsType<NativeX3Buster>(game.ShootCharged(player, player.Origin).Target);
        Assert.Equal(new byte[] { 1, 6, 0, 3 }, new[] { half.WeaponId, dash.WeaponId, lemon.WeaponId, full.WeaponId });
        foreach (var shot in new[] { half, dash, lemon, full })
        {
            Assert.False(shot.ZeroFollowup);
            Assert.Equal((byte)0, shot.ReleasedQueue);
            Assert.Equal(-1, shot.GetSpawnPriority([player, spark]));
            Assert.Equal(0, spark.GetSpawnPriority([shot]));
        }
        Assert.Equal(0, dash.GetSpawnPriority([half]));
        if (!slots) return;

        var pool = game.X3WeaponPool().Pool;
        Assert.True(pool.TryGetOwnedSlot(half.Index, out var low));
        Assert.True(pool.TryGetOwnedSlot(dash.Index, out var high));
        Assert.Equal(0x10D8, low.Address);
        Assert.Equal(0x1118, high.Address);
        Assert.Equal(-1, half.GetSpawnPriority([dust, dash]));
        Assert.Equal(1, dash.GetSpawnPriority([dust, half]));
        half.Kill();
        var replacement = Assert.IsType<NativeX3Buster>(game.ShootLemon(player, player.Origin, false).Target);
        Assert.True(pool.TryGetOwnedSlot(replacement.Index, out var reused));
        Assert.Equal(low.Address, reused.Address);
        Assert.Equal(-1, replacement.GetSpawnPriority([dust, full, lemon, dash]));
        Assert.Equal(0, dash.GetSpawnPriority([replacement]));
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(true, 2)]
    [InlineData(false, 1)]
    [InlineData(false, 2)]
    public void SecondStockOnlyGoesBehindTheTrailDuringTheArmAction(bool active, byte level)
    {
        using var stage = new PackagedStage(true) { ProfileOverride = PlayerProfile.X3 };
        stage.LoadX3(5, 0, levelTest: true);
        var game = stage.Game;
        var player = game.Player;
        if (active)
        {
            var arm = new X3ArmFiringControl();
            arm.Begin(true, false);
            player.RestoreNativeArmFiring(arm.Snapshot);
        }
        Assert.Equal(active, player.NativeArmFiringState.Active);
        Assert.True(game.FireX3StoredArmShot(player, true, level, 89));
        var shot = Assert.Single(game.Entities.OfType<NativeX3Buster>());
        Assert.Equal(level == 1 ? 1 : 3, shot.WeaponId);
        Assert.Equal(active, shot.ZeroFollowup);
        player.RestoreNativeArmFiring(default);
        Assert.Equal((byte)(active ? 4 : 0), shot.ReleasedQueue);
        var trail = new X3BusterTrailEffect();
        Assert.Equal(active ? 0 : -1, shot.GetSpawnPriority([player, trail]));
        Assert.Equal(active ? -1 : 0, trail.GetSpawnPriority([shot]));
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    public void ImportedBusterLeavesTheHostsListsUnchanged(OriginalGame host)
    {
        using var stage = new PackagedStage(true) { ProfileOverride = PlayerProfile.X3 };
        if (host == OriginalGame.X1) stage.LoadX1(1, 0, levelTest: true);
        else stage.LoadX2(1, 0, levelTest: true);
        Assert.Equal(host, stage.Game.CurrentGame);
        foreach (byte id in new byte[] { 0, 1, 3, 6 })
            Assert.Null(new NativeX3Buster { WeaponId = id }.ReleasedQueue);
        Assert.Null(new X3WeaponImpact().ReleasedQueue);
    }

    [Fact]
    public void TheBufferedListSelectionKeepsTheExistingNamedSnapshotField()
    {
        var field = typeof(NativeX3Buster).GetField("<ZeroFollowup>k__BackingField",
            BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.NotNull(field);
        Assert.True(field.IsDefined(typeof(NamedSnapshotOnlyAttribute), false));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StationaryImpactsLeadTheShotsAndRetainTheirSelectorAfterRetirement(bool slots)
    {
        using var stage = new PackagedStage(slots) { ProfileOverride = PlayerProfile.X3 };
        stage.LoadX3(5, 0, levelTest: true);
        var game = stage.Game;
        var shot = new NativeX3Buster { WeaponId = 1 };
        game.EmitX3WeaponImpact(game.Player.Origin, 0);
        var impact = Assert.Single(game.Entities.OfType<X3WeaponImpact>());
        Assert.Equal((byte)0xFF, impact.ReleasedQueue);
        Assert.Equal(-1, impact.GetSpawnPriority([shot]));
        Assert.Equal(0, shot.GetSpawnPriority([impact]));
        if (!slots) return;

        var pool = SnesObjectPoolController.GetOrCreate(game, 0x1818, 32, 40).Pool;
        impact.CreateResources();
        impact.NotifySpawn();
        impact.PostSpawn();
        var address = impact.NativeSlot.Address;
        game.EmitX3WeaponImpact(game.Player.Origin, 0);
        var later = Assert.Single(game.Entities.OfType<X3WeaponImpact>(), e => e != impact);
        Assert.True(address < later.NativeSlot.Address);
        Assert.Equal(-1, impact.GetSpawnPriority([later]));
        impact.Kill();
        game.EmitX3WeaponImpact(game.Player.Origin, 0);
        var reused = Assert.Single(game.Entities.OfType<X3WeaponImpact>(), e => !e.MarkedToRemove && e != later);
        Assert.Equal(address, reused.NativeSlot.Address);
        Assert.Equal(0xFF, pool.ReadRetainedByte(reused.Index, 0x12));
        Assert.Equal(-1, reused.GetSpawnPriority([later]));
    }
}
