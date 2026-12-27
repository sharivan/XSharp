using XSharp.Enemies.X3;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void EarthCommanderSweepReleasesItsFractionsToTheNextCrablasterSpark()
    {
        // Tornado Fang, X3 USA. Translate the four bodies by (1888,1024).
        // Only the initial enemy rows and the camera admissions are inputs.
        // In particular the projectile pool starts with no $1498 residue.
        PrepareGravityPlatform();
        engine.RestoreX3Terrain(StationaryGravityPlatform());
        Prepare(typeof(EarthCommander));
        Prepare(typeof(Crablaster));
        engine.Camera.SetOrigin((128, 112), false);
        var pool = EnableX3ProjectileSlots();
        var player = Target();
        player.Origin = (112.83984375, 143.234375); // Integer tie at the first upper turn.

        T Admit<T>(Vector origin, ushort expected) where T : Enemy, new()
        {
            var actor = engine.Entities.Create<T>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
            Assert.True(CameraEventSpawner.TryReserveX3Enemy(actor));
            Assert.Equal(expected, actor.CameraEventSlotAddress);
            actor.Spawn();
            return actor;
        }

        void Projectiles()
        {
            CompleteSpawns();
            foreach (var shot in engine.Entities.OfType<Sprite>()
                .Where(s => s is INativeProjectileContact && s.Alive && !s.MarkedToRemove)
                .OrderBy(s => s.ControllerPriority).ToArray())
                TickEarthCommander(shot);
        }

        var west = Admit<Crablaster>((64, 144), 0x0D58);
        var first = Admit<EarthCommander>((112, 80), 0x0D98);
        for (int step = 0; step < 45; step++) // 1310..1354
        {
            Projectiles();
            TickEarthCommander(first);
        }
        var second = Admit<EarthCommander>((208, 80), 0x0DD8);
        for (int step = 0; step < 9; step++) // 1355..1363
        {
            Projectiles();
            TickEarthCommander(first);
            TickEarthCommander(second);
        }
        Projectiles();
        // Isolate the first body's 48 active volley ticks from its drill pauses.
        AdvanceCrablaster(west, 49);
        TickEarthCommander(first);
        TickEarthCommander(second);
        Assert.Equal(0x1398, Assert.Single(engine.Entities.OfType<CrablasterShot>(), s => s.Side == -1).SlotAddress);
        Assert.Equal(0x1418, Assert.Single(engine.Entities.OfType<EarthCommanderArc>(),
            a => !a.MarkedToRemove && a.Mirrored).CameraEventSlotAddress);

        var east = Admit<Crablaster>((240, 144), 0x0E18);
        void Advance()
        {
            Projectiles();
            TickEarthCommander(first);
            TickEarthCommander(second);
            AdvanceCrablaster(east, 1);
        }

        for (int step = 0; step < 35; step++) Advance(); // 1365..1399
        var arc = Assert.Single(engine.Entities.OfType<EarthCommanderArc>(), a => a.CameraEventSlotAddress == 0x1498);
        Assert.Equal(new Vector(56.953125, 52.3125), arc.Origin);
        Advance();
        Assert.True(arc.MarkedToRemove);
        Assert.Equal(0xF4, pool.VacantRecord(6)[4]);
        Assert.Equal(0x50, pool.VacantRecord(6)[7]);

        player.Origin = (179.9921875, 143.234375);
        for (int step = 0; step < 13; step++) Advance(); // 1401..1413
        var spark = Assert.Single(engine.Entities.OfType<CrablasterShot>(), s => s.SlotAddress == 0x1498);
        Assert.Equal(new Vector(224.953125, 134.3125), spark.Origin);
        for (int step = 0; step < 9; step++) Advance(); // Initialization and eight moves.
        Assert.Equal(new Vector(213.671875, 123.03125), spark.Origin);
    }
}
