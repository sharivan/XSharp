using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace XSharp.LevelEditing;

/// <summary>
/// Decodes .ase and .aseprite files without a graphics device or external dependencies.
/// Format reference: https://github.com/aseprite/aseprite/blob/main/docs/ase-file-specs.md
/// </summary>
public static class AsepriteBinaryReader
{
    private const int MaxFileBytes = 128 * 1024 * 1024;
    private const int MaxCelPixels = 32 * 1024 * 1024;
    private const int MaxChunks = 1_000_000;

    public static AsepriteDocument Read(string path)
    {
        using var source = File.OpenRead(path);
        return Read(source);
    }

    /// <summary>Reads one complete sprite at the stream's current position and leaves the stream open.</summary>
    public static AsepriteDocument Read(Stream source)
    {
        ArgumentNullException.ThrowIfNull(source);
        try
        {
            Span<byte> length = stackalloc byte[4];
            source.ReadExactly(length);
            uint size = BinaryPrimitives.ReadUInt32LittleEndian(length);
            if (size is < 144 or > MaxFileBytes)
                throw new InvalidDataException("Invalid Aseprite file size. Files must contain a header and frame and fit in 128 MiB.");
            if (source.CanSeek && source.Length - source.Position != size - 4)
                throw new InvalidDataException("The Aseprite file size does not match the header.");
            var bytes = GC.AllocateUninitializedArray<byte>((int) size - 4);
            source.ReadExactly(bytes);
            return new Decoder().Decode(new Block(bytes, 0, bytes.Length));
        }
        catch (EndOfStreamException ex)
        {
            throw new InvalidDataException("Truncated Aseprite file or compressed cel.", ex);
        }
        catch (DecoderFallbackException ex)
        {
            throw new InvalidDataException("Invalid UTF-8 in an Aseprite name.", ex);
        }
    }

    // Every frame and chunk has its own byte range. Malformed counts and strings cannot
    // consume bytes from neighboring blocks, including when inflating a compressed cel.
    private sealed class Block(byte[] bytes, int start, int end)
    {
        private static readonly UTF8Encoding Utf8 = new(false, true);
        private int offset = start;
        public int Remaining => end - offset;

        private ReadOnlySpan<byte> Take(int count)
        {
            if (count < 0 || count > Remaining)
                throw new InvalidDataException("Truncated Aseprite field.");
            int position = offset;
            offset += count;
            return bytes.AsSpan(position, count);
        }

        public void Skip(int count) => Take(count);
        public byte Byte() => Take(1)[0];
        public ushort Word() => BinaryPrimitives.ReadUInt16LittleEndian(Take(2));
        public short Short() => BinaryPrimitives.ReadInt16LittleEndian(Take(2));
        public uint DWord() => BinaryPrimitives.ReadUInt32LittleEndian(Take(4));
        public int Int() => BinaryPrimitives.ReadInt32LittleEndian(Take(4));
        public string Text() => Utf8.GetString(Take(Word()));

        public Block Next(int headerSize)
        {
            uint size = DWord();
            if (size < headerSize || size - 4 > Remaining)
                throw new InvalidDataException("An Aseprite frame or chunk has an invalid size.");
            int position = offset;
            offset += (int) size - 4;
            return new(bytes, position, offset);
        }

        public byte[] Pixels(int count, bool compressed)
        {
            if (!compressed)
            {
                if (Remaining != count)
                    throw new InvalidDataException("Raw Aseprite cel size does not match its dimensions.");
                return Take(count).ToArray();
            }

            using var input = new CompressedCelStream(bytes, offset, Remaining);
            using var zlib = new ZLibStream(input, CompressionMode.Decompress);
            var pixels = GC.AllocateUninitializedArray<byte>(count);
            zlib.ReadExactly(pixels);
            if (zlib.ReadByte() != -1)
                throw new InvalidDataException("Compressed Aseprite cel exceeds its declared dimensions.");
            return pixels;
        }
    }

    // ZLibStream can otherwise report normal EOF when all pixels are available but
    // the zlib checksum trailer is missing. Only an actual zlib end marker is valid.
    private sealed class CompressedCelStream(byte[] data, int start, int length)
        : MemoryStream(data, start, length, writable: false)
    {
        public override int Read(byte[] buffer, int offset, int count) =>
            count != 0 && Position == Length ? throw new EndOfStreamException() : base.Read(buffer, offset, count);

        public override int Read(Span<byte> buffer) =>
            !buffer.IsEmpty && Position == Length ? throw new EndOfStreamException() : base.Read(buffer);
    }

    private sealed record Layer(AsepriteRenderLayer Render, bool Background);
    private sealed record Image(int Width, int Height, byte[] Pixels);
    private sealed record Cel(int X, int Y, int Z, byte Opacity, int Link)
    {
        public Image? Image { get; set; }
    }

    private sealed class Frame(int durationMs)
    {
        public int DurationMs { get; } = durationMs;
        public Dictionary<int, Cel> Cels { get; } = [];
        public List<(ushort Type, Block Data)> Palettes { get; } = [];
    }

    private sealed class Decoder
    {
        private readonly List<Layer> layers = [];
        private readonly List<Frame> frames = [];
        private readonly List<AsepriteTag> tags = [];
        private readonly List<AsepriteSlice> slices = [];
        private readonly List<string> warnings = [];
        private readonly uint?[] palette = new uint?[256];
        private int width, height, frameCount, pixelBytes, speed;
        private byte transparent;
        private uint flags;
        private int chunksLeft = MaxChunks, pixelsLeft = MaxCelPixels, sliceKeysLeft = 65536;

        private void Warn(string message)
        {
            if (!warnings.Contains(message))
                warnings.Add(message);
        }

        public AsepriteDocument Decode(Block data)
        {
            if (data.Word() != 0xA5E0)
                throw new InvalidDataException("Invalid Aseprite file signature.");
            frameCount = data.Word();
            width = data.Word();
            height = data.Word();
            AsepriteDocument.ValidateSize(width, height, frameCount);
            pixelBytes = data.Word() switch
            {
                8 => 1,
                16 => 2,
                32 => 4,
                var depth => throw new InvalidDataException($"Unsupported Aseprite color depth ({depth} bpp).")
            };
            flags = data.DWord();
            speed = data.Word();
            data.Skip(8);
            transparent = data.Byte();
            data.Skip(5); // Reserved bytes and palette size hint. Only byte indices can occur in image data.
            int aspectX = data.Byte(), aspectY = data.Byte();
            if (aspectX != 0 && aspectY != 0 && aspectX != aspectY)
                Warn("Non-square Aseprite pixels were imported as square pixels.");
            data.Skip(92); // Grid and reserved fields.

            for (int i = 0; i < frameCount; i++)
                frames.Add(ReadFrame(data.Next(16), i));
            if (data.Remaining != 0)
                throw new InvalidDataException("Unexpected data after the last Aseprite frame.");
            if (layers.Count == 0)
                throw new InvalidDataException("The Aseprite file does not contain any layers.");
            AsepriteDocument.ValidateTags(tags, frameCount);

            var result = new AsepriteFrame[frameCount];
            for (int i = 0; i < frameCount; i++)
                result[i] = Render(frames[i]);
            return new AsepriteDocument(width, height, result, tags, warnings, Slices: slices).WithSlicePivots();
        }

        private Frame ReadFrame(Block data, int index)
        {
            if (data.Word() != 0xF1FA)
                throw new InvalidDataException($"Invalid Aseprite frame signature at frame {index}.");
            int oldCount = data.Word();
            int duration = data.Word();
            data.Skip(2);
            uint count = data.DWord();
            if (count == 0)
                count = (uint) oldCount;
            if (count > chunksLeft || count > data.Remaining / 6)
                throw new InvalidDataException($"Invalid or excessive Aseprite chunk count in frame {index}.");
            chunksLeft -= (int) count;
            if (duration == 0)
                duration = speed;
            if (duration == 0)
                Warn("Missing Aseprite frame durations defaulted to 100 ms.");
            var frame = new Frame(duration == 0 ? 100 : duration);
            for (int i = 0; i < count; i++)
            {
                var chunk = data.Next(6);
                ushort type = chunk.Word();
                switch (type)
                {
                    case 0x0004 or 0x0011 or 0x2019:
                        if (pixelBytes == 1)
                            frame.Palettes.Add((type, chunk));
                        break;
                    case 0x2004:
                        if (index != 0)
                            throw new InvalidDataException("Aseprite layers must be declared in frame zero.");
                        if (layers.Count >= 65536 || (long) (layers.Count + 1) * frameCount > MaxChunks)
                            throw new InvalidDataException("The Aseprite animation exceeds 65,536 layers or 1,000,000 layer-frame pairs.");
                        layers.Add(ReadLayer(chunk));
                        break;
                    case 0x2005:
                        ReadCel(chunk, frame);
                        break;
                    case 0x2006:
                        if ((chunk.DWord() & 1) != 0)
                            Warn("Precise cel bounds are unsupported. Image cels use their integer pixel bounds.");
                        break;
                    case 0x2007:
                        if (chunk.Word() > 1 || (chunk.Word() & 1) != 0)
                            Warn("Custom Aseprite color profiles and gamma are ignored. Original channel values are preserved.");
                        break;
                    case 0x2008:
                        Warn("Aseprite external file references were ignored.");
                        break;
                    case 0x2018:
                        ReadTags(chunk);
                        break;
                    case 0x2022:
                        ReadSlice(chunk);
                        break;
                    case 0x2016 or 0x2017 or 0x2020 or 0x2023:
                        break; // Masks, paths, user data and unused tilesets do not affect raster layers.
                    default:
                        Warn("Unrecognized Aseprite chunks were skipped.");
                        break;
                }
            }
            if (data.Remaining != 0)
                throw new InvalidDataException($"Unexpected data after the last chunk in Aseprite frame {index}.");
            return frame;
        }

        private Layer ReadLayer(Block data)
        {
            int options = data.Word(), type = data.Word(), depth = data.Word();
            data.Skip(4);
            int blend = data.Word();
            byte opacity = data.Byte();
            data.Skip(3);
            string name = data.Text();
            if (type == 2)
                throw new InvalidDataException($"Aseprite tilemap layer '{name}' must be converted to an image layer before import.");
            if (type > 2)
                throw new InvalidDataException($"Unsupported Aseprite layer type {type} on '{name}'.");
            if ((flags & 4) != 0)
                data.Skip(16); // UUID
            bool group = type == 1;
            if ((flags & (group ? 2u : 1u)) == 0)
                opacity = 255;
            bool reference = (options & 64) != 0;
            if (reference)
                Warn("Aseprite reference layers were excluded from the imported animation.");
            return new(new(depth, group, (options & 1) != 0 && !reference, opacity, blend, null), (options & 8) != 0);
        }

        private void ReservePixels(int width, int height)
        {
            AsepriteDocument.ValidateSize(width, height, 1);
            pixelsLeft -= width * height;
            if (pixelsLeft < 0)
                throw new InvalidDataException("Aseprite animation exceeds 33,554,432 cel pixels, including linked cels.");
        }

        private void ReadCel(Block data, Frame frame)
        {
            int layer = data.Word(), x = data.Short(), y = data.Short();
            byte opacity = data.Byte();
            int type = data.Word(), z = data.Short();
            data.Skip(5);
            if (type == 3)
                throw new InvalidDataException("Aseprite tilemap cels must be converted to image cels before import.");
            if (type > 3)
                throw new InvalidDataException($"Unsupported Aseprite cel type {type}.");
            var cel = new Cel(x, y, z, opacity, type == 1 ? data.Word() : -1);
            if (!frame.Cels.TryAdd(layer, cel))
                throw new InvalidDataException($"Duplicate Aseprite cel on layer {layer} in frame {frames.Count}.");
            if (type != 1)
            {
                int w = data.Word(), h = data.Word();
                ReservePixels(w, h);
                try
                {
                    cel.Image = new(w, h, data.Pixels(w * h * pixelBytes, type == 2));
                }
                catch (Exception ex) when (ex is InvalidDataException or EndOfStreamException)
                {
                    throw new InvalidDataException($"Invalid Aseprite cel data in frame {frames.Count}, layer {layer}. {ex.Message}", ex);
                }
            }
        }

        private void ReadTags(Block data)
        {
            int count = data.Word();
            if (count + tags.Count > 65535)
                throw new InvalidDataException("Too many Aseprite tags.");
            data.Skip(8);
            for (int i = 0; i < count; i++)
            {
                int first = data.Word(), last = data.Word();
                string direction = data.Byte() switch
                {
                    0 => "forward",
                    1 => "reverse",
                    2 => "pingpong",
                    3 => "pingpong_reverse",
                    var value => throw new InvalidDataException($"Unsupported Aseprite tag direction {value}.")
                };
                int repeat = data.Word();
                data.Skip(10);
                tags.Add(new(data.Text(), first, last, direction, repeat));
            }
        }

        private void ReadSlice(Block data)
        {
            uint count = data.DWord(), options = data.DWord();
            if (count > sliceKeysLeft || slices.Count >= 65536)
                throw new InvalidDataException("Too many Aseprite slices or keys.");
            sliceKeysLeft -= (int) count;
            data.Skip(4);
            string name = data.Text();
            var keys = new List<AsepriteSliceKey>();
            for (int i = 0; i < count; i++)
            {
                int frame = data.Int(), x = data.Int(), y = data.Int(), w = data.Int(), h = data.Int();
                (int X, int Y, int Width, int Height)? center = null;
                if ((options & 1) != 0)
                {
                    center = (data.Int(), data.Int(), data.Int(), data.Int());
                    if (center.Value.Width < 0 || center.Value.Height < 0)
                        throw new InvalidDataException($"Invalid center dimensions in Aseprite slice '{name}'.");
                }
                int? pivotX = null, pivotY = null;
                if ((options & 2) != 0)
                {
                    pivotX = data.Int();
                    pivotY = data.Int();
                }
                keys.Add(new(frame, x, y, w, h, pivotX, pivotY, center));
            }
            slices.Add(new(name, keys));
        }

        private void ReadPalette(Block data)
        {
            uint size = data.DWord(), first = data.DWord(), last = data.DWord();
            data.Skip(8);
            if (first > last || last >= size || last - first + 1 > data.Remaining / 6)
                throw new InvalidDataException("Invalid Aseprite palette range.");
            if (size < palette.Length)
                Array.Clear(palette, (int) size, palette.Length - (int) size);
            for (uint index = first; index <= last; index++)
            {
                int options = data.Word();
                uint rgba = data.DWord();
                if (index < palette.Length)
                    palette[index] = rgba;
                if ((options & 1) != 0)
                    data.Skip(data.Word()); // Color name
            }
        }

        private void ReadOldPalette(Block data, bool sixBits)
        {
            int Channel()
            {
                int value = data.Byte();
                if (!sixBits)
                    return value;
                if (value > 63)
                    throw new InvalidDataException("Invalid six-bit Aseprite palette channel.");
                return (value << 2) | (value >> 4);
            }

            int packets = data.Word(), index = 0;
            for (int i = 0; i < packets; i++)
            {
                index += data.Byte();
                int count = data.Byte();
                if (count == 0)
                    count = 256;
                if (index + count > palette.Length)
                    throw new InvalidDataException("Invalid legacy Aseprite palette range.");
                for (int j = 0; j < count; j++)
                    palette[index++] = 0xFF000000u | (uint) (Channel() | (Channel() << 8) | (Channel() << 16));
            }
        }

        // A link shares only its source image. Offset, opacity, stacking and palette belong
        // to the destination frame. Iterative path compression also permits forward links.
        private Image Resolve(Cel cel, int layer)
        {
            if (cel.Image != null)
                return cel.Image;
            var target = cel;
            for (int hops = 0; target.Image == null; hops++)
            {
                if (hops >= frameCount)
                    throw new InvalidDataException($"Cyclic Aseprite cel links on layer {layer}.");
                if (target.Link < 0 || target.Link >= frameCount || !frames[target.Link].Cels.TryGetValue(layer, out var next))
                    throw new InvalidDataException($"Missing linked Aseprite cel on layer {layer} at frame {target.Link}.");
                target = next;
            }
            while (cel.Image == null)
            {
                ReservePixels(target.Image.Width, target.Image.Height);
                cel.Image = target.Image;
                cel = frames[cel.Link].Cels[layer];
            }
            return target.Image;
        }

        private byte[] Rgba(Image image, bool background)
        {
            byte[] pixels = image.Pixels;
            if (pixelBytes == 4)
                return pixels;

            var result = new byte[image.Width * image.Height * 4];
            for (int src = 0, dst = 0; src < pixels.Length; src += pixelBytes, dst += 4)
            {
                byte value = pixels[src];
                if (pixelBytes == 2)
                {
                    result[dst] = result[dst + 1] = result[dst + 2] = value;
                    result[dst + 3] = pixels[src + 1];
                }
                else if (background || value != transparent)
                {
                    uint color = palette[value] ?? throw new InvalidDataException($"Aseprite palette entry {value} is undefined. Embed the palette in the file.");
                    BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(dst), color);
                }
            }
            return result;
        }

        private AsepriteFrame Render(Frame frame)
        {
            // Both formats can coexist for backwards compatibility. A newer palette in
            // this frame takes precedence even when a legacy chunk appears after it.
            bool modern = frame.Palettes.Any(entry => entry.Type == 0x2019);
            foreach (var (type, data) in frame.Palettes)
            {
                if (type == 0x2019)
                    ReadPalette(data);
                else if (!modern)
                    ReadOldPalette(data, type == 0x0011);
            }

            var render = layers.Select(layer => layer.Render).ToArray();
            foreach (var (index, cel) in frame.Cels)
            {
                if (index >= layers.Count || render[index].IsGroup)
                    throw new InvalidDataException($"Aseprite cel requires a valid image layer, found layer {index}.");
                var image = Resolve(cel, index);
                render[index] = render[index] with
                {
                    Cel = new(cel.X, cel.Y, image.Width, image.Height, cel.Z, cel.Opacity, Rgba(image, layers[index].Background))
                };
            }
            return new(AsepriteCompositor.Render(width, height, render, (flags & 2) != 0), frame.DurationMs);
        }
    }
}
