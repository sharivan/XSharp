using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class AsepriteImporterTests : IDisposable
{
    private readonly string root = Directory.CreateTempSubdirectory("xsharp-aseprite-").FullName;

    private static AsepriteDocument Source() => new(2, 1,
    [
        new([1, 2, 3, 4, 9, 10, 11, 128], 50),
        new([5, 6, 7, 8, 13, 14, 15, 255], 75, -2, 3),
        new([17, 18, 19, 20, 21, 22, 23, 24], 125)
    ], []);

    [Fact]
    public void PacksInReadingOrderWithTransparentEmptyCellsAndIndependentOriginOverrides()
    {
        var source = Source();
        var conversion = AsepriteImporter.Convert(source, "cycles.png", new(Columns: 2, PivotY: -1));
        var manifest = conversion.Manifest;
        Assert.Equal("cycles.png", manifest.Image);
        Assert.Equal(new SpriteAnimationTag("Default", 0, 2, "forward", 0), Assert.Single(manifest.Tags));
        Assert.Equal(new SpriteAnimationFrame(0, 0, 50, 1, -1), manifest.Frames[0]);
        Assert.Equal(new SpriteAnimationFrame(2, 0, 75, -2, -1), manifest.Frames[1]);
        Assert.Equal(new SpriteAnimationFrame(0, 1, 125, 1, -1), manifest.Frames[2]);
        var (width, height, pixels) = ProjectPng.Decode(conversion.Png);
        Assert.Equal((4, 2), (width, height));
        Assert.Equal(new uint[] { 0x04010203, 0x80090A0B, 0x08050607, 0xFF0D0E0F,
                                  0x14111213, 0x18151617, 0, 0 }, pixels);
        Assert.Equal(3, source.Frames[1].PivotY);
        Assert.Empty(source.Tags);
    }

    [Theory]
    [InlineData(8192, 1, 1, 2)]
    [InlineData(1, 8192, 2, 1)]
    public void AutomaticLayoutFitsElongatedCanvases(int width, int height, int columns, int rows)
    {
        var frame = new AsepriteFrame(new byte[width * height * 4], 100);
        var doc = new AsepriteDocument(width, height, [frame, frame], []);
        var sheet = ProjectPng.Decode(AsepriteImporter.Convert(doc, "output.png").Png);
        Assert.Equal((width * columns, height * rows), (sheet.Width, sheet.Height));
        Assert.ThrowsAny<ArgumentException>(() =>
            AsepriteImporter.Convert(doc, "output.png", new(Columns: rows)));
    }

    [Fact]
    public void SliceOriginsApplyUntilTheNextKeyAndPreserveUnrelatedMetadata()
    {
        var source = Source() with
        {
            Warnings = ["Source warning."],
            Slices =
            [
                new("body", [new(0, 4, 4, 2, 2, 1, 1)]),
                new("origin", [new(0, 10, 10, 1, 1, 1, 1)]),
                new("Pivot", [new(0, -2, 8, 4, 4, 3, -1, (1, 1, 2, 2)), new(2, 0, 0, 0, 0)])
            ]
        };
        var converted = source.WithSlicePivots();
        Assert.Equal(1, converted.Frames[0].PivotX);
        Assert.Equal(7, converted.Frames[1].PivotY);
        Assert.Null(converted.Frames[2].PivotX);
        Assert.Equal(3, source.Frames[1].PivotY);
        Assert.Same(source.Slices, converted.Slices);
        var result = AsepriteImporter.Convert(converted, "preview.png");
        Assert.Equal(2, result.Warnings.Count);
        Assert.Contains("Source warning.", result.Warnings);
        Assert.Equal(0, result.Manifest.Frames[2].PivotY);
    }

    [Fact]
    public void InvalidFrameBuffersSliceCoordinatesAndColumnsFailBeforeEncoding()
    {
        var invalid = Source() with { Frames = [new([0], 100)] };
        Assert.Throws<InvalidDataException>(() => AsepriteImporter.Convert(invalid, "frame.png"));
        var overflow = Source() with { Slices = [new("pivot", [new(0, int.MaxValue, 0, 1, 1, 1, 1)])] };
        Assert.Throws<InvalidDataException>(() => overflow.WithSlicePivots());
        foreach (int columns in new[] { int.MinValue, -1, 0, 4, int.MaxValue })
            Assert.ThrowsAny<ArgumentException>(() => AsepriteImporter.Convert(Source(), "x.png", new(Columns: columns)));
    }

    [Theory]
    [InlineData(1, 0, 1)]
    [InlineData(0, 1, 1)]
    [InlineData(1, 1, 0)]
    [InlineData(8193, 1, 1)]
    [InlineData(1, 8193, 1)]
    [InlineData(1, 1, 65536)]
    [InlineData(4096, 4096, 2)]
    [InlineData(int.MaxValue, int.MaxValue, int.MaxValue)]
    public void RejectsOversizedSourceBeforeReadersAllocate(int width, int height, int count)
    {
        Assert.Throws<InvalidDataException>(() => AsepriteDocument.ValidateSize(width, height, count));
    }

    [Fact]
    public void SharedPngEncoderPreservesAlphaAndSupportsBothPixelFormats()
    {
        uint[] argb = [0x00000000, 0x800A0B0C, 0x01020304, 0xFFFFFFFF];
        byte[] rgba = [0, 0, 0, 0, 10, 11, 12, 128, 2, 3, 4, 1, 255, 255, 255, 255];
        Assert.Equal(argb, ProjectPng.Decode(ProjectPng.Encode(2, 2, argb)).Pixels);
        Assert.Equal(argb, ProjectPng.Decode(ProjectPng.EncodeRgba(2, 2, rgba)).Pixels);
        Assert.Throws<InvalidDataException>(() => ProjectPng.Encode(1, 1, argb));
        Assert.Throws<InvalidDataException>(() => ProjectPng.EncodeRgba(2, 3, rgba));
        Assert.Throws<InvalidDataException>(() => ProjectPng.Encode(int.MaxValue, int.MaxValue, []));
    }

    private string WriteInput()
    {
        string path = Path.Combine(root, "input.json");
        File.WriteAllBytes(Path.ChangeExtension(path, ".png"), ProjectPng.Encode(1, 1, [0x80010203]));
        File.WriteAllText(path, """
            {
              "frames": [
                { "filename": "one", "frame": {"x":0,"y":0,"w":1,"h":1}, "duration": 100,
                  "rotated": false, "trimmed": false,
                  "spriteSourceSize": {"x":0,"y":0,"w":1,"h":1}, "sourceSize": {"w":1,"h":1} }
              ],
              "meta": {"image":"input.png","size":{"w":1,"h":1},"scale":"1","format":"RGBA8888"}
            }
            """);
        return path;
    }

    [Fact]
    public void RejectsReplacingSourcePngEvenWhenOverwriteIsEnabled()
    {
        string path = WriteInput();
        string input = Path.ChangeExtension(path, ".png");
        byte[] bytes = File.ReadAllBytes(input);
        string destination = Path.ChangeExtension(path, ".xanim");
        Assert.Throws<IOException>(() => AsepriteImporter.Import(path, destination, new(Overwrite: true)));
        Assert.Equal(bytes, File.ReadAllBytes(input));
        Assert.False(File.Exists(destination));
        Assert.ThrowsAny<ArgumentException>(() => AsepriteImporter.Import(path, path, new(Overwrite: true)));
        Assert.ThrowsAny<ArgumentException>(() => AsepriteImporter.Import(input, destination));
    }

    [Fact]
    public void ExplicitImageSelectionIsAlsoProtectedFromReplacement()
    {
        string source = WriteInput();
        string alternate = Path.Combine(root, "alternate.png");
        byte[] image = ProjectPng.Encode(1, 1, [0xFF9900AA]);
        File.WriteAllBytes(alternate, image);
        string destination = Path.ChangeExtension(alternate, ".xanim");
        Assert.Throws<IOException>(() => AsepriteImporter.Import(source, destination,
            new(Overwrite: true, ImagePath: alternate)));
        Assert.Equal(image, File.ReadAllBytes(alternate));
        Assert.False(File.Exists(destination));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ImageOverrideKeepsTheOriginalJsonCompanionProtected(bool namedImage)
    {
        string source = WriteInput();
        string original = Path.ChangeExtension(source, ".png");
        if (namedImage)
        {
            string renamed = Path.Combine(root, "packed.png");
            File.Move(original, renamed);
            original = renamed;
            File.WriteAllText(source, File.ReadAllText(source).Replace("input.png", "packed.png"));
        }
        else
            File.WriteAllText(source, File.ReadAllText(source).Replace("\"image\":\"input.png\",", ""));

        string alternate = Path.Combine(root, "override.png");
        byte[] originalBytes = File.ReadAllBytes(original);
        byte[] alternateBytes = ProjectPng.Encode(1, 1, [0xFF9900AA]);
        File.WriteAllBytes(alternate, alternateBytes);
        string destination = Path.ChangeExtension(original, ".xanim");
        File.WriteAllText(destination, "previous manifest");

        Assert.Throws<IOException>(() => AsepriteImporter.Import(source, destination,
            new(Overwrite: true, ImagePath: alternate)));
        Assert.Equal(originalBytes, File.ReadAllBytes(original));
        Assert.Equal(alternateBytes, File.ReadAllBytes(alternate));
        Assert.Equal("previous manifest", File.ReadAllText(destination));
        Assert.Equal(4, Directory.GetFiles(root).Length);
    }

    [Theory]
    [InlineData("missing.png")]
    [InlineData("../outside.png")]
    public void OverrideCanStillReplaceAnUnrelatedExportWhenTheJsonImageIsUnavailable(string reference)
    {
        string source = WriteInput();
        File.WriteAllText(source, File.ReadAllText(source).Replace("input.png", reference));
        string destination = Path.Combine(root, "result.xanim");
        File.WriteAllText(Path.ChangeExtension(destination, ".png"), "previous sheet");

        var result = AsepriteImporter.Import(source, destination, new(Overwrite: true, ImagePath: "input.png"));

        Assert.Equal(0x80010203u, Assert.Single(ProjectPng.Decode(File.ReadAllBytes(result.SheetPath)).Pixels));
        Assert.True(File.Exists(destination));
    }

    [Fact]
    public void ConcurrentPublisherCannotBeOverwrittenOrUnlockedByAnImport()
    {
        string source = WriteInput();
        string destination = Path.Combine(root, "busy.xanim");
        string lease = destination + ".lock";
        File.WriteAllText(lease, "in use");
        Assert.Throws<IOException>(() => AsepriteImporter.Import(source, destination, new(Overwrite: true)));
        Assert.Equal("in use", File.ReadAllText(lease));
        Assert.False(File.Exists(destination));
        Assert.False(File.Exists(Path.ChangeExtension(destination, ".png")));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void ExistingFilesRequireExplicitOverwriteAndAreCommittedTogether(bool hasManifest, bool hasSheet)
    {
        string source = WriteInput();
        string manifest = Path.Combine(root, "target.xanim");
        string sheet = Path.ChangeExtension(manifest, ".png");
        if (hasManifest) File.WriteAllText(manifest, "old manifest");
        if (hasSheet) File.WriteAllText(sheet, "old sheet");
        Assert.Throws<IOException>(() => AsepriteImporter.Import(source, manifest));
        Assert.Equal(hasManifest, File.Exists(manifest));
        Assert.Equal(hasSheet, File.Exists(sheet));
        if (hasManifest) Assert.Equal("old manifest", File.ReadAllText(manifest));
        if (hasSheet) Assert.Equal("old sheet", File.ReadAllText(sheet));
        var result = AsepriteImporter.Import(source, manifest, new(Overwrite: true));
        Assert.Equal(manifest, result.ManifestPath);
        Assert.Equal(sheet, result.SheetPath);
        Assert.Equal("target.png", SpriteAnimationManifest.Parse(File.ReadAllText(manifest)).Image);
        Assert.Equal(0x80010203u, Assert.Single(ProjectPng.Decode(File.ReadAllBytes(sheet)).Pixels));
        Assert.Equal(4, Directory.GetFiles(root).Length);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ManifestPublicationFailureLeavesNoPartialSheetOrScratchFiles(bool hadSheet)
    {
        string manifest = Path.Combine(root, "blocked.xanim");
        Directory.CreateDirectory(manifest);
        string sheet = Path.ChangeExtension(manifest, ".png");
        if (hadSheet) File.WriteAllText(sheet, "previous sheet");
        var error = Record.Exception(() => AsepriteOutput.Publish(manifest, [1], sheet, [2], overwrite: true));
        Assert.True(error is IOException or UnauthorizedAccessException);
        Assert.True(Directory.Exists(manifest));
        Assert.Equal(hadSheet, File.Exists(sheet));
        if (hadSheet) Assert.Equal("previous sheet", File.ReadAllText(sheet));
        Assert.Equal(hadSheet ? 1 : 0, Directory.GetFiles(root).Length);
    }

    public void Dispose() => Directory.Delete(root, true);
}
