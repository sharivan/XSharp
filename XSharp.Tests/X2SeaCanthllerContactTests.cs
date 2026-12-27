using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SeaCanthller SeaCanthllerAtFirstGate(bool release = false)
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(SeaCanthller));
        PrepareSlidameDestruction();
        PrepareBusterSheet();
        var sounds = Get<Dictionary<string, int>>("precachedSoundsByName");
        sounds["Enemy Helmet Hit"] = sounds["Small Hit"] = sounds["X Regular Shot"] = 0;
        engine.PlayerProfile = PlayerProfile.X2;
        engine.PlayerBuster = BusterProfile.X2;
        var player = Target();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        typeof(Player).GetField("state", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, PlayerState.FALL);
        player.Direction = Direction.RIGHT;
        player.Origin = (313, 239);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((241, 192), false);
        var body = engine.Entities.Create<SeaCanthller>(new { Origin = new Vector(384, 192) }).Target;
        body.Spawn();
        body.CreateResources();
        engine.CompleteGameplaySpawns();
        var route = body.ActiveEncounter!.Route;
        StepCrystalRoom(body, 2);
        var expected = release ? SeaCanthllerRoute.PlayerRequest.Release : SeaCanthllerRoute.PlayerRequest.Wait;
        for (int i = 0; i < 300; i++)
        {
            var update = route.Advance(313, i, () => 15, false);
            if (update.Player != expected) continue;
            body.Origin = route.Origin;
            return body;
        }
        throw new InvalidOperationException("Sea Canthller did not reach the first gate.");
    }

    private BusterLemon SeaCanthllerShot(Vector at)
    {
        var shot = engine.Entities.Create<BusterLemon>(new { Origin = at, Shooter = engine.Player }).Target;
        shot.SpawnBasicShot();
        engine.CompleteGameplaySpawns();
        Assert.Equal(at, shot.Origin);
        Assert.Equal(2, shot.X2OriginalState!.Value.Routine);
        return shot;
    }

    [Theory]
    [InlineData(-39, 0, false)]
    [InlineData(-38, 0, true)]
    [InlineData(52, 0, true)]
    [InlineData(53, 0, false)]
    [InlineData(0, -19, false)]
    [InlineData(0, -18, true)]
    [InlineData(0, 16, true)]
    [InlineData(0, 17, false)]
    public void SeaCanthllerInvisibleHullReflectsAtTheInclusiveEdgesOfItsOwnDescriptor(int x, int y, bool reflected)
    {
        // $07:D82B, $06:CB2C. The four-pixel pellet is centered at the sampled point.
        var body = SeaCanthllerAtFirstGate();
        var before = body.PixelOrigin;
        var shot = SeaCanthllerShot(before + (x, y));
        StepCrystalRoom(body);
        Assert.Equal(before, body.PixelOrigin);
        Assert.Equal(reflected ? 4 : 2, shot.X2OriginalState!.Value.Routine);
        Assert.Equal(6, body.Health.Floor());
        Assert.False(body.Visible);
    }

    [Theory]
    [InlineData(0, 45, -2)]
    [InlineData(1, 24, 11)]
    [InlineData(2, -1, -12)]
    [InlineData(3, -26, -17)]
    [InlineData(4, -32, -1)]
    public void SeaCanthllerRetainedPieceStaysBrokenWhileItsParentReflectsFreshShots(int subtype, int dx, int dy)
    {
        var body = SeaCanthllerAtFirstGate(release: true);
        var piece = engine.Entities.OfType<SeaCanthllerPart>().Single(p => p.Part == subtype);
        StepCrystalRoom(piece);
        Assert.Equal(body.PixelOrigin + (dx, dy), piece.Hitbox.RoundOriginToFloor().Center);
        piece.Health = 0;
        Assert.Equal(5, body.Health.Floor());
        Assert.True(piece.IgnoreShots);
        var shot = SeaCanthllerShot(body.PixelOrigin + (dx, dy));
        StepCrystalRoom(body);
        StepCrystalRoom(piece);
        Assert.Equal(4, shot.X2OriginalState!.Value.Routine);
        Assert.True(piece.Visible && piece.Alive && !piece.MarkedToRemove);
        Assert.Equal(0, piece.Health.Floor());
        Assert.Equal(5, body.Health.Floor());
        Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
    }

    [Fact]
    public void SeaCanthllerExposedPartChangesRowsOnGateReleaseAndStopsWithItsParent()
    {
        var body = SeaCanthllerAtFirstGate();
        var piece = engine.Entities.OfType<SeaCanthllerPart>().Single(p => p.Part == 0);
        // Outside the hull but inside the rightmost living piece.
        var shot = SeaCanthllerShot(body.PixelOrigin + (55, -2));
        StepCrystalRoom(body);
        Assert.Equal(2, shot.X2OriginalState!.Value.Routine);
        StepCrystalRoom(piece);
        Assert.Equal(4, shot.X2OriginalState!.Value.Routine);
        Assert.Equal(12, piece.Health.Floor());

        var route = body.ActiveEncounter!.Route;
        for (int i = 0; i < 230; i++)
            if (route.Advance(313, i, () => 15, false).Player == SeaCanthllerRoute.PlayerRequest.Release)
                break;
        body.Origin = route.Origin;
        var next = SeaCanthllerShot(body.PixelOrigin + (55, -2));
        StepCrystalRoom(piece);
        Assert.Equal(8, next.X2OriginalState!.Value.Routine);
        Assert.Equal(9, piece.Health.Floor());

        var final = SeaCanthllerShot(body.PixelOrigin);
        body.Health = 0;
        StepCrystalRoom(body);
        StepCrystalRoom(piece);
        Assert.True(body.IgnoreShots && piece.IgnoreShots);
        Assert.Equal(2, final.X2OriginalState!.Value.Routine);
    }
}
