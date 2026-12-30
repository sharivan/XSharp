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
    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void TheRearSupportStaysBehindTheCargoThroughRelease(bool rock, bool right)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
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
        int first = -1, samples = 0;
        for (int visit = 0; visit <= release + 12; visit++)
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
            if (rear is not { Visible: true } || cargo is not { Visible: true } ||
                exhaust is not { Visible: true } || !carrier.Visible) continue;

            if (first < 0) first = visit;
            int age = visit - release;
            if (visit != first && age is not (-1 or 0 or 1 or 6 or 12)) continue;
            Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, carrier.Direction);
            Assert.Equal(carrier.Direction, rear.Direction);
            if (!rock) Assert.Equal(right && age >= 0 ? Direction.RIGHT : Direction.LEFT, cargo.Direction);
            CheckOverlap(game, [rear, exhaust, cargo, carrier], rock, right, age);
            samples++;
        }
        Assert.InRange(first, 0, release - 2);
        Assert.Equal(6, samples);
    }

    private static void Step(Sprite actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    private static ITexture Texture(Sprite actor) =>
        actor.SpriteSheet.GetFrameSequence(actor.CurrentAnimation.FrameSequenceName)[actor.CurrentAnimation.CurrentFrame].Texture;

    private static void CheckOverlap(BaseEngine game, Sprite[] parts, bool rock, bool right, int age)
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
        int payload = 0, cover = 0;
        for (int i = 0; i < all.Length; i++)
        {
            if (rear[i] == 0 || cargo[i] == 0) continue;
            Assert.Equal(body[i] != 0 ? body[i] : cargo[i], all[i]);
            if (body[i] != 0) cover++;
            else payload++;
        }
        if (age < -1) return;
        var expected = (rock, age) switch
        {
            (true, <= 1) => (324, 24),
            (true, 6) => (201, 11),
            (false, -1) when right => (221, 88),
            (false, -1 or 0) => (223, 88),
            (false, 1) => (right ? 245 : 248, 88),
            (false, 6) => (246, right ? 8 : 10),
            (false, 12) when !right => (8, 0),
            _ => (0, 0)
        };
        Assert.Equal(expected, (payload, cover));
        if (age != -1) return;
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
