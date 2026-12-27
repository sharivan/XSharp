using XSharp.Bosses.X1;
using XSharp.Enemies.X1;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void IntroBeeDeckWaitsForThePatchAndKeepsMovingOutsideItsSubmissionWindow()
    {
        PrepareEventSpawning();
        PrepareFacingSprite<BeeBlader>(BeeBlader.Data.Key, "Original", 19);
        PrepareFacingSprite<BeeBladerDeck>(BeeBladerDeck.Data.Key, "Original", 1);
        var palettes = Get<Dictionary<string, int>>("precachedPalettesByName");
        palettes[BeeBlader.Data.Key] = palettes[BeeBladerDeck.Data.Key] = 0;
        // The ship is only a live owner here. Exercise the actual deck from
        // reservation through dispatch without simulating a second battle.
        var ship = engine.Entities.Create<BeeBlader>().Target;
        ship.Alive = true;
        engine.Camera.SetOrigin(256, 217, false);
        var deck = engine.Entities.Create<BeeBladerDeck>().Target;
        deck.Launch(ship, (256, 392));
        Assert.True(deck.Spawning);
        Assert.False(deck.Visible);
        engine.spawnedEntities.Remove(deck);
        FinishSpawn(deck);
        void Step()
        {
            deck.PreThink();
            deck.DoFrame();
            deck.PostThink();
        }
        Step();
        Assert.False(deck.Visible);
        Assert.Equal(1, deck.Health.Floor());
        Step();
        Assert.True(deck.Visible); // y = 303 relative to the scroll origin.
        engine.Camera.SetOrigin(256, 216, false);
        var before = deck.Origin;
        Step();
        Assert.False(deck.Visible); // y = 304 is outside $82:808F.
        Assert.True(deck.Origin.Y > before.Y);
        Assert.False(deck.MarkedToRemove);
        var rider = Target();
        rider.Origin = (256, 352);
        rider.Origin += (0, deck.Origin.Y.Floor() - 24 - rider.Hitbox.Bottom.Floor());
        var previousY = rider.Origin.Y;
        for (int i = 0; i < 4; i++)
            Step();
        Assert.False(deck.Visible);
        Assert.True(rider.Origin.Y > previousY);
        Assert.Equal(deck.Origin.Y.Floor() - 24, rider.Hitbox.Bottom.Floor());
        engine.Camera.SetOrigin(256, 384, false);
        Step();
        Assert.True(deck.Visible);
    }

    [Fact]
    public void IntroFallingRoadHidesBeforeItsWiderRetirementBoundary()
    {
        PrepareEventSpawning();
        var type = typeof(HighwayCollapse);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        engine.Camera.SetOrigin(256, 256, false);
        var road = engine.Entities.Create<HighwayCollapse>().Target;
        // With both neighbors absent, the joined center releases without X.
        road.Section = HighwayCollapseSection.Center;
        road.Origin = (256, 367);
        road.Spawn();
        engine.spawnedEntities.Remove(road);
        FinishSpawn(road);
        void Step()
        {
            road.PreThink();
            road.DoFrame();
            road.PostThink();
        }
        Step();
        Assert.False(road.Visible);
        Step();
        Assert.True(road.Motion!.Falling);
        Assert.True(road.Visible); // y = 239.
        engine.Camera.SetOrigin(256, 255, false);
        Step();
        Assert.False(road.Visible); // y = 240, still inside $82:806E.
        Assert.False(road.MarkedToRemove);
        Assert.Equal(-48, road.Motion.Upward);
        engine.Camera.SetOrigin(256, 256, false);
        Step();
        Assert.True(road.Visible);
        Assert.Equal(-96, road.Motion.Upward);
        engine.Camera.SetOrigin(256, 208, false);
        Step();
        Assert.True(road.MarkedToRemove);
    }
}
