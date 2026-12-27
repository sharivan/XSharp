using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.BombBeen;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private byte[] PrepareSavedBombChildren(int sample)
    {
        PrepareBombBeenChildren(withBlast: true);
        engine.Entities.Create<BombBeen>(new { SpawnOnCameraColumn = true });
        using var file = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures/X1/penguin-cave.bin.gz"));
        using var source = new GZipStream(file, CompressionMode.Decompress);
        var ram = new byte[8192];
        for (int i = 0; i <= sample; i++)
            source.ReadExactly(ram);
        // Translate the two children by the same whole tiles. The second
        // probe is planted at y=153 above the fixture's solid row at 160.
        foreach (int address in new[] { 0x1428, 0x14A8 })
        {
            Translate(address + 5, 1056);
            Translate(address + 8, 1040);
        }
        return ram;

        void Translate(int address, int offset) => BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address),
            (ushort)(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address)) - offset));
    }

    private void SpawnSavedBomb(Entity actor)
    {
        actor.Spawn();
        engine.spawnedEntities.Remove(actor);
        FinishSpawn(actor);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(17)]
    [InlineData(41)]
    [InlineData(47)]
    [InlineData(65)]
    [InlineData(74)]
    [InlineData(101)]
    public void X1ImportedBombChildrenResumeTheirOwnFuseAndBlastAfterTheCarrierRetires(int start)
    {
        var ram = PrepareSavedBombChildren(start);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        pool.RestoreVacantRecords(ram);
        Assert.True(BombBeenBomb.RestoreActiveChildren(engine, ram, SpawnSavedBomb));
        var bombs = engine.Entities.OfType<BombBeenBomb>().OrderBy(b => b.CameraEventSlotAddress).ToArray();
        Assert.Equal(start < 42 ? 2 : 1, bombs.Length);
        Assert.True(pool.IsVacant(1));
        var planted = bombs[^1];
        Assert.Equal(0x14A8, planted.CameraEventSlotAddress);
        Assert.Equal(31L + start, planted.FrameCounter);
        Assert.Equal(new Vector(126, 153.25), planted.Origin);
        Assert.Equal(new Vector(3, 7.5), planted.Velocity);
        if (start < 42)
        {
            Assert.Equal(0x1428, bombs[0].CameraEventSlotAddress);
            Assert.Equal(103L + start, bombs[0].FrameCounter);
            Assert.Equal(new Vector(47, 101.25), bombs[0].Origin);
        }

        using var file = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures/X1/penguin-cave.bin.gz"));
        using var source = new GZipStream(file, CompressionMode.Decompress);
        for (int frame = 0; frame <= 122; frame++)
        {
            source.ReadExactly(ram);
            if (frame < start) continue;
            foreach (var bomb in bombs)
            {
                int address = bomb == planted ? 0x14A8 : 0x1428;
                int end = bomb == planted ? 122 : 42;
                if (frame > end) continue;
                if (frame != start) TickBomb(bomb);
                Assert.Equal(ram[address] == 0, bomb.MarkedToRemove);
                if (frame == end) continue;
                Assert.Equal(ram[address + 1], bomb.OriginalPhase);
                Assert.Equal(ram[address + 23] & 127, bomb.OriginalImage);
                Assert.Equal(ram[address + 0x37], bomb.OriginalFuseStage);
                Assert.Equal(ram[address + 0x38], bomb.OriginalFuseRemaining);
                if (frame == start)
                    Assert.Equal((ram[address + 14] & 128) != 0, bomb.Visible);
            }
        }
        Assert.True(pool.IsVacant(0));
        Assert.True(pool.IsVacant(2));
        Assert.Equal(768, BinaryPrimitives.ReadInt16LittleEndian(pool.VacantRecord(2)[26..]));
        Assert.Equal(-1920, BinaryPrimitives.ReadInt16LittleEndian(pool.VacantRecord(2)[28..]));
    }

    [Fact]
    public void X1ImportedBombInFlightIntegratesWithoutRepeatingInitialization()
    {
        PrepareBombBeenChildren(withBlast: true);
        engine.Entities.Create<BombBeen>(new { SpawnOnCameraColumn = true });
        using var file = File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", "penguin-stage-begin", "native", "scene.bin.gz"));
        using var source = new GZipStream(file, CompressionMode.Decompress);
        var scene = new byte[8192];
        for (int i = 0; i <= 895; i++)
            source.ReadExactly(scene);
        var ram = new byte[8192];
        scene.AsSpan(0x1428, 64).CopyTo(ram.AsSpan(0x1428));
        // Translate the falling child. The stale fuse bytes in its slot
        // belong to a prior actor and cannot be used to recover flight age.
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x142D), 87);
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1430), 59);
        Assert.True(BombBeenBomb.RestoreActiveChildren(engine, ram, SpawnSavedBomb));
        var bomb = Assert.Single(engine.Entities.OfType<BombBeenBomb>());
        Assert.Equal(7, bomb.FrameCounter);
        Assert.Equal(new Vector(87, 59.25), bomb.Origin);
        Assert.Equal(new Vector(0.5, 1.5), bomb.Velocity);
        TickBomb(bomb);
        Assert.Equal(new Vector(87.5, 61), bomb.Origin);
        Assert.Equal(new Vector(0.5, 1.75), bomb.Velocity);
        Assert.Equal(2, bomb.OriginalPhase);
    }

    [Theory]
    [InlineData(632, 0x14E8, 1)]
    [InlineData(656, 0x1528, 2)]
    [InlineData(757, 0x1568, 3)]
    [InlineData(781, 0x15A8, 4)]
    [InlineData(888, 0x1428, 2)]
    [InlineData(912, 0x1468, 3)]
    [InlineData(960, 0x14A8, 3)]
    public void X1ImportedBombReservationsDeferOnlyTheNewChild(int frame, int reservation, int count)
    {
        PrepareBombBeenChildren(withBlast: true);
        engine.Entities.Create<BombBeen>(new { SpawnOnCameraColumn = true });
        using var file = File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", "penguin-stage-begin", "native", "scene.bin.gz"));
        using var source = new GZipStream(file, CompressionMode.Decompress);
        var ram = new byte[8192];
        for (int i = 0; i <= frame; i++)
            source.ReadExactly(ram);
        // Fit the group in the test world without changing any fractions.
        int dx = (Word(reservation + 5) - 208) & ~15;
        int dy = (Word(reservation + 8) - 32) & ~15;
        for (int slot = 0x1428; slot < 0x1628; slot += 64)
        {
            if (ram[slot] == 0 || ram[slot + 10] != 0x0B)
                continue;
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(slot + 5), (ushort)(Word(slot + 5) - dx));
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(slot + 8), (ushort)(Word(slot + 8) - dy));
        }
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        pool.RestoreVacantRecords(ram);
        Assert.True(BombBeenBomb.RestoreActiveChildren(engine, ram, SpawnSavedBomb));
        var bombs = engine.Entities.OfType<BombBeenBomb>().ToArray();
        Assert.Equal(count, bombs.Length);
        foreach (var bomb in bombs)
        {
            int address = bomb.CameraEventSlotAddress;
            Assert.False(pool.IsVacant((address - 0x1428) / 64));
            Assert.Equal(address == reservation, bomb.Spawning);
            Assert.Equal(bomb.Spawning, engine.spawnedEntities.Contains(bomb));
            Assert.Equal(!bomb.Spawning, bomb.Alive);
            Assert.Equal(ram[address + 1], bomb.OriginalPhase);
            Assert.Equal((ram[address + 14] & 128) != 0, bomb.Visible);
            if (bomb.OriginalPhase is 4 or 8)
            {
                Assert.Equal(ram[address + 0x37], bomb.OriginalFuseStage);
                Assert.Equal(ram[address + 0x38], bomb.OriginalFuseRemaining);
            }
        }

        var pending = Assert.Single(bombs, b => b.Spawning);
        Assert.Equal(0, pending.FrameCounter);
        int births = 0;
        pending.SpawnEvent += _ => births++;
        for (int age = 1; age <= 2; age++)
        {
            source.ReadExactly(ram);
            engine.CompleteGameplaySpawns();
            TickBomb(pending);
            Assert.Equal(1, births);
            Assert.False(pending.Spawning);
            Assert.Equal(age, pending.FrameCounter);
            Assert.Equal(reservation, pending.CameraEventSlotAddress);
            Assert.Equal(ram[reservation + 1], pending.OriginalPhase);
            Assert.Equal(ram[reservation + 23] & 127, pending.OriginalImage);
            Assert.Equal(new Vector(Word(reservation + 5) - dx + ram[reservation + 4] / 256.0,
                Word(reservation + 8) - dy + ram[reservation + 7] / 256.0), pending.Origin);
            Assert.Equal(new Vector(BinaryPrimitives.ReadInt16LittleEndian(ram.AsSpan(reservation + 26)) / 256.0,
                -BinaryPrimitives.ReadInt16LittleEndian(ram.AsSpan(reservation + 28)) / 256.0), pending.Velocity);
        }

        int Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address));
    }

    [Fact]
    public void X1ImportedBombReservationRetainsThePreviousOwnersSpeedUntilTheLeftLaunch()
    {
        // native-bomb-salvo/native.csv, bomb_256, ages 187..189. Translate
        // the reused third shot from (4079.5,296.75) to (127.5,40.75).
        PrepareBombBeenChildren(withBlast: true);
        engine.Entities.Create<BombBeen>(new { SpawnOnCameraColumn = true });
        var ram = new byte[8192];
        const int address = 0x1468;
        ram[address] = 1;
        ram[address + 10] = 0x0B;
        ram[address + 11] = 0x82;
        ram[address + 4] = 128;
        ram[address + 5] = 127;
        ram[address + 7] = 192;
        ram[address + 8] = 40;
        BinaryPrimitives.WriteInt16LittleEndian(ram.AsSpan(address + 26), -384);
        BinaryPrimitives.WriteInt16LittleEndian(ram.AsSpan(address + 28), -2880);
        Assert.True(BombBeenBomb.RestoreActiveChildren(engine, ram, SpawnSavedBomb));
        var bomb = Assert.Single(engine.Entities.OfType<BombBeenBomb>());
        Assert.True(bomb.Spawning);
        Assert.Equal(new Vector(127.5, 40.75), bomb.Origin);
        Assert.Equal(new Vector(-1.5, 11.25), bomb.Velocity);
        engine.CompleteGameplaySpawns();
        TickBomb(bomb);
        Assert.Equal(new Vector(127.5, 40.75), bomb.Origin);
        Assert.Equal(new Vector(-3, 0), bomb.Velocity);
        TickBomb(bomb);
        Assert.Equal(new Vector(124.5, 41), bomb.Origin);
        Assert.Equal(new Vector(-3, 0.25), bomb.Velocity);
    }

    [Theory]
    [InlineData(0x03)]
    [InlineData(0x83)]
    public void X1ImportedBombReservationRejectsUnknownOrdinalsBeforeBindingSiblings(byte variant)
    {
        var ram = PrepareSavedBombChildren(0);
        ram[0x14A8 + 1] = 0;
        ram[0x14A8 + 11] = variant;
        Assert.False(BombBeenBomb.RestoreActiveChildren(engine, ram, SpawnSavedBomb));
        Assert.Empty(engine.Entities.OfType<BombBeenBomb>());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        Assert.True(pool.IsVacant(0) && pool.IsVacant(2));
    }

    [Theory]
    [InlineData(0x1428, 0x14)] // inconsistent blast cursor
    [InlineData(0x1428, 0x13)] // inconsistent blast duration
    [InlineData(0x14A8, 0x01)] // unreviewed phase
    [InlineData(0x14A8, 0x1C)] // impossible gravity phase
    [InlineData(0x14A8, 0x17)] // wrong blink image
    [InlineData(0x14A8, 0x38)] // inconsistent fuse
    public void X1ImportedBombChildrenValidateEveryRecordBeforeBindingSlots(int address, int field)
    {
        var ram = PrepareSavedBombChildren(0);
        ram[address + field] ^= 1;
        Assert.False(BombBeenBomb.RestoreActiveChildren(engine, ram, SpawnSavedBomb));
        Assert.Empty(engine.Entities.OfType<BombBeenBomb>());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        Assert.True(pool.IsVacant(0) && pool.IsVacant(2));
    }
}
