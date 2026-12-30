using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    public static IEnumerable<object[]> GuardedX3Contacts()
    {
        foreach (var target in new[] { typeof(DrimoleWShot), typeof(VictoroidGrenade), typeof(MetaCapsule),
            typeof(RollingRock), typeof(HellCrusherDrill), typeof(HellCrusherPart) })
        {
            foreach (int column in new[] { 0, 8, 0x1E, 0x0E, 0x17, 0x12, 0x0C, 0x15 })
            {
                yield return [target, false, column];
                if (target == typeof(DrimoleWShot) || target == typeof(HellCrusherDrill) || target == typeof(HellCrusherPart))
                    yield return [target, true, column];
            }
        }
    }

    // $04:CB74 scans one active descriptor at a time. A zero response
    // reaches $04:CF4E, even though HP stays unchanged. $80 uses $04:CFEC.
    [Theory]
    [MemberData(nameof(GuardedX3Contacts))]
    public void X3GuardConsumesOrReflectsOnlyTheFirstEligibleShot(Type target, bool alternate, int column)
    {
        var (actor, dx, dy) = PrepareGuardedX3Receiver(target, alternate);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var health = actor.Health;
        var first = AimAtX3Receiver(actor, column, dx, dy);
        var next = AimAtX3Receiver(actor, 8, dx, dy);
        StepGansekiCarrier(actor);

        // $08:BEDB inhibits the lob completely. $04:FB78 only masks
        // Triad Thunder's field on a grenade, so the next shot can land.
        bool stop = actor is DrimoleWShot { Lobbed: true } || column is 0x0C or 0x15;
        bool skip = actor is VictoroidGrenade && column == 0x12;
        bool zero = column is 8 or 0x1E;
        Assert.Equal(health, actor.Health);
        Assert.False(actor.MarkedToRemove);
        Assert.False(actor.IsParasitized);
        Assert.Equal(!stop && !skip && !zero, first.Reflected);
        if (first.Reflected) Assert.Equal(OriginalGame.X3, first.ReflectionSoundGame);
        Assert.Equal(!stop && zero ? 1 : 0, first.Hits);
        Assert.False(next.Reflected);
        Assert.Equal(skip ? 1 : 0, next.Hits);
        if (first.Hits != 0) Assert.Equal((FixedSingle)0, first.ImpactDamage);
        if (next.Hits != 0) Assert.Equal((FixedSingle)0, next.ImpactDamage);
    }

    private (Enemy Actor, int X, int Y) PrepareGuardedX3Receiver(Type target, bool alternate)
    {
        if (target == typeof(DrimoleWShot))
            return (FireDrimoleShot(alternate), 0, 0);
        if (target == typeof(RollingRock))
            return (PlaceRollingRock(RockRelease.Drop), 0, 0);
        if (target == typeof(MetaCapsule))
        {
            Target().Origin = (180, 100);
            return (PlaceMetaCapsule(2), 0, 0);
        }
        if (target == typeof(VictoroidGrenade))
        {
            StepVictoroid(SpawnVictoroidCustomer(50), 253);
            var grenade = Assert.Single(engine.Entities.OfType<VictoroidGrenade>());
            grenade.CreateResources();
            grenade.NotifySpawn();
            grenade.PostSpawn();
            return (grenade, 0, -3);
        }
        var body = PrepareHellCrusher();
        if (target == typeof(HellCrusherPart))
        {
            var tracks = engine.Entities.OfType<HellCrusherPart>().Single(p => !p.IsArm);
            tracks.NotifySpawn();
            tracks.PostSpawn();
            StepGansekiCarrier(tracks);
            return alternate ? (tracks, 36, -2) : (tracks, -32, -12);
        }
        Assert.Equal(typeof(HellCrusherDrill), target);
        SnesObjectPoolController.X3EnemyProjectiles(engine).Pool.Release(2000, Vector.NULL_VECTOR);
        engine.Player.Origin = (64, alternate ? 70 : 135);
        StepGansekiCarrier(body, 59 + (alternate ? 34 : 20));
        var drill = Assert.Single(engine.Entities.OfType<HellCrusherDrill>());
        drill.NotifySpawn();
        drill.PostSpawn();
        StepGansekiCarrier(drill);
        Assert.Equal(alternate, drill.Vertical);
        return (drill, 0, 0);
    }
}
