using System.Security.Cryptography;
using Moq;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaLayerTests
{
    private static Keys WallRoute(int t, int shift)
    {
        // $09CC starts at 162 after the 49 held displays. Only the
        // directions and jumps move forward on the early-wall route.
        int pad = t + shift;
        var input = t < (shift == 49 ? 136 : 185) ? Keys.SHOT : Keys.NONE;
        if (pad <= 171) input |= Keys.LEFT;
        if (pad is >= 176 and <= 186) input |= Keys.RIGHT;
        if (pad is >= 146 and <= 165 or >= 170 and <= 201) input |= Keys.JUMP;
        return input;
    }

    private static DopplerSigma CapturedFight(PackagedStage stage, int health, int index = 1)
    {
        var game = stage.Game;
        var body = Enter(stage, true, Read<Projection>("layers").AscentRow, out _);
        // Import the combat boundary once. Enter shortens Cap's fight,
        // which changes the RNG, room clocks and the unused projectile slots.
        game.RNG.UpdateSeed(12724);
        body.Battle.PrepareKaiser(index);
        var player = game.Player;
        player.AlignX3LogicClock(162);
        player.AlignX3TaskClock(91);
        player.Origin = (1856 + 13 / 256.0, 2735 + 175 / 256.0);
        player.Invincible = false;
        player.Health = health;
        return body;
    }

    private static void PreviousSlot(BaseEngine game, byte queue, int fx, int fy)
    {
        var pool = SnesObjectPoolController.X3EnemyProjectiles(game).Pool;
        Assert.True(pool.TryAllocate(5000, out var slot));
        Assert.Equal(0x1358, slot.Address);
        pool.WriteRetainedByte(5000, 0x12, queue);
        pool.Release(5000, (fx / 256.0, fy / 256.0));
    }

    private static (int X, int Y) Raw(Vector value) => (value.X.RawValue >> 8, value.Y.RawValue >> 8);

    [FinalRoom]
    [InlineData(0, 1897, 2567, 8)]
    [InlineData(1, 1889, 2583, 4)]
    [InlineData(1, 1889, 2583, 6)]
    [InlineData(2, 1993, 2563, 0)]
    [InlineData(3, 1993, 2579, 2)]
    public void PeriodicMissilePreservesOldSlotFractionsAndQueue(int index, int x, int y, byte queue)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var body = CapturedFight(stage, 16, index);
        PreviousSlot(game, queue, 120, 204);
        for (int t = 1; t <= 95; t++) stage.Tick(WallRoute(t, 49));
        var shot = Assert.Single(game.Entities.OfType<DopplerSigmaShot>(), s => s.Alive && s.Kind == 6);
        Assert.False(shot.Visible);
        Assert.Equal(0x1358, shot.CameraEventSlotAddress);
        Assert.Equal((x * 256 + 120, y * 256 + 204), Raw(shot.Origin));
        Assert.Equal((byte?)queue, shot.ReleasedQueue);
        Assert.Equal(queue <= 6, shot.Priority > body.Priority);
        int vx = index < 2 ? -512 : 512;
        Assert.Equal((vx, 0), Raw(shot.Velocity));
        stage.Tick(WallRoute(96, 49));
        Assert.Equal((x * 256 + 120 + vx, y * 256 + 204), Raw(shot.Origin));
        Assert.True(shot.Visible);
    }

    [FinalRoom]
    [InlineData(49, 3, 149, true)]
    [InlineData(49, 16, 149, true)]
    [InlineData(0, 3, 174, true)]
    [InlineData(0, 16, 174, false)]
    [InlineData(20, 3, 0, true)]
    public void PeriodicMissileTurnsOnTerrainAndSubmitsTheImpact(int shift, int hp, int hit, bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var body = CapturedFight(stage, hp);
        // $1358 last belonged to Cap's $2C/02, which used queue 4.
        if (slots) PreviousSlot(game, 4, 0, 0);
        var player = game.Player;
        int last = hit == 0 ? 190 : hit + (hp == 3 ? 30 : 0);
        DopplerSigmaShot? shot = null;
        for (int t = 1; t <= last + 1; t++)
        {
            if (t < 94) stage.Tick(WallRoute(t, shift));
            else stage.TickAndRender(WallRoute(t, shift));
            bool damaged = hit != 0 && t >= hit;
            Assert.Equal((t, damaged ? System.Math.Max(hp - 8, 0) : hp), (t, player.Health.Floor()));
            Assert.Equal(shift == 20 && t >= 190 ? 30 : 32, body.Health.Floor());
            if (damaged && hp == 16)
            {
                Assert.Equal(t > hit, player.TakingDamage);
                Assert.Equal(t > hit ? (138, -512) : shift == 49 ? (0, 45) : (-256, 0), Raw(player.Velocity));
            }
            if (t < 94) continue;
            if (t == 94)
            {
                Assert.Equal(0, player.X3LogicCounter);
                shot = Assert.Single(game.Entities.OfType<DopplerSigmaShot>(), s => s.Spawning && s.Kind == 6);
                Assert.Equal((1945 * 256, 2623 * 256), Raw(shot.Origin));
                continue;
            }
            Assert.NotNull(shot);
            if (damaged)
            {
                var flash = Assert.Single(game.Entities.OfType<X3SmallExplosionEffect>(), e => e.Alive);
                Assert.Equal(shift == 49 ? new Vector(1819, 2612) : new Vector(1812, 2663), flash.PixelOrigin);
                Assert.Equal(t <= last ? 0 : 1, flash.CurrentAnimation.CurrentFrame);
                Assert.Equal((byte?)0, flash.ReleasedQueue);
                if (t <= last) Assert.True(flash.Priority > shot.Priority);
            }
            if (t > last && hit != 0)
            {
                Assert.False(shot.Alive);
                continue;
            }
            Assert.True(shot.Alive);
            Assert.Equal(t >= 96, shot.Visible);
            Assert.Equal((byte?)4, shot.ReleasedQueue);
            Assert.True(shot.Priority > body.Priority);
            int u = hit == 0 ? t : System.Math.Min(t, hit);
            int vx = shift == 49 ? 124 : 0;
            int vy = shift == 49 ? 496 : 512;
            var position = u < 134 ? ((1889 - 2 * (u - 95)) * 256, 2583 * 256)
                : (1812 * 256 + (u - 134) * vx, 2583 * 256 + (u - 134) * vy);
            Assert.Equal((t, position), (t, Raw(shot.Origin)));
            Assert.Equal(u < 134 ? (-512, 0) : (vx, vy), Raw(shot.Velocity));
            if (t < 96) continue;
            Assert.Equal(29, shot.CurrentAnimation.CurrentFrame);
            var texture = shot.SpriteSheet.GetFrameSequence("Original")[29].Texture;
            var draw = Assert.Single(Mock.Get(game).Invocations, c =>
                c.Method.Name == nameof(BaseEngine.RenderSprite) && ReferenceEquals(texture, c.Arguments[0]));
            var plane = new byte[256 * 224];
            X2IndexedActorPlane.Compose(game, [draw], plane);
            Assert.Equal(188, plane.Count(i => i != 0));
        }
    }

    [FinalRoom]
    [InlineData(true)]
    [InlineData(false)]
    public void AnImpactOnlyWaitsForTheDyingPlayer(bool lethal)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        CapturedFight(stage, 16);
        if (lethal) game.Player.Die();
        game.EmitX3SmallExplosion((1819, 2612));
        // This test requests its effect between frames. The first Tick is already the next visit.
        for (int t = 1; t <= (lethal ? 31 : 3); t++)
        {
            stage.Tick();
            var flash = Assert.Single(game.Entities.OfType<X3SmallExplosionEffect>(), e => e.Alive);
            Assert.Equal((t, lethal ? System.Math.Max(0, t - 30) : t), (t, (int)flash.CurrentAnimation.CurrentFrame));
        }
    }

    [FinalRoom]
    [InlineData(false)]
    [InlineData(true)]
    public void FourSteeringShotsKeepTheirOwnSlotRecords(bool oneQueue)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var body = CapturedFight(stage, 16, 0);
        game.RNG.UpdateSeed(0);
        game.Player.AlignX3LogicClock(59);
        game.Player.Invincible = true;
        for (int i = 1; i <= 236; i++) stage.Tick();
        var pool = SnesObjectPoolController.X3EnemyProjectiles(game).Pool;
        for (int i = 0; i < 4; i++)
        {
            Assert.True(pool.TryAllocate(5000 + i, out var slot));
            Assert.Equal(0x13D8 + i * 64, slot.Address);
            pool.WriteRetainedByte(5000 + i, 0x12, (byte)(oneQueue ? 4 : 2 + 2 * i));
        }
        for (int i = 0; i < 4; i++) pool.Release(5000 + i, ((120 + i) / 256.0, (204 + i) / 256.0));
        for (int t = 237; t <= 239; t++)
        {
            stage.Tick();
            var burst = game.Entities.OfType<DopplerSigmaShot>().Where(s => (s.Alive || s.Spawning) && s.Kind == 8)
                .OrderBy(s => s.CameraEventSlotAddress).ToArray();
            Assert.Equal(4, burst.Length);
            for (int i = 0; i < 4; i++)
            {
                var shot = burst[i];
                Assert.Equal(0x13D8 + i * 64, shot.CameraEventSlotAddress);
                if (t == 237)
                {
                    Assert.Equal((1888 * 256 + 120 + i, 2688 * 256 + 204 + i), Raw(shot.Origin));
                    continue;
                }
                Assert.Equal((byte?)(oneQueue ? 4 : 2 + 2 * i), shot.ReleasedQueue);
                Assert.Equal(oneQueue || i < 3, shot.Priority > body.Priority);
                if (i > 0) Assert.True(burst[i - 1].Priority > shot.Priority);
                int x = (1912 - 8 * i) * 256 + 120 + i;
                int y = (i == 3 ? 2621 : 2624) * 256 + 204 + i;
                var (vx, vy) = i % 2 == 0 ? (228, -457) : (124, -496);
                Assert.Equal((vx, vy), Raw(shot.Velocity));
                Assert.Equal((x + (t - 238) * vx, y + (t - 238) * vy), Raw(shot.Origin));
                Assert.Equal(t == 239, shot.Visible);
            }
        }
    }

    [FinalRoom]
    [InlineData(false)]
    [InlineData(true)]
    public void LethalBusterLeavesASeparateImpactBeforeTheKaiserBursts(bool full)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var body = CapturedFight(stage, 3);
        PreviousSlot(game, 4, 0, 0);
        for (int t = 1; t < 190; t++) stage.Tick(WallRoute(t, 20));
        // Shorten HP for the real t190 Buster contact on the early route.
        body.Health = 1;
        stage.Tick(WallRoute(190, 20));
        Assert.True(body.Exploding);
        Assert.Equal(0, body.ExplodingFrameCounter);
        var shot = Assert.Single(game.Entities.OfType<DopplerSigmaShot>(), s => s.Alive && s.Kind == 6);
        var point = new Vector(1812, 2695);
        Assert.Equal(point, shot.Origin);
        Assert.True(shot.Visible);
        var pool = SnesObjectPoolController.GetOrCreate(game, 0x1818, 32, 40).Pool;
        if (full)
        {
            int i = 5000;
            while (pool.HasFree) Assert.True(pool.TryAllocate(i++, out _));
        }
        Assert.Equal(0, game.Player.Layer);
        for (int t = 191; t <= 213; t++)
        {
            stage.TickAndRender(Keys.NONE);
            Assert.Equal(t == 191, shot.Alive);
            if (shot.Alive)
            {
                Assert.Equal(point, shot.Origin);
                Assert.False(shot.Visible);
            }
            var effects = game.Entities.OfType<X3SmallExplosionEffect>().Where(e => e.Alive && !e.MarkedToRemove).ToArray();
            if (full || t == 213)
            {
                Assert.Empty(effects);
                continue;
            }
            var flash = Assert.Single(effects);
            Assert.Equal(point, flash.PixelOrigin);
            Assert.Equal(t - 191, flash.CurrentAnimation.CurrentFrame);
            Assert.Equal(0, flash.Layer);
            var draw = flash.SpriteSheet.GetFrameSequence(flash.CurrentAnimation.FrameSequenceName)
                [flash.CurrentAnimation.CurrentFrame].Texture;
            Assert.Single(Mock.Get(game).Invocations, c =>
                c.Method.Name == nameof(BaseEngine.RenderSprite) && ReferenceEquals(draw, c.Arguments[0]));
        }
    }

    [FinalRoom]
    [InlineData(true)]
    public void TheFourMissilesTurnThroughOppositeHeadingsAndHitTheFloor(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        CapturedFight(stage, 16, 0);
        game.RNG.UpdateSeed(0);
        var player = game.Player;
        player.AlignX3LogicClock(59);
        // The isolated CPU walker holds X here and omits the player pass.
        player.NoClip = player.Invincible = true;
        player.Origin = (1856, 2743);
        (int Tick, int X, int Y, int Pose)[] impacts =
        [
            (311, 472466, 703244, 34), (305, 477120, 703264, 30),
            (306, 474714, 703428, 32), (310, 471686, 703304, 33)
        ];
        int events = 0;
        for (int t = 1; t <= 312; t++)
        {
            stage.Tick();
            if (t < 239) continue;
            var shots = game.Entities.OfType<DopplerSigmaShot>().Where(s => s.Alive && s.Kind == 8)
                .OrderBy(s => s.CameraEventSlotAddress).ToArray();
            Assert.Equal(impacts.Count(impact => impact.Tick >= t), shots.Length);
            if (t == 240)
            {
                Assert.Equal(new[] { (307, -409), (0, -512), (307, -409), (228, -457) },
                    shots.Select(s => Raw(s.Velocity)));
                Assert.Equal(new[] { Direction.RIGHT, Direction.LEFT, Direction.RIGHT, Direction.RIGHT },
                    shots.Select(s => s.Direction));
            }
            if (t == 241)
                Assert.Equal(new[] { 33, 31, 33, 33 }, shots.Select(s => (int)s.CurrentAnimation.CurrentFrame));
            if (t == 256)
            {
                Assert.Equal(new[] { true, false, true, true }, shots.Select(s => s.CurrentAnimation.Flipped));
                Assert.Equal(new[] { Direction.RIGHT, Direction.LEFT, Direction.RIGHT, Direction.RIGHT },
                    shots.Select(s => s.Direction));
            }
            for (int i = 0; i < impacts.Length; i++)
            {
                var expected = impacts[i];
                if (expected.Tick != t) continue;
                var shot = Assert.Single(shots, s => s.CameraEventSlotAddress == 0x13D8 + i * 64);
                Assert.Equal((expected.X, expected.Y), Raw(shot.Origin));
                Assert.True(shot.Visible);
                Assert.True(shot.CurrentAnimation.Flipped);
                Assert.Equal(Direction.LEFT, shot.Direction);
                Assert.Equal(expected.Pose, shot.CurrentAnimation.CurrentFrame);
                var flash = Assert.Single(game.Entities.OfType<X3SmallExplosionEffect>(), e =>
                    e.Alive && e.CurrentAnimation.CurrentFrame == 0);
                Assert.Equal(shot.PixelOrigin, flash.PixelOrigin);
                events++;
            }
        }
        Assert.Equal(4, events);
    }

    private sealed record MissileRange(int First, int Last, string Indices);
    private sealed record MissileReference(string Missile, string Impact, MissileRange[] Windows);

    [FinalRoom]
    [InlineData(false)]
    [InlineData(true)]
    public void FirstMissileAndImpactMatchTheCapturedIndexedSubmissions(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        CapturedFight(stage, 3);
        if (slots) PreviousSlot(game, 4, 0, 0);
        var expected = Read<MissileReference>("missiles");
        for (int t = 1; t <= 95; t++) stage.Tick(WallRoute(t, 49));
        var shot = Assert.Single(game.Entities.OfType<DopplerSigmaShot>(), s => s.Alive && s.Kind == 6);
        var art = shot.SpriteSheet.GetFrameSequence("Original")[29].Texture;
        var sequence = game.GetSpriteSheetByName("X3DefeatEffects").GetFrameSequence("Explosion");
        var textures = Enumerable.Range(0, sequence.Count).Select(i => sequence[i].Texture).ToHashSet();
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int visit = 96;
        foreach (var span in expected.Windows)
        {
            Assert.Equal(visit, span.First);
            while (visit <= span.Last)
            {
                stage.TickAndRender(WallRoute(visit, 49));
                // Preserve submission order. Queue 0 (the impact) wins over
                // queue 4 (the missile) even with lower priority against BG1.
                var draws = Mock.Get(game).Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite) &&
                    (ReferenceEquals(c.Arguments[0], art) || textures.Contains(c.Arguments[0]))).ToArray();
                Assert.Equal(visit is >= 149 and < 180 ? 2 : 1, draws.Length);
                var pixels = new byte[256 * 224];
                for (int i = 0; i < draws.Length; i++)
                {
                    var draw = draws[i];
                    bool missile = visit < 180 && i == 0;
                    Assert.Equal(missile, ReferenceEquals(draw.Arguments[0], art));
                    var palette = Assert.IsAssignableFrom<Palette>(draw.Arguments[1]);
                    Assert.Equal(missile ? expected.Missile : expected.Impact, Row(palette, 0));
                    var plane = new byte[pixels.Length];
                    X2IndexedActorPlane.Compose(game, [draw], plane);
                    for (int p = 0; p < plane.Length; p++)
                        if (plane[p] != 0)
                            pixels[p] = (byte)((missile ? 192 : 160) + plane[p]);
                }
                if (visit == 149)
                {
                    Assert.Equal(208, pixels.Count(i => i is > 160 and < 176));
                    Assert.Equal(112, pixels.Count(i => i > 192));
                }
                hash.AppendData(pixels);
                visit++;
            }
            Assert.Equal(span.Indices, Convert.ToHexString(hash.GetHashAndReset()));
        }
        Assert.Equal(201, visit);
        stage.TickAndRender(Keys.NONE);
        Assert.DoesNotContain(Mock.Get(game).Invocations, c => c.Method.Name == nameof(BaseEngine.RenderSprite) &&
            (ReferenceEquals(c.Arguments[0], art) || textures.Contains(c.Arguments[0])));
    }
}
