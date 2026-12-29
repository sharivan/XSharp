using System.Security.Cryptography;
using XSharp.Tools.Enemies;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using Xunit;
using Phase = XSharp.Bosses.X2.CrystalSnailProjectile.Phase;

namespace XSharp.Tests;

public sealed class X2CrystalSnailProjectileTests
{
    private static CollisionData Air(int x, int y) => CollisionData.NONE;
    private static CollisionData Floor(int x, int y) => y >= 160 ? (CollisionData)0x3B : CollisionData.NONE;

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the reviewed X2 source.";
        }
    }

    [SourceFact]
    public void SourceDispatchAndAllFourVectorPairsMatch()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("DE67DE20511A75939658FFF7E84088A704EFED936D2753F52FA05D8ADD1F68F7", Digest(0x02D9AD, 0x02DC2D));
        Assert.Equal("EDDF7A4A1814088173B9B51EF13ACE1FABBDA1C1507A2995A338CE540D35FDC4", Digest(0x01CEAE, 0x01D070));
        Assert.Equal("F0AC6B30ECBD6E4DCD44F093F6080C6935792A6D5461F225C77724D971FC8A5C", Digest(0x07BEC7, 0x07BF19));
        for (int i = 0; i < 4; i++)
        {
            var shot = CrystalSnailProjectile.Create(64, 64, true, i);
            Assert.Equal(rom.Number(0x06DEE8 + i * 4, 2), shot.Horizontal);
            Assert.Equal(rom.Number(0x06DEEA + i * 4, 2), shot.Upward);
            shot.Advance(Air);
            shot.Advance(Air);
            Assert.Equal(rom.Number(0x06DEEA + i * 4, 2) - rom.Number(0x06DEF8 + i, 1), shot.Upward);
        }
        string Digest(int start, int end) => Convert.ToHexString(SHA256.HashData(rom.Read(start, end - start)));
    }

    [Theory]
    [InlineData(0, 256, 1024)]
    [InlineData(1, 512, 768)]
    [InlineData(2, 768, 512)]
    [InlineData(3, 1280, 256)]
    public void VolleyVectorsMirrorAndGravityPrecedesIntegration(int direction, int speed, int upward)
    {
        foreach (var right in new[] { true, false })
        {
            var shot = CrystalSnailProjectile.Create(64, 64, right, direction);
            shot.Advance(Air);
            Assert.Equal(Phase.Flight, shot.State);
            Assert.Equal(64 << 8, shot.X);
            Assert.Equal(240, shot.Timer);
            shot.Advance(Air);
            Assert.Equal((64 << 8) + (right ? speed : -speed), shot.X);
            Assert.Equal((64 << 8) - (upward - 16), shot.Y);
            Assert.Equal(239, shot.Timer);
        }
    }

    [Fact]
    public void OppositeVolleysPassThroughEachOtherUntilEachWallDispatchHasFinished()
    {
        static CollisionData Room(int x, int y) => x < 5392 || x >= 5616 || y < 528 || y >= 704
            ? (CollisionData)0x3B : CollisionData.NONE;
        var shots = (from right in new[] { false, true }
                     from direction in new[] { 3, 2, 1 }
                     select CrystalSnailProjectile.Create(right ? 5448 : 5560, 640, right, direction)).ToArray();
        for (int tick = 0; tick <= 108; tick++)
        {
            foreach (var shot in shots)
            {
                shot.Advance(Room);
                Assert.False(shot.Holding);
            }
            foreach (var (i, speed, crossing) in new[] { (0, 5, 12), (1, 3, 19), (2, 2, 28) })
            {
                var west = shots[i];
                var east = shots[i + 3];
                if (System.Math.Abs(tick - crossing) <= 1)
                {
                    Assert.Equal((5560 - tick * speed, 5448 + tick * speed), (west.X >> 8, east.X >> 8));
                    Assert.Equal((Phase.Flight, Phase.Flight), (west.State, east.State));
                    Assert.Equal(west.Y, east.Y);
                }
                if (i == 0 && tick is 32 or 33 or 34)
                {
                    Assert.Equal(tick < 34 ? (5402, 5605) : (5394, 5613), (west.X >> 8, east.X >> 8));
                    Assert.Equal((641, 641), (west.Y >> 8, east.Y >> 8));
                    Assert.False(west.Right);
                    Assert.True(east.Right);
                }
            }
            Assert.Equal(tick == 108, shots.All(shot => shot.State == Phase.Removed));
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheTrapRetainsTheShotFractionThroughTwoBounces(bool left)
    {
        static CollisionData Room(int x, int y) => y >= 704 ? (CollisionData)0x3B : CollisionData.NONE;
        var shot = CrystalSnailProjectile.Create(left ? 5419 : 5429, 620, left, 2);
        int playerY = 620;
        for (int tick = 0; tick <= 53; tick++)
        {
            int before = shot.Y >> 8;
            bool bouncing = shot.State == Phase.Bounce;
            shot.Advance(Room, 5424, playerY, !left);
            if (tick == 1) shot.Capture();
            if (bouncing) playerY = before;
            Assert.Equal(tick is 36 or 53, shot.Shake);
            if (tick >= 2) Assert.Equal(!left, shot.Right);
            if (tick is 27 or 35 or 36 or 52 or 53)
            {
                var expected = tick switch
                {
                    27 => (646, 650, 16),
                    35 => (682, 687, 16),
                    36 => (687, 684, 240),
                    52 => (683, 687, 240),
                    _ => (687, 687, 64)
                };
                Assert.Equal(expected, (playerY, shot.Y >> 8, shot.Y & 255));
            }
        }
        Assert.Equal((Phase.Hold, 50), (shot.State, shot.Timer));
    }

    [Theory]
    [InlineData(false, 5560, 5402, 5394)]
    [InlineData(true, 5448, 5605, 5613)]
    public void TheImpactPoseSitsOnTheContactSideOfTheWall(bool right, int launch, int contact, int impact)
    {
        static CollisionData Sides(int x, int y) => x is < 5392 or >= 5616
            ? (CollisionData)0x3B : CollisionData.NONE;
        var shot = CrystalSnailProjectile.Create(launch, 640, right, 3);
        for (int tick = 0; tick <= 32; tick++) shot.Advance(Sides);
        Assert.Equal((Phase.Flight, contact, right), (shot.State, shot.X >> 8, shot.Right));
        shot.Advance(Sides);
        Assert.Equal((Phase.Wall, contact, right), (shot.State, shot.X >> 8, shot.Right));
        shot.Advance(Sides);
        Assert.Equal((Phase.Wall, impact, right, 3), (shot.State, shot.X >> 8, shot.Right, shot.Script));
        for (int hold = 0; hold < 24; hold++)
        {
            shot.Advance(Sides);
            Assert.Equal((Phase.Wall, impact), (shot.State, shot.X >> 8));
        }
        shot.Advance(Sides);
        Assert.Equal(Phase.Retire, shot.State);
        shot.Advance(Sides);
        Assert.Equal(Phase.Removed, shot.State);
    }

    [Fact]
    public void SolidSpawnIsRejectedAndWallImpactWaitsForFollowingDispatch()
    {
        var blocked = CrystalSnailProjectile.Create(32, 160, true, 0);
        blocked.Advance(Floor);
        Assert.Equal(Phase.Removed, blocked.State);
        foreach (bool right in new[] { true, false })
        {
            static CollisionData Walls(int x, int y) => x is < 16 or >= 64 ? (CollisionData)0x3B : CollisionData.NONE;
            var shot = CrystalSnailProjectile.Create(right ? 52 : 27, 80, right, 3);
            shot.Advance(Walls);
            shot.Advance(Walls);
            Assert.Equal(Phase.Flight, shot.State);
            Assert.Equal(right ? 53 : 26, shot.X >> 8);
            shot.Advance(Walls);
            Assert.Equal(Phase.Wall, shot.State);
            Assert.Equal(0, shot.Script);
            shot.Advance(Walls);
            Assert.Equal(3, shot.Script);
            Assert.Equal(right, shot.Right);
            Assert.Equal(right ? 61 : 18, shot.X >> 8);
            for (int n = 0; n < 24; n++) shot.Advance(Walls);
            Assert.Equal(Phase.Wall, shot.State);
            shot.Advance(Walls);
            Assert.Equal(Phase.Retire, shot.State);
            shot.Advance(Walls);
            Assert.Equal(Phase.Removed, shot.State);
        }
    }

    [Fact]
    public void FloorImpactClipsThenOffsetsTheSprite()
    {
        var shot = CrystalSnailProjectile.Create(48, 132, false, 1);
        shot.Advance(Floor);
        for (int i = 0; i < 100 && !shot.Grounded; i++) shot.Advance(Floor);
        Assert.True(shot.Grounded);
        Assert.Equal(149, shot.Y >> 8);
        shot.Advance(Floor);
        shot.Advance(Floor);
        Assert.Equal(Phase.Floor, shot.State);
        Assert.Equal(157, shot.Y >> 8);
        Assert.Equal(2, shot.Script);
    }

    [Theory]
    [InlineData(142, 15, 2)]
    [InlineData(142, 16, 0)]
    [InlineData(142, 17, 0)]
    [InlineData(70, 17, 2)]
    public void TrapUsesPlayerBoundsThenHoldsForFiftyInputEdges(int y, int flightTurns, int shakes)
    {
        var shot = CrystalSnailProjectile.Create(64 + flightTurns * 5, y + 7, false, 3);
        shot.Advance(Floor);
        for (int i = 0; i < flightTurns; i++) shot.Advance(Floor);
        Assert.Equal((16 - flightTurns) * 16, shot.Upward);
        shot.Capture();
        shot.Advance(Floor, 64, y, true);
        Assert.Equal(1, shot.Script);
        Assert.True(shot.Right);
        for (int i = 0; i < 9; i++) shot.Advance(Floor);
        Assert.Equal(Phase.Grow, shot.State);
        Assert.Equal(shakes == 0, shot.Grounded);
        Assert.False(shot.Sound);
        shot.Advance(Floor);
        Assert.True(shot.Sound);
        int impacts = 0;
        for (int i = 0; i < 120 && shot.State == Phase.Bounce; i++)
        {
            shot.Advance(Floor);
            if (shot.Shake) impacts++;
        }
        Assert.Equal(shakes, impacts);
        Assert.Equal(Phase.Hold, shot.State);
        for (int i = 0; i < 70; i++) shot.Advance(Floor);
        Assert.Equal(50, shot.Timer);
        shot = BossSnapshot.Restore(shot);
        for (int i = 0; i < 49; i++) shot.Advance(Floor, 64, pressed: true);
        Assert.True(shot.Holding);
        Assert.Equal(65, shot.X >> 8);
        shot.Advance(Floor, 64, pressed: true);
        Assert.False(shot.Holding);
        Assert.Equal(Phase.Shatter, shot.State);
    }

    [Fact]
    public void DamageInterruptsCaptureEvenDuringFormation()
    {
        var shot = CrystalSnailProjectile.Create(64, 64, true, 2);
        shot.Advance(Air);
        shot.Capture();
        shot.Advance(Air, 65, 66);
        shot.Advance(Air, released: true);
        Assert.Equal(Phase.Shatter, shot.State);
        shot.Advance(Air);
        Assert.Equal(Phase.Retire, shot.State);
        shot.Advance(Air);
        Assert.Equal(Phase.Removed, shot.State);
    }
}
