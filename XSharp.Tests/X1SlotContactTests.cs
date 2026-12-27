using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class X1ContactReceiver : Enemy
    {
        protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-20, -20), (20, 20));
        public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
    }

    private BusterWeapon SpawnX1ContactShot(bool semi, out SnesObjectPoolController slots)
    {
        PrepareEventSpawning();
        engine.PlayerBuster = BusterProfile.X1Strict;
        engine.UseOriginalObjectSlots = true;
        PrepareBusterSheet();
        var player = Target();
        player.Direction = Direction.RIGHT;
        slots = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8);
        var ram = new byte[8192];
        ram[0x1228 + 0x30] = 4;
        ram[0x1228 + 0x33] = 71;
        slots.Pool.RestoreVacantRecords(ram);
        var shot = (BusterWeapon)(semi ? engine.ShootSemiCharged(player, (170, 100)) :
            engine.ShootLemon(player, (170, 100), false, 34)).Target;
        engine.spawnedEntities.Remove(shot);
        FinishSpawn(shot);
        shot.CheckTouchingEntities = shot.KillOnOffscreen = false;
        shot.Origin = (170.75, 100.5);
        Assert.Equal(0, slots.Pool.ReadRetainedByte(shot.Index, 0x30));
        Assert.Equal(71, slots.Pool.ReadRetainedWord(shot.Index, 0x33));
        return shot;
    }

    [Fact]
    public void X1SlotContactLaunchClearsOnlyTheScanExclusion()
    {
        var shot = SpawnX1ContactShot(false, out var slots);
        shot.Kill();
        var record = slots.Pool.VacantRecord(0);
        Assert.Equal(0, record[0x30]);
        Assert.Equal(71, record[0x33]);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 1)]
    public void X1SlotContactLemonExcludesSurvivorsBeforeTheImpactPass(int health, int immediate)
    {
        var shot = SpawnX1ContactShot(false, out var slots);
        // PrepareBusterSheet already provides the impact sequence. Register
        // its effect as prepared before the shot emits it on the next pass.
        var impact = typeof(X1LemonImpact);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[impact.AssemblyQualifiedName!] = new(impact) { Called = true };
        var target = new X1ContactReceiver { Health = health, Origin = shot.Origin };
        shot.NotifyHit(target, 1);
        Assert.Equal(immediate, slots.Pool.ReadRetainedByte(shot.Index, 0x30));
        Assert.Equal(170, slots.Pool.ReadRetainedWord(shot.Index, 0x33));
        TickRecoveryActor(shot);
        var effect = Assert.Single(engine.Entities.OfType<X1LemonImpact>());
        Assert.Equal(0x1228, effect.SourceShot);
        var record = slots.Pool.VacantRecord(0);
        Assert.Equal(immediate + 1, record[0x30]);
        Assert.Equal(100, BinaryPrimitives.ReadUInt16LittleEndian(record[0x35..]));
    }

    [Fact]
    public void X1SlotContactLethalSemiChargeCanReplaceAnEarlierPoint()
    {
        var shot = (BusterSemiCharged)SpawnX1ContactShot(true, out var slots);
        var target = new X1ContactReceiver { Health = 1, Origin = shot.Origin };
        shot.NotifyHit(target, 2);
        Assert.Equal(170, slots.Pool.ReadRetainedWord(shot.Index, 0x33));
        Assert.Equal(100, slots.Pool.ReadRetainedWord(shot.Index, 0x35));
        Assert.False(shot.Hitting);
        shot.Origin = target.Origin = (184.5, 93.75);
        shot.NotifyHit(target, 2);
        Assert.Equal(0, slots.Pool.ReadRetainedByte(shot.Index, 0x30));
        Assert.False(shot.Hitting);
        shot.Kill();
        var record = slots.Pool.VacantRecord(0);
        Assert.Equal(184, BinaryPrimitives.ReadUInt16LittleEndian(record[0x33..]));
        Assert.Equal(93, BinaryPrimitives.ReadUInt16LittleEndian(record[0x35..]));
    }
}
