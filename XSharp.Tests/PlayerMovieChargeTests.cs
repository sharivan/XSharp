using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(OriginalGame.X2, 0xA4D1, 0, 58, 22)]
    [InlineData(OriginalGame.X3, 0xCEBD, 0, 8, 72)]
    [InlineData(OriginalGame.X3, 0xCEC3, 2, 5, 87)]
    [InlineData(OriginalGame.X3, 0xCEC9, 0, 48, 96)]
    [InlineData(OriginalGame.X3, 0xCEDE, 1, 1, 171)]
    public void MovieStartRecoversTheExactIdleCellAndCountdown(OriginalGame game,
        ushort cursor, byte image, byte remaining, int frame)
    {
        byte[] slot = new byte[24];
        slot[1] = slot[3] = 2;
        slot[0x13] = remaining;
        BinaryPrimitives.WriteUInt16LittleEndian(slot.AsSpan(0x14), cursor);
        slot[0x17] = image;
        Assert.Equal(frame, Player.MovieIdleFrame(game, slot));
        slot[0x17] ^= 1;
        Assert.Null(Player.MovieIdleFrame(game, slot));
        slot[0x17] = image;
        slot[0x14]++;
        Assert.Null(Player.MovieIdleFrame(game, slot));
        slot[0x14]--;
        slot[0x13] = 0;
        Assert.Null(Player.MovieIdleFrame(game, slot));
        slot[0x13] = remaining;
        slot[2] = 4;
        Assert.Null(Player.MovieIdleFrame(game, slot));
    }

    // Sparse fields from the first samples. These tests also run without external captures.
    [Theory]
    [InlineData(OriginalGame.X2, 79, 4, 4, 0, 0, 80, 6, 2, 2)]
    [InlineData(OriginalGame.X3, 103, 6, 2, 0, 0, 104, 6, 2, 2)]
    [InlineData(OriginalGame.X3, 198, 8, 1, 14, 1, 199, 8, 1, 12)]
    public void HeldChargeFromMovieStartDoesNotGenerateAShotEdge(OriginalGame game,
        byte ticks, byte phase, byte level, byte palette, byte stock, byte next, byte nextPhase,
        byte nextLevel, byte nextPalette)
    {
        var player = PrepareEquippedX3Arms(game == OriginalGame.X2 ? "x2" : "x3");
        engine.EquipArmor(XSharp.Engine.Games.ArmorParts.Arms, new(game));
        byte[] slot = new byte[0xC0];
        slot[0x37] = 0x40;
        slot[0x57] = ticks;
        slot[0x58] = phase;
        slot[0x5A] = 1;
        slot[0x5B] = level;
        slot[0x82] = palette;
        slot[0x8E] = slot[0x8F] = stock;
        slot[0xB7] = 0x80; // A foreign or unequipped saber must not be granted.
        player.RestoreMovieCharge(game, slot);
        Assert.Equal(new SnesBusterChargeControl.State(ticks, phase, level, 1, palette, stock, stock),
            player.NativeBusterChargeState);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.False(player.PressedShot);
        Assert.Equal(new SnesBusterChargeControl.State(next, nextPhase, nextLevel, 2, nextPalette, stock, stock),
            player.NativeBusterChargeState);
        Assert.Empty(engine.Entities.OfType<Weapon>());
    }

    [Theory]
    [InlineData(OriginalGame.X2, 183, 8, 4, 1)]
    [InlineData(OriginalGame.X2, 200, 10, 6, 2)]
    [InlineData(OriginalGame.X3, 150, 8, 12, 1)]
    [InlineData(OriginalGame.X3, 201, 10, 14, 2)]
    public void MovieSpecialChargeSurvivesSelectionAndClearsBothMarkersOnRelease(
        OriginalGame game, byte counter, byte phase, byte palette, byte marker)
    {
        var shots = new List<bool>();
        var player = ChargeSwitchPlayer(game, shots.Add);
        Assert.True(engine.TrySelectWeapon("charge-a"));
        byte[] slot = new byte[0xC0];
        slot[0x37] = 0x40;
        slot[0x57] = counter;
        slot[0x58] = phase;
        slot[0x5A] = 2;
        slot[0x5B] = 1;
        slot[0x82] = palette;
        slot[0x8E] = slot[0x8F] = marker;
        player.RestoreMovieCharge(game, slot);
        var expected = new SnesBusterChargeControl.State(counter, phase, 1, 2, palette, marker, marker);
        Assert.Equal(expected, player.NativeBusterChargeState);
        Assert.True(engine.TrySelectWeapon("charge-b"));
        if (game == OriginalGame.X3)
            expected = expected with { PaletteIndex = 12 };
        Assert.Equal(expected, player.NativeBusterChargeState);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(expected with { Counter = phase == 8 ? (byte)(counter + 1) : counter, PaletteTimer = 1 },
            player.NativeBusterChargeState);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(new[] { true }, shots);
        Assert.Equal(0, player.NativeBusterChargeState.FirstStored);
        Assert.Equal(0, player.NativeBusterChargeState.SecondStored);
        Assert.False(player.NativeArmFiringState.Active);
    }

    [Fact]
    public void FrostShieldToSpecialAndBusterReplaysBothPaletteEventsWithoutLosingCharge()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X3, _ => Assert.Fail("Selection emitted a shot."));
        Assert.True(engine.TrySelectWeapon("charge-a"));
        player.RestoreNativeBusterCharge(new(201, 10, 1, 2, 14, 2, 2));
        Assert.True(engine.TrySelectWeapon("charge-b"));
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(new SnesBusterChargeControl.State(201, 10, 1, 1, 12, 2, 2), player.NativeBusterChargeState);
        Assert.True(engine.TrySelectWeapon(null!));
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(new SnesBusterChargeControl.State(201, 10, 1, 2, 6, 2, 2), player.NativeBusterChargeState);
    }

    [Fact]
    public void HeldChargeFromMovieStartPreservesAnIdleSecondShotAndRejectsInvalidCharge()
    {
        var player = PrepareEquippedX3Arms();
        byte[] slot = new byte[0xC0];
        slot[0x5A] = 2;
        slot[0x5B] = 1;
        slot[0x82] = 4;
        slot[0x8F] = 2;
        player.RestoreMovieCharge(OriginalGame.X3, slot);
        Assert.Equal(new SnesBusterChargeControl.State(0, 0, 1, 2, 4, 0, 2), player.NativeBusterChargeState);
        slot[0x58] = 7;
        Assert.Throws<InvalidDataException>(() => player.RestoreMovieCharge(OriginalGame.X3, slot));
    }

    [Theory]
    [InlineData(OriginalGame.X2, true)]
    [InlineData(OriginalGame.X3, true)]
    [InlineData(OriginalGame.X2, false)]
    [InlineData(OriginalGame.X3, false)]
    public void MovieStartRetainsOnlyVacantWeaponFractions(OriginalGame game, bool bounded)
    {
        var player = PrepareEquippedX3Arms(game == OriginalGame.X2 ? "x2" : "x3");
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        Set("aliveEntities", new EntitySet<Entity>());
        engine.UseOriginalObjectSlots = bounded;
        var ram = new byte[8192];
        ram[0x9D9] = ram[0x9DB] = 2;
        ram[0x9FF] = ram[game == OriginalGame.X2 ? 0x1FD1 : 0x1FD2] = 16;
        // Moth, reaching the capsule. $10D8 is free but still has +04 and +07.
        ram[0x10DC] = 64;
        ram[0x10DF] = 16;
        // An unsupported live actor must neither reserve nor seed a vacant slot.
        ram[0x1118] = 1;
        ram[0x111C] = 81;
        ram[0x111F] = 34;
        var movie = DemoMovieTests.SavedMovie(1, "|..|............|", ram, cx4Game: game);
        var start = Assert.IsType<BizHawkStart>(movie.BizHawk);
        Assert.Equal(game, start.Game);
        engine.ApplyBizHawkStart(start, player.Origin);
        var slots = game == OriginalGame.X2 ? engine.X2WeaponPool() : engine.X3WeaponPool();
        if (!bounded)
        {
            Assert.Null(slots);
            Assert.DoesNotContain(engine.Entities.OfType<SnesObjectPoolController>(), s => s.StartAddress == 0x10D8);
            return;
        }
        Assert.True(slots.Pool.TryAllocate(301, out var first));
        Assert.Equal(new SnesObjectSlot(0x10D8, 64, 16), first);
        Assert.True(slots.Pool.TryAllocate(302, out var second));
        Assert.Equal(new SnesObjectSlot(0x1118, 0, 0), second);
        var other = game == OriginalGame.X2 ? engine.X3WeaponPool() : engine.X2WeaponPool();
        Assert.True(other.Pool.TryAllocate(303, out var separate));
        Assert.Equal(new SnesObjectSlot(0x10D8, 0, 0), separate);
    }

    [Theory]
    [InlineData(OriginalGame.X2, "Moth Stage (reaching the capsule)")]
    [InlineData(OriginalGame.X3, "Catfish Stage (heart tank)")]
    [InlineData(OriginalGame.X3, "Catfish Stage (climbing to body armor)")]
    public void HeldChargeFromMovieStartSurvivesFirstTwoInputs(OriginalGame game, string name)
    {
        string? root = Environment.GetEnvironmentVariable($"XSHARP_TEST_{game}_CAPTURES");
        if (string.IsNullOrWhiteSpace(root)) return;
        string folder = Path.Combine(root, name);
        var movie = Bk2MovieFile.Read(Path.Combine(folder, "source.bk2"));
        var start = Assert.IsType<BizHawkStart>(movie.BizHawk);
        Assert.Equal(game, start.Game);
        var player = PrepareEquippedX3Arms(game == OriginalGame.X2 ? "x2" : "x3");
        engine.EquipArmor(start.Armor);
        player.ApplyBizHawkPlayer(start, player.Origin);

        using var stream = File.OpenRead(Path.Combine(folder, "scene-memory.bin"));
        var ram = new byte[8192];
        for (int i = 0; i <= 2; i++)
        {
            stream.ReadExactly(ram);
            if (i > 0)
            {
                Assert.True((movie[i - 1] & Keys.SHOT) != 0);
                TickOnlyWeaponInput(player, movie[i - 1]);
                Assert.False(player.PressedShot);
            }
            var expected = new SnesBusterChargeControl.State(ram[0xA2F], ram[0xA30], ram[0xA33], ram[0xA32],
                ram[0xA5A], ram[0xA66], ram[0xA67], game == OriginalGame.X3 ? ram[0xA8F] : (byte)0);
            Assert.Equal(expected, player.NativeBusterChargeState);
            Assert.True(player.PressingShot);
            Assert.Empty(engine.Entities.OfType<Weapon>());
        }
    }
}
