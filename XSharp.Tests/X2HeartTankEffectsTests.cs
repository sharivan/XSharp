using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class PlayerWeaponSchedulingTests
{
    [Theory]
    [InlineData(20, 89)]
    [InlineData(31, 85)]
    [InlineData(32, 0)]
    public void X2HeartTankEffectsAdvanceOnlyTheChargePaletteThroughRelease(int capacity, int release)
    {
        engine.PlayerProfile = PlayerProfile.X2;
        engine.HealthCapacity = capacity;
        player.Health = 16;
        PrepareScreenClock();
        Set("precachedPalettesByName", new Dictionary<string, int>());
        var contact = new SnesBusterChargeControl.State(133, 6, 2, 1, 2);
        player.RestoreNativeBusterCharge(contact, 0);
        engine.StartHeartTankAcquiring();
        Assert.Equal(contact, player.NativeBusterChargeState);
        Assert.Equal(release > 0, engine.Freezing);
        for (int visit = 1; visit <= release + 1; visit++)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
            int elapsed = System.Math.Min(visit, release);
            byte next = (byte)(((elapsed + 1) & 2) ^ 2);
            Assert.Equal(contact with { PaletteTimer = (byte)(1 + (elapsed & 1)), PaletteIndex = next },
                player.NativeBusterChargeState);
            Assert.Equal(next ^ 2, player.AppliedChargePalette);
            Assert.Equal(visit < release, engine.Freezing);
            Assert.Equal(visit == release, engine.IsPlayerUpdateHeld(player));
        }
    }
}

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X2HeartTankEffectsCopyTheMovedPlayerToEquippedArmorOnContact()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.PlayerProfile = PlayerProfile.X2;
        engine.UseOriginalObjectSlots = true;
        engine.HealthCapacity = 20;
        player.Health = 16;
        var ram = new byte[8192];
        ram[0xAE8] = 1;
        ram[0xAE8 + 16] = 0x5D;
        ram[0xAE8 + 7] = 0x30;
        player.RestoreX2ArmorFollowers(ram, new ArmorLoadout { Arms = new(OriginalGame.X2) });
        player.Origin = (52.75, 301.25);
        engine.StartHeartTankAcquiring();
        Assert.True(engine.Freezing);
        var arms = player.X2Followers.Arms;
        Assert.Equal(52 << 16, arms.X);
        Assert.Equal((301 << 16) | 0x3000, arms.Y);
        player.Origin = (65, 310);
        player.AdvanceX2ArmorFollowers();
        Assert.Equal(52 << 16, arms.X);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(20, 11)]
    [InlineData(32, 12)]
    public void X2HeartTankEffectsFinishThePalettePassWhenContactStartsAHold(int capacity, int remaining)
    {
        PrepareX2PaletteStage(true);
        engine.PlayerProfile = PlayerProfile.X2;
        engine.HealthCapacity = capacity;
        var player = Target();
        player.Health = 16;
        player.Origin = (128, 112);
        engine.ForegroundPalette = engine.BackgroundPalette = new AnimationPalette();
        var animation = X2TestPalette(0x20, 128, 128, 120, 12, 4, 6);
        animation.Spawn();
        animation.NotifySpawn();
        animation.PostSpawn();
        for (int i = 0; i < 3 && animation.Remaining != 12; i++)
            animation.AdvanceSequence();
        Assert.Equal(12, animation.Remaining);
        engine.StartHeartTankAcquiring();
        Assert.Equal(remaining, animation.Remaining);
    }
}
