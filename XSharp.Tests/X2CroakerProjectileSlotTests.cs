using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void VisitCroakerProjectile(CroakerHopperProjectile shot)
    {
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void CroakerCameraVolleySkipsUnavailableProjectileSlotsAndKeepsTheirFractions(int free)
    {
        var ram = new byte[8192];
        for (int i = 0; i < 8; i++)
            if (i == 0 || i > free)
                ram[0x1318 + 64 * i] = 1;
        ram[0x135C] = 64;
        ram[0x135F] = 128;
        var body = AdmitCroaker(ram);
        TickCroaker(body, 88);
        var shots = engine.Entities.OfType<CroakerHopperProjectile>().OrderBy(s => s.Launch.Y.RawValue).ToArray();
        Assert.Equal(free, shots.Length);
        IX2ProjectileSlotSource pool = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        Assert.False(pool.HasFreeProjectileSlot);
        if (free == 0)
            return;

        Assert.Equal(new Vector(100.25, 90.5), shots[0].Origin);
        Assert.Equal(-99, shots[0].ControllerPriority);
        FinishSpawn(shots[0]);
        Assert.Equal(new Vector(100.25, 90.5), shots[0].Origin);
        shots[0].Kill();
        Assert.True(pool.HasFreeProjectileSlot);
    }

    [Fact]
    public void CroakerCameraProjectilesWaitOnInitializationThenMoveAndBlinkOnTheLogicClock()
    {
        var ram = new byte[8192];
        ram[0x1318] = 1; // Native weather helper.
        var body = AdmitCroaker(ram);
        engine.Camera.NoConstraints = true;
        engine.Camera.LeftTop = (432, 784);
        body.Origin = (656, 884);
        TickCroaker(body, 88);
        var shots = engine.Entities.OfType<CroakerHopperProjectile>().OrderBy(s => s.ControllerPriority).ToArray();
        Assert.Equal(3, shots.Length);
        using var samples = new MemoryStream();
        using var writer = new BinaryWriter(samples);
        // Basic Movements 1934..2005. Three slots in address order,
        // including the spawn and initialization samples. Coordinates are
        // 16.16 and speeds are signed 8.8 with positive Y down.
        for (int age = 0; age < 72; age++)
        {
            foreach (var shot in shots)
            {
                if (age == 1)
                    FinishSpawn(shot);
                if (age != 0)
                    VisitCroakerProjectile(shot);
                Assert.False(shot.MarkedToRemove);
                if (age <= 1)
                    Assert.Equal(new Vector(656, 874), shot.Origin);
                if (age == 1)
                    Assert.False(shot.Visible);
                writer.Write(shot.Origin.X.RawValue);
                writer.Write(shot.Origin.Y.RawValue);
                writer.Write((short)(shot.Velocity.X.RawValue >> 8));
                writer.Write((short)(shot.Velocity.Y.RawValue >> 8));
            }
        }
        Assert.Equal("2C97F87B3B326B3E1F6193DDB2F9179088A248D8460C19EE4B33D83BC6FEEF15",
            Convert.ToHexString(SHA256.HashData(samples.ToArray())));

        var horizontal = shots[2];
        for (int moved = 71; moved <= 96; moved++)
        {
            engine.AlignX2LogicClock((byte)moved);
            VisitCroakerProjectile(horizontal);
            Assert.Equal(new Vector(656 - moved * 2, 874), horizontal.Origin);
            Assert.Equal(moved == 96, horizontal.MarkedToRemove);
            if (moved < 96)
                Assert.Equal(moved <= 80 || (moved & 1) == 0, horizontal.Visible);
        }
    }
}
