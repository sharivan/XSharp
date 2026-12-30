using Moq;
using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class RegionSheet : SpriteSheet
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            var frame = CreateFrame(frames.Count, box - box.Origin, hitbox, Mock.Of<ITexture>(), true);
            frames.Add(frame);
            return frame;
        }
    }

    private EnemyDefinition PrepareRegionSheet(Type actor)
    {
        var definition = Prepare(actor);
        var sheet = new RegionSheet();
        EnemyDefinition.AddSequences(sheet, definition);
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        sheets[Get<Dictionary<string, int>>("spriteSheetsByName")[definition.Key]] = sheet;
        return definition;
    }

    [Theory]
    [InlineData(0, 128, false)]
    [InlineData(1, 96, false)]
    [InlineData(2, 64, false)]
    [InlineData(0x80, -128, false)]
    [InlineData(0x81, -96, false)]
    [InlineData(0x82, -64, false)]
    [InlineData(0, 128, true)]
    [InlineData(0x82, -64, true)]
    public void TrapperFlashMasksOnlyTheOverlappingHalfOfTheFinalSegment(ushort subtype, int range, bool missed)
    {
        var definition = PrepareRegionSheet(typeof(Trapper));
        Floor();
        var player = Target();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)12);
        if (missed) EnableX3ProjectileSlots(8);
        var pool = missed ? ReserveCarrierRecords(1, effects: true) : null;
        var sensor = (Trapper)ContentEnemyRegistration.Create(engine, definition, subtype, (128, 128));
        sensor.Spawn();
        sensor.CreateResources();
        sensor.NotifySpawn();
        sensor.PostSpawn();
        int sign = System.Math.Sign(range), count = System.Math.Abs(range) / 16;
        player.Origin = sensor.Origin + (0, sign * 48);
        AdvanceX3Trapper(sensor, 2);
        if (pool != null)
        {
            // The scanner took the last free entry. The flash allocation
            // just failed, but the beam can get a slot on a later visit.
            Assert.False(pool.HasFree);
            Assert.True(sensor.AlarmTriggered);
            for (int i = 0; i < count; i++) pool.Release(3000 + i, (0.25, 0.75));
        }
        AdvanceX3Trapper(sensor, count);
        CompleteSpawns();
        var lights = engine.Entities.OfType<TrapperLight>().ToArray();
        var segments = lights.Where(s => s.Part == TrapperLight.Kind.Segment).OrderBy(s => sign * s.Origin.Y.Floor()).ToArray();
        Assert.Equal(count, segments.Length);
        var last = segments[^1];
        var center = sensor.Origin + (0, range - 8 * sign);
        Assert.Equal(center, last.PixelOrigin);
        if (missed)
        {
            Assert.DoesNotContain(lights, s => s.Part == TrapperLight.Kind.Flash);
            last.Visible = true;
            var submitted = Mock.Get(engine).Invocations;
            submitted.Clear();
            last.Render(null!);
            Assert.DoesNotContain(submitted, c => c.Method.Name == nameof(BaseEngine.TryRenderRegion));
            Assert.Contains(submitted, c => c.Method.Name == nameof(BaseEngine.RenderSprite));
            return;
        }

        var flash = Assert.Single(lights, s => s.Part == TrapperLight.Kind.Flash);
        Assert.Equal(center + (0, 8 * sign), flash.Origin);
        Assert.Equal(-2, flash.ObjectPlane);
        Assert.Equal(0, last.ObjectPlane);
        // The endpoint is painted before low BG1, but its opaque pixels
        // beat the segment in OBJ selection even when BG1 hides the flash.
        flash.Visible = true;
        last.Visible = true;
        segments[^2].Visible = true;
        var renderer = Mock.Get(engine);
        renderer.Setup(t => t.TryRenderRegion(It.IsAny<ITexture>(), It.IsAny<Palette>(),
            It.IsAny<FadingControl>(), It.IsAny<Box>(), It.IsAny<Vector>(),
            It.IsAny<XSharp.Math.Geometry.Matrix>())).Returns(true);
        var calls = renderer.Invocations;
        calls.Clear();
        segments[^2].Render(null!);
        Assert.DoesNotContain(calls, c => c.Method.Name == nameof(BaseEngine.TryRenderRegion));
        foreach (int frame in Enumerable.Range(6, 5))
        {
            last.CurrentAnimation.CurrentFrame = frame;
            calls.Clear();
            last.Render(null!);
            var draw = Assert.Single(calls, c => c.Method.Name == nameof(BaseEngine.TryRenderRegion));
            Assert.DoesNotContain(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite));
            Assert.Equal(new Box(0, 0, 16, 8), (Box)draw.Arguments[3]);
            Assert.Equal(center + (-8, -8), (Vector)draw.Arguments[4]);
            Assert.Equal(center, last.Origin);
            Assert.Equal(frame, last.CurrentAnimation.CurrentFrame);
        }
        Assert.Equal<byte?>(5, sensor.OriginalObjectPalette);
        Assert.Equal<byte?>(5, last.OriginalObjectPalette);
        Assert.Equal<byte?>(5, flash.OriginalObjectPalette);
        flash.Visible = false;
        calls.Clear();
        last.Render(null!);
        Assert.DoesNotContain(calls, c => c.Method.Name == nameof(BaseEngine.TryRenderRegion));
        Assert.Contains(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite));
    }
}
