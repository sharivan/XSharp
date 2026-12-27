using System.Text.Json;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class TiledXmlReaderTests : IDisposable
{
    private readonly string root = Directory.CreateTempSubdirectory("xsharp-tiled-xml-").FullName;

    private string Write(string relative, string content)
    {
        string path = Path.Combine(root, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
        return path;
    }

    private JsonElement Map(string xml) => TiledXmlReader.ReadMap(Write("level.tmx", xml));

    [Fact]
    public void TilesetsPreserveRelativeReferencesMetadataAndTypedCollisionProperties()
    {
        var map = Map("""
            <map version="1.10" orientation="orthogonal" tilewidth="16" tileheight="16" width="2" height="1">
             <tileset firstgid="1" source="sets/world.tsx"/>
             <tileset firstgid="3" name="Grass" tilewidth="16" tileheight="16" tilecount="1" columns="1">
              <image source="tiles/grass.png" width="16" height="16" trans="ff00aa"/>
              <tile id="0" type="Ground">
               <properties><property name="collision" type="int" value="4"/><property name="solid" type="bool" value="true"/></properties>
               <animation><frame tileid="0" duration="120"/></animation>
              </tile>
             </tileset>
            </map>
            """);
        Assert.Equal("map", map.GetProperty("type").GetString());
        Assert.Equal("1.10", map.GetProperty("version").GetString());
        var sets = map.GetProperty("tilesets");
        Assert.Equal("sets/world.tsx", sets[0].GetProperty("source").GetString());
        Assert.Equal(3, sets[1].GetProperty("firstgid").GetInt32());
        Assert.Equal("#ff00aa", sets[1].GetProperty("transparentcolor").GetString());
        Assert.Equal("tiles/grass.png", sets[1].GetProperty("image").GetString());
        Assert.Equal(16, sets[1].GetProperty("imagewidth").GetInt32());
        var tile = sets[1].GetProperty("tiles")[0];
        Assert.Equal("Ground", tile.GetProperty("type").GetString());
        Assert.Equal(4, tile.GetProperty("properties")[0].GetProperty("value").GetInt32());
        Assert.True(tile.GetProperty("properties")[1].GetProperty("value").GetBoolean());
        Assert.Equal(120, tile.GetProperty("animation")[0].GetProperty("duration").GetInt32());

        var tsx = TiledXmlReader.ReadTileset(Write("sets/world.tsx", """
            <tileset name="World" tilewidth="16" tileheight="16" spacing="1" margin="2" columns="2" tilecount="2">
             <tileoffset x="-1" y="2"/><image source="../rocks &amp; ice.png" width="37" height="20"/>
             <tile id="1"><objectgroup><object id="1" x="0" y="8" width="16" height="8"/></objectgroup></tile>
            </tileset>
            """));
        Assert.Equal("tileset", tsx.GetProperty("type").GetString());
        Assert.Equal("../rocks & ice.png", tsx.GetProperty("image").GetString());
        Assert.Equal(-1, tsx.GetProperty("tileoffset").GetProperty("x").GetInt32());
        Assert.Equal(20, tsx.GetProperty("imageheight").GetInt32());
        Assert.Equal(8, tsx.GetProperty("tiles")[0].GetProperty("objectgroup").GetProperty("objects")[0].GetProperty("height").GetDouble());
    }

    [Fact]
    public void XmlTilesetKeepsTheUnsupportedTerrainMarkersForImportWarnings()
    {
        var source = Map("""
            <map><tileset firstgid="1"><terraintypes/><wangsets/></tileset></map>
            """);
        var set = source.GetProperty("tilesets")[0];
        Assert.True(set.TryGetProperty("terrains", out _));
        Assert.True(set.TryGetProperty("wangsets", out _));
    }

    [Fact]
    public void RawAndCsvLayersKeepUnsignedGidsAndCellOrder()
    {
        var map = Map("""
            <map>
             <layer width="2" height="2"><data><tile gid="2147483649"/><tile/><tile gid="1610612737"/><tile gid="268435458"/></data></layer>
             <layer width="2" height="2"><data encoding="csv">
               2147483649, 0,
               1610612737, <![CDATA[268435458]]>,
             </data></layer>
            </map>
            """);
        foreach (var layer in map.GetProperty("layers").EnumerateArray())
        {
            Assert.Equal("tilelayer", layer.GetProperty("type").GetString());
            Assert.Equal(new uint[] { 0x80000001, 0, 0x60000001, 0x10000002 },
                layer.GetProperty("data").EnumerateArray().Select(cell => cell.GetUInt32()));
        }
    }

    [Theory]
    [InlineData("", "AQAAgA==")]
    [InlineData("zlib", "eJxjZGBoAAAAiACC")]
    [InlineData("gzip", "H4sIAAAAAAAACmNkYGgAAFk7QHQEAAAA")]
    public void ChunksInheritEncodingAndKeepNegativeCoordinates(string compression, string encoded)
    {
        var map = Map($"""
            <map infinite="1">
             <layer><data encoding="base64" compression="{compression}"><chunk x="-3" y="-2" width="1" height="1">
                {encoded}
             </chunk></data></layer>
             <layer><data encoding="csv"><chunk x="2" y="0" width="1" height="1">2</chunk><chunk x="-1" y="3" width="1" height="1">4</chunk></data></layer>
             <layer><data><chunk x="0" y="0" width="1" height="1"><tile gid="3"/></chunk></data></layer>
             <layer><data encoding="csv"/></layer>
            </map>
            """);
        Assert.True(map.GetProperty("infinite").GetBoolean());
        var layers = map.GetProperty("layers");
        Assert.Equal("base64", layers[0].GetProperty("encoding").GetString());
        Assert.Equal(compression, layers[0].GetProperty("compression").GetString());
        var chunk = layers[0].GetProperty("chunks")[0];
        Assert.Equal(-3, chunk.GetProperty("x").GetInt32());
        Assert.Equal(-2, chunk.GetProperty("y").GetInt32());
        Assert.Equal(encoded, chunk.GetProperty("data").GetString());
        Assert.Equal(4, layers[1].GetProperty("chunks")[1].GetProperty("data")[0].GetInt32());
        Assert.Equal(3, layers[2].GetProperty("chunks")[0].GetProperty("data")[0].GetInt32());
        Assert.Equal(0, layers[3].GetProperty("chunks").GetArrayLength());
    }

    [Fact]
    public void NestedGroupsKeepLayerOrderOffsetsObjectShapesAndClassMembers()
    {
        var map = Map("""
            <map><group id="1" offsetx="1.25" opacity="0.5" visible="0">
             <imagelayer repeatx="1"><image source="clouds.png" width="8" height="4"/></imagelayer>
             <objectgroup class="Actors" parallaxx="0.75">
              <object id="1" type="Spawn" x="2.25" y="-3.5"><point/>
               <properties>
                <property name="message">Hello &amp;
            goodbye</property>
                <property name="target" type="object" value="2"/>
                <property name="config" type="class" propertytype="Actor">
                 <properties><property name="speed" type="float" value="2.5"/><property name="enabled" type="bool"/></properties>
                </property>
               </properties>
              </object>
              <object id="2" class="Region"><polygon points="0,0 -2.5,5 8,9"/></object>
              <object id="3" gid="4026531841" visible="0"/>
              <object id="4"><text bold="1" pixelsize="12"><![CDATA[<Hi>]]></text></object>
             </objectgroup>
            </group></map>
            """);
        var group = map.GetProperty("layers")[0];
        Assert.False(group.GetProperty("visible").GetBoolean());
        Assert.Equal(1.25, group.GetProperty("offsetx").GetDouble());
        var layers = group.GetProperty("layers");
        Assert.True(layers[0].GetProperty("repeatx").GetBoolean());
        Assert.Equal("clouds.png", layers[0].GetProperty("image").GetString());
        Assert.Equal("Actors", layers[1].GetProperty("class").GetString());
        Assert.Equal(0.75, layers[1].GetProperty("parallaxx").GetDouble());
        var objects = layers[1].GetProperty("objects");
        Assert.True(objects[0].GetProperty("point").GetBoolean());
        Assert.Equal(-3.5, objects[0].GetProperty("y").GetDouble());
        var props = objects[0].GetProperty("properties");
        Assert.Equal("Hello &\ngoodbye", props[0].GetProperty("value").GetString());
        Assert.Equal(2, props[1].GetProperty("value").GetInt32());
        Assert.Equal("Actor", props[2].GetProperty("propertytype").GetString());
        Assert.Equal(2.5, props[2].GetProperty("value").GetProperty("speed").GetDouble());
        Assert.False(props[2].GetProperty("value").GetProperty("enabled").GetBoolean());
        Assert.Equal(-2.5, objects[1].GetProperty("polygon")[1].GetProperty("x").GetDouble());
        Assert.Equal(0xf0000001u, objects[2].GetProperty("gid").GetUInt32());
        Assert.Equal("<Hi>", objects[3].GetProperty("text").GetProperty("text").GetString());
    }

    [Fact]
    public void UnknownExtensionsAreIgnoredAndEmptyPropertiesUseTiledDefaults()
    {
        var map = Map("""
            <?xml version="1.0" encoding="UTF-8"?>
            <map xmlns:ext="urn:test">
             <ext:group><layer><data encoding="unknown"/></layer></ext:group>
             <editorsettings><chunksize width="16" height="16"/></editorsettings>
             <properties>
              <property name="caption" value=" Cloud "/>
              <property name="config" type="class" propertytype="Settings"/>
              <property name="file" type="file"/>
              <property name="tint" type="color"/>
              <property name="target" type="object"/>
             </properties>
             <layer><data encoding="csv">4<!-- comment -->2</data></layer>
            </map>
            """);
        var props = map.GetProperty("properties");
        Assert.Equal("string", props[0].GetProperty("type").GetString());
        Assert.Equal(" Cloud ", props[0].GetProperty("value").GetString());
        Assert.Empty(props[1].GetProperty("value").EnumerateObject());
        Assert.Equal(".", props[2].GetProperty("value").GetString());
        Assert.Equal("#00000000", props[3].GetProperty("value").GetString());
        Assert.Equal(0, props[4].GetProperty("value").GetInt32());
        var layer = Assert.Single(map.GetProperty("layers").EnumerateArray());
        Assert.Equal(42, layer.GetProperty("data")[0].GetInt32());
    }

    [Theory]
    [InlineData("<!DOCTYPE map [<!ENTITY a 'text'>]><map>&a;</map>")]
    [InlineData("<tileset/>")]
    [InlineData("<map/><map/>")]
    [InlineData("<map><group>")]
    [InlineData("<map infinite='maybe'/>")]
    [InlineData("<map><group opacity='NaN'/></map>")]
    [InlineData("<map><layer><data><tile gid='4294967296'/></data></layer></map>")]
    [InlineData("<map><layer><data encoding='csv'>1,,2</data></layer></map>")]
    [InlineData("<map><layer><data encoding='csv'>-1</data></layer></map>")]
    [InlineData("<map><layer><data encoding='csv' compression='gzip'>1</data></layer></map>")]
    [InlineData("<map><layer><data encoding='csv'>2<chunk>1</chunk></data></layer></map>")]
    [InlineData("<map><layer><data encoding='custom'>1</data></layer></map>")]
    [InlineData("<map><objectgroup><object><polyline points='1,2 bad'/></object></objectgroup></map>")]
    [InlineData("<map><tileset><image><data encoding='base64'>AAAA</data></image></tileset></map>")]
    [InlineData("<map><tileset><tile id='0'><image source='../other.png'/><image source='good.png'/></tile></tileset></map>")]
    [InlineData("<map><tileset><image source='one.png'/><image source='two.png'/></tileset></map>")]
    [InlineData("<map><tileset><image source='good.png'><data encoding='base64'>AAAA</data></image></tileset></map>")]
    [InlineData("<map><tileset><tile id='0'><animation/><animation/></tile></tileset></map>")]
    [InlineData("<map><tileset><tile id='0'><objectgroup/><objectgroup/></tile></tileset></map>")]
    [InlineData("<map><tileset><tileoffset x='4'/><tileoffset/></tileset></map>")]
    [InlineData("<map><group><properties/><properties/></group></map>")]
    [InlineData("<map><layer><data><tile gid='1'/></data><data/></layer></map>")]
    [InlineData("<map><properties><property type='int' name='score' value='abc'/></properties></map>")]
    public void InvalidOrUnsafeXmlIsRejected(string xml) =>
        Assert.Throws<InvalidDataException>(() => Map(xml));

    [Fact]
    public void InvalidTilesetRootAndExcessiveGroupNestingAreRejected()
    {
        Assert.Throws<InvalidDataException>(() => TiledXmlReader.ReadTileset(Write("bad.tsx", "<map/>")));
        string groups = string.Concat(Enumerable.Repeat("<group>", 128)) + string.Concat(Enumerable.Repeat("</group>", 128));
        Assert.Throws<InvalidDataException>(() => Map("<map>" + groups + "</map>"));
        Assert.Throws<InvalidDataException>(() => Map("<map><extension>" + groups + "</extension></map>"));
    }

    [Theory]
    [InlineData("", "AQAAgA==")]
    [InlineData("zlib", "eJxjZGBoAAAAiACC")]
    [InlineData("gzip", "H4sIAAAAAAAACmNkYGgAAFk7QHQEAAAA")]
    public void Base64ImportFollowsExternalTsxAndMirrorsTheSelectedTile(string compression, string encoded)
    {
        // Each payload decodes to the little-endian GID 0x80000001.
        string map = Write("level.tmx", $"""
            <map orientation="orthogonal" width="1" height="1" tilewidth="16" tileheight="16">
             <tileset firstgid="1" source="art/sheet.tsx"/>
             <layer name="ForegroundLayout" width="1" height="1">
              <data encoding="base64" compression="{compression}">{encoded}</data>
             </layer>
            </map>
            """);
        Write("art/sheet.tsx", """
            <tileset name="Sheet" tilewidth="16" tileheight="16" columns="1" tilecount="1">
             <image source="sheet.png" width="16" height="16"/>
            </tileset>
            """);
        TiledTestPng.Write(Path.Combine(root, "art", "sheet.png"), 16, 16, (x, _) => x < 8 ? 0xffff0000u : 0xff0000ffu);
        string output = Path.Combine(Directory.CreateDirectory(Path.Combine(root, "out")).FullName, "level.xproject");
        TiledMapImporter.Import(map, output);
        var document = MapDocument.Open(output);
        var foreground = document.Project.Layers.Single(layer => layer.Name == "ForegroundLayout");
        var pixels = new TilemapPreview(document.Assets, foreground.Tilemap).Pixels(foreground.Cells[0]);
        Assert.Equal(0xff0000ffu, pixels[0]);
        Assert.Equal(0xffff0000u, pixels[15]);
    }

    public void Dispose() => Directory.Delete(root, recursive: true);
}
