using static System.Math;

namespace XSharp.LevelEditing;

/// <summary>Byte-space Aseprite blend modes. Buffers stay in straight (unpremultiplied) RGBA order.</summary>
internal static class AsepritePixelBlend
{
    // Layer chunk 0x2004 in https://github.com/aseprite/aseprite/blob/main/docs/ase-file-specs.md
    private enum Mode
    {
        Normal = 0, Multiply = 1, Screen = 2, Overlay = 3, Darken = 4, Lighten = 5, Dodge = 6, Burn = 7,
        HardLight = 8, SoftLight = 9, Difference = 10, Exclusion = 11, Hue = 12, Saturation = 13,
        Color = 14, Luminosity = 15, Addition = 16, Subtract = 17, Divide = 18
    }

    internal static void ValidateMode(int value)
    {
        if ((uint) value > (uint) Mode.Divide)
            throw new InvalidDataException($"Unknown Aseprite blend mode {value}.");
    }

    // Fixed-point multiplication by 1/255. The 8-bit half-step is applied before widening
    // to 16 bits so signed channel differences have the same rounding as the editor.
    internal static int Product(int x, int y) => ((x * y + 128) * 257) >> 16;

    // Reference for editor-specific rounding: https://github.com/aseprite/aseprite/blob/main/src/doc/blend_funcs.cpp
    internal static void DrawRow(Span<byte> dst, ReadOnlySpan<byte> src, int opacity, int blendMode)
    {
        var mode = (Mode) blendMode;
        bool components = mode is Mode.Hue or Mode.Saturation or Mode.Color or Mode.Luminosity;
        for (int i = 0; i < src.Length; i += 4)
        {
            int a = Product(src[i + 3], opacity);
            if (a == 0) continue;
            int b = dst[i + 3];
            if (b == 0 || (mode == Mode.Normal && a == 255))
            {
                src.Slice(i, 3).CopyTo(dst[i..]);
                dst[i + 3] = (byte) a;
                continue;
            }

            int overlap = Product(a, b);
            int alpha = a + b - overlap;
            Rgb color = components ? CombineComponents(mode, new(dst[i..]), new(src[i..])) : default;
            for (int channel = 0; channel < 3; channel++)
            {
                int index = i + channel;
                int from = dst[index], to = src[index];
                // Straight source-over truncates the signed change toward the backdrop.
                int normal = from + (to - from) * a / alpha;
                int result = normal;
                if (mode != Mode.Normal)
                {
                    int blended = components ? color[channel] : BlendChannel(mode, from, to);
                    result = from + (blended - from) * a / alpha;
                    if (b != 255)
                    {
                        // Aseprite's default blend method interpolates twice on translucent
                        // backdrops, with byte rounding after each interpolation.
                        int mixed = normal + Product(result - normal, b);
                        result = mixed + Product(result - mixed, overlap);
                    }
                }
                dst[index] = (byte) result;
            }
            dst[i + 3] = (byte) alpha;
        }
    }

    // Separable and nonseparable RGB functions follow https://www.w3.org/TR/compositing-1/#blending
    private static int BlendChannel(Mode mode, int b, int s) => mode switch
    {
        Mode.Multiply => Product(b, s),
        Mode.Screen => 255 - Product(255 - b, 255 - s),
        Mode.Overlay => HardLight(s, b),
        Mode.Darken => Min(b, s),
        Mode.Lighten => Max(b, s),
        Mode.Dodge => Divide(b, 255 - s),
        Mode.Burn => 255 - Divide(255 - b, s),
        Mode.HardLight => HardLight(b, s),
        Mode.SoftLight => SoftLight(b / 255.0, s / 255.0),
        Mode.Difference => Abs(b - s),
        Mode.Exclusion => b + s - 2 * Product(b, s),
        Mode.Addition => Min(b + s, 255),
        Mode.Subtract => Max(b - s, 0),
        Mode.Divide => Divide(b, s),
        _ => throw new InvalidDataException($"Unknown Aseprite channel mode {mode}.")
    };

    private static int Divide(int b, int s) => b == 0 ? 0 : b >= s ? 255 : (b * 255 + s / 2) / s;

    private static int HardLight(int b, int s) =>
        s < 128 ? Product(b, s * 2) : 255 - Product(255 - b, (255 - s) * 2);

    private static int SoftLight(double b, double s)
    {
        double high = b > 0.25 ? Sqrt(b) : ((16 * b - 12) * b + 4) * b;
        double value = b + (2 * s - 1) * (s <= 0.5 ? b * (1 - b) : high - b);
        return (int) (value * 255 + 0.5);
    }

    private static Rgb CombineComponents(Mode mode, Rgb backdrop, Rgb source) => mode switch
    {
        Mode.Hue => source.WithSaturation(backdrop.Saturation).WithLuminosity(backdrop.Luminosity),
        Mode.Saturation => backdrop.WithSaturation(source.Saturation).WithLuminosity(backdrop.Luminosity),
        Mode.Color => source.WithLuminosity(backdrop.Luminosity),
        Mode.Luminosity => backdrop.WithLuminosity(source.Luminosity),
        _ => throw new InvalidDataException($"Unknown Aseprite component mode {mode}.")
    };

    private readonly record struct Rgb(double R, double G, double B)
    {
        public Rgb(ReadOnlySpan<byte> rgba) : this(rgba[0] / 255.0, rgba[1] / 255.0, rgba[2] / 255.0) { }
        public int this[int channel] => (int) (255 * Clamp(channel == 0 ? R : channel == 1 ? G : B, 0, 1));

        private double Low => Min(R, Min(G, B));
        private double High => Max(R, Max(G, B));
        public double Luminosity => 0.30 * R + 0.59 * G + 0.11 * B;
        public double Saturation => High - Low;

        public Rgb WithSaturation(double value)
        {
            double low = Low, range = High - low;
            return range == 0 ? default : new((R - low) * value / range, (G - low) * value / range, (B - low) * value / range);
        }

        public Rgb WithLuminosity(double value)
        {
            double offset = value - Luminosity;
            var shifted = new Rgb(R + offset, G + offset, B + offset);
            double center = shifted.Luminosity;
            if (shifted.Low < 0)
                return shifted.ScaleAround(center, center, center - shifted.Low);
            if (shifted.High > 1)
                return shifted.ScaleAround(center, 1 - center, shifted.High - center);
            return shifted;
        }

        private Rgb ScaleAround(double center, double distance, double range) =>
            new(center + (R - center) * distance / range,
                center + (G - center) * distance / range,
                center + (B - center) * distance / range);
    }
}
