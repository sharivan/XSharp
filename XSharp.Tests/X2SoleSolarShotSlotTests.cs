using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (SoleSolar seeker, SoleSolar beam, X2ActorDispatcher dispatcher) PrepareSolarPair(
        int shots, int effects, bool reverse, int xFraction = 0, int yFraction = 0)
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(SoleSolar));
        var type = typeof(SoleSolarSeeker);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.Camera.SetOrigin(968, 900, false);
        Target().Origin = (968, 824);
        PrepareSlidameDestruction();
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        var ram = new byte[8192];
        for (int i = 0; i < 8 - shots; i++)
            ram[0x1318 + 64 * i + 1] = 1;
        if (shots > 0)
        {
            int firstSlot = 0x1318 + 64 * (8 - shots);
            ram[firstSlot + 4] = (byte)xFraction;
            ram[firstSlot + 7] = (byte)yFraction;
        }
        dispatcher.ImportInitialEnemyPool(ram);
        var links = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40 - effects; i++)
            Assert.True(links.TryAllocate(4000 + i, out _));
        SoleSolar Plant(bool homing)
        {
            var point = homing ? new Vector(904, 952) : new Vector(1032, 904);
            var body = (SoleSolar)ContentEnemyRegistration.Create(engine, SoleSolar.Data, (ushort)(homing ? 2 : 0), point);
            Assert.True(X2ActorDispatcher.AdmitCameraEnemy(engine, body));
            body.Spawn();
            body.CreateResources();
            body.NotifySpawn();
            body.PostSpawn();
            return body;
        }
        var first = Plant(!reverse);
        var second = Plant(reverse);
        return reverse ? (second, first, dispatcher) : (first, second, dispatcher);
    }

    private void AdvanceSolarPair(SoleSolar first, SoleSolar second, int visit)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)visit);
        StepSoleSolar(first, 1);
        StepSoleSolar(second, 1);
        engine.AdvanceAfterCameraControllers(false);
    }

    [Theory]
    [InlineData(0, 4, false)]
    [InlineData(1, 4, false)]
    [InlineData(2, 4, false)]
    [InlineData(3, 4, false)]
    [InlineData(4, 4, false)]
    [InlineData(7, 4, false)]
    [InlineData(7, 3, false)]
    [InlineData(7, 3, true)]
    public void SoleSolarSharesBulletReservationsAndConsumesFailedMarkers(int shots, int effects, bool reverse)
    {
        var (seeker, beam, dispatcher) = PrepareSolarPair(shots, effects, reverse);
        var pool = (IX2ProjectileSlotSource)dispatcher;
        var launches = new List<(int tick, int command)>();
        int visit = 0;
        engine.NativeSoundRequested += request =>
        {
            if (request.Command is 0x5E or 0x13)
                launches.Add((visit, request.Command));
        };
        for (visit = 1; visit <= 256; visit++)
        {
            AdvanceSolarPair(reverse ? beam : seeker, reverse ? seeker : beam, visit);
            if (effects == 4 && visit == 206)
                Assert.Equal(SoleSolarPhase.Recovering, beam.Phase);
        }
        (int, int)[] expected = effects == 4 ? [(206, 0x5E), (212, 0x13), (232, 0x13), (252, 0x13)]
            : reverse ? [(206, 0x5E), (255, 0x13)] : [(212, 0x13), (232, 0x13), (249, 0x5E), (252, 0x13)];
        Assert.Equal(expected.Take(shots), launches);
        Assert.Equal(shots > launches.Count, pool.HasFreeProjectileSlot);
        var active = engine.Entities.OfType<Sprite>()
            .Where(shot => shot is SoleSolarSeeker or EnemyShot).OrderBy(shot => shot.Index).ToArray();
        Assert.Equal(launches.Count, active.Length);
        for (int i = 0; i < active.Length; i++)
        {
            var shot = active[i];
            bool homing = launches[i].command == 0x13;
            Assert.Equal(homing, shot is SoleSolarSeeker);
            Assert.Equal(homing ? new Vector(916, 883) : new Vector(1024, 835), shot.Origin);
            Assert.Equal(-100 + 8 - shots + i, shot.ControllerPriority);
            var details = X2MovieActor(shot, dispatcher);
            Assert.Equal("projectile", details.GetProperty("pool").GetString());
            Assert.Equal(homing ? 8 : 7, details.GetProperty("dispatch").GetInt32());
            Assert.Equal(0x1318 + 64 * (8 - shots + i), details.GetProperty("ownedSlots")[0].GetInt32());
        }
    }

    [Theory]
    [InlineData(1, 65, 214)]
    [InlineData(1, 0, 0)]
    [InlineData(1, 255, 255)]
    [InlineData(2, 65, 214)]
    [InlineData(2, 0, 0)]
    [InlineData(2, 255, 255)]
    [InlineData(4, 65, 214)]
    [InlineData(4, 0, 0)]
    [InlineData(4, 255, 255)]
    [InlineData(7, 65, 214)]
    [InlineData(7, 0, 0)]
    [InlineData(7, 255, 255)]
    public void SoleSolarBeamKeepsTheFirstFreeSlotsFractions(int index, int xFraction, int yFraction)
    {
        var (seeker, beam, dispatcher) = PrepareSolarPair(8 - index, 4, false, xFraction, yFraction);
        for (int visit = 1; visit <= 205; visit++)
            AdvanceSolarPair(seeker, beam, visit);
        beam.Origin += (FixedSingle.FromSubpixels(0xBA), FixedSingle.FromSubpixels(0x6F));
        AdvanceSolarPair(seeker, beam, 206);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(0x1318 + 64 * index, X2MovieActor(shot, dispatcher).GetProperty("ownedSlots")[0].GetInt32());
        Vector point = new Vector(1024, 835) + (FixedSingle.FromSubpixels((short)xFraction), FixedSingle.FromSubpixels((short)yFraction));
        Assert.Equal(point, shot.Origin);
        engine.spawnedEntities.Remove(shot);
        FinishSpawn(shot);
        Assert.Equal(point, shot.Origin);
        Assert.Equal(new Vector(-4, 0), shot.Velocity);
    }

    [Fact]
    public void SoleSolarStopsTheBurstAtFiveBeforeTestingTheLaunchMarker()
    {
        var (seeker, beam, dispatcher) = PrepareSolarPair(7, 4, false);
        var pool = (IX2ProjectileSlotSource)dispatcher;
        var launches = new List<int>();
        int visit = 0;
        engine.NativeSoundRequested += request =>
        {
            if (request.Command is 0x5E or 0x13)
                launches.Add(visit);
        };
        for (visit = 1; visit <= 484; visit++)
        {
            AdvanceSolarPair(seeker, beam, visit);
            if (visit == 377)
            {
                Assert.False(pool.HasFreeProjectileSlot);
                Assert.Equal(5, engine.Entities.OfType<SoleSolarSeeker>().Count());
                engine.Entities.OfType<EnemyShot>().First().Kill();
                Assert.True(pool.HasFreeProjectileSlot);
            }
            if (visit is 378 or 473)
                Assert.Equal(SoleSolarPhase.BetweenShots, seeker.Phase);
        }
        Assert.Equal(new[] { 206, 212, 232, 252, 305, 356, 376, 404 }, launches);
    }

    [Fact]
    public void SoleSolarSeekerReleaseDebitsTheOriginalAddressAfterReuse()
    {
        var (seeker, _, dispatcher) = PrepareSolarPair(7, 4, false);
        for (int visit = 1; visit <= 212; visit++)
            RunSolarVisit(seeker);
        var orphan = Assert.Single(engine.Entities.OfType<SoleSolarSeeker>());
        Assert.Equal(1, dispatcher.SolarCount(seeker));
        Assert.Equal(0x0D18, orphan.ParentAddress);
        seeker.Kill();
        var replacement = (SoleSolar)ContentEnemyRegistration.Create(engine, SoleSolar.Data, 2, new Vector(904, 952));
        Assert.True(X2ActorDispatcher.AdmitCameraEnemy(engine, replacement));
        replacement.Spawn();
        replacement.CreateResources();
        replacement.NotifySpawn();
        replacement.PostSpawn();
        Assert.Equal(100, replacement.ControllerPriority);
        RunSolarVisit(replacement);
        // $02:D91B decrements the new record from zero to 255. The next
        // burst cannot open even though its projectile bank has room.
        Assert.Equal(0, dispatcher.SolarCount(replacement));
        orphan.Kill();
        orphan.Kill();
        Assert.Equal(255, dispatcher.SolarCount(replacement));
        for (int visit = 2; visit <= 212; visit++)
            RunSolarVisit(replacement);
        Assert.DoesNotContain(engine.Entities.OfType<SoleSolarSeeker>(), shot => !shot.MarkedToRemove);
        Assert.Equal(SoleSolarPhase.BetweenShots, replacement.Phase);
    }

    [Fact]
    public void SoleSolarShotsClearTheirReceiverByteBeforeTheNextMagnetMinePass()
    {
        var (seeker, beam, _) = PrepareSolarPair(2, 4, false);
        for (int visit = 1; visit <= 212; visit++)
            AdvanceSolarPair(seeker, beam, visit);
        var primary = Assert.Single(engine.Entities.OfType<EnemyShot>());
        var child = Assert.Single(engine.Entities.OfType<SoleSolarSeeker>());
        var mine = new X2MagnetMineWeapon { Origin = (930, 848) };
        foreach (var shot in new Sprite[] { primary, child })
        {
            engine.spawnedEntities.Remove(shot);
            FinishSpawn(shot);
            StepSoleSolar(shot, 1);
        }
        var from = (primary.Origin, child.Origin);
        Assert.False(mine.AttractProjectiles(canAbsorb: false));
        Assert.Equal(from, (primary.Origin, child.Origin));
    }
}
