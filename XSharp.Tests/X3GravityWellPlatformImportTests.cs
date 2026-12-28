using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Sprite PrepareGravityPlatform()
    {
        PrepareTerrainGroup(true, 0);
        PrepareFacingSprite<X3GravityWellPlatform>(nameof(X3GravityWellPlatform), "Original", 7);
        using var stream = GetType().Assembly.GetManifestResourceStream("Objects/X3/GravityWellPlatform.bin");
        Assert.NotNull(stream);
        Set("gravityPlatformScript", BaseEngine.ReadGravityPlatform(stream).Script);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)5);
        return Assert.IsAssignableFrom<Sprite>(engine.AddObjectEvent(0x37, 0, (1080, 896)));
    }

    [Fact]
    public void CatfishGravityWellPlatformMatchesTheEntireOriginalTripAndRearms()
    {
        var platform = Assert.IsType<X3GravityWellPlatform>(PrepareGravityPlatform());
        EncounterTerrain(PalettePackage("X3", 5), new Box(1024, 656, 128, 304));
        engine.Camera.SetOrigin(1080, 800, false);
        Assert.True(CameraEventSpawner.TryReserveX3Enemy(platform));
        platform.Spawn();
        platform.NotifySpawn();
        platform.PostSpawn();
        StepGansekiCarrier(platform);

        PrepareFacingSprite<X3GravityWellWeapon>(BaseEngine.GravityWellSheet, "Original", 31);
        var field = engine.Entities.Create<X3GravityWellWeapon>().Target;
        field.Alive = true;
        platform.BindGravityWell(field);
        StepGansekiCarrier(platform, 180);
        Assert.Equal(new Vector(1080, 896), platform.Origin);
        field.Charged = true;
        var control = (X3GravityWellControl)typeof(X3GravityWellWeapon).GetField("control",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(field)!;
        var input = new X3GravityWellControl.Input((1080, 864), 0, 952, 720, ReleaseMarker: true);
        control.Begin(input.Player, false, true, input);
        for (int i = 0; i < 100 && !field.FieldActive; i++) control.Step(input);
        Assert.True(field.FieldActive);
        platform.BindGravityWell(field);

        // test_x3_catfish_platform.py executes these same dispatches in the
        // USA image. Keep the native subtractive velocity sign in the receipt.
        using var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer);
        for (int t = 0; t < 538; t++)
        {
            if (t == 263) field.Alive = false;
            StepGansekiCarrier(platform);
            if (t == 255) Assert.Equal(new Vector(1080, 704.75), platform.Origin);
            writer.Write((byte)(platform.Origin.Y.RawValue >> 8));
            writer.Write((ushort)platform.Origin.Y.Floor());
            writer.Write((short)(-platform.Velocity.Y.RawValue >> 8));
            writer.Write((byte)platform.CurrentAnimation.CurrentFrame);
        }
        Assert.Equal(new Vector(1080, 895), platform.Origin);
        Assert.Equal(new Vector(0, 0.875), platform.Velocity);
        Assert.Equal("27ED5B0A841F61A9553DA19F38FDD5CA0A266C70B3FD969185201D873B4B5601",
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(buffer.ToArray())));
        StepGansekiCarrier(platform);
        field.Alive = true;
        platform.BindGravityWell(field);
        StepGansekiCarrier(platform, 270);
        Assert.Equal(704, platform.Origin.Y.Floor());
    }

    private static byte[] StationaryGravityPlatform()
    {
        // Frame zero in both Frost Shield and Tornado Fang. +36 is the home
        // word for $37. $26 vertical lifts instead store it at +37.
        var ram = new byte[8192];
        var row = ram.AsSpan(0x0D18, 64);
        row[0] = 1;
        row[1] = 2;
        BinaryPrimitives.WriteUInt16LittleEndian(row[5..], 1080);
        BinaryPrimitives.WriteUInt16LittleEndian(row[8..], 896);
        row[10] = 0x37;
        row[0x12] = 6;
        BinaryPrimitives.WriteUInt16LittleEndian(row[0x20..], 0xC5D4);
        row[0x28] = 0x11;
        row[0x2C] = 0x80;
        BinaryPrimitives.WriteUInt16LittleEndian(row[0x36..], 896);
        // The first two vacant enemy slots in Tornado Fang differ by a quarter pixel.
        ram[0x0D58 + 7] = 0x40;
        return ram;
    }

    [Fact]
    public void X3GravityWellPlatformImportKeepsTheOffscreenOwnerAndTheNextTwoFractions()
    {
        var platform = PrepareGravityPlatform();
        var ram = StationaryGravityPlatform();
        engine.RestoreX3Terrain(ram);
        Assert.True(platform.Alive);
        Assert.Equal(0x0D18, platform.CameraEventSlotAddress);
        Assert.Equal(new Vector(1080, 896), platform.Origin);
        Assert.Equal(platform.Origin, platform.LastOrigin);
        Assert.False(platform.CheckTouchingEntities);
        var pool = CameraEventSpawner.X3EnemySlots.Pool;
        Assert.True(pool.TryGetOwnedSlot(platform.Index, out var occupied));
        Assert.Equal(0x0D18, occupied.Address);
        Assert.Equal(14, pool.FreeCount);
        for (int tick = 0; tick < 80; tick++)
        {
            platform.PreThink();
            platform.DoFrame();
            platform.PostThink();
        }
        Assert.True(platform.Alive);
        Assert.False(platform.MarkedToRemove);
        Assert.Equal(new Vector(1080, 896), platform.Origin);
        Assert.True(pool.TryAllocate(3000, out var crab));
        Assert.True(pool.TryAllocate(3001, out var commander));
        Assert.Equal(0x0D58, crab.Address);
        Assert.Equal(0x0D98, commander.Address);
        Assert.Equal(new Vector(1952, 1168.25), crab.ApplyFractions((1952, 1168)));
        Assert.Equal(new Vector(2000, 1104), commander.ApplyFractions((2000, 1104)));
    }

    [Fact]
    public void X3GravityWellPlatformImportDoesNotDuplicateAnExistingOwner()
    {
        var platform = PrepareGravityPlatform();
        Assert.True(CameraEventSpawner.TryReserveX3Enemy(platform));
        platform.Spawn();
        engine.CompleteGameplaySpawns();
        var pool = CameraEventSpawner.X3EnemySlots.Pool;
        var ram = StationaryGravityPlatform();
        engine.RestoreX3Terrain(ram);
        engine.RestoreX3Terrain(ram);
        Assert.True(platform.Alive);
        Assert.Equal(0x0D18, platform.CameraEventSlotAddress);
        Assert.Equal(14, pool.FreeCount);
        engine.RestoreX3Terrain(new byte[8192]);
        Assert.False(platform.Alive || platform.Spawning);
        Assert.Equal(0, platform.CameraEventSlotAddress);
        Assert.Equal(15, pool.FreeCount);
    }

    [Theory]
    [InlineData(0x00, 0)]   // Vacant, retained descriptor.
    [InlineData(0x01, 6)]   // In ascent.
    [InlineData(0x02, 2)]   // In descent.
    [InlineData(0x05, 57)]  // Different event X.
    [InlineData(0x08, 127)] // Different current Y.
    [InlineData(0x0A, 0x26)]
    [InlineData(0x0B, 1)]
    [InlineData(0x1C, 1)]   // Nonzero velocity.
    [InlineData(0x20, 0)]
    [InlineData(0x28, 0)]
    [InlineData(0x2C, 0x81)] // Occupied top needs a separate rider handoff.
    [InlineData(0x30, 1)]   // Gravity capture delay.
    [InlineData(0x35, 1)]   // Rise initialization latch.
    [InlineData(0x36, 127)] // Different stored home.
    public void X3GravityWellPlatformImportRejectsUnmatchedOrMovingRows(int offset, byte value)
    {
        var platform = PrepareGravityPlatform();
        var ram = StationaryGravityPlatform();
        ram[0x0D18 + offset] = value;
        engine.RestoreX3Terrain(ram);
        Assert.False(platform.Alive || platform.Spawning);
        Assert.Equal(0, platform.CameraEventSlotAddress);
        Assert.Equal(15, CameraEventSpawner.X3EnemySlots.Pool.FreeCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3GravityWellPlatformImportRequiresOnePlacementAndOneMatchingRow(bool duplicatePlacement)
    {
        var platform = PrepareGravityPlatform();
        var ram = StationaryGravityPlatform();
        if (duplicatePlacement)
            Assert.NotNull(engine.AddObjectEvent(0x37, 0, (1080, 896)));
        else
            ram.AsSpan(0x0D18, 64).CopyTo(ram.AsSpan(0x0D98, 64));
        engine.RestoreX3Terrain(ram);
        Assert.False(platform.Alive || platform.Spawning);
        Assert.Equal(15, CameraEventSpawner.X3EnemySlots.Pool.FreeCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3GravityWellPlatformImportCannotRespawnAnUnsupportedOwnerAtTheCamera(bool stationaryDuplicate)
    {
        var platform = PrepareGravityPlatform();
        var ram = StationaryGravityPlatform();
        if (stationaryDuplicate)
            ram.AsSpan(0x0D18, 64).CopyTo(ram.AsSpan(0x0D98, 64));
        ram[0x0D18 + 1] = 6;
        ram[0x0D18 + 8] = 120;
        engine.RestoreX3Terrain(ram);
        Assert.False(platform.Alive || platform.Spawning);
        Assert.False(platform.CanReserveCameraEvent());
        Assert.Equal(15, CameraEventSpawner.X3EnemySlots.Pool.FreeCount);

        // A separate import with no $37 owner may stream the original event.
        engine.RestoreX3Terrain(new byte[8192]);
        Assert.True(platform.CanReserveCameraEvent());
    }

    [Fact]
    public void X3GravityWellPlatformImportNeverRelocatesAConflictingRecord()
    {
        var platform = PrepareGravityPlatform();
        var pool = CameraEventSpawner.X3EnemySlots.Pool;
        Assert.True(pool.TryAllocate(3000, out var owner));
        Assert.Equal(0x0D18, owner.Address);
        engine.RestoreX3Terrain(StationaryGravityPlatform());
        Assert.False(platform.Alive || platform.Spawning);
        Assert.True(pool.TryGetOwnedSlot(3000, out var retained));
        Assert.Equal(0x0D18, retained.Address);
        Assert.Equal(14, pool.FreeCount);
    }
}
