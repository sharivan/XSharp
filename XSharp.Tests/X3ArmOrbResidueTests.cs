using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (ContentObjectSlotPool Pool, Player Owner) PrepareOrbResidue(params byte[] contacts)
    {
        var pool = PrepareX3ShotSlots(9);
        var memory = new byte[8192];
        for (int i = 0; i < contacts.Length; i++)
        {
            int address = 0x10D8 + i * 64;
            memory[address + 0x30] = contacts[i];
            memory[address + 0x2F] = 0xD3;
            memory[address + 0x31] = 0xF0;
        }
        // Same whole-record path used by the X3 movie start importer.
        pool.RestoreVacantRecords(memory);
        var owner = Target();
        owner.Direction = Direction.RIGHT;
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(owner, owner.Origin);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        return (pool, owner);
    }

    private Enemy PrepareOrbResidueReceiver(bool lethal)
    {
        Prepare(typeof(NotorBanger));
        PrepareEnemyExplosion();
        var sounds = Get<Dictionary<string, int>>("precachedSoundsByName");
        sounds["Small Hit"] = sounds["Enemy Helmet Hit"] = 0;
        var receiver = Spawn(typeof(NotorBanger));
        receiver.Health = lethal ? 1 : 64;
        return receiver;
    }

    private X3ArmOrbWeapon[] LaunchOrbResidueVolley(Player owner)
    {
        Assert.True(engine.FireX3StoredArmShot(owner, false, 2, 84));
        var core = Assert.Single(engine.Entities.OfType<X3ArmOrbWeapon>().Where(w => w.Spawning && w.Variant == 0));
        StartArmWeapon(core);
        var children = engine.Entities.OfType<X3ArmOrbWeapon>().Where(w => w.Spawning && w.Core == core).ToArray();
        foreach (var child in children) StartArmWeapon(child);
        return [core, .. children];
    }

    private static void VisitResidueShot(Weapon shot)
    {
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
    }

    [Fact]
    public void X3ArmOrbResidueLeavesEachHistoryPageInTheNextOwnersRecord()
    {
        var (pool, owner) = PrepareOrbResidue(1, 1, 1, 1);
        var parts = LaunchOrbResidueVolley(owner);
        ushort[] pages = [0, 0xBA00, 0xB900, 0xB800];
        Assert.Equal(pages, parts.Select(part => pool.ReadRetainedWord(part.Index, 0x39)));
        foreach (var part in parts) part.Kill();
        for (int i = 0; i < pages.Length; i++)
        {
            Assert.True(pool.TryAllocateAt(1000 + i, i, out _));
            Assert.Equal(pages[i], pool.ReadRetainedWord(1000 + i, 0x39));
        }
    }

    [Fact]
    public void X3ArmOrbResidueClimbRetainsIndependentCountsAcrossTheTwoVolleys()
    {
        var (pool, owner) = PrepareOrbResidue(4, 2, 1, 1);
        foreach (var expected in new byte[][] { [0, 3, 2, 2], [0, 4, 3, 3] })
        {
            var parts = LaunchOrbResidueVolley(owner);
            Assert.Equal(new byte[] { 0, 3, 2, 1 }, parts.Select(p => p.Variant));
            Assert.Equal(expected, parts.Select(p => p.OriginalState.DamageFlags));
            for (int i = 0; i < parts.Length; i++)
            {
                var part = parts[i];
                Assert.True(pool.TryGetOwnedSlot(part.Index, out var slot));
                Assert.Equal(0x10D8 + i * 64, slot.Address);
                Assert.Equal(expected[i], pool.ReadRetainedByte(part.Index, 0x30));
                Assert.Equal(0xD3, pool.ReadRetainedByte(part.Index, 0x2F));
                Assert.Equal(0xF0, pool.ReadRetainedByte(part.Index, 0x31));
                Assert.Equal(i == 0, part.Damage > 0);
                part.Kill();
            }
            Assert.Equal(9, pool.FreeCount);
        }
    }

    [Fact]
    public void X3ArmOrbResidueStartRestoresOnlySlotsVacantOnBothSides()
    {
        var (pool, owner) = PrepareOrbResidue(4, 2, 1, 1);
        Assert.True(pool.TryAllocateAt(1000, 2, out _));
        var memory = new byte[8192];
        memory[0x1118] = 1; // The source has a live actor.
        memory[0x1118 + 0x30] = 21;
        memory[0x1158 + 0x30] = 22; // The engine has a live owner.
        memory[0x1198 + 0x30] = 7;
        pool.RestoreVacantRecords(memory);
        pool.Release(1000, Vector.NULL_VECTOR);
        var parts = LaunchOrbResidueVolley(owner);
        Assert.Equal(new byte[] { 0, 3, 2, 8 }, parts.Select(p => p.OriginalState.DamageFlags));
    }

    [Fact]
    public void X3ArmOrbResidueUsesThePhysicalSlotAcrossAHoleAndWrapsOneByte()
    {
        var (pool, owner) = PrepareOrbResidue(9, 17, 255, 0, 3);
        Assert.True(pool.TryAllocateAt(1000, 1, out _));
        var parts = LaunchOrbResidueVolley(owner);
        Assert.Equal(new byte[] { 0, 0, 1, 4 }, parts.Select(p => p.OriginalState.DamageFlags));
        Assert.Equal(17, pool.ReadRetainedByte(1000, 0x30));
        Assert.True(pool.TryGetOwnedSlot(parts[1].Index, out var firstChild));
        Assert.Equal(0x1158, firstChild.Address);
        Assert.Equal(0, pool.ReadRetainedByte(parts[1].Index, 0x30));
    }

    [Theory]
    [InlineData(6, true, 1)]
    [InlineData(6, false, 2)]
    [InlineData(0, true, 1)]
    [InlineData(0, false, 2)]
    public void X3ArmOrbResidueReusesBasicShotContactCleanup(int id, bool lethal, int residue)
    {
        // The Catfish heart route starts with 14 at $1118. A lethal dash
        // shot clears it, then the impact visit leaves 1 for the next orb.
        var (pool, owner) = PrepareOrbResidue(5, 14, 0, 0);
        var receiver = PrepareOrbResidueReceiver(lethal);
        Assert.True(pool.TryAllocate(1000, out _));
        var shot = (NativeX3Buster)engine.ShootLemon(owner, (120, 100), id == 6).Target;
        StartArmWeapon(shot);
        Assert.Equal(id, shot.WeaponId);
        Assert.Equal(0, pool.ReadRetainedByte(shot.Index, 0x30));
        VisitResidueShot(shot);
        shot.NotifyHit(receiver, shot.Damage);
        Assert.Equal(lethal ? 6 : 8, shot.OriginalState.Routine);
        Assert.Equal(lethal ? 0 : 1, pool.ReadRetainedByte(shot.Index, 0x30));
        VisitResidueShot(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.True(pool.TryAllocate(1001, out var released));
        Assert.Equal(0x1118, released.Address);
        Assert.Equal(residue, pool.ReadRetainedByte(1001, 0x30));
        pool.Release(1001, Vector.NULL_VECTOR);
        pool.Release(1000, Vector.NULL_VECTOR);
        var parts = LaunchOrbResidueVolley(owner);
        Assert.Equal(new byte[] { 0, (byte)(residue + 1), 1, 1 }, parts.Select(p => p.OriginalState.DamageFlags));
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(3, 2)]
    public void X3ArmOrbResidueChargedShotKeepsDistinctSetupFlightAndOffCameraBytes(int id, int setup)
    {
        var (pool, owner) = PrepareOrbResidue(11);
        var shot = (NativeX3Buster)(id == 1
            ? engine.ShootSemiCharged(owner, (120, 100))
            : engine.ShootCharged(owner, (120, 100))).Target;
        StartArmWeapon(shot);
        Assert.Equal(setup, pool.ReadRetainedByte(shot.Index, 0x30));
        VisitResidueShot(shot);
        VisitResidueShot(shot);
        Assert.Equal(0, pool.ReadRetainedByte(shot.Index, 0x30));
        engine.Camera.SetOrigin((768, 112), false);
        VisitResidueShot(shot);
        Assert.Equal(4, pool.ReadRetainedByte(shot.Index, 0x30));
        VisitResidueShot(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.True(pool.TryAllocate(1000, out _));
        Assert.Equal(4, pool.ReadRetainedByte(1000, 0x30));
    }

    [Fact]
    public void X3ArmOrbResidueUninitializedReservationLeavesItsByteAlone()
    {
        var (pool, owner) = PrepareOrbResidue(73);
        var shot = (NativeX3Buster)engine.ShootLemon(owner, (120, 100), true).Target;
        Assert.Equal(73, pool.ReadRetainedByte(shot.Index, 0x30));
        shot.Kill();
        Assert.True(pool.TryAllocate(1000, out _));
        Assert.Equal(73, pool.ReadRetainedByte(1000, 0x30));
    }

    [Fact]
    public void X3ArmOrbResidueStruckParentClearsOnlyTheDetachedOrbiters()
    {
        var (pool, owner) = PrepareOrbResidue(7, 3, 2, 2);
        var receiver = PrepareOrbResidueReceiver(false);
        var parts = LaunchOrbResidueVolley(owner);
        parts[0].NotifyHit(receiver, parts[0].Damage);
        foreach (var part in parts.Skip(1))
        {
            VisitResidueShot(part);
            VisitResidueShot(part);
        }
        Assert.Equal(new byte[] { 1, 0, 0, 3 }, parts.Select(p => p.OriginalState.DamageFlags));
        Assert.Equal(new byte[] { 1, 0, 0, 3 }, parts.Select(p => pool.ReadRetainedByte(p.Index, 0x30)));
        Assert.Equal(new[] { false, true, true, false }, parts.Select(p => p.Damage > 0));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void X3ArmOrbResidueCrossShotOverwritesOldSlotAndCountsBothImpactVisits(byte variant)
    {
        var (pool, owner) = PrepareOrbResidue(21);
        var receiver = PrepareOrbResidueReceiver(false);
        var shot = engine.Entities.Create<X3CrossShotWeapon>(new
        {
            PlayerOwner = owner, Variant = variant, FacingRight = true, Origin = new Vector(128, 100)
        }).Target;
        shot.Spawn();
        StartArmWeapon(shot);
        Assert.Equal(0, pool.ReadRetainedByte(shot.Index, 0x30));
        VisitResidueShot(shot);
        shot.NotifyHit(receiver, shot.Damage);
        Assert.Equal(1, pool.ReadRetainedByte(shot.Index, 0x30));
        VisitResidueShot(shot);
        Assert.Equal(2, shot.OriginalState.DamageFlags);
        Assert.Equal(2, pool.ReadRetainedByte(shot.Index, 0x30));
        Assert.Equal(0, shot.Damage);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(6, true)]
    [InlineData(1, true)]
    [InlineData(3, true)]
    [InlineData(1, false)]
    [InlineData(3, false)]
    public void X3ArmOrbResidueImpactWaitDoesNotAcquireTheFlightExitByte(int id, bool reflect)
    {
        var (pool, owner) = PrepareOrbResidue(14);
        var receiver = PrepareOrbResidueReceiver(false);
        var shot = (NativeX3Buster)(id switch
        {
            1 => engine.ShootSemiCharged(owner, (120, 100)),
            3 => engine.ShootCharged(owner, (120, 100)),
            _ => engine.ShootLemon(owner, (120, 100), id == 6)
        }).Target;
        StartArmWeapon(shot);
        VisitResidueShot(shot);
        VisitResidueShot(shot);
        Assert.Equal(0, pool.ReadRetainedByte(shot.Index, 0x30));
        if (reflect) shot.Reflect();
        else shot.NotifyHit(receiver, shot.Damage);
        Assert.Equal(1, pool.ReadRetainedByte(shot.Index, 0x30));
        VisitResidueShot(shot);
        Assert.Equal(2, pool.ReadRetainedByte(shot.Index, 0x30));
        for (int i = 0; i < 100 && !shot.MarkedToRemove; i++) VisitResidueShot(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.True(pool.TryAllocate(1000, out _));
        Assert.Equal(2, pool.ReadRetainedByte(1000, 0x30));
    }
}
