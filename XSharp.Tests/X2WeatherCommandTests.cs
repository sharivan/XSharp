using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WeatherCommandTests
{
    [Theory]
    [InlineData(6, 2, 8, "0,2,4,8", 222, 3)]
    [InlineData(6, 2, 0, "0,2,0", 138, 1)]
    [InlineData(9, 8, 10, "0,4,8,10", 188, 2)]
    [InlineData(9, 8, 2, "0,4,8,6,2", 270, 0)]
    public void X2WeatherRequestsChangeTheTailBeforeTheAppliedClimate(
        byte region, byte automatic, byte request, string expected, int change, byte climate)
    {
        var weather = new X2WeatherTransition();
        for (int t = 0; t <= change; t++)
        {
            if (t == 2)
            {
                weather.Request(request);
                Assert.Equal(600, weather.RefreshBudget);
            }
            weather.Advance(region, automatic, unchecked((byte)t), () => true);
            if (t == 2) Assert.Equal(expected, string.Join(",", weather.Pending));
            Assert.Equal(t < 2 ? 600 - t : 601 - t, weather.RefreshBudget);
            byte light = t >= change ? climate : region == 6
                ? (byte)(t < 21 ? 1 : t < 138 ? 0 : 1)
                : (byte)(t < 106 ? 1 : t < 188 ? 3 : 1);
            Assert.Equal(light, weather.AppliedWeather);
            if (t == change - 1) Assert.NotEqual(climate, weather.AppliedWeather);
            if (t == change) Assert.Equal(request, weather.Action);
        }
        Assert.Null(weather.TimingControls);
    }

    [Theory]
    [InlineData(3, 3, 0, "0")]
    [InlineData(3, 6, 2, "0,2,4,8")]
    [InlineData(3, 9, 8, "0,4,8")]
    [InlineData(138, 3, 0, "4,8,6,0")]
    [InlineData(138, 6, 2, "4,8")]
    [InlineData(223, 3, 0, "8,6,0")]
    public void X2WeatherRegionChangesKeepTheSuccessorOfABridge(int crossing, byte region, byte candidate, string queue)
    {
        var weather = new X2WeatherTransition();
        for (int t = 0; t < crossing; t++)
        {
            if (t == 2) weather.Request(8);
            weather.Advance(6, 2, (byte)t, () => true);
        }
        weather.Advance(region, candidate, (byte)crossing);
        Assert.Equal(queue, string.Join(",", weather.Pending));
        Assert.Equal(region != 6 ? 600 : 601 - crossing, weather.RefreshBudget);
    }

    [Theory]
    [InlineData(true, 156, 188)]
    [InlineData(false, 137, 169)]
    public void X2WeatherStormHoldsOnlyAfterAcquiringTheTransferActor(bool granted, int leave, int arrived)
    {
        int requests = 0, releases = 0;
        var weather = new X2WeatherTransition();
        for (int t = 0; t <= arrived; t++)
        {
            if (t == 2) weather.Request(10);
            weather.Advance(9, 8, (byte)t, () => { requests++; return granted; }, () => releases++);
            Assert.Equal(t < 106 ? 0 : 1, requests);
            Assert.Equal(t >= arrived - 1 && granted ? 1 : 0, releases);
            if (t == 106) Assert.Equal(granted ? 20 : 0, weather.Hold);
            if (t == leave - 1) Assert.Equal((byte)4, weather.Phase);
            if (t >= leave && t < arrived - 1) Assert.Equal((byte)6, weather.Phase);
            Assert.Equal(t >= 106 && (t < 136 || t >= leave && (!granted || t < arrived - 1)), weather.LightningBlocked);
        }
        Assert.Equal((byte)2, weather.AppliedWeather);
    }

    [Fact]
    public void X2WeatherExplicitZeroSurvivesUntilTheAutomaticRefresh()
    {
        var weather = new X2WeatherTransition();
        for (int t = 0; t <= 602; t++)
        {
            if (t == 2) weather.Request(0);
            weather.Advance(6, 2, unchecked((byte)t));
            if (t >= 138)
                Assert.Equal((byte)(t < 602 ? 1 : 0), weather.AppliedWeather);
            if (t == 600) Assert.Equal(1, weather.RefreshBudget);
            if (t == 601) Assert.Equal(600, weather.RefreshBudget);
        }
    }

    [Fact]
    public void X2WeatherDuplicatesAndInsufficientSpaceStillRenewTheClock()
    {
        var weather = new X2WeatherTransition();
        weather.Advance(6, 2, 0);
        weather.Advance(6, 2, 1);
        weather.Request(2);
        Assert.Equal(600, weather.RefreshBudget);
        Assert.Equal("0,2", string.Join(",", weather.Pending));
        for (int i = 0; i < 13; i++) weather.Request((byte)(2 * (i & 1)));
        weather.Advance(6, 2, 2);
        Assert.Equal(15, weather.Pending.Length);
        weather.Request(8);
        Assert.Equal(600, weather.RefreshBudget);
        Assert.Equal(15, weather.Pending.Length);
        weather.Request(2);
        Assert.Equal(16, weather.Pending.Length);
        weather.Advance(6, 2, 3);
        weather.Request(0);
        Assert.Equal(600, weather.RefreshBudget);
        Assert.Equal(16, weather.Pending.Length);
    }
}
