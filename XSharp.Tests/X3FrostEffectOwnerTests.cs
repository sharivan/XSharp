using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private void SelectSparkStage(OriginalGame game)
    {
        var core = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(core, (byte)game);
        Set("mmx", core);
    }

    [Theory]
    [InlineData(0x1978, 0x60, 0x70)] // 2838
    [InlineData(0x19B8, 0x00, 0x70)] // 2904
    [InlineData(0x1958, 0x90, 0xB0)] // 3019
    [InlineData(0x18D8, 0x40, 0x40)] // 3140
    [InlineData(0, 0, 0)] // Only four slots remain.
    public void CrablasterReservesTheNextSmallSlotAfterItsFourPieces(int slot, byte x, byte y)
    {
        var (body, drill) = PrepareCrablasterContact(false);
        SelectSparkStage(OriginalGame.X3);
        Set("precachedSoundsByName", new Dictionary<string, int>
        {
            ["Small Hit"] = 0, ["Enemy Helmet Hit"] = 0, ["X Hurt"] = 0, ["Enemy Die (1)"] = 0
        });
        ImportX3WeaponSlots(DrillLaunches().Take(1).ToArray());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var memory = new byte[8192];
        int first = (slot == 0 ? 0x1D18 : slot) - 4 * 32;
        for (int address = 0x1818; address < first; address += 32)
            memory[address] = 1;
        if (slot != 0)
        {
            memory[slot + 4] = x;
            memory[slot + 7] = y;
        }
        pool.ImportInitialState(memory);
        body.Origin = (128.625, 144.5);
        body.Health = 2;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        drill.Hurt(body, 2);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        body.PreThink();
        body.DoFrame();
        body.PostThink();
        var pieces = engine.Entities.OfType<CrablasterShellPiece>().ToArray();
        Assert.Equal(4, pieces.Length);
        for (int i = 0; i < pieces.Length; i++)
        {
            Assert.True(pool.TryGetOwnedSlot(pieces[i].Index, out var piece));
            Assert.Equal(first + i * 32, piece.Address);
        }
        if (slot == 0)
        {
            Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
            return;
        }
        var burst = Assert.IsType<X3SmallExplosionEffect>(Assert.Single(engine.Entities.OfType<ExplosionEffect>()));
        Assert.True(pool.TryGetOwnedSlot(burst.Index, out var record));
        Assert.Equal(slot, record.Address);
        Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(128, x),
            FixedSingle.FromPixelsAndSubPixels(144, y)), burst.Origin);
        engine.Camera.SetOrigin((128, 144), false);
        burst.CreateResources();
        burst.NotifySpawn();
        burst.PostSpawn();
        for (int age = 1; age <= 22; age++)
        {
            Assert.False(burst.MarkedToRemove);
            Assert.True(pool.TryGetOwnedSlot(burst.Index, out _));
            burst.AdvanceBurst();
        }
        Assert.True(burst.MarkedToRemove);
        Assert.True(pool.IsVacant((slot - 0x1818) / 32));
    }

    [Theory]
    [InlineData(0x18F8, 0x60, 0x80, false)] // 3187
    [InlineData(0x18D8, 0x40, 0x90, true)]  // 3565
    public void X3RecoilSparkFollowsIntegersThroughRelease(int slot, byte x, byte y, bool airborne)
    {
        var player = BeginX3SparkRecoil(false, airborne, false);
        SelectSparkStage(OriginalGame.X3);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var ram = new byte[8192];
        for (int address = 0x1818; address < slot; address += 32)
            ram[address] = 1;
        ram[slot + 4] = x;
        ram[slot + 7] = y;
        pool.ImportInitialState(ram);
        for (int t = 1; t <= 4; t++)
        {
            player.Tick(Keys.NONE);
            Assert.Empty(engine.Entities.OfType<X3RecoilSpark>());
        }
        player.Tick(Keys.NONE);
        var spark = Assert.Single(engine.Entities.OfType<X3RecoilSpark>());
        Assert.True(pool.TryGetOwnedSlot(spark.Index, out var record));
        Assert.Equal(slot, record.Address);
        spark.NotifySpawn();
        spark.PostSpawn();
        var fractions = new Vector(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
        for (int age = 0; age <= 16; age++)
        {
            Assert.False(spark.MarkedToRemove);
            Assert.Equal(player.PixelOrigin + fractions, spark.Origin);
            Assert.Equal(0xDA15 + 3 * (age / 4), spark.Cursor);
            Assert.Equal(4 - age % 4, spark.Remaining);
            Assert.Equal(age == 16 ? 128 : 0, spark.Flags);
            player.Tick(Keys.NONE);
            player.Origin += (1, 0);
            spark.PreThink();
            spark.DoFrame();
            spark.PostThink();
        }
        Assert.Equal(player.PixelOrigin + fractions, spark.Origin);
        Assert.Equal(4, spark.Remaining);
        Assert.True(spark.MarkedToRemove);
        Assert.True(pool.IsVacant((slot - 0x1818) / 32));
    }

    [Theory]
    [InlineData(OriginalGame.X2, false, false)]
    [InlineData(OriginalGame.X3, true, false)]
    [InlineData(OriginalGame.X3, false, true)]
    public void X3RecoilSparkHonorsStageBodyAndCapacity(OriginalGame game, bool body, bool full)
    {
        var player = BeginX3SparkRecoil(false, false, false);
        SelectSparkStage(game);
        if (body) engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X3));
        if (full)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(i + 1000, out _));
        }
        for (int age = 0; age < 8; age++) player.Tick(Keys.NONE);
        Assert.Empty(engine.Entities.OfType<X3RecoilSpark>());
    }
}
