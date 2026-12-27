using System.Text.Json.Nodes;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private GameManager PrepareMovieInventory(OriginalGame game, bool demo = false, bool campaign = false)
    {
        var runtime = new Mock<IRomLevelRuntime>();
        runtime.SetupGet(x => x.Type).Returns((byte)game);
        Set("mmx", runtime.Object);
        var level = new LevelDefinition("inventory", () => Stream.Null);
        GameManager manager = campaign ? new CampaignGameManager("campaign", [level], level.Id) :
            demo ? new DemoGameManager("demo", level) : new LevelTestGameManager(level);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition))!.SetValue(engine, level);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)2);
        return manager;
    }

    private static BizHawkStart MovieInventoryStart(OriginalGame game, byte[] ram) =>
        DemoMovieTests.SavedMovie(2, "|..|............|", ram, cx4Game: game).BizHawk!;

    [Fact]
    public void MovieInventoryRestoresTheHeartAndOneUnitReserveBeforeTheFirstX2Input()
    {
        var manager = PrepareMovieInventory(OriginalGame.X2);
        var session = manager.Context;
        manager.TryCollect(PersistentItemKind.SubTank, "old");
        session.SubTankEnergy["old"] = 9;
        session.ActiveSubTank = new("old", OriginalGame.X2, false, 9, 2);
        session.CollectedItems.Add("unrelated");
        byte[] ram = new byte[8192];
        ram[0x1FB3] = 2;
        ram[0x1FB6] = 0x81;
        ram[0x1FD0] = 0x40;
        ram[0x1FD1] = 18;
        ram[0x1FD3] = 0x80;
        var start = MovieInventoryStart(OriginalGame.X2, ram);

        Assert.True(engine.TryRestoreMovieInventory(start));
        Assert.Single(session.HeartTanks);
        string id = Assert.Single(session.SubTankOrder);
        Assert.Equal(1, session.GetSubTankEnergy(id));
        Assert.Null(session.ActiveSubTank);
        Assert.False(manager.WasCollected("old"));
        Assert.True(manager.WasCollected("unrelated"));
        Assert.Equal(18, engine.HealthCapacity.Floor());
        Assert.Equal(0, engine.PlayerMaxHealthOverride);
        Assert.True(engine.TryRestoreMovieInventory(start));
        Assert.Equal(id, Assert.Single(session.SubTanks));
        manager.RestoreState(manager.CaptureState());
        Assert.Equal(1, manager.Context.GetSubTankEnergy(id));
        Assert.True(manager.TryCollect(PersistentItemKind.HeartTank, "next"));
        manager.OnLevelLoaded(engine, manager.InitialLevel);
        Assert.Equal(20, engine.HealthCapacity.Floor());
        Assert.Equal(0x81, start.LowRam.Span[0x1FB6]);
    }

    [Theory]
    [InlineData(OriginalGame.X1, 0x1F80, 0x1F83, 0x1F99)]
    [InlineData(OriginalGame.X2, 0x1FB3, 0x1FB6, 0x1FD0)]
    [InlineData(OriginalGame.X3, 0x1FB4, 0x1FB7, 0x1FD1)]
    public void MovieInventorySeparatesHealthStepsOwnershipAndChargeOrder(
        OriginalGame game, int lives, int reserves, int armor)
    {
        var manager = PrepareMovieInventory(game, demo: true);
        manager.RecordArmorUpgrade(game, ArmorParts.Helmet, false);
        byte[] ram = new byte[8192];
        ram[lives] = 7;
        ram[reserves] = 0x80;
        ram[reserves+1] = 0x8E;
        ram[armor] = 0x94;
        ram[armor+1] = 21; // The ownership flag can precede the second HP step.
        ram[armor+3] = 0xA1;
        if (game == OriginalGame.X3) ram[0x1FD7] = 0x42;
        Assert.True(engine.TryRestoreMovieInventory(MovieInventoryStart(game, ram)));
        var session = manager.Context;
        Assert.Equal(7, session.Lives);
        Assert.Equal(3, session.HeartTanks.Count);
        Assert.Equal(21, engine.HealthCapacity.Floor());
        Assert.Equal(new[] { 0, 14 }, session.SubTankOrder.Select(session.GetSubTankEnergy));
        Assert.False(manager.OwnsArmorUpgrade(game, ArmorParts.Helmet));
        Assert.True(manager.OwnsArmorUpgrade(game, ArmorParts.Body));
        if (game == OriginalGame.X3)
            Assert.True(manager.OwnsArmorUpgrade(game, ArmorParts.Body, true));
        Assert.Equal(game == OriginalGame.X1, session.NativeX1Reserves != null);

        Array.Clear(ram);
        ram[armor+1] = 16;
        Assert.True(engine.TryRestoreMovieInventory(MovieInventoryStart(game, ram)));
        Assert.Empty(session.HeartTanks);
        Assert.Empty(session.SubTanks);
        Assert.Empty(session.SubTankOrder);
        Assert.Empty(session.SubTankEnergy);
        Assert.Equal(0, session.Lives);
        Assert.False(manager.OwnsArmorUpgrade(game, ArmorParts.Body));
        Assert.Equal(16, engine.HealthCapacity.Floor());
    }

    [Fact]
    public void MovieInventoryX1PreservesPackedUnderflowAndRestoresRegisteredWeaponFractions()
    {
        var manager = PrepareMovieInventory(OriginalGame.X1);
        engine.RegisterSpecialWeapon(new("shotgun_ice", "Ice", 7168, 256)
            { SourceGame = OriginalGame.X1, EnergyUnitsPerPoint = 256 }, _ => false);
        engine.RegisterSpecialWeapon(new("custom", "Custom", 28, 1), _ => false);
        Assert.True(engine.TryUnlockWeapon("custom"));
        byte[] ram = new byte[8192];
        ram[0x1F9A] = 16;
        ram[0x1F83] = 0x70;
        ram[0x1F84] = 0x8E;
        ram[0x1F95] = 128;
        ram[0x1F96] = 0xC5;
        ram[0xBDB] = 16;
        ram[0xA0B] = 2;
        Assert.True(engine.TryRestoreMovieInventory(MovieInventoryStart(OriginalGame.X1, ram)));
        Assert.Equal("shotgun_ice", engine.SelectedSpecialWeapon?.Id);
        Assert.Equal(5 * 256 + 128, engine.GetWeaponEnergy("shotgun_ice"));
        manager.RestoreState(manager.CaptureState());
        Assert.Equal(0x8E70U, manager.Context.NativeX1Reserves!.Bank.Packed);
        Assert.Equal(14, manager.Context.GetSubTankEnergy(Assert.Single(manager.Context.SubTanks)));
        ram[0x1F96] = 0x85;
        Assert.True(engine.TryRestoreMovieInventory(MovieInventoryStart(OriginalGame.X1, ram)));
        Assert.Null(engine.SelectedSpecialWeapon);
        Assert.DoesNotContain("shotgun_ice", manager.Context.WeaponEnergy.Keys);
        Assert.Equal(28, engine.GetWeaponEnergy("custom"));
    }

    [Theory]
    [InlineData(true, 0x0B, 0x80)]
    [InlineData(false, 0x05, 0x40)]
    public void MovieInventorySuppressesOnlyOwnedNativePlacementsAndReleasesThePreviousHostSlot(
        bool heart, int id, int mask)
    {
        PrepareEventSpawning();
        var manager = PrepareMovieInventory(OriginalGame.X2);
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["level.json"]["stageId"] = 2;
        JsonObject Placement(int x, int flag) => new()
        {
            ["type"] = 0, ["id"] = id, ["subtype"] = flag, ["x"] = x, ["y"] = 112
        };
        fixture["events/native.json"] = new JsonArray(Placement(96, mask),
            Placement(97, mask), Placement(97, mask >> 1));
        using var package = LevelPackageTests.Archive(fixture);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, LevelPackage.Read(package));
        if (heart) PrepareFacingSprite<HeartTank>("X Weapons", "HeartTank", 44);
        else PrepareFacingSprite<SubTankItem>("X Weapons", "SubTank", 44);
        PlacedTankItem Add(int x) => heart ? engine.AddHeartTank((x, 112)) : engine.AddSubTank((x, 112));
        var native = Add(96);
        var ambiguous = Add(97);
        var authored = Add(98);
        native.Spawn();
        Assert.True(native.Spawning);
        if (heart)
        {
            engine.CompleteGameplaySpawns();
            Assert.True(native.Alive);
        }
        byte[] ram = new byte[8192];
        ram[0x1FD1] = heart ? (byte)18 : (byte)16;
        ram[heart ? 0x1FD3 : 0x1FD0] = (byte)mask;
        if (!heart) ram[0x1FB6] = 0x80;
        Assert.True(engine.TryRestoreMovieInventory(MovieInventoryStart(OriginalGame.X2, ram)));
        Assert.False(native.Alive || native.Spawning || native.CanSpawnFromProximity());
        Assert.True(manager.WasCollected(native.PlacementCollectionId));
        Assert.False(manager.TryCollect(heart ? PersistentItemKind.HeartTank : PersistentItemKind.SubTank,
            native.PlacementCollectionId));
        Assert.True(ambiguous.CanSpawnFromProximity());
        Assert.True(authored.CanSpawnFromProximity());
        Assert.False(manager.WasCollected(authored.PlacementCollectionId));
        ram[0x1FD3] = ram[0x1FD0] = ram[0x1FB6] = 0;
        ram[0x1FD1] = 16;
        Assert.True(engine.TryRestoreMovieInventory(MovieInventoryStart(OriginalGame.X2, ram)));
        Assert.True(native.CanSpawnFromProximity());
    }

    [Fact]
    public void MovieInventoryDoesNotReplaceCampaignProgress()
    {
        var manager = PrepareMovieInventory(OriginalGame.X2, campaign: true);
        manager.TryCollect(PersistentItemKind.HeartTank, "campaign-heart");
        manager.TryCollect(PersistentItemKind.SubTank, "campaign-tank");
        manager.Context.SubTankEnergy["campaign-tank"] = 7;
        manager.RecordArmorUpgrade(OriginalGame.X2, ArmorParts.Body, false);
        var before = manager.CaptureState();
        byte[] ram = new byte[8192];
        ram[0x1FD1] = 16;
        Assert.False(engine.TryRestoreMovieInventory(MovieInventoryStart(OriginalGame.X2, ram)));
        Assert.Equal(before, manager.CaptureState());
    }

    [Theory]
    [InlineData(10, 0, 0)]
    [InlineData(2, 0, 0x80)]
    [InlineData(2, 0x8F, 0)]
    public void MovieInventoryUnsupportedReserveLayoutsLeaveTheSessionAlone(byte lives, byte first, byte second)
    {
        var manager = PrepareMovieInventory(OriginalGame.X2);
        manager.TryCollect(PersistentItemKind.HeartTank, "old");
        var before = manager.CaptureState();
        byte[] ram = new byte[8192];
        ram[0x1FB3] = lives;
        ram[0x1FB6] = first;
        ram[0x1FB7] = second;
        ram[0x1FD1] = 16;
        Assert.False(engine.TryRestoreMovieInventory(MovieInventoryStart(OriginalGame.X2, ram)));
        Assert.Equal(before, manager.CaptureState());
    }
}
