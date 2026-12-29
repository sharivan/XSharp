using System.Reflection;
using XSharp.Enemies.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2HunterSeaSignalTests
{
    [Theory]
    [InlineData(0x00, true)]
    [InlineData(0x05, true)]
    [InlineData(0x45, true)]
    [InlineData(0x48, true)]
    [InlineData(0x52, true)]
    [InlineData(0xD6, true)]
    [InlineData(0xDB, false)]
    public void X2SeaExitPublishesTheHunterFlagOnlyBeforeParking(int cursor, bool signal)
    {
        var route = new SeaCanthllerRoute();
        route.Reset((384, 1216));
        typeof(SeaCanthllerRoute).GetMethod("PrepareAt", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(route, [cursor]);
        var first = route.Advance(384, 1, () => throw new InvalidOperationException(), broken: true);
        Assert.Equal(signal, first.SignalHunter);
        Assert.Equal(SeaCanthllerRoute.PartPhase.Stop, route.LinkedParts);
        var second = route.Advance(384, 2, () => throw new InvalidOperationException(), broken: true);
        Assert.False(second.SignalHunter);
        Assert.Equal(SeaCanthllerRoute.PartPhase.Follow, route.LinkedParts);
    }
}
