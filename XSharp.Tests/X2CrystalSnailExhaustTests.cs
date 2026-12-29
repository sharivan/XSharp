using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Snail = XSharp.Bosses.X2.CrystalSnailControl;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void CrystalSnailReleasesExhaustBeforeClippingTheShell(bool right, bool limited)
    {
        PrepareX2CameraPool(limited);
        X2EncounterTerrain("06", new Box(5376, 512, 256, 256));
        engine.Camera.LeftTop = (5376, 512);
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<CrystalSnail>(CrystalSnailAtlas.Sheet, "Body", 52);
        Get<List<SpriteSheet>>("spriteSheets").Last().AddFrameSquence("Shot")
            .AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX);
        Get<Dictionary<string, int>>("precachedPalettesByName")[CrystalSnailAtlas.Sheet] = 0;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(CrystalSnailShot).AssemblyQualifiedName!] =
            new(typeof(CrystalSnailShot)) { Called = true };
        var boss = engine.Entities.Create<CrystalSnail>().Target;
        boss.Spawn();
        engine.CompleteGameplaySpawns();
        var sync = typeof(CrystalSnail).GetMethod("SyncBody", BindingFlags.NonPublic | BindingFlags.Instance)!
            .CreateDelegate<Action>(boss);
        var post = typeof(CrystalSnailShot).GetMethod("Handle", BindingFlags.NonPublic | BindingFlags.Static)!
            .CreateDelegate<Action<CrystalSnail, Snail.Output>>();
        var body = boss.Control;
        CollisionData Material(int x, int y) => engine.World.ForegroundLayout
            .GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;
        void SetBody(string name, object value) => typeof(Snail).GetProperty(name)!.SetValue(body, value);
        void Visit(bool dive, bool clipped, int high = 546)
        {
            // Enter a movement step with the original arena, speeds and
            // fractions. The ceiling and side probes share the small pass.
            int x = dive ? right ? 5601 : 5406 : right ? 5424 : 5584;
            int y = dive ? 670 : clipped ? high : 677;
            short dx = (short)(dive ? right ? 850 : -850 : 0);
            short up = (short)(dive ? -568 : 1024);
            var before = new Snail.Motion((x << 8) + (dive ? right ? 76 : 180 : 0) - dx,
                (y << 8) + (dive ? 28 : 76) + up, dx, up);
            SetBody(nameof(Snail.State), dive ? Snail.Phase.Dive : Snail.Phase.Rise);
            SetBody(nameof(Snail.Step), dive ? 5 : 3);
            SetBody(nameof(Snail.Timer), 10);
            SetBody(nameof(Snail.Angle), dive ? 164 : 504);
            SetBody(nameof(Snail.SpinRate), dive ? 0x1818 : 0);
            SetBody(nameof(Snail.Right), right);
            SetBody(nameof(Snail.ShellAnimation), true);
            SetBody(nameof(Snail.Animation), 1);
            var action = body.Advance(new(5400, 687, 2, Corrected: before), () => 0);
            Assert.True(action.Requests.HasFlag(Snail.Request.ShellTrail));
            Assert.Equal((x, y), (body.Position.X >> 8, body.Position.Y >> 8));
            var resolved = CrystalSnailTerrain.Resolve(body, before, Material);
            body.ApplyTerrain(resolved.Corrected);
            sync();
            Assert.Equal((dive ? right ? 5597 : 5410 : x, dive || !clipped ? y : 550),
                (body.Position.X >> 8, body.Position.Y >> 8));
            post(boss, action);
            engine.CompleteGameplaySpawns();
            var trail = Assert.Single(engine.Entities.OfType<CrystalSnailShot>(), e => !e.MarkedToRemove);
            Assert.False(trail.Visible);
            Assert.Equal(42, trail.CurrentAnimation.CurrentFrame);
            Assert.Equal(new Vector(x, y), trail.PixelOrigin);
            var start = trail.Origin;
            int vx = (right ? 1 : -1) * (dive ? -425 : 99);
            int vy = dive ? -284 : 501;
            for (int n = 1; n <= 9; n++)
            {
                trail.PreThink();
                trail.DoFrame();
                trail.PostThink();
                if (n == 9)
                {
                    Assert.True(trail.MarkedToRemove || !trail.Alive);
                    break;
                }
                Assert.True(trail.Visible);
                Assert.Equal((vx * n, vy * n),
                    ((trail.Origin.X - start.X).RawValue >> 8, (trail.Origin.Y - start.Y).RawValue >> 8));
                Assert.Equal(n switch { 1 => 42, 2 or 3 => 43, 4 or 5 => 46, _ => 47 },
                    trail.CurrentAnimation.CurrentFrame);
                var drawn = new Dictionary<Sprite, BaseEngine.MovieDraw>();
                engine.ObserveMovieDrawQueues(drawn);
                Assert.Equal((byte)2, boss.ReleasedQueue);
                Assert.Equal((byte)6, trail.ReleasedQueue);
                Assert.Equal(drawn[boss].Layer, drawn[trail].Layer);
                Assert.True(drawn[boss].Order > drawn[trail].Order);
            }
            if (trail.MarkedToRemove) FinishRemoval(trail);
        }

        Visit(false, true);
        Visit(false, true, 549);
        Visit(true, true);
        Visit(false, false);
    }
}
