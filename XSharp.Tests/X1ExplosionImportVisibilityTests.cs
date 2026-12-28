using System;
using XSharp.Engine.Entities.Effects;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("Automatic", 0, 0)]
    [InlineData("Automatic", 1, 1)]
    [InlineData(BehindTiles, 1, 0)]
    [InlineData(AboveTiles, 0, 1)]
    public void X1SmallExplosionSamplesThePlayerAtInitialization(string actors, int player, int expected)
    {
        PrepareEventSpawning();
        StagePlayerLayer(LayerFixture("Automatic", actors));
        PrepareFacingSprite<X1SmallExplosionEffect>("Explosion", "Explosion", 22);
        var burst = engine.CreateExplosionEffect((100, 100), ExplosionEffectSound.NONE, XSharp.Engine.Content.OriginalGame.X1).Target;
        engine.Player.Layer = player;
        engine.CompleteGameplaySpawns();
        Assert.IsType<X1SmallExplosionEffect>(burst);
        engine.Player.Layer = 1 - player;
        Assert.Equal(expected, burst.Layer);
        Assert.Contains(burst, engine.GetSprites(expected));
    }

    // Vile initial snapshot, then the second Bee Blader at sample 656. The
    // checkpoint view intentionally gives the opposite result on import.
    [Theory]
    [InlineData(1, "01010000407E1C7CB3010205A80E81000024000172A8088B0000000140F94000", 20, true)]
    [InlineData(1, "01010000407E1C7CB3010205A80E81000034000172A8088B0000000140F94000", 20, true)]
    [InlineData(2, "01010000B06E1C09B3010205A80E8100002400016CA80889000030FE10F94000", 15, true)]
    [InlineData(0, "0101000000140D200E020205680E0000002400015DA808850000000000072000", 1, false)]
    public void X1ImportedExplosionUsesSavedSubmissionBeforeFirstCameraUpdate(
        int slot, string hex, int frame, bool submitted)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<X1SmallExplosionEffect>("Explosion", "Explosion", 22);
        engine.UseOriginalObjectSlots = true;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.Camera.SetOrigin(3332, submitted ? 384 : 500, false);

        var burst = Assert.IsType<X1SmallExplosionEffect>(
            X1SmallExplosionEffect.Import(engine, slot, Convert.FromHexString(hex)));
        SpawnImportedActor(burst);
        Assert.Equal((Convert.FromHexString(hex)[0x11] >> 4) & 1, burst.Layer);
        Assert.Equal(submitted, burst.Visible);
        Assert.Equal(slot, burst.NativeSlot);
        Assert.Equal(frame, burst.CurrentAnimation.CurrentFrame);
        Assert.False(burst.MarkedToRemove);

        // Imported actors are already live. The regular pre-think pass
        // enables their first controller tick after the initial sample.
        burst.PreThink();
        engine.Camera.SetOrigin(submitted ? 7338 : 3332, 384, false);
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(!submitted, burst.MarkedToRemove);
        if (!submitted)
            return;

        // The imported bit must not pin the actor on later scrolls.
        burst.PreThink();
        engine.Camera.SetOrigin(3332, 384, false);
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(burst.MarkedToRemove);
    }
}
