using System.Text.Json;

namespace XSharp.Editor;

internal sealed record EditorWindowState(int X, int Y, int Width, int Height, bool Maximized);

/// <summary>Persists normal bounds separately from maximization and repairs stale monitor coordinates.</summary>
internal sealed class WindowStateStore(string? path = null)
{
    private readonly string file = path ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "XSharp", "LevelEditor", "window.json");
    internal EditorWindowState? Read()
    {
        try { return File.Exists(file) ? JsonSerializer.Deserialize<EditorWindowState>(File.ReadAllText(file)) : null; }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException) { return null; }
    }
    internal void Write(EditorWindowState state)
    {
        string? temporary = null;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file))!);
            temporary = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
            File.WriteAllText(temporary, JsonSerializer.Serialize(state)); File.Move(temporary, file, true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        finally { if (temporary != null) { try { File.Delete(temporary); } catch (IOException) { } catch (UnauthorizedAccessException) { } } }
    }
    internal static Rectangle VisibleBounds(EditorWindowState state, IReadOnlyList<Rectangle> screens)
    {
        var areas = screens.Where(r => r.Width > 0 && r.Height > 0).ToArray();
        if (areas.Length == 0) return new(0, 0, 1000, 650);
        var saved = new Rectangle(state.X, state.Y, System.Math.Clamp(state.Width, 1000, 16384), System.Math.Clamp(state.Height, 650, 16384));
        // Use long arithmetic: a malformed configuration must not overflow Rectangle.Right.
        long Area(Rectangle area)
        {
            long w = System.Math.Max(0, System.Math.Min((long)saved.X + saved.Width, (long)area.X + area.Width) - System.Math.Max(saved.X, area.X));
            long h = System.Math.Max(0, System.Math.Min((long)saved.Y + saved.Height, (long)area.Y + area.Height) - System.Math.Max(saved.Y, area.Y));
            return w * h;
        }
        var screen = areas.OrderByDescending(Area).First();
        int width = System.Math.Min(saved.Width, screen.Width), height = System.Math.Min(saved.Height, screen.Height);
        int x = Area(screen) == 0 ? screen.X + (screen.Width - width) / 2 : System.Math.Clamp(saved.X, screen.Left, screen.Right - width);
        int y = Area(screen) == 0 ? screen.Y + (screen.Height - height) / 2 : System.Math.Clamp(saved.Y, screen.Top, screen.Bottom - height);
        return new(x, y, width, height);
    }
}
