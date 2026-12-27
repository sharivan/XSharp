using XSharp.Engine.Graphics;
using Xunit;
using static XSharp.LevelEditing.Tests.AsepriteTestFile;

namespace XSharp.LevelEditing.Tests;

public sealed class AsepriteConversionTests : IDisposable
{
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("xsharp-ase-conversion-");

    [Fact]
    public void BinaryAndTrimmedExportProduceTheSameSheetPivotsAndPlayback()
    {
        var options = new AsepriteImportOptions(Columns: 2);
        var binary = AsepriteImporter.Import(WriteBinary("sample.ase"), Destination("binary"), options);
        var exported = AsepriteImporter.Import(WriteExport(), Destination("export"), options);

        byte[] json = File.ReadAllBytes(binary.ManifestPath);
        Assert.Equal(json, File.ReadAllBytes(exported.ManifestPath));
        var manifest = SpriteAnimationManifest.Parse(json);
        Assert.Equal("sample.png", manifest.Image);
        Assert.Equal((4, 3), (manifest.Width, manifest.Height));
        Assert.Equal(new SpriteAnimationFrame[]
        {
            new(0, 0, 20, 3, 1),
            new(4, 0, 22, 3, 1),
            new(0, 3, 58, 1, 2)
        }, manifest.Frames);
        Assert.Equal(new SpriteAnimationTag[]
        {
            new("Bounce", 0, 2, "pingpong", 0),
            new("Return", 1, 2, "reverse", 2)
        }, manifest.Tags);

        uint[] pixels = ReadSheet(binary, manifest);
        Assert.Equal(pixels, ReadSheet(exported, manifest));
        // The linked cel moves down and left. The unused fourth cell must remain transparent.
        const uint a = 0xFF112233, b = 0xFF446688, c = 0xFFAABBDD, d = 0x8000FFFF;
        Assert.Equal(new uint[]
        {
            0, 0, 0, 0,  0, 0, 0, 0,
            0, a, b, 0,  0, 0, 0, 0,
            0, 0, 0, 0,  a, b, 0, 0,

            0, 0, 0, c,  0, 0, 0, 0,
            0, 0, 0, d,  0, 0, 0, 0,
            0, 0, 0, 0,  0, 0, 0, 0
        }, pixels);

        // At 60 Hz the first 42 ms take three ticks, even though each duration rounds to one alone.
        Assert.Collection(manifest.BuildSequences(),
            bounce =>
            {
                Assert.Equal("Bounce", bounce.Name);
                Assert.Equal(0, bounce.LoopFromFrame);
                Assert.Equal(new[] { 0, 1, 1, 2, 2, 2, 1 }, bounce.FrameIndices);
            },
            reverse =>
            {
                Assert.Equal("Return", reverse.Name);
                Assert.Equal(-1, reverse.LoopFromFrame);
                Assert.Equal(new[] { 2, 2, 2, 1, 1, 2, 2, 2, 1, 1 }, reverse.FrameIndices);
            });
    }

    [Fact]
    public void AShortFinalCelStaysVisibleWithoutStretchingThePreviewLoop()
    {
        using var input = new MemoryStream(Sprite(1, 1, 32,
            Frame(42, Layer(), Cel(0, 1, 1, [1, 2, 3, 255]), Tags(("Out", 0, 1, 0, 0), ("Back", 0, 1, 1, 0))),
            Frame(8, Cel(0, 1, 1, [9, 8, 7, 255]))));
        var conversion = AsepriteImporter.Convert(AsepriteBinaryReader.Read(input), "probe.png");
        var manifest = SpriteAnimationManifest.Parse(conversion.Manifest.ToUtf8Bytes());
        Assert.Equal(new[] { 42, 8 }, manifest.Frames.Select(f => f.DurationMs));

        var png = ProjectPng.Decode(conversion.Png);
        var sheet = new SpriteAnimationSheet(manifest, png.Width, png.Pixels);
        var forward = new SpriteAnimationClip(sheet, "Out", default);
        var reverse = new SpriteAnimationClip(sheet, "Back", default);
        // Both tags last 50 ms. A second loop begins on tick three.
        Assert.Equal(new[] { 0, 0, 1, 0, 0, 1 }, Enumerable.Range(0, 6).Select(i => forward.FrameIndexAtTick(i)));
        Assert.Equal(new[] { 1, 0, 0, 1, 0, 0 }, Enumerable.Range(0, 6).Select(i => reverse.FrameIndexAtTick(i)));
        Assert.Same(forward.FrameAtTick(0), forward.FrameAt(50));
        Assert.Same(reverse.FrameAtTick(0), reverse.FrameAt(50));
    }

    [Theory]
    [InlineData("sample.aseprite")]
    [InlineData("sample.json")]
    [InlineData("packed.png")]
    public void TruncatedSourceCannotReplaceAPreviousConversion(string damagedFile)
    {
        string source = damagedFile == "sample.aseprite" ? WriteBinary(damagedFile) : WriteExport();
        var original = AsepriteImporter.Import(source, Destination("built"), new(Columns: 2));
        byte[] manifest = File.ReadAllBytes(original.ManifestPath);
        byte[] sheet = File.ReadAllBytes(original.SheetPath);

        string path = Path.Combine(root.FullName, damagedFile);
        byte[] bytes = File.ReadAllBytes(path);
        File.WriteAllBytes(path, bytes[..(bytes.Length / 2)]);
        Assert.Throws<InvalidDataException>(() =>
            AsepriteImporter.Import(source, original.ManifestPath, new(Overwrite: true, Columns: 1)));

        Assert.Equal(manifest, File.ReadAllBytes(original.ManifestPath));
        Assert.Equal(sheet, File.ReadAllBytes(original.SheetPath));
        Assert.Equal(new[] { original.SheetPath, original.ManifestPath }.Order(),
            Directory.GetFileSystemEntries(Path.GetDirectoryName(original.ManifestPath)!).Order());
    }

    private static uint[] ReadSheet(AsepriteImportResult result, SpriteAnimationManifest manifest)
    {
        Assert.Equal((4, 3, 3), (result.Width, result.Height, result.FrameCount));
        Assert.Equal(new[] { "Bounce", "Return" }, result.TagNames);
        string path = Path.Combine(Path.GetDirectoryName(result.ManifestPath)!, manifest.Image);
        Assert.Equal(path, result.SheetPath);
        byte[] png = File.ReadAllBytes(path);
        manifest.ValidatePngHeader(png);
        var sheet = ProjectPng.Decode(png);
        Assert.Equal((8, 6), (sheet.Width, sheet.Height));
        return sheet.Pixels;
    }

    private string Destination(string directory) => Path.Combine(root.FullName, directory, "sample.xanim");

    private string WriteBinary(string name)
    {
        string path = Path.Combine(root.FullName, name);
        File.WriteAllBytes(path, Sprite(4, 3, 32,
            Frame(20, Layer(),
                Cel(0, 2, 1, [0x11, 0x22, 0x33, 255, 0x44, 0x66, 0x88, 255], x: 1, y: 1),
                Tags(("Bounce", 0, 2, 2, 0), ("Return", 1, 2, 1, 2)),
                Pivot("pivot", (0, 1, 0, 3, 3, 2, 1), (2, 0, 1, 2, 2, 1, 1))),
            Frame(22, Linked(0, 0, x: 0, y: 2)),
            Frame(58, Cel(0, 1, 2, [0xAA, 0xBB, 0xDD, 255, 0, 255, 255, 128], compressed: true, x: 3))));
        return path;
    }

    private string WriteExport()
    {
        // Two frames share one packed rectangle. The unused source pixels must never reach the sheet.
        File.WriteAllBytes(Path.Combine(root.FullName, "packed.png"), AsepriteJsonReaderTests.Png(3, 2,
        [
            1, 2, 3, 255,          4, 5, 6, 255,          0xAA, 0xBB, 0xDD, 255,
            0x11, 0x22, 0x33, 255, 0x44, 0x66, 0x88, 255, 0, 255, 255, 128
        ]));
        string path = Path.Combine(root.FullName, "sample.json");
        File.WriteAllText(path, """
            {
              "frames": [
                { "filename":"a", "frame":{"x":0,"y":1,"w":2,"h":1}, "rotated":false, "trimmed":true,
                  "spriteSourceSize":{"x":1,"y":1,"w":2,"h":1}, "sourceSize":{"w":4,"h":3}, "duration":20 },
                { "filename":"b", "frame":{"x":0,"y":1,"w":2,"h":1}, "rotated":false, "trimmed":true,
                  "spriteSourceSize":{"x":0,"y":2,"w":2,"h":1}, "sourceSize":{"w":4,"h":3}, "duration":22 },
                { "filename":"c", "frame":{"x":2,"y":0,"w":1,"h":2}, "rotated":false, "trimmed":true,
                  "spriteSourceSize":{"x":3,"y":0,"w":1,"h":2}, "sourceSize":{"w":4,"h":3}, "duration":58 }
              ],
              "meta": {
                "image":"packed.png", "size":{"w":3,"h":2}, "format":"RGBA8888", "scale":"1",
                "frameTags":[
                  { "name":"Bounce", "from":0, "to":2, "direction":"pingpong" },
                  { "name":"Return", "from":1, "to":2, "direction":"reverse", "repeat":"2" }
                ],
                "slices":[{ "name":"pivot", "keys":[
                  { "frame":0, "bounds":{"x":1,"y":0,"w":3,"h":3}, "pivot":{"x":2,"y":1} },
                  { "frame":2, "bounds":{"x":0,"y":1,"w":2,"h":2}, "pivot":{"x":1,"y":1} }
                ] }]
              }
            }
            """);
        return path;
    }

    public void Dispose() => root.Delete(recursive: true);
}
