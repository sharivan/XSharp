using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (SubTankItem Tank, Player Player, SnesObjectPoolController Slots) SpawnX1SubTank(
        bool native = true, bool full = false, int fraction = 0)
    {
        PrepareEventSpawning();
        Floor();
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.PlayerProfile = native ? PlayerProfile.X1Strict : PlayerProfile.X1;
        var campaign = new CampaignGameManager("sub", [new LevelDefinition("stage", () => new MemoryStream())], "stage");
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, campaign);
        engine.HealthCapacity = 16;
        var player = Target();
        player.Health = 11;
        player.Origin = (20, 160);
        PrepareFacingSprite<SubTankItem>("X Weapons", "SubTank", 44);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16);
        var ram = new byte[8192];
        ram[0x1628 + 7] = (byte)fraction;
        slots.Pool.RestoreVacantRecords(ram);
        if (full)
            for (int i = 0; i < 16; i++)
                Assert.True(slots.Pool.TryAllocate(2000 + i, out _));
        SubTankItem item = engine.AddSubTank((146, 176));
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        return (item, player, slots);
    }

    [Fact]
    public void X1SubTankKeepsThePlacementFractionAndSettlesFromTheCenter()
    {
        var (tank, _, slots) = SpawnX1SubTank();
        Assert.Equal(0x1628, tank.CameraEventSlotAddress);
        Assert.False(slots.Pool.IsVacant(0));
        // Stage 03 starts at Y=880 above the floor at 896, translated to 192 here.
        for (int visit = 1; visit <= 13; visit++) TickRecoveryActor(tank);
        Assert.Equal(new Vector(146, 183) + (0, FixedSingle.FromSubpixels(8)), tank.Origin);
        Assert.Equal(new Box(tank.Origin, (-6, -8), (6, 8)), tank.Hitbox);
        Assert.Equal(new Vector(0, 8), tank.CurrentAnimation.Offset);
        Assert.True(tank.Visible);
        Assert.Equal(10, tank.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public void X1SubTankRespectsTheStageBankOnlyWithStrictTiming(bool native, bool full)
    {
        var (tank, _, _) = SpawnX1SubTank(native, full, 128);
        Assert.Equal(!native || !full, tank.Alive);
        if (tank.Alive)
            Assert.Equal(new Vector(146, native ? 176.5 : 176), tank.Origin);
    }

    [Theory]
    [InlineData("walk")]
    [InlineData("edge")]
    [InlineData("hp")]
    [InlineData("full")]
    [InlineData("camera")]
    public void X1SubTankRechecksEligibilityButNotOverlapOnTheClaimVisit(string change)
    {
        var (tank, player, slots) = SpawnX1SubTank();
        for (int tick = 0; tick < 20; tick++) TickRecoveryActor(tank);
        player.Origin = tank.Origin;
        int frame = tank.CurrentAnimation.CurrentFrame;
        TickRecoveryActor(tank);
        Assert.False(tank.Collected || engine.Freezing || tank.MarkedToRemove);
        Assert.Empty(engine.GameManager.Context.SubTanks);
        Assert.Equal(frame + 1, tank.CurrentAnimation.CurrentFrame);
        player.Origin = (20, 160);
        if (change == "hp") player.Health = 0;
        if (change == "full")
            for (int index = 0; index < 4; index++)
                Assert.True(engine.GameManager.TryCollect(PersistentItemKind.SubTank, "taken" + index));
        if (change == "camera") engine.Camera.Left = 211;
        if (change == "edge") engine.Camera.Left = 210;
        TickRecoveryActor(tank);
        bool credit = change is "walk" or "edge";
        Assert.Equal(credit, engine.Freezing);
        Assert.Equal(credit, tank.Collected);
        int owned = credit ? 1 : change == "full" ? 4 : 0;
        Assert.Equal(owned, engine.GameManager.Context.SubTanks.Count);
        Assert.Equal(owned, engine.GameManager.Context.CollectedItems.Count);
        Assert.Equal(change == "camera", slots.Pool.IsVacant(0));
        Assert.False(tank.Visible);
        if (change is "hp" or "full")
        {
            TickRecoveryActor(tank);
            Assert.True(tank.MarkedToRemove);
            Assert.True(slots.Pool.IsVacant(0));
        }
    }

    [Fact]
    public void X1SubTankCommitsFallingContactAndRestoresBeforeFreeingTheSlot()
    {
        var (tank, player, slots) = SpawnX1SubTank();
        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if (fading.GetValue(engine) == null)
            fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
        if (engine.RNG == null)
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG());
        player.Origin = tank.Origin;
        for (int visit = 1; visit <= 4; visit++)
        {
            TickRecoveryActor(tank);
            Assert.False(engine.Freezing || tank.Collected || tank.MarkedToRemove);
        }
        Assert.Equal(1, tank.CurrentAnimation.CurrentFrame);
        player.Origin = (20, 160);
        TickRecoveryActor(tank);
        Assert.True(tank.Collected && engine.Freezing);
        Assert.False(tank.Visible);
        var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (int visit = 1; visit <= 81; visit++)
        {
            engine.BeginEntityUpdateFrame();
            screen.Invoke(engine, null);
            if (!engine.Freezing) TickRecoveryActor(tank);
            Assert.Equal(visit < 81, engine.Freezing);
            Assert.Equal(visit == 81, engine.IsPlayerUpdateHeld(player));
            Assert.False(tank.MarkedToRemove || tank.Visible || slots.Pool.IsVacant(0));
        }
        engine.BeginEntityUpdateFrame();
        TickRecoveryActor(tank);
        Assert.False(engine.IsPlayerUpdateHeld(player));
        Assert.True(tank.MarkedToRemove && slots.Pool.IsVacant(0));
        Assert.Single(engine.GameManager.Context.SubTanks);
        Assert.Equal(11, (int)player.Health);
    }
}
