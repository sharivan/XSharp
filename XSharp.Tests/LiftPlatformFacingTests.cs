using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 0, 320, 14, false)]
    [InlineData(1, 384, 0, 16, false)]
    [InlineData(2, -384, 0, 16, true)]
    [InlineData(3, 0, 320, 14, false)]
    [InlineData(4, 0, -320, 12, false)]
    public void LiftPlatformKeepsNativeArrowMirroringForEveryInitialRoute(int route, int vx, int vy, int frame, bool mirrored)
    {
        var definition = LiftPlatform.Data;
        var sheet = new MemorySheet(); var sequence = sheet.AddFrameSquence("Original"); sequence.Hitbox = definition.Hitbox;
        foreach (var f in definition.Art.Frames)
            sequence.AddFrame(f.OriginX, f.OriginY, f.Left, f.Top, f.Width, f.Height, 1, sequence.Count == 0);
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")[definition.Key] = sheets.Count; sheets.Add(sheet);
        Get<Dictionary<string, int>>("precachedPalettesByName")[definition.Key] = 0;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(LiftPlatform).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(LiftPlatform)) { Called = true };
        var platform = engine.Entities.Create<LiftPlatform>(new { Origin = new Vector(256, 256), Subtype = (ushort)route }).Target;
        platform.Spawn(); platform.CreateResources(); platform.NotifySpawn(); platform.PostSpawn();
        for (int tick = 0; tick < 5; tick++)
        {
            var before = platform.Origin;
            platform.PreThink(); platform.DoFrame(); platform.PostThink();
            Assert.Equal(frame, platform.CurrentAnimation.CurrentFrame);
            Assert.Equal(mirrored, platform.MirrorAnimationFromDirection && platform.Direction != platform.DefaultDirection);
            Assert.False(platform.UpsideDown);
            if (tick == 0) Assert.Equal(before, platform.Origin); // Native route selection precedes movement.
            else Assert.Equal(before + new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy)), platform.Origin);
        }
    }
}
