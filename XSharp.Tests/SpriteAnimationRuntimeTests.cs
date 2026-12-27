using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using System.Text.Json.Nodes;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed partial class SpriteAnimationRuntimeTests : IDisposable
{
    private const string ManifestPath = "animations/probe.xanim";
    private static readonly SpriteAnimationManifest Manifest = new("probe.png", 2, 2,
        [new(0, 0, 20, -1, 1), new(2, 0, 22, 2, 2), new(4, 0, 58, 1, 0)],
        [new("Play", 0, 2, "pingpong"), new("Stop", 0, 2, "reverse", 1)]);

    private readonly Mock<BaseEngine> host = new();
    private readonly Mock<ITexture> atlas = new();
    private readonly List<Mock<ITexture>> crops = [];
    private readonly List<SpriteSheet> sheets = [];
    private BaseEngine Engine => host.Object;

    public SpriteAnimationRuntimeTests()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, Engine);
        typeof(BaseEngine).GetProperty("Entities")!.SetValue(Engine, new EntityFactory());
        SetField("spriteSheetsByName", new Dictionary<string, int>());
        SetField("spriteSheets", sheets);
        SetField("partition", new Partition<Entity>(new Box(0, 0, 256, 256), 1, 1));
        Engine.precacheActions = [];
        atlas.SetupGet(t => t.Width).Returns(6);
        atlas.SetupGet(t => t.Height).Returns(2);
        host.Setup(e => e.CreateImageTextureFromStream(It.IsAny<Stream>(), true)).Returns(atlas.Object);
        host.Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new CropSheet(crops));
    }

    private void SetField(string name, object value) =>
        typeof(BaseEngine).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(Engine, value);

    public void Dispose()
    {
        foreach (var sheet in sheets) sheet?.Dispose();
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, null);
    }

    // A simulated renderer normalizes a crop just like the SDL and DX9 implementations.
    private sealed class CropSheet(List<Mock<ITexture>> textures, int failAfter = -1) : SpriteSheet(true, true)
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            Assert.NotNull(CurrentTexture);
            if (frames.Count == failAfter)
                throw new InvalidOperationException("Texture allocation failed.");
            var crop = new Mock<ITexture>();
            textures.Add(crop);
            var frame = CreateFrame(frames.Count, box - box.Origin, hitbox, crop.Object, true);
            frames.Add(frame);
            return frame;
        }
    }

    [ExplicitAssetDependencies]
    public sealed class Probe : Sprite
    {
        [Precache(PerLevel = true)]
        public static void Prepare() => BaseEngine.Engine.PrecacheLevelSpriteAnimation("Probe", ManifestPath);

        protected override void OnCreate()
        {
            base.OnCreate();
            SpriteSheetName = "Probe";
        }
    }

    // Header only. The mock texture factory stands in for the renderer's PNG decoder.
    private static byte[] Header(int width = 6, int height = 2)
    {
        byte[] bytes = new byte[33];
        new byte[] { 137, 80, 78, 71, 13, 10, 26, 10, 0, 0, 0, 13, 73, 72, 68, 82 }.CopyTo(bytes, 0);
        BinaryPrimitives.WriteInt32BigEndian(bytes.AsSpan(16), width);
        BinaryPrimitives.WriteInt32BigEndian(bytes.AsSpan(20), height);
        bytes[24] = 8;
        bytes[25] = 6;
        return bytes;
    }

    private static LevelPackage Package(params (string Path, byte[] Bytes)[] files) =>
        Package(LevelPackageTests.Fixture(), files);

    private static LevelPackage Package(Dictionary<string, JsonNode> entries, params (string Path, byte[] Bytes)[] files)
    {
        using var stream = LevelPackageTests.Archive(entries);
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Update, leaveOpen: true))
            foreach (var file in files)
            {
                using var entry = zip.CreateEntry(file.Path).Open();
                entry.Write(file.Bytes);
            }
        stream.Position = 0;
        return LevelPackage.Read(stream);
    }

    [Fact]
    public void PerLevelPrecacheBuildsRealSpriteAnimationsAndDropsOnlyTheLevelSheet()
    {
        var package = Package(("animations/probe.png", Header()), (ManifestPath, Manifest.ToUtf8Bytes()));
        Assert.Equal(Manifest.ToJson(), package.SpriteAnimations[ManifestPath].ToJson());
        package.ValidateForRuntime();
        typeof(BaseEngine).GetProperty("CurrentLevelPackage")!.SetValue(Engine, package);
        Probe sprite = Engine.Entities.Create<Probe>();
        var sheet = Engine.GetSpriteSheetByName("Probe");
        Assert.Same(sheet, Engine.PrecacheLevelSpriteAnimation("Probe", ManifestPath));
        Assert.Same(sheet, sprite.SpriteSheet);
        Assert.Null(sheet.CurrentTexture);
        atlas.Verify(t => t.Dispose(), Times.Once);
        Assert.Equal(3, sheet.FrameCount);
        Assert.Equal(3, crops.Count);
        Assert.Equal(new Box(4, 2, 2, 0, 2, 2), sheet.GetFrame(1).SourceBox);
        Assert.Equal(new Box(0, 0, -2, -2, 2, 2), sheet.GetFrame(1).BoundingBox);
        Assert.Equal(new Box(0, 0, 1, -1, 2, 2), sheet.GetFrame(0).BoundingBox);
        Assert.Same(sheet.GetFrame(1), sheet.GetFrameSequence("Play")[6]);
        Assert.Same(sheet.GetFrame(1), sheet.GetFrameSequence("Stop")[3]);

        sprite.CreateResources();
        int ended = 0;
        sprite.AnimationEndEvent += (_, _) => ended++;
        void Check(string name, int[] poses, int finalTick)
        {
            sprite.CurrentAnimationName = name;
            var animation = sprite.CurrentAnimation;
            animation.StartFromBegin();
            foreach (int pose in poses)
            {
                Assert.Equal(sheet.GetFrame(pose).BoundingBox, animation.CurrentFrameBoundingBox);
                animation.NextFrame();
            }
            Assert.Equal(finalTick, animation.CurrentFrame);
        }
        Check("Play", [0, 1, 1, 2, 2, 2, 1, 0], 1);
        Assert.Equal(1, ended);
        Check("Stop", [2, 2, 2, 1, 1, 0, 0, 0], 5);
        Assert.Equal(2, ended);

        using var png = new MemoryStream(Header());
        var shared = Engine.PrecacheSpriteAnimation("Shared", Manifest, png);
        Assert.True(png.CanRead);
        Engine.ResetLevelAssetPrecache();
        Assert.Null(Engine.GetSpriteSheetByName("Probe"));
        Assert.Same(shared, Engine.GetSpriteSheetByName("Shared"));
        foreach (var crop in crops.Take(3)) crop.Verify(t => t.Dispose(), Times.Once);
        Engine.PrecacheEntityAssets<Probe>();
        Assert.NotNull(Engine.GetSpriteSheetByName("Probe"));
        Assert.NotSame(sheet, Engine.GetSpriteSheetByName("Probe"));
    }

    [Fact]
    public void MountedSheetsResolveTheSiblingOnceAndReplayAfterADeviceReset()
    {
        var assembly = new Mock<Assembly>();
        assembly.Setup(a => a.GetName()).Returns(new AssemblyName("TestAssets"));
        assembly.Setup(a => a.GetManifestResourceNames()).Returns(new[] { "Sprites/test.xanim", "Sprites/probe.png" });
        assembly.Setup(a => a.GetManifestResourceStream("Sprites/test.xanim")).Returns(() => new MemoryStream(Manifest.ToUtf8Bytes()));
        assembly.Setup(a => a.GetManifestResourceStream("Sprites/probe.png")).Returns(() => new MemoryStream(Header()));
        Engine.RegisterAssetAssembly(assembly.Object);

        var sheet = Engine.PrecacheSpriteAnimation("Mounted", "Sprites/test.xanim");
        Assert.Same(sheet, Engine.PrecacheSpriteAnimation("Mounted", @"Sprites\test.xanim"));
        Assert.Throws<DuplicateSpriteSheetNameException>(() => Engine.PrecacheSpriteAnimation("Mounted", "other.xanim"));
        assembly.Verify(a => a.GetManifestResourceStream("Sprites/probe.png"), Times.Once);
        sheet.Dispose();
        sheets.Clear();
        SetField("spriteSheetsByName", new Dictionary<string, int>());
        typeof(BaseEngine).GetMethod("RecallPrecacheActions", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(Engine, null);
        var restored = Engine.GetSpriteSheetByName("Mounted");
        Assert.NotSame(sheet, restored);
        Assert.Equal(7, restored.GetFrameSequence("Play").Count);
        assembly.Verify(a => a.GetManifestResourceStream("Sprites/probe.png"), Times.Exactly(2));
    }

    [Fact]
    public void ResetDoesNotReplayThePreviousLevelsAnimationDeclarations()
    {
        var package = Package((ManifestPath, Manifest.ToUtf8Bytes()), ("animations/probe.png", Header()));
        var current = typeof(BaseEngine).GetProperty("CurrentLevelPackage")!;
        current.SetValue(Engine, package);
        Engine.PrecacheEntityAssets<Probe>();
        Assert.NotNull(Engine.GetSpriteSheetByName("Probe"));
        Engine.ResetLevelAssetPrecache();
        current.SetValue(Engine, Package());
        typeof(BaseEngine).GetMethod("RecallPrecacheActions", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(Engine, null);
        Assert.Null(Engine.GetSpriteSheetByName("Probe"));
    }

    [Theory]
    [InlineData("forward", 0, 0, "012")]
    [InlineData("reverse", 2, -1, "210210")]
    [InlineData("pingpong", 0, 0, "0121")]
    [InlineData("pingpong_reverse", 0, 0, "2101")]
    [InlineData("pingpong", 1, -1, "012")]
    [InlineData("pingpong", 2, -1, "01210")]
    [InlineData("pingpong_reverse", 3, -1, "2101210")]
    public void DurationsAndRepeatCountsFollowDirectionalPasses(string direction, int repeat, int loop, string order)
    {
        var input = Manifest with
        {
            Frames = Manifest.Frames.Select(f => f with { DurationMs = 17 }).ToArray(),
            Tags = [new("A", 0, 2, direction, repeat)]
        };
        var sequence = Assert.Single(SpriteAnimationManifest.Parse(input.ToJson()).BuildSequences());
        Assert.Equal(order.Select(c => c - '0'), sequence.FrameIndices);
        Assert.Equal(loop, sequence.LoopFromFrame);
    }

    [Fact]
    public void UntaggedAndSingleFrameInputsAlwaysHaveAPlayableTick()
    {
        var input = Manifest with { Tags = [], Frames = [new(0, 0, 1, 0, 0)] };
        var fallback = Assert.Single(input.BuildSequences());
        Assert.Equal("Default", fallback.Name);
        Assert.Equal(0, Assert.Single(fallback.FrameIndices));
        var single = input with { Tags = [new("One", 0, 0, "pingpong_reverse", 3)] };
        Assert.Equal(new[] { 0, 0, 0 }, Assert.Single(single.BuildSequences()).FrameIndices);
    }

    [Fact]
    public void FailedCropsReleaseBothTheAtlasAndCompletedTexturesBeforeRetry()
    {
        host.Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new CropSheet(crops, failAfter: 1));
        using var png = new MemoryStream(Header());
        Assert.Throws<InvalidOperationException>(() => Engine.PrecacheSpriteAnimation("Probe", Manifest, png));
        Assert.Null(Engine.GetSpriteSheetByName("Probe"));
        atlas.Verify(t => t.Dispose(), Times.Once);
        Assert.Single(crops).Verify(t => t.Dispose(), Times.Once);
    }

    [Fact]
    public void InvalidInputsDoNotPublishASheetOrLeakDecodedTextures()
    {
        using var wrongSize = new MemoryStream(Header(5));
        Assert.Throws<InvalidDataException>(() => Engine.PrecacheSpriteAnimation("Bad", Manifest, wrongSize));
        host.Verify(e => e.CreateImageTextureFromStream(It.IsAny<Stream>(), true), Times.Never);
        using var png = new MemoryStream(Header());
        atlas.SetupGet(t => t.Width).Returns(4);
        Assert.Throws<InvalidDataException>(() => Engine.PrecacheSpriteAnimation("Bad", Manifest, png));
        atlas.Verify(t => t.Dispose(), Times.Once);
        Assert.Null(Engine.GetSpriteSheetByName("Bad"));
        Assert.Empty(crops);
        typeof(BaseEngine).GetProperty("LevelAssetsPrecached")!.SetValue(Engine, true);
        Assert.Throws<InvalidOperationException>(() => Engine.PrecacheSpriteAnimation("Late", Manifest, png));
        Assert.Throws<InvalidOperationException>(() => Engine.PrecacheLevelSpriteAnimation("Late", ManifestPath));
    }

    [Fact]
    public void ManifestAndPackageLimitsAreCheckedBeforeExpandingOrDecoding()
    {
        Assert.Throws<InvalidDataException>(() => SpriteAnimationManifest.Parse("{}"));
        Assert.Throws<InvalidDataException>(() => (Manifest with { Image = "../probe.png" }).Validate());
        Assert.Throws<InvalidDataException>(() => (Manifest with { Image = @"..\probe.png" }).Validate());
        Assert.Throws<InvalidDataException>(() => (Manifest with { Frames = [new(0, 0, 0, 1, 1)] }).Validate());
        Assert.Throws<InvalidDataException>(() => (Manifest with { Frames = [new(0, 0, 50, int.MaxValue, 1)] }).Validate());
        Assert.Throws<InvalidDataException>(() => (Manifest with { Tags = [new("A", 1, 2), new("A", 0, 0)] }).Validate());
        Assert.Throws<InvalidDataException>(() => (Manifest with { Tags = [new("A", 0, 3)] }).Validate());
        Assert.Throws<InvalidDataException>(() => (Manifest with { Tags = [new("A", 1, 2, "bad")] }).Validate());
        Assert.Throws<InvalidDataException>(() => (Manifest with
        {
            Frames = [new(0, 0, 65535, 0, 0)], Tags = [new("Long", 0, 0, "forward", 65535)]
        }).Validate());
        Assert.Throws<InvalidDataException>(() => (Manifest with { Image = "con.layer.png" }).Validate());
        Assert.Throws<InvalidDataException>(() => (Manifest with { Image = "LPT7.png" }).Validate());
        var data = Manifest.ToUtf8Bytes();
        Assert.Throws<InvalidDataException>(() => Package((ManifestPath, data)));
        Assert.Throws<InvalidDataException>(() => Package((ManifestPath, data), ("animations/probe.png", Header(4))));
        Assert.Throws<InvalidDataException>(() => Package((ManifestPath, data), ("animations/probe.png", Header(8192, 8192))));
        Assert.Throws<InvalidDataException>(() => Package((ManifestPath, data), ("animations/probe.png", Header()),
            ("animations/PROBE.png", Header())));
        Assert.Throws<InvalidDataException>(() => Package(("animations/../probe.xanim", data), ("probe.png", Header())));
    }
}
