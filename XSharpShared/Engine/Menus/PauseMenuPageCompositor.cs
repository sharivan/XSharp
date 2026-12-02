using System;

namespace XSharp.Engine.Menus;

/// <summary>Clip two adjacent page canvases to one pane without touching its frame or other HUD panes.</summary>
public static class PauseMenuPageCompositor
{
    public static void Compose(Span<uint> screen, int screenWidth, int left, int top, int width, int height,
        ReadOnlySpan<uint> current, ReadOnlySpan<uint> target, int offset)
    {
        if (screenWidth <= 0 || screen.Length % screenWidth != 0 || left < 0 || top < 0 || width <= 0 || height <= 0 ||
            left > screenWidth - width || top > screen.Length / screenWidth - height ||
            current.Length != (long) width * height || target.Length != current.Length || System.Math.Abs((long) offset) > width)
            throw new ArgumentException("Invalid pause page canvas geometry.");
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int from = x - offset;
                uint pixel = from >= 0 && from < width ? current[y * width + from] :
                    target[y * width + (from < 0 ? from + width : from - width)];
                screen[(top + y) * screenWidth + left + x] = pixel;
            }
    }
}
