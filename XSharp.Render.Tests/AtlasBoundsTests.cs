using System.Drawing;
using System.Text.Json;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class AtlasBoundsTests
{
    [Fact]
    public void PackedFramesStayInsideTheirSourceAndDoNotShareVisiblePixels()
    {
        string root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../.."));
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            AttributesToSkip = FileAttributes.ReparsePoint
        };
        int atlases = 0;
        foreach (string project in Directory.EnumerateDirectories(root, "XSharp.*.X?"))
        foreach (string path in Directory.EnumerateFiles(project, "*.png", options))
        {
            string relative = Path.GetRelativePath(project, path);
            if (relative.Split(Path.DirectorySeparatorChar)[0] is "bin" or "obj") continue;
            string manifest = Path.ChangeExtension(path, ".json");
            if (!File.Exists(manifest)) continue;
            using var json = JsonDocument.Parse(File.ReadAllText(manifest));
            var data = json.RootElement;
            if (data.ValueKind != JsonValueKind.Object || !data.TryGetProperty("Frames", out var frames) ||
                frames.ValueKind != JsonValueKind.Array || frames.GetArrayLength() == 0 ||
                frames[0].ValueKind != JsonValueKind.Object || !frames[0].TryGetProperty("Left", out _))
                continue;

            using var image = new Bitmap(path);
            var bounds = new Rectangle(0, 0, image.Width, image.Height);
            var cells = new HashSet<Rectangle>();
            foreach (var item in frames.EnumerateArray())
            {
                var cell = new Rectangle(item.GetProperty("Left").GetInt32(), item.GetProperty("Top").GetInt32(),
                    item.GetProperty("Width").GetInt32(), item.GetProperty("Height").GetInt32());
                Assert.True(cell.Width > 0 && cell.Height > 0 && bounds.Contains(cell), $"{path} outside atlas {cell}");
                // Reusing the same source with another pivot or delay is intentional.
                if (cells.Contains(cell)) continue;
                foreach (var previous in cells)
                {
                    var overlap = Rectangle.Intersect(previous, cell);
                    for (int y = overlap.Top; y < overlap.Bottom; y++)
                    for (int x = overlap.Left; x < overlap.Right; x++)
                        Assert.True(image.GetPixel(x, y).A == 0, $"{path} {previous} and {cell} share pixel {x},{y}");
                }
                cells.Add(cell);
            }
            atlases++;
        }
        Assert.True(atlases >= 179, $"Only {atlases} packed atlases were scanned.");
    }
}
