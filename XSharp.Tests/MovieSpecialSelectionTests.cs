using System.Buffers.Binary;
using System.Text.Json;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private JsonElement ObserveWeaponGlobals(OriginalGame game)
    {
        var runtime = new Mock<IRomLevelRuntime>();
        runtime.SetupGet(x => x.Type).Returns((byte)game);
        Set("mmx", runtime.Object);
        return JsonSerializer.SerializeToElement(engine.ObserveMovieSceneGlobals());
    }

    private void RegisterMovieSpecial(string id, OriginalGame game)
    {
        engine.RegisterSpecialWeapon(new(id, id, 28, 0)
        {
            SourceGame = game, ChargeGame = game, ChargedShotCost = 0
        }, new(_ => false) { ChargedFire = _ => false });
        Assert.True(engine.TryUnlockWeapon(id));
    }

    [Fact]
    public void MovieX2ShoulderCycleExposesTheSharedClockAndKeepsEightInventorySlots()
    {
        var player = PrepareEquippedX3Arms("x2");
        engine.EquipArmor(new ArmorLoadout
        {
            Arms = new(OriginalGame.X2), Helmet = new(OriginalGame.X2), Body = new(OriginalGame.X2)
        });
        RegisterMovieSpecial("strike_chain", OriginalGame.X2);
        RegisterMovieSpecial("speed_burner", OriginalGame.X2);
        engine.PrepareNativeArmorWeapons();
        var idle = new SnesBusterChargeControl.State(1, 0, 0, 0, 4);
        player.RestoreNativeBusterCharge(idle);
        foreach (int expected in new[] { 20, 18, 16, 12 })
        {
            TickOnlyWeaponInput(player, Keys.LWS);
            var globals = ObserveWeaponGlobals(OriginalGame.X2);
            var inventory = globals.GetProperty("inventory");
            Assert.Equal(expected, inventory.GetProperty("selectedWeaponOffset").GetInt32());
            Assert.Equal(0xA0, inventory.GetProperty("weaponMask").GetInt32());
            Assert.Equal(8, inventory.GetProperty("weaponEnergy").GetArrayLength());
            Assert.True(globals.GetProperty("chargeMapped").GetBoolean());
            Assert.Equal(JsonValueKind.Null, globals.GetProperty("x2BaseCharge").ValueKind);
            Assert.Equal(idle, player.NativeBusterChargeState);
            TickOnlyWeaponInput(player, Keys.NONE);
        }
        for (int i = 0; i <= 140; i++)
            TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(new SnesBusterChargeControl.State(140, 8, 1, 1, 4, 1, 1), player.NativeBusterChargeState);
    }

    [Theory]
    [InlineData(OriginalGame.X2, "strike_chain", 12)]
    [InlineData(OriginalGame.X3, "frost_shield", 14)]
    public void MovieSpecialChargeRequiresANativeSelectionAndMatchingArms(OriginalGame game, string id, int offset)
    {
        PrepareEquippedX3Arms(game == OriginalGame.X2 ? "x2" : "x3");
        engine.EquipArmor(ArmorParts.Arms, new(game));
        RegisterMovieSpecial(id, game);
        Assert.True(engine.TrySelectWeapon(id));
        var globals = ObserveWeaponGlobals(game);
        Assert.True(globals.GetProperty("chargeMapped").GetBoolean());
        Assert.Equal(offset, globals.GetProperty("inventory").GetProperty("selectedWeaponOffset").GetInt32());
        engine.EquipArmor(ArmorParts.Arms, new(game == OriginalGame.X2 ? OriginalGame.X3 : OriginalGame.X2));
        Assert.False(ObserveWeaponGlobals(game).GetProperty("chargeMapped").GetBoolean());
        engine.EquipArmor(ArmorParts.Arms, null);
        Assert.False(ObserveWeaponGlobals(game).GetProperty("chargeMapped").GetBoolean());
        engine.EquipArmor(ArmorParts.Arms, new(game));
        RegisterMovieSpecial("custom", game);
        Assert.True(engine.TrySelectWeapon("custom"));
        globals = ObserveWeaponGlobals(game);
        Assert.False(globals.GetProperty("chargeMapped").GetBoolean());
        Assert.Equal(JsonValueKind.Null, globals.GetProperty("inventory").GetProperty("selectedWeaponOffset").ValueKind);
        engine.GameManager.Context.SelectedWeaponId = "missing";
        Assert.False(ObserveWeaponGlobals(game).GetProperty("chargeMapped").GetBoolean());
    }

    [Theory]
    [InlineData(OriginalGame.X2, BaseEngine.GigaCrushWeaponId, 18)]
    [InlineData(OriginalGame.X2, BaseEngine.ItemTracerWeaponId, 20)]
    [InlineData(OriginalGame.X3, BaseEngine.HyperChargeWeaponId, 18)]
    public void MovieRestoresEquippedActionBeforeChargeAndKeepsItsOwnResource(
        OriginalGame game, string id, byte offset)
    {
        var player = PrepareEquippedX3Arms(game == OriginalGame.X2 ? "x2" : "x3");
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        Set("aliveEntities", new EntitySet<Entity>());
        bool tracer = id == BaseEngine.ItemTracerWeaponId;
        engine.PrepareNativeArmorWeapons();
        var ram = new byte[8192];
        ram[0x9D9] = ram[0x9DB] = 2;
        int equipment = game == OriginalGame.X2 ? 0x1FD0 : 0x1FD1;
        ram[equipment] = 7;
        ram[0x1FD7] = 0x20;
        ram[0x9FF] = ram[equipment + 1] = 16;
        ram[0xA0B] = offset;
        int address = (game == OriginalGame.X2 ? 0x1FB8 : 0x1FB9) + offset;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address), tracer ? (ushort)0x5C00 : (ushort)0xD281);
        if (game == OriginalGame.X2)
        {
            ram[0xA2F] = 200;
            ram[0xA32] = 2;
            ram[0xA33] = 1;
            ram[0xA5A] = 4;
            ram[0xA66] = 1;
            ram[0xA67] = 2;
        }
        var start = DemoMovieTests.SavedMovie(1, "|..|............|", ram, cx4Game: game).BizHawk!;
        engine.ApplyBizHawkStart(start, player.Origin);
        Assert.Equal(id, engine.SelectedSpecialWeapon?.Id);
        Assert.Equal(tracer ? 1 : 0x1281, engine.GetWeaponEnergy(id));
        var globals = ObserveWeaponGlobals(game);
        Assert.Equal(offset, globals.GetProperty("inventory").GetProperty("selectedWeaponOffset").GetByte());
        Assert.Equal(0, globals.GetProperty("inventory").GetProperty("weaponMask").GetInt32());
        Assert.Equal(game == OriginalGame.X2, globals.GetProperty("chargeMapped").GetBoolean());
        if (game == OriginalGame.X2)
        {
            Assert.Equal(new SnesBusterChargeControl.State(200, 0, 1, 2, 4, 1, 2), player.NativeBusterChargeState);
            TickOnlyWeaponInput(player, Keys.NONE);
            Assert.Equal(new SnesBusterChargeControl.State(200, 0, 1, 1, 4, 1, 2), player.NativeBusterChargeState);
        }
    }

    [Theory]
    [InlineData(false, true, 0x9C00)] // Bit 7 alone is not ownership.
    [InlineData(false, false, 0x5C00)]
    [InlineData(true, true, 0x5C00)]
    public void MovieCannotSelectAnUnavailableArmorActionOrCarryItAcrossCheckpoint(
        bool checkpoint, bool chip, ushort word)
    {
        PrepareEquippedX3Arms();
        engine.PrepareNativeArmorWeapons();
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3, chip));
        var ram = new byte[8192];
        ram[0xA0B] = 18;
        ram[0x1FD7] = chip ? (byte)0x20 : (byte)0;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1FCB), word);
        engine.RestoreX3WeaponInventory(ram, checkpoint);
        Assert.Null(engine.SelectedSpecialWeapon);
        Assert.Equal(chip, engine.UnlockedSpecialWeapons.Any(w => w.Id == BaseEngine.HyperChargeWeaponId));
    }
}
