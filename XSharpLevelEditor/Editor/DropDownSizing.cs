namespace XSharp.Editor;

internal static class DropDownSizing
{
    internal const int MaximumWidth = 250;
    internal static int Width(Font font, IEnumerable<string> items, int padding = 24)
        => System.Math.Clamp(items.Select(text => TextRenderer.MeasureText(text, font).Width + padding)
            .DefaultIfEmpty(80).Max(), 80, MaximumWidth);
}
