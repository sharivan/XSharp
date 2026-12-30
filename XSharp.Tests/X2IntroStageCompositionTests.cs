using System.Security.Cryptography;
using Moq;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2IntroStageCompositionTests
{
    // test_x2_intro_composition.py packs indexed 64x80 windows for
    // all sixteen loadouts, in ArmorParts order. X stays at (32, 48).
    private static readonly Dictionary<int, string> Rider = new()
    {
        [104] = "5626B4FF4A04F4152872EDD862B1C7DE28173917EDC015D1E1CEA6A50562A5C1",
        [106] = "507868B1638F8C77D70BB1FEBCDC75F0FA7CC81AF4014B41D00889A9D6D73E75",
        [105] = "4AB811F29C5B8325C797320DD8B0909222717354FAEFDFAF6206C1BA8AAB4D7E",
        [23] = "B482996C2EF842D7457F9C747D1A3C55BE1BDD4758B2E4F3DF90049A35AEE774",
        [24] = "AAE491E1BFF509DC872C94EC316C746A9F75D5F109133A7ECA060A77F069F94F",
        [25] = "D7667EDEB5CB1B75A6E9C4378AAB121820723894F8FB37FF5ADCDE08CFD2C6BF",
        [0] = "4D39D283AEE78364FBC8A37179650DA1DB52B525AB15370C561BFD2551E745F0",
    };

    [Fact]
    public void BothPassesKeepGreenBehindTheBikeAndXKeepsTheSameEquipmentUntilRelease()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(0, 0);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        game.EquipArmor(ArmorLoadout.FromParts((ArmorParts)15, OriginalGame.X2));
        var seen = new HashSet<int>();
        var overlaps = new HashSet<int>();
        var counts = new Dictionary<int, int>();
        var errors = new List<string>();
        bool released = false;
        for (int i = 0; i < 1100; i++)
        {
            stage.Tick();
            var x = game.Player;
            if (x?.Alive != true) continue;
            var ride = game.Entities.OfType<X2ActorDispatcher>().FirstOrDefault(a => a.Ride != null)?.Ride;
            if (ride == null || !Rider.ContainsKey(ride.Pose)) continue;
            if (ride.State == X2IntroControl.Phase.Done)
            {
                Assert.Null(x.X2ScenePresentation);
                Assert.Null(game.SelectPlayerPoseEffect(x));
                Assert.Equal(4, PlayerLayers(game, Draw(game)).Length);
                released = true;
                break;
            }

            int image = ride.Pose;
            Assert.Equal(new Player.X2SceneImage((byte)image, (byte)ride.AnimationTicks), x.X2ScenePresentation);
            counts[image] = counts.GetValueOrDefault(image) + 1;
            int where = x.PixelOrigin.X.Floor();
            if (where is 2012 or 2060 or 2108 or 2156 or 2540 or 2588 or 2636 or 2684 or 2732 or 2780)
                CheckOverlap(game, where, overlaps, errors);
            if (where >= 1100 && seen.Add(image))
                CheckGear(game, image, errors);
        }

        Assert.True(released);
        Assert.Equal(new[] { 464, 8, 55, 4, 4, 35, 120 }, Rider.Keys.Select(image => counts[image]));
        Assert.Equal(10, overlaps.Count);
        Assert.Empty(errors);
    }

    private static IInvocation[] PlayerLayers(BaseEngine game, IInvocation[] calls) =>
        calls.Where(c => ReferenceEquals(c.Arguments[1], game.Player.Palette)).ToArray();

    private static void CheckOverlap(BaseEngine game, int where, HashSet<int> samples, List<string> errors)
    {
        var bikes = game.Entities.OfType<X2IntroBike>().Where(b => b.Alive && b.Visible && !b.MarkedToRemove);
        var own = Assert.Single(bikes, b => b.Role == X2IntroBike.Actor.Rider);
        var green = Assert.Single(bikes, b => b.Role == X2IntroBike.Actor.Partner);
        var calls = Draw(game);
        IInvocation Part(X2IntroBike b) => Assert.Single(calls, c =>
            ReferenceEquals(c.Arguments[0], b.SpriteSheet.GetFrameSequence("Original")[b.Pose].Texture));
        var front = PlayerLayers(game, calls);
        var rear = Part(green);
        var hull = Part(own);
        var ordered = calls.Where(c => c == rear || c == hull || front.Contains(c)).ToArray();
        var expected = X2IndexedActorPlane.Compose(game, [rear, hull, .. front]);
        var actual = X2IndexedActorPlane.Compose(game, ordered);
        Assert.Equal(4, front.Length);
        Assert.True(X2IndexedActorPlane.Compose(game, rear).Zip(X2IndexedActorPlane.Compose(game, [hull, .. front]))
            .Any(p => p.First != 0 && p.Second != 0 && p.First != p.Second));
        if (ordered[0] != rear || ordered[1] != hull || !actual.SequenceEqual(expected))
            errors.Add($"Rider order at X={where} differs from the first opaque object.");
        samples.Add(where);
    }

    private static void CheckGear(BaseEngine game, int image, List<string> errors)
    {
        var x = game.Player;
        var strip = new byte[16 * 64 * 80];
        int left = (x.PixelOrigin.X - game.Camera.Left).Floor() - 32;
        int top = (x.PixelOrigin.Y - game.Camera.Top).Floor() - 48;
        for (int mask = 0; mask < 16; mask++)
        {
            game.EquipArmor(ArmorLoadout.FromParts((ArmorParts)mask, OriginalGame.X2));
            var indices = new byte[256 * 224];
            X2IndexedActorPlane.Compose(game, PlayerLayers(game, Draw(game)), indices);
            for (int y = 0; y < 80; y++)
                Array.Copy(indices, (top + y) * 256 + left, strip, (mask * 80 + y) * 64, 64);
        }
        if (Convert.ToHexString(SHA256.HashData(strip)) != Rider[image])
            errors.Add($"Rider image {image} differs from X2 equipment.");
    }

    private static IInvocation[] Draw(BaseEngine game)
    {
        var mock = Mock.Get(game);
        mock.Invocations.Clear();
        game.DrawWorldActors(0);
        game.DrawWorldActors(1);
        return mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
    }
}
