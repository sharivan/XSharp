using XSharp.Bosses.X1;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, -15, -15, false)]
    [InlineData(true, -14, -15, true)]
    [InlineData(false, -13, -15, true)]
    [InlineData(true, -12, -15, true)]
    [InlineData(false, -11, -14, true)]
    public void X1EagleRechecksTheNewSupportBeforeCarryingTheFirstRise(bool slots, int offset, int result, bool carried)
    {
        var deck = Assert.IsType<EagleBoarding>(AdmitAirport(97, slots));
        TickRecoveryActor(deck);
        var player = engine.Player;
        var start = deck.Origin;
        player.Origin = start + (0.25, 2.5);
        TickRecoveryActor(deck);
        Assert.True(player.IsEncounterHeldBy(deck));
        for (int i = 1; i <= 16; i++)
        {
            TickRecoveryActor(deck);
            Assert.Equal(start, deck.Origin);
            Assert.Equal(start + (0.25, 0.5 - new[] { 0, 5, 9, 13 }[System.Math.Min(3, i / 4)]), player.Origin);
        }
        Assert.Equal(EagleBoarding.Step.Moving, deck.Phase);
        player.Origin = start + (0.25, offset + 0.5);
        TickRecoveryActor(deck);
        Assert.Equal(start - (0, 1), deck.Origin);
        Assert.Equal(start + (0.25, result + 0.5), player.Origin);
        Assert.Equal(carried, deck.GetPlayerSolidContact(player).CarriesUp);
        TickRecoveryActor(deck);
        Assert.Equal(start - (0, 2), deck.Origin);
        Assert.Equal(start + (0.25, -15.5), player.Origin);
    }
}
