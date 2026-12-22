using XSharp.Enemies.X3;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-160 * 256 + 255, false)]
    [InlineData(-159 * 256, true)]
    [InlineData(160 * 256 - 1, true)]
    [InlineData(160 * 256, false)]
    public void X3WindTurbineActivationReadsIntegerX(int dxSubpixels, bool active)
    {
        Prepare(typeof(WindTurbine));
        var player = Target();
        var turbine = (WindTurbine) Spawn(typeof(WindTurbine));
        player.Origin = turbine.Origin + new Vector(FixedSingle.FromSubpixels(dxSubpixels), -10);

        UpdateWindTurbine(turbine);

        Assert.Equal(active, turbine.WindActive);
        Assert.Equal(active, turbine.Visible);
        Assert.Equal(!active, turbine.Invincible);
        Assert.Equal(active, turbine.CheckTouchingEntities);
    }

    [Theory]
    [InlineData(-32 * 256 + 255, 0, false)]
    [InlineData(-31 * 256, 0, true)]
    [InlineData(32 * 256 - 1, 0, true)]
    [InlineData(32 * 256, 0, false)]
    [InlineData(0, 255, true)]
    [InlineData(0, 256, false)]
    public void X3WindTurbineReadsIntegerCoordinatesAndPreservesSubpixels(int dxSubpixels, int dySubpixels, bool lifted)
    {
        Prepare(typeof(WindTurbine));
        var player = Target();
        var turbine = (WindTurbine) Spawn(typeof(WindTurbine));
        Vector start = turbine.Origin + new Vector(FixedSingle.FromSubpixels(dxSubpixels), FixedSingle.FromSubpixels(dySubpixels));
        player.Origin = start;
        player.Velocity = (2, -1);

        UpdateWindTurbine(turbine);
        Assert.True(turbine.WindActive);
        Assert.False(player.InUpdraft);
        Assert.Equal(start, player.Origin);

        UpdateWindTurbine(turbine);
        Assert.Equal(lifted, player.InUpdraft);
        Assert.Equal(start + (0, lifted ? -6 : 0), player.Origin);
        Assert.Equal(new Vector(2, -1), player.Velocity);
        Assert.Equal(0, turbine.CurrentAnimation.CurrentFrame);

        player.Origin = turbine.Origin + new Vector(FixedSingle.FromSubpixels(-32 * 256 + 255), -1);
        UpdateWindTurbine(turbine);
        Assert.False(player.InUpdraft);
    }

    private sealed class Receiver02Shot(OriginalGame game, byte column, bool native) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => game;
        public byte NativeWeaponIndex => column;
        public bool UsesOriginalWeaponDamage => native;
    }

    [Theory]
    [InlineData(OriginalGame.X3, 0, true, 3)]
    [InlineData(OriginalGame.X3, 1, true, 5)]
    [InlineData(OriginalGame.X3, 3, true, 9)]
    [InlineData(OriginalGame.X3, 6, true, 5)]
    [InlineData(OriginalGame.X3, 12, true, 0)]
    [InlineData(OriginalGame.X3, 31, true, 18)]
    [InlineData(OriginalGame.X3, 38, true, 7)]
    [InlineData(OriginalGame.X3, 0, false, 7)]
    [InlineData(OriginalGame.X2, 0, true, 7)]
    public void X3WindTurbineAcceptsOnlyNativeX3ColumnsForReceiver02(OriginalGame game, byte column, bool native, int damage)
    {
        Prepare(typeof(WindTurbine));
        var player = Target();
        var turbine = (WindTurbine) Spawn(typeof(WindTurbine));
        player.Origin = turbine.Origin + (48, 0);
        UpdateWindTurbine(turbine);
        var shot = new Receiver02Shot(game, column, native);
        Assert.Equal((FixedSingle) damage, turbine.ResolvePersistentWeaponDamage(shot, 7));
        Assert.Equal((FixedSingle) 0, turbine.ResolvePersistentWeaponDamage(shot, 0));
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(shot, true);
        shot.Hurt(turbine, 7);
        Assert.Equal((FixedSingle) (32 - damage), turbine.Health);
        Assert.Equal((FixedSingle) 48, turbine.Hitbox.Width);
        Assert.Equal((FixedSingle) 32, turbine.Hitbox.Height);
    }

    [Fact]
    public void X3WindTurbineDefersLethalDamageAndReleasesLiftWithFourLocalExplosions()
    {
        Prepare(typeof(WindTurbine));
        var player = Target();
        var turbine = (WindTurbine) Spawn(typeof(WindTurbine));
        PrepareEnemyExplosion();
        turbine.SmallHealthDropOdd = turbine.SmallAmmoDropOdd = 0;
        turbine.NothingDropOdd = 100;
        player.Origin = turbine.Origin + (0, -48);
        UpdateWindTurbine(turbine);
        UpdateWindTurbine(turbine);
        Assert.True(player.InUpdraft);
        var shot = new Receiver02Shot(OriginalGame.X3, 37, true);
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(shot, true);
        shot.Hurt(turbine, 1);
        Assert.Equal((FixedSingle) 0, turbine.Health);
        Assert.False(turbine.MarkedToRemove);
        Assert.True(player.InUpdraft);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        var before = player.Origin;
        UpdateWindTurbine(turbine);
        Assert.Equal(before, player.Origin);
        Assert.True(turbine.MarkedToRemove);
        Assert.False(turbine.WindActive);
        Assert.False(player.InUpdraft);
        Vector[] offsets = [(-16, -16), (16, -4), (-20, 8), (24, 16)];
        Assert.Equal(offsets, engine.Entities.OfType<ExplosionEffect>().Select(e => e.Origin - turbine.Origin));
    }

    [Fact]
    public void WindTurbineEmitsIndependentRisingEffectsAndReleasesAfterCrossingTheCutoff()
    {
        Prepare(typeof(WindTurbine));
        var player = Target();
        var turbine = (WindTurbine) Spawn(typeof(WindTurbine));
        turbine.Origin = (100.5, 912.75);
        player.Origin = (160, 912);
        engine.Camera.SetOrigin((128, 850), false);
        EnableX3ProjectileSlots(1);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        UpdateWindTurbine(turbine);
        CompleteSpawns();
        var gust = Assert.Single(engine.Entities.OfType<Sprite>(), s => s != turbine && s != player);
        Assert.Equal(new Vector(100, 904), gust.Origin);
        Assert.Equal(new Vector(0, -16), gust.Velocity);
        Assert.False(gust.Visible);
        Assert.Equal(1, gust.CurrentAnimation.CurrentFrame);
        for (int tick = 1; tick <= 26; tick++)
        {
            UpdateWindTurbine(turbine);
            gust.PreThink();
            gust.DoFrame();
            gust.PostThink();
            Assert.Equal(new Vector(100, 904 - tick * 16), gust.Origin);
            Assert.Equal(1 + tick / 6 % 4, gust.CurrentAnimation.CurrentFrame);
            Assert.Equal(tick < 5 ? 39 : 38 - (tick - 5) / 6, pool.FreeCount);
            Assert.False(gust.MarkedToRemove);
        }
        gust.PreThink();
        gust.DoFrame();
        gust.PostThink();
        Assert.True(gust.MarkedToRemove);
        Assert.Equal(36, pool.FreeCount);
    }

    [Fact]
    public void WindTurbineConsumesFailedGustRequestAndResumesOnNextMarker()
    {
        Prepare(typeof(WindTurbine));
        Target();
        var turbine = (WindTurbine) Spawn(typeof(WindTurbine));
        EnableX3ProjectileSlots(1);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        UpdateWindTurbine(turbine);
        pool.Release(3000, (0, 0));
        for (int i = 0; i < 4; i++) UpdateWindTurbine(turbine);
        Assert.True(pool.HasFree);
        UpdateWindTurbine(turbine);
        Assert.False(pool.HasFree);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(4)]
    public void WindTurbineSelectsFourDebrisPosesSubjectToSharedEffectCapacity(int free)
    {
        Prepare(typeof(WindTurbine));
        PrepareEnemyExplosion();
        Target();
        var turbine = (WindTurbine) Spawn(typeof(WindTurbine));
        EnableX3ProjectileSlots(1);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        UpdateWindTurbine(turbine);
        for (int i = 0; i < 39 - free; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        turbine.Break();
        var pieces = engine.Entities.OfType<X3ShatterPiece>().OrderBy(p => p.Index).ToArray();
        Assert.Equal(free, pieces.Length);
        for (int i = 0; i < free; i++)
        {
            pieces[i].NotifySpawn();
            pieces[i].PostSpawn();
            Assert.Equal(5 + i, pieces[i].CurrentAnimation.CurrentFrame);
        }
        Assert.False(pool.HasFree);
        Assert.Equal(4, engine.Entities.OfType<ExplosionEffect>().Count());
    }

    private static void UpdateWindTurbine(WindTurbine turbine)
    {
        turbine.PreThink();
        turbine.DoFrame();
        turbine.PostThink();
    }
}

public partial class LadderGapPhysicsTests
{
    [ContactSourceFact]
    public void X3WindTurbineSourcePinsHousingReceiverAndBuffaloForegroundRuns()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        void Check(int address, int length, string hash) =>
            Assert.Equal(hash, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(rom.Read(address, length))));
        Check(0x07E1BB, 126, "2D6EAE398324DAC6C76A2D65F06A13D870EB0D58116396EC479894540858752B");
        Check(0x07E243, 59, "3C50043709924879BF6CCDCA84B86CA693E7C83AE5B8A693C0E1EF67183920BA");
        Check(0x07E2B4, 32, "FF98AFDABCCE87975AB51768BD613A50F74710BF34714719831548B0C7A33DEF");
        Assert.Equal("012002", Convert.ToHexString(rom.Read(0x06E28E + 35 * 5 + 2, 3)));
        Assert.Equal("0000181000", Convert.ToHexString(rom.Read(0x06C1B4, 5)));
        Assert.Equal("F0F010FCEC0818100000", Convert.ToHexString(rom.Read(0x06C1BE, 10)));
        int Word(int address) => System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(rom.Read(address, 2));
        int table = 0x05E739;
        int patch = 0x050000 | Word(table + Word(table + 2 * 2) + 2 * 8);
        Assert.Equal(0x05EA64, patch);
        Assert.Equal("01860000000065008600001000650086000020006B0000", Convert.ToHexString(rom.Read(patch, 23)));
        Assert.Equal("00000000000059005A005B00", Convert.ToHexString(rom.Read(patch + 0x65, 12)));
    }
}
