using Moq;
using Moq.Protected;
using System.Reflection;
using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public class LevelReaderTests : IDisposable
{
    private readonly Mock<BaseEngine> engine = new();
    private readonly List<MemoryTexture> textures = [];

    public LevelReaderTests()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine.Object);
        var world = Activator.CreateInstance(typeof(World), BindingFlags.Instance | BindingFlags.NonPublic, null, [1, 1], null);
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine.Object, world);
        SetField("precachedPalettes", new List<Palette>());
        SetField("precachedPalettesByName", new Dictionary<string, int>());
        engine.Setup(value => value.CreateEmptyTexture(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<Format>()))
            .Returns((int width, int height, Format format) =>
            {
                var texture = new MemoryTexture(width, height, format);
                textures.Add(texture);
                return texture;
            });
        engine.Setup(value => value.CreateDataStream(It.IsAny<IntPtr>(), It.IsAny<int>(), true, true))
            .Returns((IntPtr pointer, int length, bool read, bool write) =>
            {
                var stream = new Mock<DataStream>();
                int position = 0;
                stream.Setup(value => value.Write(It.IsAny<int>())).Callback<int>(value =>
                {
                    Marshal.WriteInt32(pointer + position, value);
                    position += 4;
                });
                return stream.Object;
            });
        engine.Protected().Setup<Palette>("CreatePalette", ItExpr.IsAny<ITexture>(), ItExpr.IsAny<int>(), ItExpr.IsAny<string>(), ItExpr.IsAny<int>())
            .Returns((ITexture texture, int index, string name, int count) => new MemoryPalette(texture, index, name, count).Initialize());
        engine.Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns((int id) => new Mock<Scene>(id).Object);
    }

    private void SetField(string name, object value)
    {
        typeof(BaseEngine).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine.Object, value);
    }

    [Theory]
    [InlineData("aboveActors")]
    [InlineData("visible")]
    [InlineData("downLayerVisible")]
    [InlineData("upLayerVisible")]
    public void InvalidLayerFlagsFailBeforeAllocatingGraphics(string flag)
    {
        var fixture = LevelPackageTests.Fixture(); fixture["layouts/layouts.json"][0]![flag] = "true";
        using var stream = LevelPackageTests.Archive(fixture);
        Assert.Throws<InvalidDataException>(() => new LevelReader().Load(stream)); Assert.Empty(textures);
    }

    [Fact]
    public void AdditionalTileGridsOwnTheirGeometryGraphicsAndUnloadLifetime()
    {
        var fixture = LevelPackageTests.Fixture();
        var layouts = fixture["layouts/layouts.json"].AsArray();
        var extra = layouts[0]!.DeepClone(); extra["name"] = "Clouds"; extra["parentLayout"] = "ForegroundLayout"; extra["aboveActors"] = true; extra["downLayerVisible"] = false; extra["opacity"] = 0.5;
        layouts.Add(extra);
        using var stream = LevelPackageTests.Archive(fixture);
        var loader = new JsonLevelLoader(LevelPackage.Read(stream)); loader.Apply(engine.Object);
        var grid = Assert.Single(engine.Object.World.DecorativeLayers);
        Assert.Equal("Clouds", grid.Name); Assert.True(grid.AboveActors); Assert.False(grid.Background); Assert.False(grid.DownLayerVisible);
        Assert.NotNull(grid[0,0]); Assert.NotNull(grid.Tilemap); Assert.NotSame(grid.Tilemap,engine.Object.ForegroundTilemap);
        Assert.Equal(0.5f, grid.FadingControl.FadingLevel.W);
        var originalTexture = grid.Tilemap; loader.ApplyGraphics(engine.Object);
        Assert.NotSame(originalTexture,grid.Tilemap); Assert.NotNull(engine.Object.ForegroundTilemap);
        engine.Object.World.Clear(); Assert.Empty(engine.Object.World.DecorativeLayers); Assert.Null(grid.Tilemap);
    }

    [Fact]
    public void SourceMapLookupAccountsForReservedTransparentAtlasSlotAndChecksTheSourceExtent()
    {
        using var stream = LevelPackageTests.Archive(LevelPackageTests.Fixture());
        var package = LevelPackage.Read(stream);
        var loader = new JsonLevelLoader(package);
        loader.Apply(engine.Object);
        SetField("customLevel", loader);
        string tilemap = package.Resources("tilemaps").First().GetProperty("name").GetString()!;
        var resolved = engine.Object.ResolveLevelMap(tilemap, 0);
        Assert.Equal(1, resolved.ID);
        Assert.Same(engine.Object.World.ForegroundLayout.GetMapByID(1), resolved);
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.Object.ResolveLevelMap(tilemap, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.Object.ResolveLevelMap(tilemap, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.Object.ResolveLevelMap("missing", 0));
    }

    [Fact]
    public void NormalReaderBuildsWorldAndWritesUsingRowPitch()
    {
        using var stream = LevelPackageTests.Archive(LevelPackageTests.Fixture(true, true));
        new LevelReader().Load(stream);
        var world = engine.Object.World;
        Assert.Equal(1, world.ForegroundLayout.SceneRowCount);
        var map = world.ForegroundLayout[0, 0][0, 0][0, 0];
        Assert.Equal(1, map.ID);
        Assert.Equal(1, (int) map.CollisionData);
        Assert.True(map[0, 0].Flipped);
        Assert.True(map[0, 0].Mirrored);
        Assert.True(map[0, 0].UpLayer);
        Assert.Equal(32, engine.Object.ForegroundPalette.Count);
        Assert.Equal(Color.FromRgba(0xFF0000FF), engine.Object.ForegroundPalette.GetColor(0));
        var atlas = (MemoryTexture) engine.Object.ForegroundTilemap;
        Assert.Equal(16 + (7 + 7 * 2) % 16, atlas.Bytes[16]);
        Assert.Equal(16 + (6 + 7 * 2) % 16, atlas.Bytes[atlas.Pitch + 16]);
        Assert.Equal(0, atlas.Bytes[512]); // Row padding must remain untouched.
    }

    [Fact]
    public void InvalidReferencesDoNotMutateWorldOrAllocateTextures()
    {
        var original = engine.Object.World;
        var fixture = LevelPackageTests.Fixture();
        fixture["blocks/blocks.json"][0]!["maps"]![0]![0] = 999;
        using var stream = LevelPackageTests.Archive(fixture);
        Assert.Throws<InvalidDataException>(() => new LevelReader().Load(stream));
        Assert.Same(original, engine.Object.World);
        Assert.Null(original.ForegroundLayout[0, 0]);
        Assert.Empty(textures);
    }

    [Fact]
    public void UnknownEntitiesAreRejectedBeforeWorldMutation()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(System.Text.Json.Nodes.JsonNode.Parse("""{"ClassName":"unknown","Properties":{}}"""));
        using var stream = LevelPackageTests.Archive(fixture);
        Assert.Throws<InvalidDataException>(() => new LevelReader().Load(stream));
        Assert.Empty(textures);
    }

    [Fact]
    public void MissingCheckpointIsRejectedBeforeWorldMutation()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(System.Text.Json.Nodes.JsonNode.Parse("""{"ClassName":"trigger_checkpoint","Properties":{"id":1,"origin":{"x":10,"y":20}}}"""));
        using var stream = LevelPackageTests.Archive(fixture);
        Assert.Throws<InvalidDataException>(() => new LevelReader().Load(stream));
        Assert.Empty(textures);
    }

    [Fact]
    public void RepeatedLoadReusesPaletteAndReplacesLayout()
    {
        var reader = new LevelReader();
        using (var first = LevelPackageTests.Archive(LevelPackageTests.Fixture()))
            reader.Load(first);
        var palette = engine.Object.ForegroundPalette;
        using (var second = LevelPackageTests.Archive(LevelPackageTests.Fixture()))
            reader.Load(second);
        Assert.Same(palette, engine.Object.ForegroundPalette);
        Assert.Equal(1, engine.Object.World.ForegroundLayout[0, 0][0, 0][0, 0].ID);
    }

    public void Dispose()
    {
        foreach (var texture in textures)
            texture.Dispose();
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, null);
    }

    private sealed class MemoryTexture : ITexture
    {
        private GCHandle pin;
        public int Width
        {
            get;
        }
        public int Height
        {
            get;
        }
        public Format Format
        {
            get;
        }
        public int Pitch
        {
            get;
        }
        public byte[] Bytes
        {
            get;
        }
        public IRenderTarget RenderTarget => throw new NotSupportedException();

        public MemoryTexture(int width, int height, Format format)
        {
            Width = width;
            Height = height;
            Format = format;
            Pitch = width * (format == Format.L8 ? 1 : 4) + 16;
            Bytes = new byte[Pitch * height];
            pin = GCHandle.Alloc(Bytes, GCHandleType.Pinned);
        }

        public DataRectangle LockRectangle(bool discard = false)
        {
            return new(pin.AddrOfPinnedObject(), Pitch);
        }

        public void UnlockRectangle()
        {
        }
        public void Dispose()
        {
            if (pin.IsAllocated)
                pin.Free();
        }
    }

    private sealed class MemoryPalette(ITexture texture, int index, string paletteName, int count) : Palette
    {
        public override int LookupColor(Color color, int start, int count)
        {
            throw new NotSupportedException();
        }

        public override Color GetColor(int index)
        {
            var data = texture.LockRectangle();
            return Color.FromBgra(Marshal.ReadInt32(data.DataPointer + index * 4));
        }
        public override void SetColor(ITexture palette, int index, Color color)
        {
            throw new NotSupportedException();
        }

        protected override void SerializeContent(ISerializer serializer)
        {
            throw new NotSupportedException();
        }

        public MemoryPalette Initialize()
        {
            Texture = texture;
            Index = index;
            name = paletteName;
            Count = count;
            return this;
        }
    }
}
