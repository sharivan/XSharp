using System.Reflection;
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

    [Theory]
    [InlineData(-45, 2, 16, false, -45, 2)]
    [InlineData(-44, 2, 16, true, -44, 2)]
    [InlineData(54, 2, 16, true, 54, 2)]
    [InlineData(55, 2, 16, false, 55, 2)]
    [InlineData(0, 1, 16, false, 0, 1)]
    [InlineData(0, 2, 16, true, 0, 2)]
    [InlineData(0, 8, 16, true, 0, 6)]
    [InlineData(0, 9, 16, false, -6, 9)]
    [InlineData(0, 2, 0, false, 0, 2)]
    [InlineData(0, 2, 1, true, 0, 2)]
    [InlineData(-41, 9, 16, false, -44, 9)]
    [InlineData(50, 9, 16, false, 54, 9)]
    [InlineData(-37, 9, 16, false, -43, 9)]
    [InlineData(45, 9, 16, false, 51, 9)]
    [InlineData(5, 9, 16, false, -1, 9)]
    [InlineData(6, 9, 16, false, 12, 9)]
    public void X1EagleResolvesTheOuterFacesBeforeTestingBoarding(
        int x, int y, int hp, bool accepted, int resultX, int resultY)
    {
        var deck = Assert.IsType<EagleBoarding>(AdmitAirport(97, true));
        TickRecoveryActor(deck);
        var player = engine.Player;
        player.Origin = deck.Origin + (x + 0.25, y + 0.5);
        // Sample the low seven health bits separately from the death
        // sequence that setting Health to zero would start.
        typeof(Sprite).GetMethod("InitializeHealth", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(player, [(XSharp.Math.Fixed.FixedSingle)hp]);
        TickRecoveryActor(deck);
        Assert.Equal(accepted, deck.BoardingStarted);
        Assert.Equal(accepted, player.IsEncounterHeldBy(deck));
        Assert.Equal(deck.Origin + (resultX + 0.25, resultY + 0.5), player.Origin);
    }
}
