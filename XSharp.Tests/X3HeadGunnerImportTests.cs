using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static byte[] IdleGunnerRecord(bool right = true)
    {
        var row = new byte[64];
        row[0] = 1;
        row[1] = 2;
        row[4] = 17;
        row[5] = 100;
        row[7] = 245;
        row[8] = 92;
        row[10] = 0x18;
        row[0x0E] = 0x81;
        row[0x0F] = 0x80;
        row[0x11] = right ? (byte)0x6B : (byte)0x2B;
        row[0x13] = 0xFE;
        row[0x14] = 0xD5;
        row[0x15] = 0x95;
        row[0x17] = 0x81;
        row[0x26] = 6;
        row[0x27] = 18;
        row[0x28] = 4;
        row[0x35] = 9;
        row[0x36] = 1;
        row[0x37] = 3;
        row[0x38] = 1;
        row[0x39] = 1;
        return row;
    }

    private HeadGunner PreparePlacedGunner()
    {
        PrepareEventSpawning();
        SetGunnerStage(5);
        Prepare(typeof(HeadGunner));
        engine.UseOriginalObjectSlots = true;
        Target();
        Get<HashSet<Type>>("preparedEntityAssets").Add(typeof(HeadGunner));
        var gun = engine.Entities.Create<HeadGunner>(new { Origin = new Vector(100, 100) }).Target;
        gun.SpawnOnNear = true;
        gun.CreateResources();
        return gun;
    }

    [Theory]
    [InlineData(true, true, 0x0D18)]
    [InlineData(false, false, 0x1098)]
    public void HeadGunnerImportResumesTheRecordedSideAndNextMuzzle(bool right, bool lower, int address)
    {
        var gun = PreparePlacedGunner();
        engine.Player.Origin = (right ? 50 : 150, 100);
        var ram = new byte[8192];
        var row = IdleGunnerRecord(right);
        if (!lower)
        {
            row[0x36] = 0;
            row[0x0E] = 0;
        }
        row.CopyTo(ram, address);
        engine.RestoreX3CameraEnemies(ram);

        Assert.True(gun.Alive);
        Assert.False(gun.Spawning);
        Assert.Equal(address, gun.CameraEventSlotAddress);
        Assert.True(CameraEventSpawner.X3EnemySlots.Pool.TryGetOwnedSlot(gun.Index, out var slot));
        Assert.Equal(address, slot.Address);
        Assert.Equal(new Vector(100, 100), gun.ProximitySpawnOrigin);
        Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(100, 17),
            FixedSingle.FromPixelsAndSubPixels(92, 245)), gun.Origin);
        Assert.Equal(gun.Origin, gun.LastOrigin);
        Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, gun.Direction);
        Assert.Equal(lower, ((IX3WeaponTarget)gun).Submitted);
        Assert.Equal(9, gun.AttackTicks);
        Assert.Equal(254, gun.AnimationTicks);
        StepHeadGunner(gun, 55);
        Assert.Equal(9, gun.AttackTicks);
        Assert.Equal(1, gun.AnimationFrame);
        engine.Player.Origin = (right ? 150 : 50, 100);
        StepHeadGunner(gun, 9);
        Assert.Equal(lower ? 64 : 144, gun.AttackTicks);
        Assert.Equal(lower ? 3 : 5, gun.AnimationSelector);
        Assert.Equal(lower ? 0 : 2, gun.ActionCode);
    }

    [Fact]
    public void HeadGunnerImportRunsAnAlreadyActiveBodyOnTheFirstUpdate()
    {
        var gun = PreparePlacedGunner();
        var ram = new byte[8192];
        IdleGunnerRecord().CopyTo(ram, 0x0D98);
        engine.RestoreX3CameraEnemies(ram);
        StepHeadGunner(gun, 1);
        Assert.Equal(8, gun.AttackTicks);
        engine.RestoreX3CameraEnemies(ram);
        Assert.Equal(8, gun.AttackTicks);
    }

    [Fact]
    public void HeadGunnerImportRejectsUnreviewedStatesBeforeMutatingThePlacement()
    {
        var gun = PreparePlacedGunner();
        var decoder = (IX3CameraEnemyImport)gun;
        var home = gun.ProximitySpawnOrigin;
        var row = IdleGunnerRecord();
        Assert.Null(decoder.ReadActiveBody(row.AsSpan(0, 63), home));
        Assert.Null(decoder.ReadActiveBody(row, home + (1, 0)));
        Assert.Null(decoder.ReadActiveBody(row, home + (0, -8)));
        foreach ((int offset, byte value) in new (int, byte)[] {
            (0, 0), (1, 0), (1, 4), (1, 10), (2, 2), (3, 1), (10, 0x19), (11, 1), (11, 0x80),
            (0x0E, 1), (0x0F, 0), (0x13, 255), (0x14, 0xEB), (0x17, 0x80), (0x1B, 1),
            (0x26, 4), (0x27, 17), (0x28, 0), (0x2F, 1), (0x35, 0), (0x35, 49), (0x36, 2),
            (0x37, 2), (0x38, 0) })
        {
            var changed = IdleGunnerRecord();
            changed[offset] = value;
            Assert.Null(decoder.ReadActiveBody(changed, home));
        }
        gun.InitialFacing = HeadGunnerFacing.Left;
        Assert.Null(decoder.ReadActiveBody(row, home));
        gun.InitialFacing = HeadGunnerFacing.Player;
        engine.Console.Variables["sv_x3_head_gunner"].Set("masspro");
        Assert.Null(decoder.ReadActiveBody(row, home));
        Assert.False(gun.Alive || gun.Spawning);
        Assert.Equal(0, gun.CameraEventSlotAddress);
    }

    [Theory]
    [InlineData("short")]
    [InlineData("disabled")]
    [InlineData("unprepared")]
    [InlineData("duplicate record")]
    [InlineData("duplicate placement")]
    [InlineData("occupied")]
    public void HeadGunnerImportLeavesUnsupportedCameraStartsAlone(string reason)
    {
        var gun = PreparePlacedGunner();
        var ram = new byte[reason == "short" ? 8191 : 8192];
        IdleGunnerRecord().CopyTo(ram, 0x0D18);
        switch (reason)
        {
            case "disabled": engine.UseOriginalObjectSlots = false; break;
            case "unprepared": Get<HashSet<Type>>("preparedEntityAssets").Clear(); break;
            case "duplicate record": IdleGunnerRecord().CopyTo(ram, 0x0D58); break;
            case "duplicate placement":
                var other = engine.Entities.Create<HeadGunner>(new { Origin = new Vector(100, 100) }).Target;
                other.SpawnOnNear = true;
                break;
            case "occupied": Assert.True(CameraEventSpawner.X3EnemySlots.Pool.TryAllocate(5000, out _)); break;
        }
        engine.RestoreX3CameraEnemies(ram);
        Assert.False(gun.Alive || gun.Spawning);
        Assert.Equal(0, gun.CameraEventSlotAddress);
        if (reason == "occupied")
            Assert.True(CameraEventSpawner.X3EnemySlots.Pool.TryGetOwnedSlot(5000, out _));
        else
            Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
    }
}
