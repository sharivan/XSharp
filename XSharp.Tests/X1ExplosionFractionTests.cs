using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.BombBeen;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0xA8, 0x18)]
    [InlineData(0xA8, 0xD8)]
    public void BombBeenDropOverwritesOnlyTheIntegerCoordinatesOfAChildSlot(byte x, byte y)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<BombBeen>("BombBeen", "Flying", 3);
        var sheet = Get<List<SpriteSheet>>("spriteSheets")[Get<Dictionary<string, int>>("spriteSheetsByName")["BombBeen"]];
        foreach (string name in new[] { "BombDropped", "BombPlanted", "BombIdle", "BombAboutToExplode" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var type = typeof(BombBeenBomb);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        var bank = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        var ram = new byte[8192];
        ram[0x1428 + 4] = x;
        ram[0x1428 + 7] = y;
        bank.RestoreVacantRecords(ram);
        var bee = engine.Entities.Create<BombBeen>().Target;
        bee.Origin = (120.25, 96.5);
        typeof(BombBeen).GetMethod("DropBomb", System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance)!.Invoke(bee, [BombBeen.FIRST_BOMB_SPEED_X]);
        var bomb = Assert.Single(engine.Entities.OfType<BombBeenBomb>());
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new XSharp.Engine.World.World(1, 1));
        FinishSpawn(bomb);
        Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(120, x),
            FixedSingle.FromPixelsAndSubPixels(106, y)), bomb.Origin);
    }

    [Fact]
    public void BombBeenBreaksWithoutRollingForARecoveryItem()
    {
        PrepareEventSpawning();
        PrepareFacingSprite<BombBeen>("BombBeen", "Flying", 3);
        var sheet = Get<List<SpriteSheet>>("spriteSheets")[Get<Dictionary<string, int>>("spriteSheetsByName")["BombBeen"]];
        foreach (string sequence in new[] { "DroppingBombs", "PostDroppingBombs" })
            sheet.AddFrameSquence(sequence).AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        PrepareEnemyExplosion();
        PrepareBusterSheet();
        var type = typeof(BigHealthRecover);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        var bee = engine.Entities.Create<BombBeen>().Target;
        bee.Spawn();
        bee.CreateResources();
        bee.NotifySpawn();
        bee.PostSpawn();
        bee.Origin = (120.25, 96.5);
        // At the second flyer in the falling floor movie the stage RNG is
        // $0129. The generic weighted drop table would give a large refill.
        engine.RNG.UpdateSeed(0x0129);
        bee.Break();
        Assert.NotEmpty(engine.Entities.OfType<ExplosionEffect>());
        Assert.Empty(engine.Entities.OfType<Item>());
        Assert.Equal(0x0129, engine.RNG.Value);
    }

    // Rev 1 Intro, Jamminger area. $83:DD86 calls $84:A4B5. The emitter
    // writes only the integer words of the victim into the $02/$05 slot.
    [Theory]
    [InlineData(0, 5303, 327, 0x75, 0x9C, 0x00, 0x20)] // f96
    [InlineData(0, 5465, 288, 0x96, 0xFE, 0x00, 0x20)] // f210
    [InlineData(1, 5534, 296, 0x34, 0x40, 0xC0, 0x3C)] // f223
    public void X1SharedExplosionKeepsSlotFractionsThroughSpawnAndRetirement(
        int slot, int x, int y, int victimX, int victimY, int retainedX, int retainedY)
    {
        PrepareExplosionSlotFixture(slot);
        engine.UseOriginalObjectSlots = true;
        var bank = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        int address = 0x1928 + slot * 32;
        ram[address + 4] = (byte)retainedX;
        ram[address + 7] = (byte)retainedY;
        ram[address + 30] = 0x78;
        bank.RestoreVacantRecords(ram);

        Vector victim = (FixedSingle.FromPixelsAndSubPixels(x, victimX), FixedSingle.FromPixelsAndSubPixels(y, victimY));
        Vector expected = (FixedSingle.FromPixelsAndSubPixels(x, retainedX), FixedSingle.FromPixelsAndSubPixels(y, retainedY));
        var burst = Assert.IsType<X1SmallExplosionEffect>(
            engine.CreateExplosionEffect(victim, ExplosionEffectSound.NONE, OriginalGame.X1).Target);
        Assert.Equal(slot, burst.NativeSlot);
        Assert.Equal(expected, burst.Origin);
        Assert.False(bank.IsVacant(slot));
        burst.CreateResources();
        burst.NotifySpawn();
        burst.PostSpawn();
        Assert.Equal(expected, burst.Origin);
        burst.Kill();
        var released = bank.VacantRecord(slot);
        Assert.Equal((byte)retainedX, released[4]);
        Assert.Equal((byte)retainedY, released[7]);
        Assert.Equal(0x78, released[30]);
    }

    [Fact]
    public void X1SharedExplosionWithoutNativeSlotsPreservesFullOrigin()
    {
        PrepareExplosionSlotFixture();
        engine.UseOriginalObjectSlots = false;
        Vector origin = (10.75, 12.25);
        var burst = engine.CreateExplosionEffect(origin, ExplosionEffectSound.NONE, OriginalGame.X1).Target;
        Assert.Equal(origin, burst.Origin);
        Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
    }
}
