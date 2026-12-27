using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (Caterkiller Body, SnesObjectPoolController Effects) PrepareTreadPool(
        string game, int free, bool placed, bool slots = true)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = slots;
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = game;
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        var body = PrepareCaterkiller(80, 100);
        body.SpawnOnCameraColumn = placed;
        body.KillOnOffscreen = false;
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
        if (slots)
        {
            var memory = new byte[8192];
            for (int i = 0; i < 40; i++)
            {
                int address = 0x1818 + 32 * i;
                if (i < 8 || i >= 8 + free)
                    memory[address] = 1;
                memory[address + 4] = 128;
                memory[address + 7] = 144;
            }
            effects.Pool.ImportInitialState(memory);
        }
        return (body, effects);
    }

    [Theory]
    [InlineData("X3", 32, true, 31)]
    [InlineData("X3", 1, true, 0)]
    [InlineData("X3", 0, true, 0)]
    [InlineData("X2", 1, true, 1)]
    [InlineData("X3", 1, false, 1)]
    public void X3CaterkillerTreadReservesOneSmallSlotOnThePlacedBodyInitializer(
        string game, int free, bool placed, int remaining)
    {
        var (body, effects) = PrepareTreadPool(game, free, placed);
        Assert.Equal(free, effects.Pool.FreeCount);
        StepCaterkiller(body);
        Assert.Equal(remaining, effects.Pool.FreeCount);
        StepCaterkiller(body, 4);
        Assert.Equal(remaining, effects.Pool.FreeCount);
        Assert.Equal(placed ? 28 : 27, body.RemainingTicks);
    }
}
