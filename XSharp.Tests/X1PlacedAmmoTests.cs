using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (BigAmmoRecover Ammo, SnesObjectPoolController Bank) SpawnX1PlacedAmmo(
        byte contact = 4, bool full = false, bool strict = true)
    {
        PrepareEventSpawning();
        PrepareBusterSheet();
        Floor();
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.PlayerProfile = strict ? PlayerProfile.X1Strict : PlayerProfile.X1;
        Target().Origin = (20, 160);
        var type = typeof(BigAmmoRecover);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var bank = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16);
        var ram = new byte[8192];
        // The departing heart tank left 30/256 Y, a stored rate of 110
        // and floor contact in the second record. The first is occupied.
        ram[0x1658 + 7] = 30;
        ram[0x1658 + 0x2B] = contact;
        BinaryPrimitives.WriteInt16LittleEndian(ram.AsSpan(0x1658 + 28), -110);
        bank.Pool.RestoreVacantRecords(ram);
        for (int i = 0; i < (full ? 16 : 1); i++)
            Assert.True(bank.Pool.TryAllocate(9200 + i, out _));
        var ammo = engine.AddBigAmmoRecover((144, 192));
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        return (ammo, bank);
    }

    [Fact]
    public void X1PlacedAmmoInheritsHeartTankContactAndKeepsTheSettlingVelocity()
    {
        var (ammo, bank) = SpawnX1PlacedAmmo();
        Assert.Equal(0x1658, ammo.CameraEventSlotAddress);
        Assert.True(ammo.Alive);
        // Translate the Penguin stage floor from 608 to 192. The stationary
        // placement skips the launch impulse and takes the apex branch.
        for (int tick = 0; tick < 109; tick++)
        {
            TickRecoveryActor(ammo);
            int y = tick switch { < 2 => 192 * 256 + 30, 2 => 192 * 256 + 85, _ => 185 * 256 + 140 };
            int speed = tick switch { 0 => 110, < 3 => 0, _ => 55 };
            Assert.Equal(new Vector(144, FixedSingle.FromSubpixels(y)), ammo.Origin);
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(speed)), ammo.Velocity);
            Assert.Equal(tick != 1, ammo.Visible);
            Assert.Equal(System.Math.Max(0, tick - 2) % 8, ammo.CurrentAnimation.CurrentFrame);
            Assert.Equal(new Box(ammo.Origin, (-6, -6), (6, 6)), ammo.Hitbox);
            Assert.Equal(new Vector(0, 6), ammo.CurrentAnimation.Offset);
            Assert.False(ammo.Blinking);
        }
        engine.Camera.SetOrigin(512, 128, false);
        TickRecoveryActor(ammo);
        Assert.True(ammo.MarkedToRemove && ammo.KilledOnOffscreen);
        Assert.True(bank.Pool.TryAllocate(9300, out var slot));
        Assert.Equal(0x1658, slot.Address);
        Assert.Equal(140, slot.FractionY);
        Assert.Equal(0x8001, bank.Pool.ReadRetainedWord(9300, 0x0A));
        Assert.Equal(0xA81C, bank.Pool.ReadRetainedWord(9300, 0x14));
        Assert.Equal(2, bank.Pool.ReadRetainedByte(9300, 0x13));
        Assert.Equal(0xF0, bank.Pool.ReadRetainedByte(9300, 0x26));
        Assert.Equal(unchecked((ushort)-55), bank.Pool.ReadRetainedWord(9300, 0x1C));
    }

    [Theory]
    [InlineData(0, 110, 250)]
    [InlineData(8, 110, 195)]
    [InlineData(4, 55, 140)]
    public void X1PlacedAmmoReadsThePreviousContactBeforeIntegrating(byte contact, int speed, int fraction)
    {
        var (ammo, _) = SpawnX1PlacedAmmo(contact);
        for (int tick = 0; tick < 6; tick++) TickRecoveryActor(ammo);
        Assert.Equal(FixedSingle.FromSubpixels(speed), ammo.Velocity.Y);
        Assert.Equal(FixedSingle.FromSubpixels(185 * 256 + fraction), ammo.Origin.Y);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X1PlacedAmmoOnlyConsumesSlotsInStrictMode(bool strict, bool full)
    {
        var (ammo, bank) = SpawnX1PlacedAmmo(full: full, strict: strict);
        Assert.Equal(!strict, ammo.Alive);
        Assert.Equal(0, ammo.CameraEventSlotAddress);
        Assert.Equal(full ? 0 : 15, bank.Pool.FreeCount);
        if (!strict) Assert.Equal(new Vector(144, 192), ammo.Origin);
    }
}
