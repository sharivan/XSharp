using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private LiftPlatform PrepareLiftPlatform(int route)
    {
        PrepareEventSpawning();
        var definition = LiftPlatform.Data;
        var sheet = new MemorySheet();
        var sequence = sheet.AddFrameSquence("Original");
        sequence.Hitbox = definition.Hitbox;
        foreach (var f in definition.Art.Frames)
            sequence.AddFrame(f.OriginX, f.OriginY, f.Left, f.Top, f.Width, f.Height, 1, sequence.Count == 0);
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")[definition.Key] = sheets.Count;
        sheets.Add(sheet);
        Get<Dictionary<string, int>>("precachedPalettesByName")[definition.Key] = 0;
        foreach (var type in new[] { typeof(LiftPlatform), typeof(LiftPlatform).Assembly.GetType("XSharp.Objects.X2.LiftPlatformThruster")! })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var platform = engine.Entities.Create<LiftPlatform>(new
        {
            Origin = new Vector(256, 256),
            Subtype = (ushort) route
        }).Target;
        platform.Spawn();
        FinishSpawn(platform);
        foreach (var helper in PlatformThrusters(platform))
            FinishSpawn(helper);
        return platform;
    }
    private Sprite[] PlatformThrusters(LiftPlatform platform)
    {
        return engine.Entities.OfType<Sprite>()
        .Where(e => e != platform && e.SpriteSheetName == LiftPlatform.Data.Key).OrderBy(e => e.Index).ToArray();
    }

    private static void TickPlatformSprite(Sprite sprite)
    {
        sprite.PreThink();
        sprite.DoFrame();
        sprite.PostThink();
    }
    [Theory]
    [InlineData(0, 0, 320, 14, false)]
    [InlineData(1, 384, 0, 16, false)]
    [InlineData(2, -384, 0, 16, true)]
    [InlineData(3, 0, 320, 14, false)]
    [InlineData(4, 0, -320, 12, false)]
    public void LiftPlatformKeepsNativeArrowMirroringForEveryInitialRoute(int route, int vx, int vy, int frame, bool mirrored)
    {
        var platform = PrepareLiftPlatform(route);
        for (int tick = 0; tick < 5; tick++)
        {
            var before = platform.Origin;
            platform.PreThink();
            platform.DoFrame();
            platform.PostThink();
            Assert.Equal(frame, platform.CurrentAnimation.CurrentFrame);
            Assert.Equal(mirrored, platform.MirrorAnimationFromDirection && platform.Direction != platform.DefaultDirection);
            Assert.False(platform.UpsideDown);
            if (tick == 0)
                Assert.Equal(before, platform.Origin); // Native route selection precedes movement.
            else
                Assert.Equal(before + new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy)), platform.Origin);
        }
    }

    [Theory]
    [InlineData(0, 6, 2, false, false)]
    [InlineData(1, 3, 3, true, false)]
    [InlineData(2, 3, 3, false, true)]
    [InlineData(3, 6, 2, false, false)]
    [InlineData(4, 0, 3, false, false)]
    public void LiftPlatformThrustersUseNativeFramesAndTheSideOppositeHorizontalTravel(int route, int bottom, int bottomLength, bool left, bool right)
    {
        var platform = PrepareLiftPlatform(route);
        var helpers = PlatformThrusters(platform);
        Assert.Equal(3, helpers.Length);
        for (int tick = 0; tick < 24; tick++)
        {
            TickPlatformSprite(platform);
            foreach (var helper in helpers)
                TickPlatformSprite(helper);
            Assert.True(helpers[0].Visible);
            Assert.Equal(left, helpers[1].Visible);
            Assert.Equal(right, helpers[2].Visible);
            Assert.Equal(bottom + (tick / (bottom == 0 ? 1 : 2)) % bottomLength, helpers[0].CurrentAnimation.CurrentFrame);
            if (left)
                Assert.Equal(8 + tick / 2 % 3, helpers[1].CurrentAnimation.CurrentFrame);
            if (right)
                Assert.Equal(8 + tick / 2 % 3, helpers[2].CurrentAnimation.CurrentFrame);
            Assert.Equal(Direction.RIGHT, helpers[1].Direction);
            Assert.Equal(Direction.LEFT, helpers[2].Direction);
            Assert.All(helpers, helper =>
            {
                Assert.Equal(new Vector(platform.Origin.X.Floor(), platform.Origin.Y.Floor()), helper.Origin);
                Assert.True(helper.Priority < platform.Priority);
                Assert.False(helper.CheckTouchingEntities);
                Assert.False(helper.CheckCollisionWithWorld);
                Assert.False(helper.CheckCollisionWithSolidSprites);
            });
        }
        platform.Kill();
        Assert.All(helpers, helper => Assert.True(helper.MarkedToRemove));
    }
}
