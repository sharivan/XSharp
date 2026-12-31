using System.Text.Json.Nodes;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (SubTankItem Tank, Player Player) PlaceSubTank(OriginalGame game, int y, bool limited, int priorContact = 0,
        LevelDefinition? native = null)
    {
        PrepareEventSpawning();
        Floor();
        engine.UseOriginalObjectSlots = limited;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.PlayerProfile = game switch
        {
            OriginalGame.X1 => PlayerProfile.X1Strict,
            OriginalGame.X2 => PlayerProfile.X2,
            _ => PlayerProfile.X3
        };
        var level = new Mock<IRomLevelRuntime>();
        level.SetupGet(r => r.Type).Returns((byte)game);
        Set("mmx", level.Object);
        var stage = native ?? new LevelDefinition("stage", () => new MemoryStream());
        var campaign = new CampaignGameManager("sub", [stage], stage.Id);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, campaign);
        if (native != null)
        {
            using var input = native.OpenPackage();
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition))!.SetValue(engine, native);
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, LevelPackage.Read(input));
            campaign.OnLevelLoaded(engine, native);
        }
        engine.HealthCapacity = 16;
        var player = Target();
        player.Health = 11;
        player.Origin = (20, 160);
        PrepareFacingSprite<SubTankItem>("X Weapons", "SubTank", 44);
        if (priorContact != 0)
        {
            int start = game == OriginalGame.X1 ? 0x1628 : 0x1518;
            var slots = game == OriginalGame.X3 ? SnesObjectPoolController.X3StageObjects(engine)
                : SnesObjectPoolController.GetOrCreate(engine, start, 48, 16);
            var ram = new byte[8192];
            ram[start + 0x2B] = (byte)priorContact;
            slots.Pool.RestoreVacantRecords(ram);
        }
        SubTankItem tank = engine.AddSubTank((146, y));
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        return (tank, player);
    }

    [Theory]
    [InlineData(true, 0)]
    [InlineData(false, 0)]
    [InlineData(true, 3)]
    [InlineData(false, 3)]
    [InlineData(true, 4)]
    [InlineData(false, 4)]
    public void X2SubTankClaimsThePlacementOnlyWhenTheNextVisitGrantsAMeter(bool limited, int owned)
    {
        var stage = X2SelectedStageTests.Level(events: new JsonArray(new JsonObject
        {
            ["type"] = 0, ["id"] = 5, ["subtype"] = 0x10, ["x"] = 146, ["y"] = 178
        }));
        var (tank, player) = PlaceSubTank(OriginalGame.X2, 178, limited, native: stage);
        var manager = Assert.IsType<CampaignGameManager>(engine.GameManager);
        for (int slot = 0; slot < owned; slot++)
            Assert.True(manager.TryCollect(PersistentItemKind.SubTank, $"initial-{slot}"));
        for (int i = 0; i < 16; i++) TickRecoveryActor(tank);
        Assert.NotEqual(tank.ProximitySpawnOrigin, tank.Origin);
        player.Origin = tank.Origin;
        TickRecoveryActor(tank);
        Assert.False(tank.Collected);
        Assert.Equal(0, manager.Context.X2SubTankMask);
        player.Origin = (30, 160);
        TickRecoveryActor(tank);
        Assert.Equal(owned < 4, tank.Collected);
        Assert.Equal(owned < 4 ? 0x10 : 0, manager.Context.X2SubTankMask);
        Assert.Equal(owned < 4, manager.WasCollected(tank.PlacementCollectionId));
        Assert.Equal(owned < 4 ? owned + 1 : 4, manager.Context.SubTankOrder.Count);
    }

    [Theory]
    [InlineData(OriginalGame.X1, 4)]
    [InlineData(OriginalGame.X1, 8)]
    [InlineData(OriginalGame.X2, 4)]
    [InlineData(OriginalGame.X2, 8)]
    [InlineData(OriginalGame.X3, 4)]
    [InlineData(OriginalGame.X3, 8)]
    public void SubTankInitialFallChecksOnlyThePreviousCeilingBit(OriginalGame game, int priorContact)
    {
        var (tank, _) = PlaceSubTank(game, 176, true, priorContact);
        for (int i = 1; i <= 3; i++) TickRecoveryActor(tank);
        Assert.Equal(priorContact == 4, tank.Visible);
        int fraction = priorContact == 4 ? 55 : 0;
        Assert.Equal(176 + FixedSingle.FromSubpixels(fraction), tank.Origin.Y);
        TickRecoveryActor(tank);
        Assert.Equal(176 + FixedSingle.FromSubpixels(fraction + 55), tank.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(55), tank.Velocity.Y);
    }

    // Translate the original floors to Y=192, preserving the placement offset.
    // test_trilogy_sub_tanks.py visits all twelve original actors on their own foregrounds.
    [Theory]
    [InlineData(OriginalGame.X1, 176, 13, 8, 550)]
    [InlineData(OriginalGame.X1, 182, 8, 112, 275)]
    [InlineData(OriginalGame.X1, 184, 5, 220, 110)]
    [InlineData(OriginalGame.X2, 175, 13, 8, 550)] // Sponge
    [InlineData(OriginalGame.X2, 178, 11, 243, 440)] // Moth and Stag
    [InlineData(OriginalGame.X2, 182, 8, 112, 275)]
    [InlineData(OriginalGame.X3, 176, 13, 8, 550)]
    [InlineData(OriginalGame.X3, 184, 5, 220, 110)]
    [InlineData(OriginalGame.X3, 182, 8, 112, 275)]
    public void SubTankUsesTheOriginalCenteredFallAndSupport(OriginalGame game, int y, int visits, int fraction, int speed)
    {
        var (tank, _) = PlaceSubTank(game, y, true);
        Assert.Equal(game == OriginalGame.X1 ? 0x1628 : 0x1518, tank.CameraEventSlotAddress);
        for (int i = 1; i <= visits; i++)
        {
            TickRecoveryActor(tank);
            Assert.Equal(i != 2, tank.Visible);
        }
        var expected = new Vector(146, 183) + (0, FixedSingle.FromSubpixels(fraction));
        Assert.Equal(expected, tank.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(speed)), tank.Velocity);
        Assert.Equal(new Box(expected, (-6, -8), (6, 8)), tank.Hitbox);
        Assert.Equal(new Vector(0, 8), tank.CurrentAnimation.Offset);
        TickRecoveryActor(tank);
        Assert.Equal(expected, tank.Origin);
    }

    [Theory]
    [InlineData(OriginalGame.X1, true, -12, -21)]
    [InlineData(OriginalGame.X1, false, 12, 23)]
    [InlineData(OriginalGame.X2, true, -12, 23)]
    [InlineData(OriginalGame.X2, true, 12, -21)]
    [InlineData(OriginalGame.X2, false, 12, 23)]
    [InlineData(OriginalGame.X2, false, -12, -21)]
    [InlineData(OriginalGame.X3, true, -12, -21)]
    [InlineData(OriginalGame.X3, false, 12, 23)]
    public void SubTankIncludesBothEdgesAndLatchesContactBeforeGrant(OriginalGame game, bool limited, int x, int y)
    {
        var (tank, player) = PlaceSubTank(game, 176, limited);
        for (int i = 0; i < 16; i++) TickRecoveryActor(tank);
        Assert.Equal(183, tank.Origin.Y.Floor());
        Assert.Equal(limited, tank.CameraEventSlotAddress != 0);
        var edge = tank.Origin.RoundToFloor() + new Vector(x + 0.875, y + 0.875);
        player.Origin = edge + (System.Math.Sign(x), 0);
        TickRecoveryActor(tank);
        player.Origin = edge + (0, System.Math.Sign(y));
        TickRecoveryActor(tank);
        player.Origin = edge;
        TickRecoveryActor(tank);
        Assert.True(tank.Visible);
        Assert.False(tank.Collected);
        player.Origin = (30, 160);
        TickRecoveryActor(tank);
        Assert.False(tank.Visible);
        Assert.True(tank.Collected && engine.Freezing);
        Assert.Single(engine.GameManager.Context.SubTanks);
        Assert.Single(engine.GameManager.Context.CollectedItems);
        Assert.Equal(81, engine.FreezingFrames);
        Assert.Equal(1, engine.FreezingFrameCounter);
    }
}
