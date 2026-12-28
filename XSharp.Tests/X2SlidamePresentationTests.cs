using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("SlidameIntro", 30, 3, 144, "1F4CCD5E550E6B56CDB3C7B0BA31A795E1FA248826649ECC6B78D04FEEEBDC1F")]
    [InlineData("SlidameFortress", 22, 16, 128, "392E6158CB96B5BA11E9AAF86CFF9FCB9E8A662F5E79E735E8CD83C34D5E4C23")]
    public void SlidameMovingFrontsMatchTheLoadedTilesPivotsAndColors(
        string bank, int tiles, int count, int height, string expected)
    {
        using var stream = GetType().Assembly.GetManifestResourceStream($"Objects/X2/{bank}.bin");
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        var palette = NativeObjectArt.ReadColors(reader);
        var art = NativeObjectArt.ReadGroup(reader, "Original", count, reader.ReadBytes(tiles * 32), palette, height);
        Assert.Equal(stream.Length, stream.Position);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var frame in art.Frames)
        {
            int[] bounds = [frame.X, frame.Y, frame.Width, frame.Height];
            hash.AppendData(MemoryMarshal.AsBytes(bounds.AsSpan()));
            hash.AppendData(MemoryMarshal.AsBytes(frame.Pixels.AsSpan()));
        }
        Assert.Equal(expected, Convert.ToHexString(hash.GetHashAndReset()));
    }

    [Theory]
    [InlineData(0, 0, 105, 410, 6, false)]
    [InlineData(0, 0, 105, 410, 6, true)]
    [InlineData(9, 3, 175, 226, 10, false)]
    [InlineData(9, 3, 175, 226, 10, true)]
    public void SlidameHeadAttachmentsAndWallSpritesUseTheirOwnScripts(
        ushort stage, ushort layout, int rise, int anchor, int count, bool mounted)
    {
        using var graphics = new StageGraphics(engine);
        Mock.Get(engine).Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new MemorySheet());
        Mock.Get(engine).Setup(e => e.CreateAtlasSource(It.IsAny<int>(), It.IsAny<int>())).CallBase();
        if (mounted)
            engine.RegisterAssetAssembly(GetType().Assembly);
        SlidameArt.Precache();
        Assert.NotNull(engine.GetPaletteByName(SlidameArt.Palette));
        Assert.NotNull(engine.GetSpriteSheetByName(SlidameArt.Sheet(layout == 0 ? 0 : 3)));
        Assert.Equal(3, engine.GetSpriteSheetByName(SlidameArt.Sheet(0)).GetFrameSequence("Original").Count);
        Assert.Equal(16, engine.GetSpriteSheetByName(SlidameArt.Sheet(3)).GetFrameSequence("Original").Count);
        Assert.Equal(new Color(200, 208, 224, 255), engine.GetPaletteByName(SlidameArt.Palette).GetColor(1));

        Floor();
        SetSlidamePackage(stage, stage == 0 ? 5 : 15);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
        var body = SpawnSlidame(layout, (256, 688));
        var player = Target();
        player.Origin = (183, 688);
        engine.Camera.LeftTop = (128, anchor - 64);
        int supportRow = (anchor + 5) & ~15;
        engine.World.ForegroundLayout.AddMap((160, supportRow), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((336, supportRow), CollisionData.SOLID);
        for (int t = 0; t <= rise + 78; t++)
        {
            SetSlidameFrame(t + 51);
            AdvanceSlidameEncounter(body);
            player.Origin = (0, 0);
            Assert.Equal(SlidameArt.Palette, body.PaletteName);
            var parts = engine.Entities.OfType<SlidameAttachment>().OrderByDescending(e => e.Rotor).ToArray();
            Assert.Equal(2, parts.Length);
            Assert.Equal((t + 1) % 6, parts[0].CurrentAnimation.CurrentFrame);
            // Small $05 spends the arrival visit creating the arms.
            Assert.Equal(14 + (t + (t < rise ? 1 : 0)) / 6 % 6, parts[1].CurrentAnimation.CurrentFrame);
            Assert.Equal(t < rise, parts[1].Visible);
            Assert.All(parts, part =>
            {
                Assert.Equal(body.PixelOrigin, part.PixelOrigin);
                Assert.Equal(SlidameArt.Palette, part.PaletteName);
                Assert.Equal(CollisionData.NONE, part.CollisionData);
            });
            Assert.Equal(8 + ((t + 1) % 12) / 4 * 2 + ((t + 1) % 4 == 3 ? 1 : 0), body.BodyPose);
        }
        var fields = engine.Entities.OfType<SlidameField>().ToArray();
        Assert.Equal(count, fields.Length);
        Assert.Contains(fields, field => field.Visible);
        foreach (var field in fields)
        {
            Assert.NotNull(field.CurrentAnimation);
            Assert.Equal(SlidameArt.Pose(field.FieldType), field.CurrentAnimation.CurrentFrame);
            Assert.Equal(SlidameArt.Sheet(field.FieldType), field.SpriteSheetName);
            Assert.Equal(SlidameArt.Sheet(field.FieldType), field.PaletteName);
            Assert.Equal(field.StartOffset < 0 ? Direction.RIGHT : Direction.LEFT, field.Direction);
        }
    }

    [Theory]
    [InlineData(0, 146, 0)]
    [InlineData(1, 150, 6)]
    [InlineData(16, 178, 0)]
    [InlineData(17, 179, 6)]
    [InlineData(18, 179, 6)]
    [InlineData(38, 179, 6)]
    public void SlidameOnlyPairedTrailFailuresSuppressRelease(int free, int launch, int fields)
    {
        Floor();
        SetSlidamePackage();
        engine.UseOriginalObjectSlots = true;
        var body = SpawnSlidame(0, (256, 688));
        var player = Target();
        player.Origin = (183, 688);
        engine.Camera.LeftTop = (128, 512);
        engine.World.ForegroundLayout.AddMap((160, 400), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((336, 400), CollisionData.SOLID);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 38 - free; i++)
            Assert.True(pool.TryAllocate(4096 + i, out _));
        for (int t = 0; t <= launch; t++)
        {
            SetSlidameFrame(t + 51);
            AdvanceSlidameEncounter(body);
            player.Origin = (0, 0);
            if (t == 0) Assert.Equal(free, pool.FreeCount);
            if (t == launch - 1) Assert.Empty(engine.Entities.OfType<SlidameField>());
        }
        Assert.Equal(fields, engine.Entities.OfType<SlidameField>().Count());
        Assert.Equal(2, engine.Entities.OfType<SlidameAttachment>().Count());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void SlidameRequiresBothSmallSlotsBeforePublishingAttachments(int free)
    {
        Floor();
        engine.UseOriginalObjectSlots = true;
        var body = SpawnSlidame(0);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40 - free; i++)
            Assert.True(pool.TryAllocate(4096 + i, out _));
        AdvanceSlidameEncounter(body);
        Assert.True(body.MarkedToRemove || !body.Alive);
        Assert.Empty(engine.Entities.OfType<SlidameAttachment>());
        Assert.Equal(free, pool.FreeCount);
    }

    [Fact]
    public void SlidameFirstHalfStepClaimsAllNineCellsWithoutRefreshingTheSameColumnTwice()
    {
        Floor();
        SetSlidamePackage();
        PrepareSlidameParts();
        var layout = engine.World.ForegroundLayout;
        layout.SetMapLocal((168, 352), layout.GetMapByID(1));
        var scene = layout.GetSceneFrom(new Vector(168, 352));
        typeof(Scene).GetProperty(nameof(Scene.Tessellated))!.SetValue(scene, true);
        Mock.Get(scene).Invocations.Clear();
        var field = engine.Entities.Create<SlidameField>(new { FieldType = 0, StartOffset = -8, EndX = 216 }).Target;
        field.Origin = (176, 423);
        field.Spawn();
        field.CreateResources();
        field.NotifySpawn();
        field.PostSpawn();
        var contacts = Direction.NONE;
        field.Step(false, 0x80, null, ref contacts);
        Mock.Get(scene).Protected().Verify("RefreshLayersImpl", Times.Exactly(9),
            ItExpr.IsAny<int>(), ItExpr.IsAny<int>(), ItExpr.IsAny<int>(), ItExpr.IsAny<int>());
    }
}
