using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // t1 includes the first visit to the firing part. Advance new parts
    // once each, in slot order, before handing control to a fresh receiver.
    private List<X3RaySplasherWeapon> FireRayForContact(bool charged, int visit)
    {
        var player = PrepareX3ContactPlayer(charged);
        RegisterRaySplasherForTest();
        Assert.True(engine.TryFireSelectedWeapon(player, charged));

        var parts = new List<X3RaySplasherWeapon>();
        for (int t = 1; t <= visit; t++)
        {
            if (t > 1)
            {
                if (charged) player.Tick(Keys.NONE);
                AdvanceDepartureParts(parts.ToArray());
            }
            foreach (var shot in engine.Entities.OfType<X3RaySplasherWeapon>().Except(parts).OrderBy(w => w.Index))
            {
                shot.CreateResources();
                shot.NotifySpawn();
                shot.PostSpawn();
                parts.Add(shot);
                Assert.True(engine.X3WeaponPool().Pool.TryGetOwnedSlot(shot.Index, out _));
            }
        }
        return parts;
    }

    [Fact]
    public void OnlyTheRayArmRequestsTheLatePassAndItEmitsAfterSevenFrames()
    {
        var arm = Assert.Single(FireRayForContact(false, 1));
        Assert.True(arm.DelaysWeaponPassUntilAfterItems);
        // The ordinary arm runs at initialization, then at the late gate
        // of the same frame. The ray is reserved after the seventh scan.
        arm.PreThink();
        arm.DoFrame();
        arm.PostThink();
        for (int visit = 2; visit < 7; visit++) AdvanceDepartureParts(arm);
        Assert.Single(engine.Entities.OfType<X3RaySplasherWeapon>());
        AdvanceDepartureParts(arm);
        var ray = Assert.Single(engine.Entities.OfType<X3RaySplasherWeapon>(), w => w.IsRay);
        Assert.False(ray.DelaysWeaponPassUntilAfterItems);
    }

    [Theory]
    [InlineData(1, 12, 3, 12, -1)]
    [InlineData(2, 1, 0, 3, 0)]
    [InlineData(36, 12, 3, 12, -1)]
    [InlineData(37, 1, 0, 3, 0)]
    [InlineData(38, 12, 3, 12, -1)]
    [InlineData(61, 12, 3, 12, -1)]
    [InlineData(69, 12, 3, 7, 1)]
    [InlineData(69, 1, 0, 3, 0)]
    [InlineData(71, 12, 7, 12, -1)]
    [InlineData(71, 1, 0, 7, 1)]
    [InlineData(8, 12, 7, 12, -1)]
    [InlineData(8, 1, 0, 7, 1)]
    public void RaySplasherSpendsEachPartOnlyWhenTheFirstReceiverSurvives(
        int visit, int hp, int remaining, int other, int secondOwner)
    {
        var parts = FireRayForContact(visit != 8, visit);
        var at = engine.Player.Origin.RoundToFloor() + (visit switch
        {
            8 => new Vector(-30, -1),
            61 or 69 => new Vector(2, -79),
            71 => new Vector(-22, -56),
            _ => new Vector(2, -44)
        });
        if (visit < 37 && visit != 8)
        {
            Assert.False(parts[0].Visible);
            Assert.Equal(at, parts[0].PixelOrigin);
        }
        var first = SpawnCrablaster(at);
        var second = SpawnCrablaster(at);
        first.Health = hp;
        second.Health = 12;
        Assert.Same(parts[visit is 8 or 71 ? 1 : 0], CheckWeaponContact(first));
        Assert.Equal(remaining, first.Health.Floor());
        Assert.Same(secondOwner < 0 ? null : parts[secondOwner], CheckWeaponContact(second));
        Assert.Equal(other, second.Health.Floor());
        if (visit == 69 && hp == 1)
        {
            AdvanceDepartureParts(parts.ToArray());
            Assert.Same(parts[1], CheckWeaponContact(second));
            Assert.Equal(0, second.Health.Floor());
        }
    }

    [Fact]
    public void RaySplasherKeepsALethalRayForTheSurvivingFirstReceiver()
    {
        var parts = FireRayForContact(true, 69);
        var at = engine.Player.PixelOrigin + (2, -79);
        var first = SpawnCrablaster(at);
        var second = SpawnCrablaster(at);
        first.Health = 12;
        second.Health = 1;
        Assert.Same(parts[0], CheckWeaponContact(first));
        Assert.Same(parts[1], CheckWeaponContact(second));
        Assert.Equal(3, first.Health.Floor());
        Assert.Equal(0, second.Health.Floor());
        AdvanceDepartureParts(parts.ToArray());
        Assert.Same(parts[1], CheckWeaponContact(first));
        Assert.Equal(0, first.Health.Floor());
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(1, true)]
    [InlineData(12, true)]
    public void RaySplasherOrbCanBurstAgainWhenAnotherReceiverIsHitDuringRelease(int hp, bool insert)
    {
        var orb = Assert.Single(FireRayForContact(true, 2));
        var center = engine.Player.Origin.RoundToFloor() + (2, -44);
        var first = SpawnCrablaster(center);
        first.Health = hp;
        Assert.Same(orb, CheckWeaponContact(first));
        var pool = engine.X3WeaponPool().Pool;
        Assert.True(pool.TryGetOwnedSlot(orb.Index, out _));
        AdvanceDepartureParts(orb);
        Assert.Equal(center + (8, 0), orb.PixelOrigin);
        Assert.True(pool.TryGetOwnedSlot(orb.Index, out _));
        Assert.False(orb.Casting);
        if (insert)
        {
            var duringBurst = SpawnCrablaster(center);
            duringBurst.Health = 12;
            CheckWeaponContact(duringBurst);
            Assert.Equal(hp == 1 ? 3 : 12, duringBurst.Health.Floor());
        }
        AdvanceDepartureParts(orb);
        if (insert && hp == 1)
        {
            Assert.True(pool.TryGetOwnedSlot(orb.Index, out _));
            Assert.Equal(center + (16, 0), orb.PixelOrigin);
            AdvanceDepartureParts(orb);
        }
        Assert.False(pool.TryGetOwnedSlot(orb.Index, out _));
        Assert.Null(CheckWeaponContact(SpawnCrablaster(center)));
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    [InlineData(false, 23)]
    [InlineData(true, 23)]
    public void RaySplasherLethalContactStillHitsDuringTheLastImpactVisit(bool charged, int steps)
    {
        var parts = FireRayForContact(charged, charged ? 71 : 8);
        parts[0].Kill();
        var ray = parts[1];
        var at = ray.PixelOrigin;
        var first = SpawnCrablaster(at);
        first.Health = 1;
        Assert.Same(ray, CheckWeaponContact(first));
        for (int i = 0; i < steps; i++) AdvanceDepartureParts(ray);
        var next = SpawnCrablaster(at);
        next.Health = 12;
        Assert.Same(ray, CheckWeaponContact(next));
        Assert.Equal(7, next.Health.Floor());
        Assert.False(ray.CanHit(next));
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(false, 12)]
    [InlineData(true, 1)]
    [InlineData(true, 12)]
    public void RaySplasherRayStaysAtImpactUntilTheDrainVisit(bool charged, int hp)
    {
        var parts = FireRayForContact(charged, charged ? 71 : 8);
        parts[0].Kill();
        var ray = parts[1];
        var at = ray.PixelOrigin;
        var first = SpawnCrablaster(at);
        first.Health = hp;
        Assert.Same(ray, CheckWeaponContact(first));
        var second = SpawnCrablaster(at);
        // $01:A2E0 selects the impact image without advancing. At $01:A2FF
        // the record is still eligible. Only $01:A316 latches the drain.
        for (int i = 1; i <= 23; i++)
        {
            AdvanceDepartureParts(ray);
            Assert.Equal(at, ray.PixelOrigin);
            Assert.Equal(hp == 1, ray.CanHit(second));
        }
        AdvanceDepartureParts(ray);
        Assert.Null(CheckWeaponContact(second));
        var pool = engine.X3WeaponPool().Pool;
        for (int i = 0; i < 8; i++) AdvanceDepartureParts(ray);
        Assert.True(pool.TryGetOwnedSlot(ray.Index, out _));
        AdvanceDepartureParts(ray);
        Assert.False(pool.TryGetOwnedSlot(ray.Index, out _));
    }
}
