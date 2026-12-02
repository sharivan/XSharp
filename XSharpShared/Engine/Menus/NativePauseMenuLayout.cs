using System;

namespace XSharp.Engine.Menus;

public enum NativePauseLayoutMode
{
    Responsive, Original
}

/// <summary>Screen-space layout of extracted menu panels. The 256x224 source is an
/// asset coordinate system, not a required window size, camera size or aspect ratio.
/// Frames tile at their edges; content moves without stretching glyphs or sprites.</summary>
public static class NativePauseMenuLayout
{
    private readonly record struct Rect(int X, int Y, int W, int H);

    public static (int Width, int Height) Canvas(int windowWidth, int windowHeight)
    {
        if (windowWidth <= 0 || windowHeight <= 0)
            throw new ArgumentOutOfRangeException(nameof(windowWidth));
        double scale = System.Math.Min(windowWidth / 256.0, windowHeight / 224.0);
        int width = (int) System.Math.Ceiling(windowWidth / scale);
        int height = (int) System.Math.Ceiling(windowHeight / scale);
        if (width > 4096 || height > 4096)
            throw new ArgumentOutOfRangeException(nameof(windowWidth), "Menu aspect ratio exceeds the supported canvas extent.");
        return (width, height);
    }

    public static void Compose(string game, ReadOnlySpan<uint> source, Span<uint> target, int width, int height,
        NativePauseLayoutMode mode = NativePauseLayoutMode.Responsive, bool hostPage = false)
    {
        if (game is not ("X1" or "X2" or "X3") || source.Length != 256 * 224 ||
            width < 256 || height < 224 || width > 4096 || height > 4096 || target.Length != (long) width * height ||
            !Enum.IsDefined(mode) || source.Overlaps(target))
            throw new ArgumentException("Invalid native menu viewport.");
        if (width == 256 && height == 224)
        {
            source.CopyTo(target);
            return;
        }
        // The source margin is a decorative background, never UI content.
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                target[y * width + x] = source[(y % 8) * 256 + x % 8];
        if (mode == NativePauseLayoutMode.Original)
        {
            Blit(source, target, width, new(0, 0, 256, 224), (width - 256) / 2, (height - 224) / 2);
            return;
        }
        if (game == "X1")
            ComposeX1(source, target, width, height);
        else
            ComposeLater(game, source, target, width, height, hostPage);
    }

    private static void ComposeX1(ReadOnlySpan<uint> source, Span<uint> target, int width, int height)
    {
        int extra = height - 224, upperHeight = 120 + extra / 2, lowerY = 128 + extra / 2, lowerHeight = height - lowerY - 8;
        Frame(source, target, width, new(16, 8, 224, 120), new(16, 8, width - 32, upperHeight));
        Blit(source, target, width, new(64, 16, 128, 16), (width - 128) / 2, 16);
        Blit(source, target, width, new(24, 32, 104, 88), 24, 32);
        Blit(source, target, width, new(128, 32, 104, 88), width - 128, 32);
        int total = width - 32, left = total * 64 / 224, middle = total * 96 / 224;
        Panel(source, target, width, new(16, 128, 64, 88), new(16, lowerY, left, lowerHeight), new(26, 136, 46, 68));
        Panel(source, target, width, new(80, 128, 96, 88), new(16 + left, lowerY, middle, lowerHeight), new(88, 136, 80, 68));
        Panel(source, target, width, new(176, 128, 64, 88), new(16 + left + middle, lowerY, total - left - middle, lowerHeight), new(184, 136, 44, 68));
    }

    private static void ComposeLater(string game, ReadOnlySpan<uint> source, Span<uint> target, int width, int height, bool hostPage)
    {
        int split = width / 2, rightWidth = width - split - 8, extra = height - 224;
        Frame(source, target, width, new(8, 8, 120, 208), new(8, 8, split - 8, height - 16));
        // Preserve the complete weapon/page canvas, including a host page mid-slide.
        var content = hostPage ? new Rect(9, 16, 115, 192) : game == "X2" ? new Rect(18, 16, 102, 188) : new Rect(16, 16, 104, 188);
        Blit(source, target, width, content, 8 + (split - 8 - content.W) / 2, 16);
        int middleY = game == "X2" ? 72 : 96, bottomY = game == "X2" ? 136 : 168;
        int tankWidth = game == "X2" ? 64 : 68;
        int upperHeight = middleY - 8 + extra / 3, middleHeight = bottomY - middleY + extra / 3;
        int targetMiddle = 8 + upperHeight, targetBottom = targetMiddle + middleHeight;
        Panel(source, target, width, new(128, 8, 120, middleY - 8), new(split, 8, rightWidth, upperHeight),
            new(136, 16, game == "X2" ? 102 : 104, middleY - 24));
        int tankTarget = rightWidth * tankWidth / 120;
        Panel(source, target, width, new(128, middleY, tankWidth, bottomY - middleY), new(split, targetMiddle, tankTarget, middleHeight));
        Panel(source, target, width, new(128 + tankWidth, middleY, 120 - tankWidth, bottomY - middleY),
            new(split + tankTarget, targetMiddle, rightWidth - tankTarget, middleHeight),
            game == "X2" ? new(200, 80, 32, 48) : new(208, 116, 32, 44));
        Panel(source, target, width, new(128, bottomY, 120, 216 - bottomY), new(split, targetBottom, rightWidth, height - 8 - targetBottom),
            game == "X2" ? new(136, 144, 102, 60) : new(136, 180, 100, 24));
    }

    private static void Panel(ReadOnlySpan<uint> source, Span<uint> target, int width, Rect from, Rect to, Rect? contents = null)
    {
        Frame(source, target, width, from, to);
        Rect content = contents ?? new(from.X + 8, from.Y + 8, from.W - 16, from.H - 16);
        Blit(source, target, width, content, to.X + (to.W - content.W) / 2, to.Y + (to.H - content.H) / 2);
    }

    private static void Frame(ReadOnlySpan<uint> source, Span<uint> target, int width, Rect from, Rect to)
    {
        // Clear area above the right-side content in all three skins. It is
        // outside the X3 host-page canvas; corners can contain frame shadows.
        uint background = source[20 * 256 + 136];
        for (int y = 0; y < to.H; y++)
            for (int x = 0; x < to.W; x++)
            {
                bool border = x < 8 || y < 8 || x >= to.W - 8 || y >= to.H - 8;
                // Repeat a plain edge tile, not the whole source edge: the latter
                // contains junctions belonging to the original neighboring panels.
                int sx = x < 8 ? x : x >= to.W - 8 ? from.W - (to.W - x) : 16 + (x - 8) % 8;
                int sy = y < 8 ? y : y >= to.H - 8 ? from.H - (to.H - y) : 16 + (y - 8) % 8;
                target[(to.Y + y) * width + to.X + x] = border ? source[(from.Y + sy) * 256 + from.X + sx] : background;
            }
    }

    private static void Blit(ReadOnlySpan<uint> source, Span<uint> target, int width, Rect rect, int x, int y)
    {
        for (int row = 0; row < rect.H; row++)
            source.Slice((rect.Y + row) * 256 + rect.X, rect.W).CopyTo(target.Slice((y + row) * width + x, rect.W));
    }
}
