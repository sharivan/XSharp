using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SpikyChecksAnOverlappingShotOnlyAfterItsFirstSubmission(bool nativeSlots)
    {
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.UseOriginalObjectSlots = nativeSlots;
        PrepareEventSpawning();
        var body = PrepareNativeSpiky();
        body.SpawnOnCameraColumn = true;
        Assert.True(body.OwnsWeaponCollisionPass);
        PrepareBusterSheet();
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var player = engine.Player;
        player.Direction = Direction.RIGHT;
        var shot = Assert.IsType<BusterLemon>(engine.ShootLemon(player, body.Origin, false, 34).Target);
        engine.spawnedEntities.Remove(shot);
        FinishSpawn(shot);
        shot.Origin = body.Origin;
        Assert.True(shot.CanHit(body));

        // The first display is published after the $84:9B43 check.
        body.PreThink();
        body.DoFrame();
        body.PostThink();
        Assert.True(body.OriginalControl.Visible);
        Assert.Equal((FixedSingle)2, body.Health);
        Assert.Equal(LemonState.SHOOTING, shot.State);

        // Keep the same shot in range. The next dispatch must accept it.
        TickSpiky(body);
        Assert.False(body.OriginalControl.Bare); // Standard lemon removes one shell HP.
        Assert.Equal((FixedSingle)1, body.Health);
        Assert.Equal(LemonState.EXPLODING, shot.State);
        Assert.True(X1RegistrationState(body).GetProperty("hitMarker").GetBoolean());
        TickSpiky(body);
        Assert.Equal((FixedSingle)1, body.Health);
        Assert.False(X1RegistrationState(body).GetProperty("hitMarker").GetBoolean());
    }
}
