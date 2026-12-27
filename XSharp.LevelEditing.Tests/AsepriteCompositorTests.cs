using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class AsepriteCompositorTests
{
    private static AsepriteRenderLayer Pixel(byte[] rgba, int mode = 0, int depth = 0, int z = 0,
        byte opacity = 255, byte celOpacity = 255, int x = 0, int y = 0) =>
        new(depth, false, true, opacity, mode, new(x, y, 1, 1, z, celOpacity, rgba));

    private static AsepriteRenderLayer Group(int depth = 0, int mode = 0, byte opacity = 255) =>
        new(depth, true, true, opacity, mode, null);

    private static byte[] Compose(params AsepriteRenderLayer[] layers) =>
        AsepriteCompositor.Render(1, 1, layers);

    [Theory]
    [InlineData(0, 207, 64, 88)]
    [InlineData(1, 34, 28, 59)]
    [InlineData(2, 215, 148, 200)]
    [InlineData(3, 68, 56, 145)]
    [InlineData(4, 42, 64, 88)]
    [InlineData(5, 207, 112, 171)]
    [InlineData(6, 223, 150, 255)]
    [InlineData(7, 0, 0, 12)]
    [InlineData(8, 175, 56, 118)]
    [InlineData(9, 80, 81, 154)]
    [InlineData(10, 165, 48, 83)]
    [InlineData(11, 181, 120, 141)]
    [InlineData(12, 185, 56, 78)]
    [InlineData(13, 35, 113, 178)]
    [InlineData(14, 194, 51, 75)]
    [InlineData(15, 54, 124, 183)]
    [InlineData(16, 249, 176, 255)]
    [InlineData(17, 0, 48, 83)]
    [InlineData(18, 52, 255, 255)]
    public void OpaquePixelsUseFileBlendModeNumbers(int mode, int r, int g, int b)
    {
        var actual = Compose(Pixel([42, 112, 171, 255]), Pixel([207, 64, 88, 255], mode));
        Assert.Equal(new byte[] { (byte) r, (byte) g, (byte) b, 255 }, actual);
    }

    [Fact]
    public void ExtremeChannelsAndAchromaticColorsHaveDefinedResults()
    {
        var bottom = Pixel([0, 255, 64, 255]);
        Assert.Equal(new byte[] { 0, 255, 64, 255 }, Compose(bottom, Pixel([255, 0, 0, 255], 6)));
        Assert.Equal(new byte[] { 0, 255, 0, 255 }, Compose(bottom, Pixel([255, 0, 0, 255], 7)));
        Assert.Equal(new byte[] { 255, 255, 255, 255 }, Compose(bottom, Pixel([255, 64, 192, 255], 16)));
        Assert.Equal(new byte[] { 0, 255, 255, 255 }, Compose(bottom, Pixel([0, 0, 0, 255], 18)));
        Assert.Equal(new byte[] { 76, 76, 76, 255 }, Compose(Pixel([255, 0, 0, 255]), Pixel([5, 5, 5, 255], 12)));
        Assert.Equal(new byte[] { 223, 223, 255, 255 }, Compose(Pixel([255, 255, 0, 255]), Pixel([0, 0, 255, 255], 14)));
    }

    [Fact]
    public void StraightAlphaCombinesPixelCelAndLayerOpacity()
    {
        Assert.Equal(new byte[] { 11, 12, 13, 32 },
            Compose(Pixel([11, 12, 13, 128], 1, opacity: 128, celOpacity: 128)));
        Assert.Equal(new byte[] { 170, 85, 170, 192 },
            Compose(Pixel([0, 255, 0, 128]), Pixel([255, 0, 255, 128])));
        Assert.Equal(new byte[] { 123, 129, 128, 255 },
            Compose(Pixel([123, 129, 127, 255]), Pixel([124, 128, 130, 128])));
        Assert.Equal(new byte[] { 98, 65, 101, 177 },
            Compose(Pixel([42, 112, 171, 98]), Pixel([207, 64, 88, 128], 1)));
        Assert.Equal(new byte[] { 1, 2, 3, 255 }, Compose(Pixel([1, 2, 3, 255]),
            Pixel([42, 5, 9, 0]), Pixel([23, 15, 12, 255], celOpacity: 0), Pixel([77, 33, 11, 255], opacity: 0)));
    }

    [Fact]
    public void ClipsAllEdgesWithOriginalRowStrideAndPreservesLinkedCelBytes()
    {
        byte[] image = Enumerable.Range(1, 9).SelectMany(n => new byte[] { (byte) n, 0, 0, 255 }).ToArray();
        byte[] original = image.ToArray();
        var cel = new AsepriteRenderCel(-1, -1, 3, 3, 0, 255, image);
        var first = new AsepriteRenderLayer(0, false, true, 255, 0, cel);
        var second = first with { Cel = cel with { X = 1, Y = 1 } };
        var result = AsepriteCompositor.Render(2, 2, [first, second, Pixel([0, 0, 1, 255], x: -2)]);
        Assert.Equal(new byte[] { 5, 0, 0, 255, 6, 0, 0, 255, 8, 0, 0, 255, 1, 0, 0, 255 }, result);
        Assert.Equal(original, image);
    }

    [Fact]
    public void ZIndexTiesUseSignedOffsetAndKeepHiddenAndEmptyLayerSlots()
    {
        var red = Pixel([255, 0, 0, 255], z: 1);
        var blue = Pixel([0, 0, 255, 255]);
        Assert.Equal(red.Cel!.Rgba, Compose(red, blue));
        Assert.Equal(blue.Cel!.Rgba, Compose(blue, Pixel([255, 0, 0, 255], z: -1)));
        Assert.Equal(blue.Cel!.Rgba, Compose(red, blue with { Visible = false }, blue));
        Assert.Equal(blue.Cel!.Rgba, Compose(red, blue with { Cel = null }, blue));
    }

    [Fact]
    public void GroupsAreIsolatedOnlyWhenHeaderRequestsCompositing()
    {
        var bottom = Pixel([160, 120, 80, 255]);
        var child = Pixel([255, 0, 0, 255], mode: 2, depth: 1);
        Assert.Equal(new byte[] { 160, 0, 0, 255 }, Compose(bottom, Group(mode: 1), child));
        Assert.Equal(new byte[] { 255, 120, 80, 255 }, AsepriteCompositor.Render(1, 1,
            [bottom, Group(mode: 99, opacity: 0), child], compositeGroups: false));
        Assert.Equal(bottom.Cel!.Rgba, AsepriteCompositor.Render(1, 1,
            [bottom, Group() with { Visible = false }, child], compositeGroups: false));
    }

    [Fact]
    public void NestedGroupsApplyOpacityOnceAndRespectBoundsAndHiddenParents()
    {
        var result = AsepriteCompositor.Render(3, 2, [
            Pixel([255, 0, 0, 255], x: 2, y: 1),
            Group(opacity: 128), Group(depth: 1),
            Pixel([0, 255, 0, 255], depth: 2, x: 2, y: 1),
            Pixel([0, 0, 255, 255], depth: 2, x: 2, y: 1),
            Group() with { Visible = false }, Group(depth: 1), Pixel([255, 255, 255, 255], depth: 2)
        ]);
        Assert.Equal(new byte[20], result[..20]);
        Assert.Equal(new byte[] { 127, 0, 128, 255 }, result[20..]);
    }

    [Fact]
    public void IsolatedGroupOccupiesOneStackSlotAndContainsItsChildZOrder()
    {
        var bottom = Pixel([10, 20, 30, 255], z: 2);
        var child = Pixel([77, 88, 99, 255], depth: 1, z: 20);
        var top = Pixel([44, 55, 66, 255]);
        Assert.Equal(bottom.Cel!.Rgba, Compose(bottom, Group(), child, top));
        Assert.Equal(top.Cel!.Rgba, Compose(Group(), child, top));
    }

    [Fact]
    public void RejectsBrokenHierarchiesIncompleteBuffersAndUnknownModesEvenWithoutCels()
    {
        var image = Pixel([0, 0, 0, 0]);
        Assert.Throws<InvalidDataException>(() => Compose(image, image with { Depth = 1 }));
        Assert.Throws<InvalidDataException>(() => Compose(Group(), image with { Depth = 2 }));
        Assert.Throws<InvalidDataException>(() => Compose(Group() with { Cel = image.Cel }));
        Assert.Throws<InvalidDataException>(() => Compose(Pixel([1, 2, 3])));
        Assert.Throws<InvalidDataException>(() => Compose(image with { BlendMode = 19, Cel = null }));
        Assert.Throws<InvalidDataException>(() => Compose(Group(mode: 19)));
        Assert.Throws<InvalidDataException>(() => Compose(Enumerable.Range(0, 65).Select(d => Group(d)).ToArray()));
    }
}
