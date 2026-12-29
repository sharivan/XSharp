using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SilkShotTests
{
    private static readonly Lazy<NativeSpecialWeaponArt> Source = new(() =>
    {
        using var stream = typeof(X2SilkShotTests).Assembly.GetManifestResourceStream("Weapons/X2/SilkShot.bin");
        Assert.NotNull(stream);
        return new NativeSpecialWeaponArt(stream, OriginalGame.X2, 6);
    });

    private static X2SilkShotControl Start(byte material, bool charged = false, byte member = 0,
        bool release = false, bool right = true, byte? live = null, bool height = false)
    {
        X2SilkShotControl s = new();
        s.Begin(Source.Value, member != 0 ? (100, 100) : (right ? 125 : 75, 94), right,
            charged, member, release, material, live ?? material, height, 0, 0, () => 0);
        return s;
    }

    private static void Tick(ref X2SilkShotControl s, int t, bool held = true, bool right = true,
        bool wall = false, Vector delta = default)
    {
        s.Step(Source.Value, new((right ? 125 : 75, 94), delta, right, held), t, 0, 0,
            (_, _) => wall ? (CollisionData)0x33 : 0, () => 0);
    }

    [Theory]
    [InlineData(0, 9, 2, -288)]
    [InlineData(1, 24, 3, -448)]
    [InlineData(2, 27, 1, 768)]
    [InlineData(4, 30, 127, -688)]
    public void PriorGroundContactAndReboundAreProcessedBeforeTerrain(byte m, int id, int bounces, int speed)
    {
        var s = Start(m);
        Assert.Equal(id, s.Weapon);
        Assert.Equal(bounces, s.Count);
        Assert.Equal(new Vector(2, -3), s.Velocity);
        Assert.Equal(0x48, s.Cue);
        s.RestoreMotion((2, 3), 4);
        Tick(ref s, 1);
        Assert.Equal(bounces - 1, s.Count);
        Assert.Equal(FixedSingle.FromSubpixels(speed), s.Velocity.Y);
        Assert.Equal(bounces == 1 ? 125 : 127, s.Origin.X.Floor());
        Assert.Equal(bounces == 1 ? 2 : 0, s.Phase);
    }

    [Fact]
    public void ReboundTestsAccumulatorLowBitsAndClampsOnlyTheHighByte()
    {
        var s = Start(0);
        s.RestoreMotion((2, FixedSingle.FromSubpixels(769)), 4);
        Tick(ref s, 1);
        Assert.Equal(2, s.Phase);
        Assert.Equal(new Vector(125, 94), s.Origin);
        Tick(ref s, 2);
        Assert.True(s.Split);
        Assert.Equal(10, s.Routine);
        Tick(ref s, 3);
        Assert.False(s.Alive);
        s = Start(0);
        for (int t = 1; t <= 33; t++) Tick(ref s, t);
        Assert.Equal(FixedSingle.FromSubpixels(1888), s.Velocity.Y);
        Assert.Equal(FixedSingle.FromSubpixels(51808), s.Origin.Y);
    }

    [Theory]
    [InlineData(1, 5, 5)]
    [InlineData(2, -5, 5)]
    [InlineData(3, 5, -5)]
    [InlineData(4, -5, -5)]
    public void ShardsReadLiveAliasAndInheritedSpeed(byte member, int dx, int up)
    {
        var s = Start(4, member: member, live: 0);
        Assert.Equal(9, s.Weapon);
        Assert.False(s.CanDamage);
        Tick(ref s, 1);
        Assert.True(s.CanDamage);
        Assert.Equal(new Vector(dx, -up), s.Velocity);
        Assert.Equal(new Vector(100, 100), s.Origin);
        Tick(ref s, 2);
        Assert.Equal(new Vector(100 + dx, 100 - up), s.Origin);
        s.Contact();
        Tick(ref s, 3);
        Assert.Equal(10, s.Routine);
        Assert.False(s.Split);
    }

    [Fact]
    public void TimedLaunchDeceleratesAndSplitsAfterTheApex()
    {
        var s = Start(3);
        for (int t = 1; t <= 20; t++) Tick(ref s, t);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(44160), FixedSingle.FromSubpixels(17984)), s.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(64), FixedSingle.FromSubpixels(-608)), s.Velocity);
        Tick(ref s, 21);
        Assert.Equal(new Vector(0, -1), s.Velocity);
        for (int t = 22; t <= 30; t++) Tick(ref s, t);
        Assert.Equal(2, s.Phase);
        Tick(ref s, 31);
        Assert.True(s.Split);
        Assert.False(s.Burst);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ColdShardsIgnoreAdmissionLossAndMoveOnTheLastOddTick(bool charged)
    {
        var s = Start(3, charged, 1, charged);
        if (charged)
        {
            Tick(ref s, 0);
            s.Contact();
            Tick(ref s, 0);
        }
        Tick(ref s, 1);
        if (!charged) Assert.Equal(new Vector(108, 104), s.Origin);
        var start = s.Origin;
        for (int t = 2; t <= 61; t++)
        {
            Tick(ref s, t);
            Assert.Equal(t % 2 == 1, s.Visible);
            Assert.Equal(start + new Vector(0, t - 1), s.Origin);
        }
        Assert.Equal(10, s.Routine);
        Tick(ref s, 62);
        Assert.False(s.Alive);
    }

    [Theory]
    [InlineData(0, 18)]
    [InlineData(1, 31)]
    [InlineData(2, 32)]
    [InlineData(3, 33)]
    [InlineData(4, 34)]
    public void DelayedReleaseHasOneDebitAndFollowsTheMovingOwner(byte m, int alias)
    {
        var s = Start(m, true, 1);
        Assert.Equal(alias, s.Weapon);
        Assert.Equal(0x4B, s.Cue);
        Assert.False(s.CanDamage);
        for (int t = 1; t <= 32; t++) Tick(ref s, t, delta: t == 1 ? (2, -1) : default);
        Assert.Equal(new Vector(94, 91), s.Origin);
        for (int t = 33; t <= 38; t++) Tick(ref s, t, held: t != 38);
        Assert.Equal(new Vector(117, 94), s.Origin);
        Assert.False(s.Debit);
        Tick(ref s, 39, false);
        Assert.True(s.Debit);
        Assert.True(s.CanDamage);
        Tick(ref s, 40, false);
        Assert.False(s.Debit);
        Assert.Equal(new Vector(121, FixedSingle.FromSubpixels(23840)), s.Origin);
    }

    [Theory]
    [InlineData(1, 117, 94, 0, 8)]
    [InlineData(2, 121, 84, -8, 8)]
    [InlineData(3, 129, 98, -8, 0)]
    [InlineData(4, 133, 86, -8, -8)]
    [InlineData(5, 121, 82, 0, -8)]
    [InlineData(6, 121, 102, 8, 8)]
    [InlineData(7, 123, 92, 8, 0)]
    [InlineData(8, 135, 94, 8, -8)]
    public void ImmediateReleaseHitsATileThenFansOut(byte ordinal, int x, int y, int dx, int dy)
    {
        var s = Start(1, true, ordinal, true);
        Tick(ref s, 1);
        Assert.Equal(new Vector(x, y), s.Origin);
        Assert.True(s.Debit);
        Tick(ref s, 2, wall: true);
        Assert.Equal(6, s.Phase);
        Assert.Equal(new Vector(x, y), s.Origin);
        Tick(ref s, 3);
        Assert.Equal(new Vector(dx, dy), s.Velocity);
        Assert.True(s.Burst);
        Assert.Equal(0x4C, s.Cue);
        Tick(ref s, 4);
        Assert.Equal(new Vector(x + dx, y + dy), s.Origin);
        s.Contact();
        Tick(ref s, 5);
        Assert.Equal(10, s.Routine);
    }

    [Theory]
    [InlineData(5, 2)]
    [InlineData(6, 1)]
    public void RoomItemPathsRefundOrRequestExactlyOnePickup(byte material, int item)
    {
        var parent = Start(material);
        Assert.False(parent.Alive);
        Assert.True(parent.Refund);
        var s = Start(material, true, 1);
        Assert.False(s.Visible);
        for (int t = 1; t < 31; t++)
        {
            Tick(ref s, t, held: false);
            Assert.Equal(0, s.Item);
            Assert.False(s.CanDamage);
            Assert.False(s.Debit);
        }
        Tick(ref s, 31);
        Assert.Equal(item, s.Item);
        Assert.Equal(new Vector(84, 76), s.Origin);
        Tick(ref s, 32);
        Assert.Equal(0, s.Item);
        Assert.False(s.Alive);
    }
}
