using System.IO.Compression;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class SpriteAnimationRuntimeTests
{
    private static JsonObject Prop(string name, string asset = ManifestPath, string tag = null)
    {
        var data = new JsonObject
        {
            ["TargetName"] = name,
            ["Origin"] = new JsonObject { ["x"] = 24, ["y"] = 36 }
        };
        if (asset != null) data["AnimationAsset"] = asset;
        if (tag != null) data["AnimationTag"] = tag;
        return new JsonObject { ["ClassName"] = "prop_sprite", ["Properties"] = data };
    }

    private static LevelPackage PropPackage(params JsonObject[] entities)
    {
        var entries = LevelPackageTests.Fixture();
        entries["entities/entities.json"] = new JsonArray(entities);
        return Package(entries, (ManifestPath, Manifest.ToUtf8Bytes()), ("animations/probe.png", Header()),
            ("animations/unused.xanim", (Manifest with { Image = "unused.png", Tags = [] }).ToUtf8Bytes()),
            ("animations/unused.png", Header()));
    }

    private void LoadProps(LevelPackage package, LevelPackage root = null)
    {
        package.ValidateForRuntime();
        Assert.Empty(package.InspectEntities());
        host.Verify(e => e.CreateImageTextureFromStream(It.IsAny<Stream>(), true), Times.Never);

        typeof(BaseEngine).GetProperty("CurrentLevelPackage")!.SetValue(Engine, root ?? package);
        Engine.spawnedEntities = new EntitySet<Entity>();
        Engine.precacheActions[typeof(Camera).AssemblyQualifiedName!] = new PrecacheAction(typeof(Camera)) { Called = true };
        Camera camera = Engine.Entities.Create<Camera>(new { Width = (FixedSingle)64, Height = (FixedSingle)64 });
        camera.NoConstraints = true;
        camera.SetOrigin((32, 32), false);
        SetField("camera", Engine.Entities.GetReferenceTo(camera));

        new JsonLevelLoader(package, root).ApplyEntities(Engine);
        foreach (var prop in Engine.Entities.OfType<PropSprite>().Where(p => p.Spawning))
        {
            prop.NotifySpawn();
            prop.PostSpawn();
        }
        typeof(BaseEngine).GetProperty("LevelAssetsPrecached")!.SetValue(Engine, true);
    }

    [Fact]
    public void AuthoredPropsShareOneLevelSheetButRunIndependentTagsAtTheirPlacedPivots()
    {
        var first = Prop("first");
        first["Outputs"] = new JsonArray(new JsonObject
        {
            ["id"] = Guid.NewGuid().ToString(), ["output"] = "OnAnimationEnd",
            ["target"] = "second", ["input"] = "PlayAnimation", ["once"] = true
        });
        var second = Prop("second", "ANIMATIONS/PROBE.XANIM", "Stop");
        second["EditorClassName"] = "hanging_light";
        LoadProps(PropPackage(first, second));

        var left = Engine.Entities.OfType<PropSprite>().Single(p => p.TargetName == "first");
        var right = Engine.Entities.OfType<PropSprite>().Single(p => p.TargetName == "second");
        Assert.Equal("Play", left.CurrentAnimationName);
        Assert.Equal("Stop", right.CurrentAnimationName);
        Assert.True(left.Static);
        Assert.False(left.CheckCollisionWithWorld);
        Assert.False(left.CheckTouchingEntities);
        Assert.Same(left.SpriteSheet, right.SpriteSheet);
        Assert.Same(left.SpriteSheet, Assert.Single(sheets));
        Assert.Equal(3, crops.Count);
        Assert.Equal(new Box(24, 36, 25, 35, 2, 2), left.Hitbox);
        Assert.Equal(new Box(24, 36, 23, 36, 2, 2), right.Hitbox);

        var ended = new List<string>();
        right.AnimationCompleted += (_, tag) => ended.Add(tag);
        for (int i = 0; i < 7; i++)
        {
            left.DoFrame();
            left.PostThink();
            right.DoFrame();
            right.PostThink();
            if (i == 0) Assert.Equal(new Box(24, 36, 22, 34, 2, 2), left.Hitbox);
        }
        Assert.Equal(new Vector(24, 36), left.Origin);
        Assert.Equal(0, left.CurrentAnimation.CurrentFrame);
        Assert.Equal(5, right.CurrentAnimation.CurrentFrame);
        Assert.Equal("Stop", Assert.Single(ended));
        Engine.EntityOutputs.Drain();
        Assert.Equal("Play", right.CurrentAnimationName);
        Assert.Equal(0, right.CurrentAnimation.CurrentFrame);
        host.Verify(e => e.CreateImageTextureFromStream(It.IsAny<Stream>(), true), Times.Once);

        string sheetName = left.SpriteSheetName;
        Engine.ResetLevelAssetPrecache();
        Assert.Null(Engine.GetSpriteSheetByName(sheetName));
        foreach (var crop in crops) crop.Verify(t => t.Dispose(), Times.Once);
    }

    [Fact]
    public void ResourceViewPrecacheRetainsTheSelectedPackageAcrossDeviceRecreation()
    {
        using var stream = LevelResourcePackageTests.Package();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Update, true))
        using (var entry = archive.GetEntry("resources/snapshots/shared.xlevel")!.Open())
        using (var snapshot = new ZipArchive(entry, ZipArchiveMode.Update, true))
        {
            using (var writer = new StreamWriter(snapshot.CreateEntry("entities/entities.json").Open()))
                writer.Write(new JsonArray(Prop("variant", tag: "Stop")).ToJsonString());
            using (var manifest = snapshot.CreateEntry(ManifestPath).Open())
                manifest.Write(Manifest.ToUtf8Bytes());
            using (var image = snapshot.CreateEntry("animations/probe.png").Open())
                image.Write(Header());
        }
        stream.Position = 0;
        var root = LevelPackage.Read(stream);
        Assert.Empty(root.SpriteAnimations);
        LoadProps(root.ForResources(new(1, 0, 0)), root);
        var prop = Assert.Single(Engine.Entities.OfType<PropSprite>());
        var before = prop.SpriteSheet;
        before.Dispose();
        sheets.Clear();
        SetField("spriteSheetsByName", new Dictionary<string, int>());
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        using (var scope = (IDisposable)typeof(BaseEngine).GetMethod("BeginAssetPrecache", flags)!.Invoke(Engine, null)!)
            typeof(BaseEngine).GetMethod("RecallPrecacheActions", flags)!.Invoke(Engine, null);
        prop.OnDeviceReset();
        Assert.NotSame(before, prop.SpriteSheet);
        Assert.Equal("Stop", prop.CurrentAnimationName);
        Assert.Equal(new Box(0, 0, -1, 0, 2, 2), prop.CurrentAnimation.CurrentFrameBoundingBox);
        host.Verify(e => e.CreateImageTextureFromStream(It.IsAny<Stream>(), true), Times.Exactly(2));
    }

    [Fact]
    public void AnimationInputsChangeTheCurrentTagWithoutLoadingAssetsDuringGameplay()
    {
        var node = Prop("lamp", tag: "Stop");
        node["Properties"]["Animating"] = false;
        LoadProps(PropPackage(node));
        var prop = Assert.Single(Engine.Entities.OfType<PropSprite>());
        var outputs = Engine.EntityOutputs;
        prop.PostThink();
        Assert.Equal(0, prop.CurrentAnimation.CurrentFrame);
        outputs.FireTextInput("lamp", "ResumeAnimation");
        prop.PostThink();
        Assert.Equal(1, prop.CurrentAnimation.CurrentFrame);
        outputs.FireTextInput("lamp", "PauseAnimation");
        prop.PostThink();
        Assert.Equal(1, prop.CurrentAnimation.CurrentFrame);
        outputs.FireTextInput("lamp", "PlayAnimation", "Play");
        Assert.Equal("Play", prop.CurrentAnimationName);
        Assert.Equal(0, prop.CurrentAnimation.CurrentFrame);
        prop.PostThink();
        outputs.FireTextInput("lamp", "Disable");
        Assert.False(prop.Visible);
        prop.PostThink();
        Assert.Equal(1, prop.CurrentAnimation.CurrentFrame);
        outputs.FireTextInput("lamp", "Toggle");
        Assert.True(prop.Visible);
        prop.PostThink();
        Assert.Equal(2, prop.CurrentAnimation.CurrentFrame);
        outputs.FireTextInput("lamp", "RestartAnimation");
        Assert.Equal(0, prop.CurrentAnimation.CurrentFrame);
        Assert.Throws<ArgumentException>(() => prop.PlayAnimation("missing"));
        Assert.Equal("Play", prop.CurrentAnimationName);
        Assert.Equal("Stop", prop.AnimationTag);
        Assert.Equal(0, outputs.IsolatedCount);
        host.Verify(e => e.CreateImageTextureFromStream(It.IsAny<Stream>(), true), Times.Once);
    }

    [Fact]
    public void DormantPropPreparesDefaultTagBeforeGameplayAndSpawnsWithoutNewIo()
    {
        var node = Prop("far", "animations/unused.xanim", " ");
        var properties = node["Properties"]!;
        properties["SpawnOnNear"] = true;
        properties["SpawnOnCameraColumn"] = false;
        properties["Origin"] = new JsonObject { ["x"] = 190, ["y"] = 190 };
        LoadProps(PropPackage(node));
        var prop = Assert.Single(Engine.Entities.OfType<PropSprite>());
        Assert.True(prop.ResourcesCreated);
        Assert.False(prop.Alive);
        Assert.False(prop.Spawning);
        prop.Spawn();
        prop.NotifySpawn();
        prop.PostSpawn();
        Assert.Equal("Default", prop.CurrentAnimationName);
        Assert.Equal(0, prop.CurrentAnimation.LoopFromFrame);
        host.Verify(e => e.CreateImageTextureFromStream(It.IsAny<Stream>(), true), Times.Once);
    }

    [Theory]
    [InlineData(null, "Play")]
    [InlineData("", "Play")]
    [InlineData("animations/missing.xanim", null)]
    [InlineData("probe.xanim", "Stop")]
    [InlineData(@"animations\probe.xanim", "Play")]
    [InlineData("animations/./probe.xanim", "Play")]
    [InlineData("animations/../animations/probe.xanim", "Play")]
    [InlineData("animations/probe.png", null)]
    [InlineData(ManifestPath, "play")]
    [InlineData(ManifestPath, "Default")]
    [InlineData("animations/unused.xanim", "Play")]
    public void InvalidPropReferencesAreCaughtDuringHeadlessPreflight(string asset, string tag)
    {
        var package = PropPackage(Prop("invalid", asset, tag));
        Assert.Throws<InvalidDataException>(package.ValidateForRuntime);
        var error = Assert.Single(package.InspectEntities());
        Assert.Equal("prop_sprite", error.ClassName);
        Assert.Contains("animation", error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(sheets);
        Assert.Empty(Engine.Entities);
    }

    [Fact]
    public void PlacementAndEditorReadTheSameOptionalKeysAndRejectDuplicateSpellings()
    {
        var legacy = PropSprite.ReadAnimationBinding(JsonSerializer.SerializeToElement(new
        {
            AnimationAsset = (string)null, AnimationTag = "  "
        }));
        Assert.Null(legacy.Asset);
        Assert.Null(legacy.Tag);
        var mapped = PropSprite.ReadAnimationBinding(JsonSerializer.SerializeToElement(new
        {
            animationasset = ManifestPath, animationtag = "Stop", unrelated = 123
        }));
        Assert.Equal((ManifestPath, "Stop"), mapped);
        var node = Prop("duplicate");
        node["Properties"]["animationasset"] = ManifestPath;
        var package = PropPackage(node);
        Assert.Throws<InvalidDataException>(package.ValidateForRuntime);
    }

    [Fact]
    public void AnimationKeysMustBeStringsEvenWhenRawJsonMatchesATag()
    {
        var node = Prop("invalid");
        node["Properties"]["AnimationTag"] = 123;
        var package = PropPackage(node);
        Assert.Throws<InvalidDataException>(package.ValidateForRuntime);
        Assert.Contains("AnimationTag", Assert.Single(package.InspectEntities()).Message);
    }

    [Theory]
    [InlineData("CurrentAnimationName", "Play")]
    [InlineData("currentanimationindex", "0")]
    public void AttachedTagRemainsAuthoritativeAfterSpawnRestoresLegacyProperties(string key, string value)
    {
        var node = Prop("signal", tag: "Stop");
        node["Properties"][key] = value;
        LoadProps(PropPackage(node));
        var prop = Assert.Single(Engine.Entities.OfType<PropSprite>());
        Assert.Equal("Stop", prop.CurrentAnimationName);
        prop.PlayAnimation("Play");
        Assert.Equal("Play", prop.CurrentAnimationName);
    }

    [Fact]
    public void AttachedRgbaSpriteDoesNotLookUpTheRedChannelInALegacyPalette()
    {
        var palette = new Mock<Palette>().Object;
        SetField("precachedPalettes", new List<Palette> { palette });
        SetField("precachedPalettesByName", new Dictionary<string, int> { ["Indexed"] = 0 });
        var node = Prop("signal");
        node["Properties"]["PaletteName"] = "Indexed";
        LoadProps(PropPackage(node));
        var animated = Assert.Single(Engine.Entities.OfType<PropSprite>());
        Assert.Equal("Indexed", animated.PaletteName);
        Assert.Null(Engine.WorldSpritePalette(animated));
        Assert.Same(palette, Engine.WorldSpritePalette(new PropSprite { PaletteName = "Indexed" }));
    }

    [Fact]
    public void PropsMirrorOnlyWhenTheStartupDirectionDiffersFromTheDefault()
    {
        Engine.DrawScale = FixedSingle.ONE;
        var normal = Prop("normal");
        normal["Properties"]["Direction"] = "RIGHT";
        var mirror = Prop("mirror");
        mirror["Properties"]["Direction"] = "LEFT";
        var flip = Prop("flip", tag: "Stop");
        flip["Properties"]["UpsideDown"] = true;
        LoadProps(PropPackage(normal, mirror, flip));
        var props = Engine.Entities.OfType<PropSprite>().ToDictionary(p => p.TargetName);
        Assert.Equal(new Box(24, 36, 25, 35, 2, 2), props["normal"].DrawBox);
        Assert.Equal(new Box(24, 36, 21, 35, 2, 2), props["mirror"].DrawBox);
        Assert.Equal(new Box(24, 36, 23, 34, 2, 2), props["flip"].DrawBox);
    }

    [Fact]
    public void UnconfiguredPropsKeepTheLegacySheetPathAndLeaveUnreferencedAssetsAlone()
    {
        var package = PropPackage(Prop("legacy", null));
        package.ValidateForRuntime();
        typeof(BaseEngine).GetProperty("CurrentLevelPackage")!.SetValue(Engine, package);
        Engine.spawnedEntities = new EntitySet<Entity>();
        new JsonLevelLoader(package).ApplyEntities(Engine);
        var unconfigured = Assert.Single(Engine.Entities.OfType<PropSprite>());
        Assert.Null(unconfigured.SpriteSheet);
        host.Verify(e => e.CreateImageTextureFromStream(It.IsAny<Stream>(), true), Times.Never);

        using var stream = new MemoryStream(Header());
        var sheet = Engine.PrecacheSpriteAnimation("Existing", Manifest, stream);
        PropSprite legacy = Engine.Entities.Create<PropSprite>(new { SpriteSheetName = sheet.Name, InitialAnimationName = "Stop" });
        legacy.CreateResources();
        Assert.Same(sheet, legacy.SpriteSheet);
        Assert.Equal("Stop", legacy.InitialAnimationName);
        Assert.Equal(2, legacy.Animations.Count);
        Engine.ResetLevelAssetPrecache();
        Assert.Same(sheet, Engine.GetSpriteSheetByName("Existing"));
    }
}
