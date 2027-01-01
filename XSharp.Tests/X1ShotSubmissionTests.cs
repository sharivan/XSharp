using XSharp.Engine.Entities.Weapons;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X1ShotSubmissionUsesTheOwnedAddressAfterReusingAnEarlierRecord(bool fullCharge, bool removeFirst)
    {
        var first = SpawnX1ContactShot(false, out _);
        BusterWeapon Admit(bool charged)
        {
            var shot = (BusterWeapon)(charged
                ? engine.ShootCharged(engine.Player, (150, 100), 34)
                : engine.ShootLemon(engine.Player, (150, 100), false, 34)).Target;
            engine.spawnedEntities.Remove(shot);
            FinishSpawn(shot);
            return shot;
        }

        var survivor = Admit(fullCharge);
        Assert.Equal(0x1228, first.X1ShotAddress);
        Assert.Equal(0x1268, survivor.X1ShotAddress);
        Assert.True(first.Priority > survivor.Priority, "First shot must start in front.");

        first.Kill();
        if (removeFirst)
            FinishRemoval(first);
        var replacement = Admit(false);
        Assert.Equal(0x1228, replacement.X1ShotAddress);
        Assert.Equal(0x1268, survivor.X1ShotAddress);
        Assert.True(replacement.Priority > survivor.Priority,
            $"Reused low record {replacement.Priority} behind the survivor {survivor.Priority}.");

        var later = Admit(false);
        Assert.Equal(0x12A8, later.X1ShotAddress);
        Assert.True(later.Priority < survivor.Priority, "High record must stay behind the survivor.");
        Assert.True(replacement.Priority > survivor.Priority,
            $"Reused low record {replacement.Priority} behind the survivor {survivor.Priority}.");
    }
}
