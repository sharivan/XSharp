using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("X3", 0, 0)]
    [InlineData("X3", 1, 1)]
    [InlineData("X3", 5, 5)]
    [InlineData("X3", 40, 6)]
    [InlineData("X2", 40, 0)]
    public void X3ArmOrbHistoryReservesTwoSmallSlotsPerOrbiter(string game, int free, int expected)
    {
        var (_, _, effects) = StartOrbVolley(game, free);
        Assert.Equal(free - expected, effects.Pool.FreeCount);
        var readers = engine.Entities.OfType<X3ArmOrbTrail>().ToArray();
        Assert.Equal(expected, readers.Length);
        foreach (var reader in readers)
        {
            Assert.True(engine.X3WeaponPool().Pool.TryGetOwnedSlot(reader.Producer.Index, out var owner));
            Assert.Equal(owner.Address, effects.Pool.ReadRetainedWord(reader.Index, 0x0C));
        }
    }

    private (X3ArmOrbWeapon Core, X3ArmOrbWeapon[] Children, SnesObjectPoolController Effects)
        StartOrbVolley(string game, int free)
    {
        PrepareX3ShotSlots(9);
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = game;
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
        var pool = effects.Pool;
        var memory = new byte[8192];
        for (int i = 0; i < 40; i++)
        {
            int slot = 0x1818 + 32 * i;
            if (i >= free) memory[slot] = 1;
            memory[slot + 4] = 128;
            memory[slot + 7] = 64;
        }
        pool.ImportInitialState(memory);
        var owner = Target();
        owner.Direction = Direction.RIGHT;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        Assert.True(engine.FireX3StoredArmShot(owner, false, 2, 84));
        var core = Assert.Single(engine.Entities.OfType<X3ArmOrbWeapon>());
        StartArmWeapon(core);
        Assert.Equal(free, pool.FreeCount);
        var children = engine.Entities.OfType<X3ArmOrbWeapon>().Where(p => p != core).ToArray();
        foreach (var child in children) StartArmWeapon(child);
        return (core, children, effects);
    }
}
