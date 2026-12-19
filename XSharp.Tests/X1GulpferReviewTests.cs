using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1GulpferReviewTests
{
    private sealed class Host : IX1GulpferServices
    {
        public Vector PlayerOrigin { get; set; }
        public Box PlayerHitbox => PlayerOrigin + new Box(-8, -15, 16, 30);
        public bool CanCapturePlayer => !OwnsPlayer;
        public bool OwnsPlayer { get; private set; }
        public bool JumpPressed => false;
        public bool HorizontalHeld => false;
        public bool CapturePlayer() => OwnsPlayer = true;
        public void SuctionPlayer(Vector delta) => PlayerOrigin += delta;
        public void PlaceCapturedPlayer(Vector origin, bool swallowed) => PlayerOrigin = origin;
        public void ReleasePlayer() => OwnsPlayer = false;
        public void DamagePlayer(int damage) { }
        public void DeathSound() { }
        public void EmitBubble(bool rising, int horizontalOffset) { }
        public byte NextRandom() => 0;
        public byte Terrain(ushort x, ushort y) => 0x0D;
    }

    private static (X1GulpferControl Fish, Host Host) Swallow(int homeX, int direction)
    {
        var host = new Host { PlayerOrigin = (homeX + direction * 31, 200) };
        var fish = new X1GulpferControl();
        fish.Initialize((homeX, 200));
        for (int i = 0; i < 30; i++)
            fish.Advance(host);
        Assert.Equal(new Vector(homeX + direction * 15, 200), fish.Origin);
        fish.Advance(host);
        Assert.True(host.OwnsPlayer);
        for (int i = 0; i < 18; i++)
            fish.Advance(host);
        Assert.True(fish.Swallowed);
        Assert.Equal(8, fish.Animation.Frame);
        return (fish, host);
    }

    [Fact]
    public void SwallowedPatrolTurnsAfterCrossingZeroEvenWithoutSideContact()
    {
        var (fish, host) = Swallow(47, -1);
        for (int i = 0; i < 64; i++)
            fish.Advance(host);

        Assert.Equal(new Vector(0, 200), fish.Origin);
        Assert.False(fish.Right);
        Assert.Equal(9, fish.Animation.Frame);
        Vector playerAtZero = host.PlayerOrigin;
        Assert.Equal(0, playerAtZero.X.Floor());

        fish.Advance(host);
        Assert.Equal(new Vector(-0.5, 200), fish.Origin);
        Assert.Equal(playerAtZero + (-1, 0), host.PlayerOrigin);
        Assert.Equal(0, fish.Contacts & 3);
        Assert.True(fish.Right);
        Assert.Equal(-128, fish.Horizontal);
        Assert.Equal(10, fish.Animation.Frame);

        // The next anchor comparison sees the wrapped coordinate as an unsigned word.
        fish.Advance(host);
        Assert.Equal(new Vector(-1, 200), fish.Origin);
        Assert.Equal(playerAtZero + (-1, 0), host.PlayerOrigin);
        Assert.True(fish.Right);
        Assert.Equal(-128, fish.Horizontal);
        Assert.True(fish.Swallowed);
        Assert.True(host.OwnsPlayer);
    }

    [Fact]
    public void SignedWorldCoordinatesRoundTripThroughBothNativePositionWords()
    {
        var fish = new X1GulpferControl();
        var origin = new Vector(-0.25, -1.75);
        fish.Initialize(origin);
        Assert.Equal(origin, fish.Origin);
    }

    [Theory]
    [InlineData(-1, 225, 72.5)]
    [InlineData(1, 226, 328.0)]
    public void PatrolReversesBeforeMovingAtTheOutwardIntegerAnchor(int direction, int steps, double atBound)
    {
        var (fish, host) = Swallow(200, direction);
        for (int i = 0; i < steps; i++)
            fish.Advance(host);
        Assert.Equal(new Vector(atBound, 200), fish.Origin);
        Assert.Equal(direction > 0, fish.Right);
        Assert.Equal(direction * 128, fish.Horizontal);

        fish.Advance(host);
        Assert.Equal(new Vector(atBound - direction * 0.5, 200), fish.Origin);
        Assert.Equal(direction < 0, fish.Right);
        Assert.Equal(-direction * 128, fish.Horizontal);
        Assert.True(fish.Swallowed);
    }
}
