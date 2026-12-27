using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class SplitX1ShotReceiver : Enemy
    {
        public override int HitboxPartCount => 2;
        public override Box GetHitboxPart(int index) => index switch
        {
            0 => new Box((188, 100), (-10, -20), (10, 20)),
            1 => new Box((144, 100), (-10, -20), (10, 20)),
            _ => throw new ArgumentOutOfRangeException(nameof(index))
        };
        protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-36, -20), (36, 20));
        public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
    }

    [Fact]
    public void X1LiveBusterExcludesTheSemiChargeBeforeTheDeferredRetirement()
    {
        // $81:A331..A339 selects release and writes +$30 on the first
        // outside visit. The owner still exists throughout this visit.
        var shot = (BusterSemiCharged)SpawnX1ContactShot(true, out var slots);
        shot.RestoreImportedAge(10);
        shot.Origin = (engine.Camera.Right + 26, 100);
        shot.KillOnOffscreen = true;

        TickRecoveryActor(shot);

        Assert.False(shot.Visible);
        Assert.False(shot.MarkedToRemove);
        Assert.True(slots.Pool.TryGetOwnedSlot(shot.Index, out _));
        Assert.Equal(4, slots.Pool.ReadRetainedByte(shot.Index, 0x30));
        Assert.Equal(4, X1RegistrationState(shot).GetProperty("shotRecord").GetProperty("scanExclusion").GetInt32());
        Assert.Equal(71, slots.Pool.ReadRetainedWord(shot.Index, 0x33));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    public void X1LiveBusterContactAndDeferredImpactUseTheSameReceiverPart(int health)
    {
        var shot = (BusterSemiCharged)SpawnX1ContactShot(true, out var slots);
        var receiver = new SplitX1ShotReceiver { Health = health, Origin = (170, 100) };
        Assert.True(shot.CanHit(receiver));
        var expected = X2BusterControl.ContactPoint(receiver.GetHitboxPart(0), shot.Hitbox, shot.Origin);
        Assert.NotEqual(X2BusterControl.ContactPoint(receiver.Hitbox, shot.Hitbox, shot.Origin), expected);

        shot.NotifyHit(receiver, 2);

        Assert.Equal(expected.X.Floor(), slots.Pool.ReadRetainedWord(shot.Index, 0x33));
        Assert.Equal(expected.Y.Floor(), slots.Pool.ReadRetainedWord(shot.Index, 0x35));
        Assert.Equal<Vector?>(health > 2 ? expected : null, shot.PendingX1Impact);
        Assert.Equal(health <= 2, X1RegistrationState(shot).GetProperty("pierced").GetBoolean());
        Assert.Equal(health > 2 ? 1 : 0, slots.Pool.ReadRetainedByte(shot.Index, 0x30));
    }

    [Fact]
    public void X1LiveBusterPierceResetsOnDispatchAndIgnoresRejectedContacts()
    {
        var shot = (BusterSemiCharged)SpawnX1ContactShot(true, out _);
        var receiver = new X1ContactReceiver { Health = 1, Origin = shot.Origin, Invincible = true };
        shot.NotifyHit(receiver, 2);
        Assert.False(shot.X1Pierced);

        receiver.Invincible = false;
        shot.NotifyHit(receiver, 2);
        Assert.True(shot.X1Pierced);
        TickRecoveryActor(shot);
        Assert.False(shot.X1Pierced);
    }

    [Theory]
    [InlineData(47, 0)]
    [InlineData(0, 32)]
    public void X1LiveBusterStationaryImpactRefreshesPreviousPixelsOnEachDispatch(int dx, int dy)
    {
        var shot = (BusterSemiCharged)SpawnX1ContactShot(true, out var slots);
        shot.RestoreImportedAge(10);
        TickRecoveryActor(shot);
        var incoming = shot.Origin;
        var speed = shot.Velocity;
        var receiver = new X1ContactReceiver { Origin = incoming + (dx, dy), Health = 8 };
        Assert.True(shot.CanHit(receiver));
        shot.NotifyHit(receiver, 2);
        var contact = Assert.IsType<Vector>(shot.PendingX1Impact);
        Assert.NotEqual(incoming.RoundToFloor(), contact);
        var impact = contact + (incoming - incoming.RoundToFloor());

        // Rev 1 $80:D439 runs before the weapon dispatch. The first
        // response sees the incoming position. Later visits see the
        // contact even when the response animation does not move.
        for (int ticks = 10; ticks > 0; ticks--)
        {
            TickRecoveryActor(shot);
            Assert.True(shot.Hitting);
            Assert.Equal(ticks, shot.X1ImpactTicks);
            Assert.Equal(speed, shot.Velocity);
            Assert.Equal(impact, shot.Origin);
            var previous = ticks == 10 ? incoming : impact;
            Assert.Equal(previous, shot.LastOrigin);
            var record = X1RegistrationState(shot).GetProperty("shotRecord");
            Assert.Equal(previous.X.Floor(), record.GetProperty("previousPixels")[0].GetInt32());
            Assert.Equal(previous.Y.Floor(), record.GetProperty("previousPixels")[1].GetInt32());
            Assert.Equal(contact.X.Floor(), record.GetProperty("contactWords")[0].GetInt32());
            Assert.Equal(contact.Y.Floor(), record.GetProperty("contactWords")[1].GetInt32());
            Assert.Equal(2, record.GetProperty("scanExclusion").GetInt32());
        }

        TickRecoveryActor(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.False(slots.Pool.TryGetOwnedSlot(shot.Index, out _));
    }

    [Fact]
    public void X1LiveBusterTerminalResponseKeepsTheShapeAtContact()
    {
        var shot = (BusterSemiCharged)SpawnX1ContactShot(true, out _);
        TickRecoveryActor(shot);
        TickRecoveryActor(shot);
        Assert.Equal(1, shot.X1ContactAge);
        shot.NotifyHit(new X1ContactReceiver { Origin = shot.Origin, Health = 8 }, 2);
        TickRecoveryActor(shot);
        Assert.True(shot.Hitting);
        Assert.Equal(1, shot.X1ContactAge);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1LiveBusterPierceIsOptionalInSnapshots(bool named)
    {
        var shot = (BusterSemiCharged)SpawnX1ContactShot(true, out _);
        shot.NotifyHit(new X1ContactReceiver { Origin = shot.Origin, Health = 1 }, 2);
        Assert.True(shot.X1Pierced);
        using var bytes = new MemoryStream();
        using var writer = new EngineBinarySerializer(bytes);
        if (named)
            writer.WriteSnapshotHeader();
        writer.WriteObject(shot, ignoreItems: true);
        writer.WriteInt(0x12345678);
        bytes.Position = 0;
        using var reader = new EngineBinarySerializer(bytes);
        Assert.Equal(named, reader.ReadSnapshotHeader());
        var restored = Assert.IsType<BusterSemiCharged>(reader.ReadObject(ignoreItems: true));
        reader.Resolve();
        Assert.Equal(named ? true : (bool?)null, restored.X1Pierced);
        Assert.Equal(0x12345678, reader.ReadInt());
        Assert.Equal(bytes.Length, bytes.Position);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1LiveBusterObservationIsReadOnlyAndDoesNotFollowAReusedSlot(bool semi)
    {
        var shot = SpawnX1ContactShot(semi, out var slots);
        var pool = slots.Pool;
        pool.WriteRetainedWord(shot.Index, 5, 0xFFFA);
        pool.WriteRetainedWord(shot.Index, 8, 0x0105);
        pool.WriteRetainedWord(shot.Index, 0x35, 0xFFFC);
        shot.LastOrigin = (30.75, 40.5);
        shot.RestoreImportedAge(1);
        var record = X1RegistrationState(shot).GetProperty("shotRecord");
        Assert.Equal(1, record.GetProperty("status").GetInt32());
        Assert.Equal(0, record.GetProperty("scanExclusion").GetInt32());
        Assert.Equal(-6, record.GetProperty("previousPixels")[0].GetInt32());
        Assert.Equal(261, record.GetProperty("previousPixels")[1].GetInt32());
        Assert.Equal(71, record.GetProperty("contactWords")[0].GetInt32());
        Assert.Equal(-4, record.GetProperty("contactWords")[1].GetInt32());
        Assert.Equal(record.GetRawText(), X1RegistrationState(shot).GetProperty("shotRecord").GetRawText());

        shot.RestoreImportedAge(2);
        var previous = X1RegistrationState(shot).GetProperty("shotRecord").GetProperty("previousPixels");
        Assert.Equal(30, previous[0].GetInt32());
        Assert.Equal(40, previous[1].GetInt32());
        Assert.Equal(0xFFFA, pool.ReadRetainedWord(shot.Index, 5));
        pool.Release(shot.Index, shot.Origin);
        Assert.True(pool.TryAllocate(1000, out var replacement));
        Assert.Equal(0x1228, replacement.Address);
        Assert.Equal(JsonValueKind.Null, X1RegistrationState(shot).GetProperty("shotRecord").ValueKind);
    }
}
