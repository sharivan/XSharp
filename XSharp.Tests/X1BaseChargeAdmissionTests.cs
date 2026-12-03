using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Gameplay.X1;
using XSharp.Engine.Entities.Weapons;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory, InlineData(false), InlineData(true)]
    public void RelaxedX1ChargesAndReleasesWhileItsPreviousChargedShotStillExists(bool arms)
    {
        var player = PrepareEquippedX3Arms("x1");
        engine.EquipArmor(ArmorParts.Arms, arms ? new(OriginalGame.X1) : null);
        player.ShootCharged(); player.shootingCharged = true;
        var previous = Assert.Single(engine.Entities.OfType<BusterCharged>());
        player.PushKeys(Keys.SHOT);
        for (int tick = 0; tick < (arms ? 141 : 81); tick++)
            TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(arms ? 1 : 2, player.X1BusterChargeState.PaletteLevel);
        Assert.True(previous.Alive || previous.Spawning);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(2, player.shots);
        if (arms) Assert.Single(engine.Entities.OfType<X1ArmBusterWeapon>());
        else Assert.Equal(2, engine.Entities.OfType<BusterCharged>().Count());
        Assert.False(player.UsesNativeCharge);
    }

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)] [InlineData(3)]
    public void BaseX1BusterChargesWhileNormalPelletsAreOwned(int normals)
    {
        var player = PrepareEquippedX3Arms("x1-strict");
        engine.EquipArmor(ArmorParts.Arms, null);
        player.shots = normals;
        var source = new X1BusterChargeControl();
        for (int tick = 0; tick < 31; tick++)
        {
            TickOnlyWeaponInput(player, Keys.SHOT);
            source.Step(true, arms: false);
            Assert.Equal(source.Snapshot, player.X1BusterChargeState);
        }
        Assert.True(player.UsesX1Charge);
        Assert.False(player.HasX1ArmUpgrade);
        Assert.Equal(3, player.X1BusterChargeState.PaletteLevel);
        Assert.True(NativeGateAllowsCharge(normals, 0));
    }

    [Theory]
    [InlineData(1)] [InlineData(2)] [InlineData(3)]
    public void BaseX1ChargedOwnershipFreezesTheWholeDispatcherUntilRetirement(int count)
    {
        var player = PrepareEquippedX3Arms("x1-strict");
        engine.EquipArmor(ArmorParts.Arms, null);
        player.RestoreX1BusterCharge(new(70, 4, 2, 1, 0, true));
        player.shootingCharged = true;
        var frozen = player.X1BusterChargeState;
        for (int tick = 0; tick < 12; tick++)
        {
            TickOnlyWeaponInput(player, Keys.SHOT);
            Assert.Equal(frozen, player.X1BusterChargeState);
        }
        Assert.False(NativeGateAllowsCharge(3, count));
        player.shootingCharged = false;
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(69, player.X1BusterChargeState.Countdown);
        Assert.Equal(2, player.X1BusterChargeState.PaletteIndex);
    }

    [Theory]
    [InlineData(OriginalGame.X2)] [InlineData(OriginalGame.X3)]
    public void ForeignArmsStillSelectTheirOwnChargeFamilyOnAnX1Base(OriginalGame arms)
    {
        var player = PrepareEquippedX3Arms("x1");
        engine.EquipArmor(ArmorParts.Arms, new(arms));
        Assert.False(player.UsesX1Charge);
        Assert.True(player.UsesNativeCharge);
    }

    private static bool NativeGateAllowsCharge(int normalCount, int chargedCount)
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/Armor/x1-charge-admission-source.json")));
        var span = receipt.RootElement.GetProperty("source")[0];
        byte[] code = Convert.FromHexString(span.GetProperty("bytes").GetString()!);
        int pc = 0, a = 0; bool zero = false;
        // Execute the original leading admission instructions up to97D0.
        // +35 is total ownership, deliberately not substituted for +7D.
        for (int budget = 0; budget < 8; budget++)
        {
            if (pc == 8) return true;
            byte op = code[pc++];
            switch (op)
            {
                case 0xA5:
                    byte address = code[pc++];
                    a = address switch { 0x7D => chargedCount, 0x27 => 16, 0x35 => normalCount,
                        _ => throw new InvalidDataException("Unexpected X1 charge admission read.") };
                    zero = a == 0; break;
                case 0xD0: case 0xF0:
                    int offset = (sbyte)code[pc++];
                    if (op == 0xD0 && !zero || op == 0xF0 && zero) pc += offset;
                    break;
                case 0x60: return false;
                default: throw new InvalidDataException($"Unexpected X1 admission opcode{op:X2}.");
            }
        }
        throw new InvalidDataException("X1 admission execution exceeded its budget.");
    }
}
