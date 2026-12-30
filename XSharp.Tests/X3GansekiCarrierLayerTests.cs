using System.Security.Cryptography;
using Moq;
using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3GansekiCarrierLayerTests
{
    private readonly record struct Sample(int Age, int SupportPose, int CargoX, int CargoY, int Payload, int Body, string MaskSha256);

    private static Sample[] LoadSamples(bool rock, bool right)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "b179-carrier-overlap.csv");
        return File.ReadLines(path).Skip(1).Select(line => line.Split(','))
            .Where(row => row[0] == (rock ? "7" : "0") && row[1] == (right ? "1" : "0"))
            .Select(row => new Sample(int.Parse(row[2]), int.Parse(row[3]), int.Parse(row[4]), int.Parse(row[5]),
                int.Parse(row[6]), int.Parse(row[7]), row[8])).ToArray();
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, true, false)]
    [InlineData(true, false, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, true)]
    [InlineData(false, true, false)]
    [InlineData(false, false, true)]
    [InlineData(false, false, false)]
    public void TheRearSupportStaysBehindTheCargoThroughRelease(bool rock, bool right, bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX3(rock ? 7 : 0, 0);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        for (int t = 0; t < 700 && game.Player is not { Alive: true }; t++)
            stage.Tick();

        // Event 1 in the mine and event 58 in the intro. Keep the target
        // fixed while the carrier decides when to release its payload.
        Vector marker = rock ? (896, 1840) : (5760, 584);
        game.NoCameraConstraints = game.Camera.NoConstraints = true;
        game.Camera.FocusOn = null!;
        game.Camera.LeftTop = marker - (128, 100);
        game.Player.Origin = marker + (right ? 76 : -76, 60);
        game.PrecacheEntityAssets<GansekiCarrier>();
        // The intro already has placed mines. Step only the children
        // that this carrier creates after the target is fixed.
        var earlierMines = game.Entities.OfType<GansekiMine>().ToHashSet();
        var earlierRocks = game.Entities.OfType<GansekiCarrierRock>().ToHashSet();
        var earlierExhaust = game.Entities.OfType<GansekiCarrierExhaust>().ToHashSet();
        var carrier = (GansekiCarrier)ContentEnemyRegistration.Create(
            game, GansekiCarrier.Data, (ushort)(rock ? 1 : 4), marker);
        if (!carrier.Spawning) carrier.Spawn();
        game.CompleteGameplaySpawns();

        int release = rock ? right ? 10 : 9 : 50;
        Sprite? cargo = null;
        GansekiCarrierAttachment? rear = null;
        GansekiCarrierExhaust? exhaust = null;
        var samples = LoadSamples(rock, right);
        int first = rock ? 2 : 6;
        Assert.Equal(Enumerable.Range(first - release, release + 31 - first), samples.Select(s => s.Age));
        for (int visit = 0; visit <= release + 30; visit++)
        {
            // The projectile consumes a release request one visit after
            // the cargo. The draw pass reads the parts after all updates.
            if (visit != 0)
            {
                if (rear != null) Step(rear);
                Step(carrier);
                game.CompleteGameplaySpawns();
            }
            cargo ??= rock ? game.Entities.OfType<GansekiCarrierRock>().SingleOrDefault(s => !earlierRocks.Contains(s))
                : game.Entities.OfType<GansekiMine>().SingleOrDefault(s => !earlierMines.Contains(s));
            rear ??= game.Entities.OfType<GansekiCarrierAttachment>().SingleOrDefault(s => s.Owner.Target == carrier);
            exhaust ??= game.Entities.OfType<GansekiCarrierExhaust>().SingleOrDefault(s => !earlierExhaust.Contains(s));
            if (cargo != null) Step(cargo);
            if (exhaust != null) Step(exhaust);
            if (visit < first)
            {
                Assert.False(rear is { Visible: true } && cargo is { Visible: true } &&
                    exhaust is { Visible: true } && carrier.Visible);
                continue;
            }

            var sample = samples[visit - first];
            Assert.True(carrier.Visible);
            Assert.True(rear is { Visible: true });
            Assert.True(cargo is { Visible: true });
            Assert.True(exhaust is { Visible: true });
            Assert.Equal(sample.SupportPose, rear.CurrentAnimation.CurrentFrame);
            Assert.Equal((sample.CargoX, sample.CargoY), (cargo.PixelOrigin.X.Floor(), cargo.PixelOrigin.Y.Floor()));
            Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, carrier.Direction);
            Assert.Equal(carrier.Direction, rear.Direction);
            if (!rock) Assert.Equal(right && sample.Age >= 0 ? Direction.RIGHT : Direction.LEFT, cargo.Direction);
            CheckOverlap(game, [rear, exhaust, cargo, carrier], rock, right, sample);
        }
    }

    private static void Step(Sprite actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    private static ITexture Texture(Sprite actor) =>
        actor.SpriteSheet.GetFrameSequence(actor.CurrentAnimation.FrameSequenceName)[actor.CurrentAnimation.CurrentFrame].Texture;

    private static void CheckOverlap(BaseEngine game, Sprite[] parts, bool rock, bool right, Sample sample)
    {
        var queue = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        game.ObserveMovieDrawQueues(queue);
        Assert.Equal(parts, parts.OrderBy(s => queue[s].Order));
        Assert.Equal(new byte?[] { 8, 6, 6, 4 }, parts.Select(s => s.ReleasedQueue));
        Assert.All(parts, s => Assert.Equal((byte)2, s.OriginalObjectPriority));
        var mock = Mock.Get(game);
        mock.Invocations.Clear();
        game.DrawWorldActors(parts[^1].ObjectPlane);
        var art = parts.Select(Texture).ToArray();
        var draws = mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite) &&
            art.Contains(i.Arguments[0])).ToArray();
        Assert.Equal(art, draws.Select(c => (ITexture)c.Arguments[0]));
        var rear = X2IndexedActorPlane.Compose(game, draws[0]);
        var cargo = X2IndexedActorPlane.Compose(game, draws[2]);
        var body = X2IndexedActorPlane.Compose(game, draws[3]);
        var all = X2IndexedActorPlane.Compose(game, draws);
        var winners = new byte[all.Length];
        int payload = 0, cover = 0;
        for (int i = 0; i < all.Length; i++)
        {
            if (rear[i] == 0 || cargo[i] == 0) continue;
            Assert.Equal(body[i] != 0 ? body[i] : cargo[i], all[i]);
            winners[i] = body[i] == 0 ? (byte)1 : (byte)2;
            if (body[i] != 0) cover++;
            else payload++;
        }
        Assert.Equal((sample.Payload, sample.Body), (payload, cover));
        Assert.Equal(sample.MaskSha256, Convert.ToHexStringLower(SHA256.HashData(winners)));
        if (sample.Age != -1) return;
        var (x, color, back) = (rock, right) switch
        {
            (true, true) => (133, 5, 15),
            (true, false) => (108, 8, 15),
            (false, true) => (101, 2, 15),
            _ => (150, 1, 14)
        };
        int witness = 100 * 256 + x;
        Assert.Equal(parts[0].Palette.GetColor(back).ToBgra(), rear[witness]);
        Assert.Equal(parts[2].Palette.GetColor(color).ToBgra(), all[witness]);
        Assert.NotEqual(rear[witness], all[witness]);
    }
}
