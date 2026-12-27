using System.Runtime.InteropServices;

namespace XSharp.LevelEditing;

internal sealed record TiledImage(byte[] Png, int Width, int Height, uint? TransparentRgb);

internal sealed record TiledAtlas(uint FirstGid, string Name, byte[] Png, int TileWidth, int TileHeight,
    int Columns = 0, int TileCount = 0, int Margin = 0, int Spacing = 0, uint? TransparentRgb = null,
    IReadOnlyDictionary<int, int>? Collisions = null, int ImageWidth = 0, int ImageHeight = 0,
    IReadOnlyDictionary<int, TiledImage>? Images = null, bool ScaleToGrid = false, bool PreserveAspectFit = false);

/// <summary>
/// Reassembles orthogonal layers into editable 16x16 maps. All layers share a native atlas.
/// Only a single output map needs to be rasterized at a time, even for large sparse layers.
/// </summary>
internal sealed class TiledGraphics
{
    private const uint Horizontal = 0x80000000, Vertical = 0x40000000, Diagonal = 0x20000000;
    internal const uint GidMask = 0x0FFFFFFF; // Tiled retains bit 29 after switching from a hexagonal map.
    private const int Side = 16, Area = Side * Side;
    private readonly int tileWidth, tileHeight;
    private readonly record struct Atlas(TiledAtlas Source, int Width, int Columns, int Count, uint[] Pixels,
        IReadOnlyDictionary<int, CellImage>? Images = null)
    {
        public bool Contains(int id) => (uint)id < Count && (Images == null || Images.ContainsKey(id));
    }
    private readonly Atlas[] atlases;
    private readonly uint[] firstGids;

    private readonly record struct Map(uint[] Pixels, int Collision)
    {
        public bool Equals(Map other) => Collision == other.Collision && Pixels.AsSpan().SequenceEqual(other.Pixels);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(Collision);
            hash.AddBytes(MemoryMarshal.AsBytes(Pixels.AsSpan()));
            return hash.ToHashCode();
        }
    }

    private readonly List<Map> maps = [];
    private readonly uint[] framePixels = new uint[Area];
    private readonly Dictionary<Map, int> mapIds = [];
    private readonly Dictionary<(uint Gid, int X, int Y), int> wholeCells = [];

    public bool HasPartialAlpha { get; private set; }
    public bool HasFlippedCollision { get; private set; }

    private readonly record struct CellImage(int Width, int Height, uint[] Pixels);

    private CellImage ReadImage(byte[] png, string name, uint? colorKey, int width, int height, ref int remainingPixels)
    {
        (int Width, int Height, uint[] Pixels) image;
        try
        {
            image = ProjectPng.Decode(png, remainingPixels);
        }
        catch (InvalidDataException error)
        {
            throw new InvalidDataException($"Cannot decode the PNG for tileset '{name}'. {error.Message}", error);
        }
        remainingPixels -= image.Pixels.Length;
        if (width != 0 && width != image.Width || height != 0 && height != image.Height)
            throw new InvalidDataException($"Tileset '{name}' image dimensions disagree with its PNG.");

        // Normalize before deduplication, using IndexedTilesheet's native one-bit alpha threshold.
        for (int p = 0; p < image.Pixels.Length; p++)
        {
            uint color = image.Pixels[p];
            if (colorKey == (color & 0xFFFFFF))
                color = 0;
            if ((color >> 24) is > 0 and < 255)
                HasPartialAlpha = true;
            image.Pixels[p] = color < 0x80000000 ? 0 : color | 0xFF000000;
        }
        return new(image.Width, image.Height, image.Pixels);
    }

    private Atlas ReadCollection(TiledAtlas source, IReadOnlyDictionary<int, TiledImage> images, ref int remainingPixels)
    {
        var cells = new Dictionary<int, CellImage>(images.Count);
        int extent = 0;
        foreach (var (id, input) in images)
        {
            if (id < 0 || id > GidMask - source.FirstGid)
                throw new InvalidDataException($"Invalid tile {id} in collection '{source.Name}'.");
            var image = ReadImage(input.Png, source.Name, input.TransparentRgb, input.Width, input.Height, ref remainingPixels);
            // Larger images are valid as object anchors, animation frames or grid-scaled tiles.
            cells.Add(id, image);
            extent = System.Math.Max(extent, id + 1);
        }
        if (extent == 0 || source.Collisions?.Any(c => !cells.ContainsKey(c.Key) || c.Value is < 0 or > 255) == true)
            throw new InvalidDataException($"Invalid tile range or collision property in collection '{source.Name}'.");
        return new(source, 0, 1, extent, [], cells);
    }

    public TiledGraphics(int tileWidth, int tileHeight, IReadOnlyList<TiledAtlas> atlases)
    {
        if (tileWidth is < 1 or > 4096 || tileHeight is < 1 or > 4096)
            throw new InvalidDataException("Invalid Tiled tile dimensions.");
        this.tileWidth = tileWidth;
        this.tileHeight = tileHeight;
        var sources = atlases.OrderBy(a => a.FirstGid).ToArray();
        this.atlases = new Atlas[sources.Length];
        firstGids = new uint[sources.Length];

        uint nextGid = 1;
        int remainingPixels = 16_777_216;
        for (int i = 0; i < sources.Length; i++)
        {
            var source = sources[i];
            if (source.FirstGid < nextGid || source.FirstGid > GidMask)
                throw new InvalidDataException($"Tileset '{source.Name}' has an overlapping or invalid firstgid.");
            if (source.TileWidth is < 1 or > 65_536 || source.TileHeight is < 1 or > 65_536)
                throw new InvalidDataException($"Invalid tile dimensions in tileset '{source.Name}'.");
            if (source.Margin is < 0 or > 65_536 || source.Spacing is < 0 or > 65_536)
                throw new InvalidDataException($"Invalid spacing or margin in tileset '{source.Name}'.");

            if (source.Images is { } images)
            {
                var group = ReadCollection(source, images, ref remainingPixels);
                this.atlases[i] = group;
                firstGids[i] = source.FirstGid;
                nextGid = source.FirstGid + (uint)group.Count;
                continue;
            }
            var image = ReadImage(source.Png, source.Name, source.TransparentRgb, source.ImageWidth,
                source.ImageHeight, ref remainingPixels);
            int columns = (image.Width - 2 * source.Margin + source.Spacing) / (source.TileWidth + source.Spacing);
            int rows = (image.Height - 2 * source.Margin + source.Spacing) / (source.TileHeight + source.Spacing);
            if (columns <= 0 || rows <= 0 || source.Columns != 0 && source.Columns != columns)
                throw new InvalidDataException($"The tile grid of '{source.Name}' does not fit its PNG.");
            int count = source.TileCount == 0 ? columns * rows : source.TileCount;
            if (count <= 0 || count > columns * rows || source.FirstGid + count - 1 > GidMask ||
                source.Collisions?.Any(c => c.Key < 0 || c.Key >= count || c.Value is < 0 or > 255) == true)
                throw new InvalidDataException($"Invalid tile range or collision property in tileset '{source.Name}'.");
            this.atlases[i] = new(source, image.Width, columns, count, image.Pixels);
            firstGids[i] = source.FirstGid;
            nextGid = source.FirstGid + (uint)count;
        }

        // LevelAtlas otherwise inserts an extra empty map before the first opaque tilemap.
        AddMap(new uint[Area], 0);
    }

    private int AddMap(uint[] pixels, int collision)
    {
        var map = new Map(pixels, collision);
        if (mapIds.TryGetValue(map, out int id))
            return id;
        if (maps.Count == 1024)
            throw new InvalidDataException("Tiled layers exceed 1023 distinct 16x16 maps plus the empty map.");
        id = maps.Count;
        var stored = new Map((uint[])pixels.Clone(), collision);
        maps.Add(stored);
        mapIds.Add(stored, id);
        return id;
    }

    private Atlas Resolve(uint gid, out int placed)
    {
        int slot = Array.BinarySearch(firstGids, gid);
        if (slot < 0) slot = ~slot - 1;
        if (slot < 0 || gid - firstGids[slot] >= atlases[slot].Count)
            throw new InvalidDataException($"Tiled GID {gid} does not identify a tile in any atlas.");

        var atlas = atlases[slot];
        placed = (int)(gid - atlas.Source.FirstGid);
        if (!atlas.Contains(placed))
            throw new InvalidDataException($"Tiled GID {gid} refers to missing tile {placed} in collection '{atlas.Source.Name}'.");
        return atlas;
    }

    internal void ValidateGid(uint gid) => Resolve(gid, out _);

    internal (int Width, int Height) TileSize(uint gid)
    {
        var atlas = Resolve(gid, out int id);
        if (atlas.Images == null) return (atlas.Source.TileWidth, atlas.Source.TileHeight);
        var image = atlas.Images[id];
        return (image.Width, image.Height);
    }

    internal bool HasTile(uint firstGid, int id)
    {
        int index = Array.BinarySearch(firstGids, firstGid);
        return index >= 0 && atlases[index].Contains(id);
    }

    // Animation frames select only the graphic. Flips and collision belong to
    // the placed tile, even if its first frame points at another local tile.
    internal int AddFrame(uint placement, int tileId, int sourceX, int sourceY)
    {
        var part = Draw(framePixels, placement, -sourceX, -sourceY, tileId);
        if (part.Area != Area)
            throw new InvalidDataException("An animated tile must cover its entire 16 × 16 map.");
        return AddMap(framePixels, part.Collision);
    }

    internal delegate int? AnimatedCell(uint gid, int sourceX, int sourceY, int cellIndex);

    /// <summary>Source dimensions count Tiled cells. Offsets are pixels. Target dimensions count native maps.</summary>
    public int[] Convert(uint[] gids, int width, int height, int offsetX, int offsetY, int mapWidth, int mapHeight,
        AnimatedCell? animation = null)
    {
        if (width < 0 || height < 0 || (long)width * height != gids.Length ||
            mapWidth is < 1 or > 4096 || mapHeight is < 1 or > 4096 || (long)mapWidth * mapHeight > 1_048_576 ||
            offsetX < 0 || offsetY < 0 || offsetX + (long)width * tileWidth > mapWidth * Side ||
            offsetY + (long)height * tileHeight > mapHeight * Side)
            throw new InvalidDataException("Tiled layer dimensions or placement are outside the project bounds.");

        var result = new int[mapWidth * mapHeight];
        Array.Fill(result, -1);
        if (gids.Length == 0)
            return result;

        var pixels = new uint[Area];
        int right = offsetX + width * tileWidth, bottom = offsetY + height * tileHeight;
        for (int my = offsetY / Side; my * Side < bottom; my++)
        {
            int top = my * Side - offsetY;
            int firstY = System.Math.Max(0, top / tileHeight);
            int lastY = System.Math.Min(height - 1, (top + Side - 1) / tileHeight);
            for (int mx = offsetX / Side; mx * Side < right; mx++)
            {
                int left = mx * Side - offsetX;
                int firstX = System.Math.Max(0, left / tileWidth);
                int lastX = System.Math.Min(width - 1, (left + Side - 1) / tileWidth);
                int index = my * mapWidth + mx;

                // Common case: an entire output cell fits in one tile. Cache these across layers.
                (uint Gid, int X, int Y) key = default;
                if (firstX == lastX && firstY == lastY)
                {
                    uint raw = gids[firstY * width + firstX];
                    if ((raw & GidMask) == 0)
                        continue;
                    if (left >= 0 && top >= 0 && left + Side <= width * tileWidth && top + Side <= height * tileHeight)
                    {
                        key = (raw, left % tileWidth, top % tileHeight);
                        // Every occurrence must register its own placement, including
                        // duplicates and tiles already seen on a static background.
                        if (animation?.Invoke(raw & (GidMask | Horizontal | Vertical | Diagonal), key.X, key.Y, index) is int first)
                        {
                            result[index] = first;
                            continue;
                        }
                        if (wholeCells.TryGetValue(key, out int cached))
                        {
                            result[index] = cached;
                            continue;
                        }
                    }
                }

                Array.Clear(pixels);
                bool occupied = false;
                int collision = 0, covered = 0;
                for (int ty = firstY; ty <= lastY; ty++)
                    for (int tx = firstX; tx <= lastX; tx++)
                    {
                        uint raw = gids[ty * width + tx];
                        if ((raw & GidMask) == 0)
                            continue;
                        occupied = true;
                        var part = Draw(pixels, raw, tx * tileWidth - left, ty * tileHeight - top);
                        if (part.Collision == 0)
                            continue;
                        if (collision != 0 && collision != part.Collision)
                            throw new InvalidDataException($"Multiple collision codes overlap native map ({mx},{my}).");
                        collision = part.Collision;
                        covered += part.Area;
                    }
                if (!occupied)
                    continue;
                if (collision != 0 && covered != Area)
                    throw new InvalidDataException($"Collision must cover the entire 16x16 map at ({mx},{my}).");
                int id = AddMap(pixels, collision);
                result[index] = id;
                if (key.Gid != 0 && wholeCells.Count < 16_384)
                    wholeCells[key] = id;
            }
        }
        return result;
    }

    // Sample pixel centers. A shared rational scale centers an aspect-fitted image
    // inside its target rectangle without preallocating a resized image per frame.
    private readonly record struct Axis(int Extent, int Source, int Numerator, int Denominator)
    {
        public int Sample(int position, bool reverse)
        {
            if ((uint)position >= Extent) return -1;
            if (reverse) position = Extent - 1 - position;
            if (Extent == Source && Numerator == Denominator) return position;
            long scaled = (2L * position + 1 - Extent) * Denominator + (long)Source * Numerator;
            return scaled < 0 || scaled >= 2L * Source * Numerator ? -1 : (int)(scaled / (2L * Numerator));
        }
    }

    private (int Collision, int Area) Draw(uint[] pixels, uint raw, int dx, int dy, int? frame = null)
    {
        uint gid = raw & GidMask;
        var atlas = Resolve(gid, out int placed);
        var source = atlas.Source;
        int id = frame ?? placed;
        if (frame.HasValue && !atlas.Contains(id))
            throw new InvalidDataException($"Animation frame {id} falls outside tileset '{source.Name}'.");

        // Tiled picks the target size from the placement before switching to a
        // frame. The frame can have different source dimensions.
        int width = source.ScaleToGrid ? tileWidth : source.TileWidth;
        int height = source.ScaleToGrid ? tileHeight : source.TileHeight;
        int inputWidth = source.TileWidth, inputHeight = source.TileHeight;
        uint[] input = atlas.Pixels;
        int stride = atlas.Width;
        int sx, sy;
        if (atlas.Images is { } images)
        {
            var image = images[id];
            input = image.Pixels;
            stride = inputWidth = image.Width;
            inputHeight = image.Height;
            sx = sy = 0;
            if (!source.ScaleToGrid)
            {
                var owner = frame.HasValue ? images[placed] : image;
                width = owner.Width;
                height = owner.Height;
            }
        }
        else
        {
            sx = source.Margin + id % atlas.Columns * (inputWidth + source.Spacing);
            sy = source.Margin + id / atlas.Columns * (inputHeight + source.Spacing);
        }
        var horizontal = new Axis(width, inputWidth, width, inputWidth);
        var vertical = new Axis(height, inputHeight, height, inputHeight);
        if (source.PreserveAspectFit)
        {
            if ((long)width * inputHeight < (long)height * inputWidth)
                vertical = new(height, inputHeight, width, inputWidth);
            else
                horizontal = new(width, inputWidth, height, inputHeight);
        }
        bool mirror = (raw & Horizontal) != 0, flip = (raw & Vertical) != 0, transpose = (raw & Diagonal) != 0;
        if (transpose) (horizontal, vertical) = (vertical, horizontal);
        if (horizontal.Extent > tileWidth || vertical.Extent > tileHeight)
            throw new InvalidDataException($"Tiled GID {gid} extends beyond its cell after transformation. Resize it or use grid rendering.");

        // Anchor the transformed rectangle at the lower left. Only the artwork
        // flips, so a small tile never carries transparent cell padding across it.
        int padding = tileHeight - vertical.Extent;
        int x0 = System.Math.Max(0, dx), x1 = System.Math.Min(Side, dx + tileWidth);
        int y0 = System.Math.Max(0, dy), y1 = System.Math.Min(Side, dy + tileHeight);
        for (int y = y0; y < y1; y++)
        {
            int v = vertical.Sample(y - dy - padding, flip);
            for (int x = x0; x < x1; x++)
            {
                int u = horizontal.Sample(x - dx, mirror);
                int sourceX = sx + (transpose ? v : u), sourceY = sy + (transpose ? u : v);
                pixels[y * Side + x] = u < 0 || v < 0 ? 0u : input[sourceY * stride + sourceX];
            }
        }

        int collision = source.Collisions?.GetValueOrDefault(placed) ?? 0;
        if (collision != 0 && (mirror || flip || transpose))
            HasFlippedCollision = true;
        return (collision, (x1 - x0) * (y1 - y0));
    }

    public TilesheetImport Build(string name)
    {
        var pixels = new uint[maps.Count * Area];
        var collisions = new int[maps.Count];
        for (int id = 0; id < maps.Count; id++)
        {
            maps[id].Pixels.CopyTo(pixels, id * Area);
            collisions[id] = maps[id].Collision;
        }
        return IndexedTilesheet.Import(pixels, Side, Side * maps.Count, name, collisions);
    }
}
