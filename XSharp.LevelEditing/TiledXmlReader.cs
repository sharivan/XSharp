using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml;
using Fields = System.Collections.Generic.Dictionary<string, object>;

namespace XSharp.LevelEditing;

/// <summary>
/// Normalize TMX and TSX to the same fields consumed by the Tiled JSON importer.
/// References remain relative to the document that declares them. The shared importer
/// resolves files, inflates base64 data and handles the orientation bits in each GID.
/// </summary>
internal sealed class TiledXmlReader(XmlReader xml)
{
    // Nested groups consume a JSON object and array per level. Bound XML metadata
    // separately from tile cells so compact elements cannot form a huge object graph.
    private const int MaxXmlDepth = 24;
    private int remainingRecords = 262_144;
    private int remainingCells = TiledMapImporter.MaxSourceCells;
    private bool infinite;

    public static JsonElement ReadMap(string path) => Read(path, "map");
    public static JsonElement ReadTileset(string path) => Read(path, "tileset");

    private static JsonElement Read(string path, string root)
    {
        using var stream = File.OpenRead(path);
        if (stream.Length > TiledMapImporter.MaxSourceBytes)
            throw new InvalidDataException($"Tiled XML file is too large: {Path.GetFileName(path)}.");
        using var reader = XmlReader.Create(stream, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            MaxCharactersInDocument = TiledMapImporter.MaxSourceBytes,
            IgnoreComments = true,
            IgnoreProcessingInstructions = true
        });
        try
        {
            if (reader.MoveToContent() != XmlNodeType.Element || reader.Name != root || reader.NamespaceURI.Length != 0)
                throw new InvalidDataException($"Expected a <{root}> root element.");
            var fields = new TiledXmlReader(reader).Element();
            if (reader.MoveToContent() != XmlNodeType.None)
                throw new InvalidDataException("Unexpected content after the document root.");
            return JsonSerializer.SerializeToElement(fields);
        }
        catch (Exception error) when (error is XmlException or InvalidDataException or FormatException or OverflowException or JsonException)
        {
            string location = reader is IXmlLineInfo info ? $" near line {info.LineNumber}" : "";
            throw new InvalidDataException($"Invalid Tiled XML in {Path.GetFileName(path)}{location}: {error.Message}", error);
        }
    }

    // Each handler consumes the current child, leaving the reader on the next node.
    // Stream even the legacy <tile gid="..."/> format without materializing an XML tree.
    private void Children(Action<string> handle, Action<string>? data = null)
    {
        bool empty = xml.IsEmptyElement;
        xml.Read();
        if (empty)
            return;
        while (xml.NodeType != XmlNodeType.EndElement)
        {
            if (xml.NodeType == XmlNodeType.Element)
            {
                if (xml.Depth > MaxXmlDepth)
                    throw new InvalidDataException("Tiled XML nesting is too deep.");
                if (data == null || xml.Name != "tile")
                    CountRecord();
                if (xml.NamespaceURI.Length != 0)
                    Skip();
                else
                    handle(xml.Name);
                continue;
            }
            data?.Invoke(xml.Value);
            if (!xml.Read())
                throw new InvalidDataException("Unexpected end of Tiled XML.");
        }
        xml.Read();
    }

    // Keep the same depth and record limits when ignoring extension elements.
    private void Skip()
    {
        if (xml.IsEmptyElement)
            xml.Read();
        else
            Children(_ => Skip());
    }

    private void CountRecord()
    {
        if (--remainingRecords < 0)
            throw new InvalidDataException("Too many records in Tiled XML.");
    }

    private Fields Element()
    {
        string tag = xml.Name;
        var fields = Attributes();
        switch (tag)
        {
            case "map":
                fields["type"] = "map";
                fields["tilesets"] = new List<Fields>();
                fields["layers"] = new List<Fields>();
                infinite = fields.GetValueOrDefault("infinite") is true;
                break;
            case "tileset" when xml.Depth == 0:
                fields["type"] = "tileset";
                break;
            case "layer":
                fields["type"] = "tilelayer";
                break;
            case "group":
                fields["type"] = tag;
                fields["layers"] = new List<Fields>();
                break;
            case "objectgroup":
                fields["type"] = tag;
                fields["objects"] = new List<Fields>();
                break;
            case "imagelayer":
                fields["type"] = tag;
                break;
            case "text":
                fields["text"] = xml.ReadElementContentAsString();
                return fields;
        }

        void AddUnique(string child, object value)
        {
            if (!fields.TryAdd(child, value))
                throw new InvalidDataException($"Duplicate <{child}> in Tiled <{tag}>.");
        }

        Children(child =>
        {
            switch (child)
            {
                case "tileset" when tag == "map":
                    ((List<Fields>)fields["tilesets"]).Add(Element());
                    break;
                case "layer" or "objectgroup" or "imagelayer" or "group" when tag is "map" or "group":
                    ((List<Fields>)fields["layers"]).Add(Element());
                    break;
                case "object" when tag == "objectgroup":
                    ((List<Fields>)fields["objects"]).Add(Element());
                    break;
                case "tile" when tag == "tileset":
                    if (!fields.TryGetValue("tiles", out var tiles))
                        fields["tiles"] = tiles = new List<Fields>();
                    ((List<Fields>)tiles).Add(Element());
                    break;
                case "data" when tag == "layer":
                    LayerData(fields);
                    break;
                case "image" when tag is "tileset" or "tile" or "imagelayer":
                    Image(fields);
                    break;
                case "terraintypes" or "wangsets" when tag == "tileset":
                    // Match JSON's presence markers for the unsupported terrain warning.
                    fields[child == "terraintypes" ? "terrains" : child] = Array.Empty<object>();
                    Skip();
                    break;
                case "tileoffset" or "grid" or "transformations" when tag == "tileset":
                case "objectgroup" when tag == "tile":
                case "text" when tag == "object":
                    AddUnique(child, Element());
                    break;
                case "animation" when tag == "tile":
                    AddUnique(child, Collection("frame"));
                    break;
                case "point" or "ellipse" or "capsule" when tag == "object":
                    fields[child] = true;
                    Skip();
                    break;
                case "polygon" or "polyline" when tag == "object":
                    fields[child] = Points();
                    Skip();
                    break;
                case "properties":
                    AddUnique(child, Collection("property"));
                    break;
                default:
                    Skip();
                    break;
            }
        });
        return fields;
    }

    private List<Fields> Collection(string item)
    {
        var entries = new List<Fields>();
        Children(child =>
        {
            if (child == item)
                entries.Add(item == "property" ? Property() : Element());
            else
                Skip();
        });
        return entries;
    }

    private Fields Attributes()
    {
        bool pixelBounds = xml.Name == "object";
        var fields = new Fields();
        while (xml.MoveToNextAttribute())
        {
            if (xml.NamespaceURI.Length != 0)
                continue;
            string key = xml.Name, raw = xml.Value;
            object? value = key switch
            {
                "gid" or "firstgid" => XmlConvert.ToUInt32(raw),
                "x" or "y" or "width" or "height" when pixelBounds => Number(raw),
                "x" or "y" or "width" or "height" or "id" or "nextobjectid" or "nextlayerid"
                    or "tilewidth" or "tileheight" or "tilecount" or "columns" or "spacing" or "margin"
                    or "tileid" or "duration" or "pixelsize" or "compressionlevel" or "hexsidelength"
                    or "skewx" or "skewy" => XmlConvert.ToInt32(raw),
                "offsetx" or "offsety" or "opacity" or "rotation" or "probability" or "parallaxx"
                    or "parallaxy" or "parallaxoriginx" or "parallaxoriginy" => Number(raw),
                "visible" or "locked" or "infinite" or "repeatx" or "repeaty" or "wrap" or "bold"
                    or "italic" or "underline" or "strikeout" or "kerning" or "hflip" or "vflip"
                    or "rotate" or "preferuntransformed" => XmlConvert.ToBoolean(raw),
                "name" or "type" or "class" or "version" or "tiledversion" or "orientation" or "renderorder"
                    or "staggeraxis" or "staggerindex" or "backgroundcolor" or "color" or "tintcolor"
                    or "mode" or "draworder" or "halign" or "valign" or "fontfamily" or "template"
                    or "source" or "objectalignment" or "tilerendersize" or "fillmode" => raw,
                _ => null
            };
            if (value != null)
                fields[key] = value;
        }
        xml.MoveToElement();
        return fields;
    }

    private void Image(Fields fields)
    {
        if (fields.ContainsKey("image"))
            throw new InvalidDataException("Duplicate Tiled image. Each tile or atlas may specify only one PNG.");
        if (xml.GetAttribute("source") is not { Length: > 0 } source)
            throw new InvalidDataException("Expected a Tiled image source path. Embedded image data is unsupported.");
        fields["image"] = source;
        if (xml.GetAttribute("width") is string width)
            fields["imagewidth"] = XmlConvert.ToInt32(width);
        if (xml.GetAttribute("height") is string height)
            fields["imageheight"] = XmlConvert.ToInt32(height);
        if (xml.GetAttribute("trans") is string color)
            fields["transparentcolor"] = color.StartsWith('#') ? color : "#" + color;
        Children(child =>
        {
            if (child == "data")
                throw new InvalidDataException("A Tiled image cannot specify both a source and embedded data.");
            Skip();
        });
    }

    private Fields Property()
    {
        string name = xml.GetAttribute("name") ?? throw new InvalidDataException("Missing Tiled property name.");
        string type = xml.GetAttribute("type") ?? "string";
        var property = new Fields { ["name"] = name, ["type"] = type };
        if (xml.GetAttribute("propertytype") is string custom)
            property["propertytype"] = custom;
        if (type == "class")
        {
            var members = new Fields();
            Children(child =>
            {
                if (child != "properties")
                {
                    Skip();
                    return;
                }
                foreach (var member in Collection("property"))
                    if (!members.TryAdd((string)member["name"], member["value"]))
                        throw new InvalidDataException($"Duplicate member of class property '{name}'.");
            });
            property["value"] = members;
            return property;
        }

        string? attribute = xml.GetAttribute("value");
        string text = xml.ReadElementContentAsString();
        string raw = attribute ?? text;
        property["value"] = type switch
        {
            "int" or "object" => raw.Length == 0 ? 0 : XmlConvert.ToInt32(raw),
            "float" => raw.Length == 0 ? 0d : Number(raw),
            "bool" => raw.Length != 0 && XmlConvert.ToBoolean(raw),
            "color" when raw.Length == 0 => "#00000000",
            "file" when raw.Length == 0 => ".",
            _ => raw
        };
        return property;
    }

    private List<Fields> Points()
    {
        var points = new List<Fields>();
        var text = (xml.GetAttribute("points") ?? throw new InvalidDataException("Missing object points.")).AsSpan();
        foreach (var range in text.Split(' '))
        {
            var pair = text[range];
            if (pair.IsEmpty)
                continue;
            CountRecord();
            int comma = pair.IndexOf(',');
            if (comma < 0)
                throw new InvalidDataException("Expected x,y coordinates in Tiled object.");
            points.Add(new Fields { ["x"] = Number(pair[..comma]), ["y"] = Number(pair[(comma + 1)..]) });
        }
        return points;
    }

    private static double Number(ReadOnlySpan<char> text)
    {
        double value = double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
        return double.IsFinite(value) ? value : throw new InvalidDataException("Expected a finite Tiled number.");
    }

    private void LayerData(Fields layer)
    {
        if (layer.ContainsKey("data") || layer.ContainsKey("chunks"))
            throw new InvalidDataException("Duplicate Tiled layer data.");
        string encoding = xml.GetAttribute("encoding") ?? "";
        if (encoding is not ("" or "csv" or "base64"))
            throw new InvalidDataException($"Unsupported Tiled data encoding '{encoding}'.");
        if (encoding.Length != 0)
            layer["encoding"] = encoding;
        if (xml.GetAttribute("compression") is string compression)
        {
            if (compression.Length != 0 && encoding != "base64")
                throw new InvalidDataException("Compressed Tiled data requires base64 encoding.");
            layer["compression"] = compression;
        }
        Payload(layer, encoding, allowChunks: true);
    }

    private void Payload(Fields target, string encoding, bool allowChunks)
    {
        string? first = null;
        StringBuilder? joined = null;
        var cells = new List<uint>();
        var chunks = new List<Fields>();
        Children(tag =>
        {
            switch (tag)
            {
                case "chunk" when allowChunks:
                    var chunk = Attributes();
                    Payload(chunk, encoding, allowChunks: false);
                    chunks.Add(chunk);
                    break;
                case "tile" when encoding.Length == 0:
                    AddCell(cells, XmlConvert.ToUInt32(xml.GetAttribute("gid") ?? "0"));
                    Skip();
                    break;
                default:
                    throw new InvalidDataException($"Unexpected <{tag}> in Tiled layer data.");
            }
        }, value =>
        {
            // Usually a large CSV/base64 layer is a single text node. Only concatenate
            // when CDATA or a comment divides the payload into multiple nodes.
            if (first == null)
                first = value;
            else
                (joined ??= new StringBuilder(first)).Append(value);
        });

        string body = joined?.ToString() ?? first ?? "";
        var raw = body.AsSpan().Trim();
        if (chunks.Count > 0 || (allowChunks && infinite && cells.Count == 0 && raw.Length == 0))
        {
            if (cells.Count != 0 || raw.Length != 0)
                throw new InvalidDataException("Tiled layer mixes chunks and direct tile data.");
            target["chunks"] = chunks;
            return;
        }
        if (encoding == "base64")
        {
            target["data"] = body.Trim();
            return;
        }
        if (raw.Length != 0)
        {
            if (encoding != "csv")
                throw new InvalidDataException("Unencoded Tiled data must contain tile elements.");
            var csv = raw[^1] == ',' ? raw[..^1] : raw;
            foreach (var range in csv.Split(','))
            {
                if (!uint.TryParse(csv[range].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out uint gid))
                    throw new InvalidDataException("Expected an unsigned tile ID in Tiled CSV data.");
                AddCell(cells, gid);
            }
        }
        target["data"] = cells;
    }

    private void AddCell(List<uint> cells, uint gid)
    {
        if (--remainingCells < 0)
            throw new InvalidDataException("Tiled layer data exceeds the source cell limit.");
        cells.Add(gid);
    }
}
