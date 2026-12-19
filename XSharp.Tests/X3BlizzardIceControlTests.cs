using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Buffalo = XSharp.Bosses.X3.BlizzardBuffaloControl;
using Ice = XSharp.Bosses.X3.BlizzardIceControl;

namespace XSharp.Tests;

public sealed class X3BlizzardIceControlTests
{
    private static readonly Ice.Input Room = new(100, (0, 0));
    private static Ice.Terrain Air(Vector origin) => new(origin);
    private static Ice.Terrain Unexpected(Vector _) => throw new InvalidOperationException("Unexpected terrain probe.");

    private static Ice Create(int bias = 0, Direction facing = Direction.LEFT)
    {
        var ice = new Ice();
        ice.Initialize(new Buffalo.Projectile((100, 140), facing, bias, Beam: false, Allocated: true));
        return ice;
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to verify the reviewed X3 projectile.";
        }
    }

    [SourceFact]
    public void AllocationMotionRetirementAndCollisionMatchTheSupportedRevision()
    {
        var source = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", source.Sha1);
        string Hash(int start, int length) => Convert.ToHexString(SHA256.HashData(source.Read(start, length)));
        Assert.Equal("25F69285450F69C9C3CD056A32A29913E6583C5DC20C8D9EEA0CB60F8DE1CE81", Hash(0x03CE2F, 115));
        Assert.Equal("E04C42243A6D6CC7BE491051818BAA061992EE0211E123AEC7F7D9FC4470E042", Hash(0x089CE6, 97));
        Assert.Equal("BF20200DA857F984D3F5962CA2C10FDF4A61E039A36FC7F1A2750BC2544CDB29", Hash(0x089D7C, 247));
        Assert.Equal("06E6DF8777D7EE46949E88419301F508DDCCB76D96D9066D1E86BA01C57FE805", Hash(0x089F4E, 29));
        Assert.Equal("CF04E1D2A550410F8939FB793F0A89314A4A51424307EC035C36A45877EB8BEF", Hash(0x06EE55, 44));
        Assert.Equal(0x3FB59C, source.Number(0x3F8000 + Ice.Group * 3, 3));
        Assert.Equal("AEDB0BB0B3E19E3A11AA7B89BBFC9DB50D7B2F78D1525F7E492074EC15E2BC0F", Hash(0x3FB5D3, 14));
        Assert.Equal("A2F0DD6B371C00B7A3D45FA62556D94D8BD87C1524B82A1F714DFB38283A60CE", Hash(0x3FB600, 22));
        int row = 0x06E4A5 + source.Number(0x06E4A5 + 2 * Create().Receiver, 2);
        Assert.Equal(0x06E55D, row);
        for (int column = 0; column < 38; column++)
            Assert.Equal(source.Number(row + column), Ice.DamageFor(column));
    }

    [Fact]
    public void OnlyAnAllocatedOrdinaryShotCanOwnAnIceSlot()
    {
        var ice = new Ice();
        var shot = new Buffalo.Projectile((0, 0), Direction.LEFT, 0, false, false);
        Assert.Throws<ArgumentException>(() => ice.Initialize(shot));
        Assert.Throws<ArgumentException>(() => ice.Initialize(shot with { Allocated = true, Beam = true }));
        Assert.False(ice.Active);
    }

    [Theory]
    [InlineData(180, -32, 288)]
    [InlineData(180, 0, 480)]
    [InlineData(180, 32, 672)]
    [InlineData(20, 32, -288)]
    [InlineData(6100, 0, -29536)]
    public void AdmissionSamplesTheActualPlayerAndMovesOnlyOnTheNextDispatch(int playerX, int bias, int dx)
    {
        var ice = Create(bias);
        ice.Advance(Room with { PlayerX = playerX }, Unexpected);
        Assert.Equal(new Vector(100, 140), ice.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(dx), -6), ice.Velocity);
        Assert.Equal((1, 4, 5), (ice.Selector, ice.Frame, ice.Remaining));
        Assert.False(ice.Visible);
        var moved = new Vector(100 + dx / 256.0, 134.25);
        ice.Advance(Room, p => { Assert.Equal(moved, p); return new Ice.Terrain(p); },
            touch: _ => throw new InvalidOperationException());
        Assert.Equal(moved, ice.Origin);
        Assert.Equal(4, ice.Remaining);
    }

    [Fact]
    public void FlightLoopsAtTwentyAndGravityReversesAfterTheZeroVelocityStep()
    {
        var ice = Create();
        ice.Advance(Room, Unexpected);
        for (int i = 1; i <= 24; i++)
        {
            ice.Advance(Room, Air);
            Assert.Equal(4 + i / 5 % 4, ice.Frame);
        }
        Assert.Equal(Vector.NULL_VECTOR, ice.Velocity);
        Assert.Equal(new Vector(100, 71), ice.Origin);
        ice.Advance(Room, Air);
        Assert.Equal(new Vector(100, 71.25), ice.Origin);
    }

    [Theory]
    [InlineData(true, true, true, false, 5, 150, 138, 150, 126)]
    [InlineData(false, true, false, true, 7, 158, 130, 170, 130)]
    [InlineData(false, false, true, false, 7, 142, 130, 130, 130)]
    [InlineData(false, true, true, false, 7, 142, 130, 130, 130)]
    public void ImpactPrioritizesFloorAndAppliesTheNativeOffsetAfterTerrainCorrection(
        bool floor, bool rightWall, bool leftWall, bool right, int selector, int x, int y, int cx, int cy)
    {
        var ice = Create();
        ice.Advance(Room, Unexpected);
        var impact = ice.Advance(Room with { Shatter = true },
            _ => new Ice.Terrain((150.25, 130.75), floor, rightWall, leftWall),
            overlapsOwner: _ => throw new InvalidOperationException());
        Assert.False(impact.SpawnFragments);
        Assert.True(ice.Embedded);
        Assert.Equal(right, ice.Right);
        Assert.Equal(new Vector(x + 0.25, y + 0.75), ice.Origin);
        Assert.Equal(new Ice.Contact(new Vector(cx, cy), floor ? 14 : 16, floor ? 16 : 14, 3), ice.Hitbox);
        Assert.Equal((selector, floor ? 15 : 17, 5), (ice.Selector, ice.Frame, ice.Remaining));
        for (int tick = 2; tick <= 12; tick++)
            ice.Advance(Room, Unexpected);
        Assert.Equal((selector, floor ? 16 : 18, 255), (ice.Selector, ice.Frame, ice.Remaining));
        var copy = BossSnapshot.Restore(ice);
        foreach (var spike in new[] { ice, copy })
        {
            spike.Advance(Room, Unexpected);
            Assert.Equal((selector + 1, 254), (spike.Selector, spike.Remaining));
            Assert.Equal(new Vector(x + 0.25, y + 0.75), spike.Origin);
        }
    }

    [Fact]
    public void OffscreenMotionContinuesAndThePreviousVisibilityControlsDamage()
    {
        var ice = Create();
        ice.Advance(Room, Unexpected);
        ice.Advance(Room with { Camera = (133, 0) }, Air);
        Assert.False(ice.Visible);
        ice.Advance(Room with { Camera = (132, 0) }, Air, weaponDamage: _ => throw new InvalidOperationException());
        Assert.True(ice.Visible);
        int touches = 0;
        ice.Advance(Room with { Camera = (-188, 0) }, Air, touch: _ => touches++);
        Assert.Equal(1, touches);
        Assert.False(ice.Visible);
        Assert.True(ice.Active);
    }

    [Fact]
    public void NonlethalWeaponsStillAllowContactButLethalDamageShattersBeforeTouch()
    {
        var ice = Create();
        ice.Advance(Room, Unexpected);
        ice.Advance(Room, Air);
        Assert.Equal(6, ice.Health);
        Assert.Equal(0, Ice.DamageFor(0x0C));
        Assert.Equal(0, Ice.DamageFor(0x15));
        Assert.Equal(0, Ice.DamageFor(-1));
        Assert.Equal(0, Ice.DamageFor(38));
        int touches = 0;
        Ice.Result Shoot() => ice.Advance(Room, Air, weaponDamage: _ => Ice.DamageFor(0), touch: _ => touches++);
        Assert.Equal(0x20, Shoot().DamageCue);
        Assert.Equal((3, 1), (ice.Health, touches));
        var lethal = Shoot();
        Assert.Equal((0, 1), (ice.Health, touches));
        Assert.Equal(0x2C, lethal.Cue);
        Assert.True(lethal.SpawnFragments);
        Assert.False(lethal.RetireShard);
        Assert.True(ice.Active);
        Assert.Equal(Ice.Phase.Breaking, ice.State);
        var restored = BossSnapshot.Restore(ice);
        foreach (var shot in new[] { ice, restored })
        {
            var done = shot.Advance(Room with { OwnerDefeated = true }, Unexpected);
            Assert.Equal(new Ice.Result(RetireShard: true), done);
            Assert.False(shot.Active);
            Assert.Equal(default(Ice.Result), shot.Advance(Room, Unexpected));
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EitherOwnerEdgeContactOrShatterFlagBreaksTheSpikeBeforeWeapons(bool flag)
    {
        var ice = Create();
        ice.Advance(Room, Unexpected);
        ice.Advance(Room, p => new Ice.Terrain(p, Floor: true));
        var center = ice.Hitbox.Origin;
        Assert.False(ice.Advance(Room, Unexpected,
            overlapsOwner: box => box.Intersects(center + (49, 48), 34, 32)).SpawnFragments);
        var result = ice.Advance(Room with { Shatter = flag }, Unexpected,
            overlapsOwner: box => !flag && box.Intersects(center + (48, 48), 34, 32),
            weaponDamage: _ => throw new InvalidOperationException());
        Assert.True(result.SpawnFragments);
        Assert.Equal(0x2C, result.Cue);
        Assert.True(ice.Advance(Room, Unexpected).RetireShard);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OwnerDefeatUsesSharedCleanupWithoutFragmentsOrOrdinaryCounterDebit(bool embedded)
    {
        var ice = Create();
        ice.Advance(Room, Unexpected);
        ice.Advance(Room, p => new Ice.Terrain(p, Floor: embedded));
        var result = ice.Advance(Room with { OwnerDefeated = true, Shatter = true }, Unexpected);
        Assert.True(result.SpawnCleanupEffect);
        Assert.Equal(0x23, result.Cue);
        Assert.False(result.SpawnFragments);
        Assert.False(result.RetireShard);
        Assert.False(ice.Active);
        Assert.False(ice.Visible);
        ice.Initialize(new Buffalo.Projectile((50, 64), Direction.RIGHT, 0, false, true));
        Assert.Equal((true, false, 6, 4), (ice.Right, ice.Embedded, ice.Health, ice.Frame));
    }
}
