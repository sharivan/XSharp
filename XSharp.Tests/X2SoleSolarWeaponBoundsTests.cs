using XSharp.Enemies.X2;
using XSharp.Engine;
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
    public void SoleSolarReceivesTheTipAtTheMirroredC525Edges(bool left, bool charged)
    {
        var (body, _, _) = PrepareSolarFlight(true, left, 0, false);
        var hook = new X2StrikeChainWeapon { Charged = charged, Direction = left ? Direction.RIGHT : Direction.LEFT };
        hook.Control.Begin(body.Origin, left, charged);
        var center = body.Origin + (left ? 1 : -1, -3);
        int tip = charged ? 8 : 5;
        foreach (int side in new[] { -1, 1 })
        {
            for (int beyond = 0; beyond <= 1; beyond++)
            {
                hook.Origin = center + (side * (11 + tip + beyond), 0);
                Assert.Equal(beyond == 0, hook.CanHit(body));
                hook.Origin = center + (0, side * (13 + tip + beyond));
                Assert.Equal(beyond == 0, hook.CanHit(body));
            }
        }
    }
}
