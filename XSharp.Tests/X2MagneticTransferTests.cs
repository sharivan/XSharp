using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (MagneticField Owner, X2ActorDispatcher Dispatcher, X2ObjectGraphicsLoader Loader)
        PrepareX2MagneticPair(bool fullEffects, bool fullEnemies)
    {
        var (field, slots) = PlaceX2Field(false);
        var type = typeof(X2ActorDispatcher);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var dispatcher = engine.Entities.Create<X2ActorDispatcher>().Target;
        dispatcher.Spawn();
        engine.CompleteGameplaySpawns();
        var ram = new byte[8192];
        for (int slot = 0; slot < (fullEnemies ? 15 : 3); slot++) ram[0xD18 + 64 * slot] = 1;
        ram[0xDDC] = 0x90;
        ram[0xDDF] = 0xC0;
        dispatcher.ImportInitialEnemyPool(ram);
        if (fullEffects)
            for (int i = 1; i < 40; i++) Assert.True(slots.Pool.TryAllocate(1000 + i, out _));
        var loader = new X2ObjectGraphicsLoader();
        engine.X2ObjectGraphicsTask = loader;
        for (int i = 0; i < 2; i++)
        {
            field.PreThink();
            engine.AdvanceAfterCameraControllers(false);
            field.PostThink();
        }
        engine.CompleteGameplaySpawns();
        return (field, dispatcher, loader);
    }

    [Fact]
    public void X2MagneticTransferScrollsOnlyTheFieldTilesAndLeavesTheLastPageResident()
    {
        using var graphics = new StageGraphics(engine);
        var (field, _, _) = PrepareX2MagneticPair(false, false);
        var transfer = Assert.Single(engine.Entities.OfType<Entity>(), actor => actor.ControllerPriority == 103);
        var root = PalettePackage("X2", 1);
        LoadStageGraphics(root, root.DefaultResources);
        int[] maps = [593, 594, 595, 596, 597, 598, 599, 600, 601, 602, 605, 606, 607, 657, 658, 659, 980, 982];
        string Page() => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            StageMapPixels(engine.ForegroundTilemap, maps)));
        const string first = "7612376B0D4140D38D7BE75573ED2B91EA56809E21672CEAA741FBB8908DEE1B";
        const string second = "91BCDAC4C795194F8E44CA31AE089E39F959F3F052C29227FFCA175C3E3D49FA";
        var adjacent = StageMapPixels(engine.ForegroundTilemap, [592, 603, 604, 608, 981]);
        Assert.Equal(first, Page());
        foreach (string expected in new[] { first, first, second, second, first, first, second })
        {
            TickRecoveryActor(transfer);
            Assert.Equal(expected, Page());
            Assert.Equal(adjacent, StageMapPixels(engine.ForegroundTilemap, [592, 603, 604, 608, 981]));
        }
        field.Kill();
        Assert.Equal(second, Page());
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X2MagneticTransferClaimsTheEnemySlotOnlyAfterPaletteAllocation(bool fullEffects, bool fullEnemies)
    {
        var (field, dispatcher, loader) = PrepareX2MagneticPair(fullEffects, fullEnemies);
        Assert.Equal(!fullEffects, engine.Entities.OfType<PaletteAnimation>().Any());
        Assert.Empty(loader.Queue.Transfers.ToArray());
        var probe = new Scriver { Index = 900 };
        Assert.Equal(!fullEnemies, dispatcher.AllocateLinkedEnemy(probe, out var slot));
        if (!fullEnemies) Assert.Equal(fullEffects ? 0xDD8 : 0xE18, slot.Address);
        field.Kill();
        Assert.Equal(!fullEffects && !fullEnemies, dispatcher.AllocateLinkedEnemy(
            new Scriver { Index = 901 }, out var recycled) && recycled.Address == 0xDD8);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2MagneticTransferCyclesBeforeExitAndPreservesRecycledFractions(bool cameraMiss)
    {
        var (field, dispatcher, loader) = PrepareX2MagneticPair(false, false);
        var transfer = Assert.Single(engine.Entities.OfType<Entity>(), actor => actor.ControllerPriority == 103);
        Assert.Equal(0xDD8, X2MovieActor(transfer, dispatcher).GetProperty("ownedSlots")[0].GetInt32());
        Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(128, 0x90),
            FixedSingle.FromPixelsAndSubPixels(112, 0xC0)), transfer.Origin);

        TickRecoveryActor(transfer);
        Assert.Empty(loader.Queue.Transfers.ToArray());
        var pages = new List<X2SpriteTileTransfer>();
        foreach (int source in new[] { 0x2BF300, 0x2BF500, 0, 0x2BF300, 0, 0x2BF500, 0 })
        {
            TickRecoveryActor(transfer);
            if (source != 0) pages.Add(new(128, 0x2800, source, 512));
            Assert.Equal(pages, loader.Queue.Transfers.ToArray());
        }
        Assert.Equal(64, loader.Queue.UsedUnits);
        if (cameraMiss)
        {
            engine.Camera.NoConstraints = true;
            engine.Camera.SetOrigin(8191 + 128, 128, false);
            TickRecoveryActor(transfer);
            Assert.False(transfer.MarkedToRemove);
            TickRecoveryActor(transfer);
        }
        else
            field.Kill();
        Assert.True(transfer.MarkedToRemove);
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 902 }, out var recycled));
        Assert.Equal(0xDD8, recycled.Address);
        Assert.Equal(0x90, recycled.FractionX);
        Assert.Equal(0xC0, recycled.FractionY);
        Assert.Equal(pages, loader.Queue.Transfers.ToArray());
    }
}
