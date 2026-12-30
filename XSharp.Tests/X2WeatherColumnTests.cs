using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WeatherColumnTests
{
    private sealed class WithSourceAttribute : TheoryAttribute
    {
        public WithSourceAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the approved X2 USA image.";
        }
    }

    [Theory]
    [InlineData(1, 0x21)]
    [InlineData(3, 0x2B)]
    public void UnsupportedNeighborsStillRequireAHandler(byte type, byte selector)
    {
        foreach (bool optIn in new[] { false, true })
        {
            var placement = new X2TriggerPlacementBuffer(0, 0, optIn, 0);
            byte[] record = [type, 0, 0, selector, optIn ? (byte)1 : (byte)0, 0, 0];
            Assert.Throws<NotSupportedException>(() => placement.Allocate(record, 0, 0xFA02, 0, []));
            Assert.Empty(placement.Observers);
            Assert.Empty(placement.PendingEnemies);
            Assert.False(placement.Owns(0xFA02));
        }
    }

    private static int Visit(X2TriggerPlacementBuffer placements)
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var bank = rom.AsSpan(0x29 * 0x8000 + rom.Length % 0x8000, 0x8000);
        return X2CameraEventScan.Measure(2879, 224, 2880, 224, bank, 2, [], placements);
    }

    [WithSource]
    [InlineData(0, 0, 8256, 3054)]
    [InlineData(0, 1, 8604, 3054)]
    [InlineData(0, 2, 8952, 3054)]
    [InlineData(0, 14, 12116, 6328)]
    [InlineData(0, 15, 11278, 9602)]
    [InlineData(1, 0, 8430, 3054)]
    [InlineData(40, 0, 14204, 10678)]
    [InlineData(40, 15, 17226, 17226)]
    public void ThirdPedestalClaimsOnlyTheNeighborsWhichFoundSpace(int effects, int bodies, int initial, int repeated)
    {
        static ulong Fill(int count) => (1UL << count) - 1;
        var placement = new X2TriggerPlacementBuffer(0, (ushort)Fill(bodies), true, Fill(effects));
        Assert.Equal(initial, Visit(placement));
        Assert.Equal(repeated, Visit(placement));
        Assert.Equal(Fill(System.Math.Min(40, effects + 1)), placement.OccupiedSmall);
        Assert.Equal((ushort)Fill(System.Math.Min(15, bodies + 2)), placement.OccupiedEnemies);
        Assert.Equal(effects < 40, placement.Owns(0xFB65));
        Assert.Equal(bodies < 15, placement.Owns(0xFB6A));
        Assert.Equal(bodies < 14, placement.Owns(0xFB6F));
        if (effects < 40)
            Assert.Equal(new X2ObserverPlacement((byte)effects, 3136, 336, 0xFB65), Assert.Single(placement.Observers));
        else
            Assert.Empty(placement.Observers);
        Assert.Empty(placement.Markers);
        Assert.Empty(placement.Palettes);
        Assert.Equal(System.Math.Min(2, 15 - bodies), placement.PendingEnemies.Count);
        if (bodies < 15)
            Assert.Equal(new X2PendingEnemy((byte)bodies, 0x20, 0, 3136, 336, 0xFB6A), placement.PendingEnemies[0]);
        if (bodies < 14)
            Assert.Equal(new X2PendingEnemy((byte)(bodies + 1), 0x2B, 0, 3136, 336, 0xFB6F), placement.PendingEnemies[1]);
    }

    [WithSource]
    [InlineData(1)]
    [InlineData(40)]
    public void AResidentObserverKeepsItsOwnLinkAndDoesNotClaimTheTwoEnemyMarkers(int effects)
    {
        var claimed = new X2TriggerPlacementBuffer(0, 0, true, (1UL << effects) - 1, [0xFB65]);
        Assert.Equal(6580, Visit(claimed));
        Assert.Empty(claimed.Observers);
        Assert.Equal(2, claimed.PendingEnemies.Count);
        Assert.Equal(3054, Visit(claimed));
        foreach (var missing in new[]
        {
            new X2TriggerPlacementBuffer(0, 0, true),
            new X2TriggerPlacementBuffer(0, 0, false, 0)
        })
            Assert.Throws<NotSupportedException>(() => Visit(missing));
    }
}
