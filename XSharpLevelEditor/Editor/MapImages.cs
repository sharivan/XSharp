using System.Drawing.Imaging;
using System.IO.Compression;
using System.Text.Json.Nodes;
using XSharp.Engine.IO;
using System.Runtime.InteropServices;
using XSharp.LevelEditing;

namespace XSharp.Editor;

/// <summary>Disposable GDI adapter; the shared authoring API only produces ARGB pixels.</summary>
internal sealed class MapImages : IDisposable
{
    private readonly Dictionary<(string, int, bool, bool), Bitmap> images = [];
    private readonly Dictionary<(string Name, int Id, bool Down, bool Up, bool Background), (Bitmap Image, int Banks)> animated = [];
    private PalettePreview? animation;
    internal MapAnimationPreview? MapAnimation { get; private set; }
    internal PropSpriteImages SpriteProps { get; }
    private readonly Dictionary<string, TilemapPreview> previews = [];
    private readonly MapDocument document;
    private readonly Dictionary<LevelResourceState, string?> resourceIndex = [];
    private string? currentSnapshot;
    internal int Generation { get; private set; }
    internal string? PreviewWarning { get; private set; }
    private readonly Action<ProjectDiagnostic>? report;
    private readonly HashSet<string> reported = [];
    private void Report(string source, Exception error) { if (reported.Add(source + error.Message)) report?.Invoke(new(DiagnosticSeverity.Error, source, error.Message)); }
    public MapImages(MapDocument document, Action<ProjectDiagnostic>? report = null)
    {
        this.document = document; this.report = report;
        if (document.Assets.TryGetValue("resources/index.json", out var index))
            try
            {
                foreach (var entry in JsonNode.Parse(System.Text.Encoding.UTF8.GetString(index).TrimStart('\uFEFF'))!.AsArray())
                    resourceIndex[new((int)LevelSettingsEditor.Number(entry?["objectTile"]), (int)LevelSettingsEditor.Number(entry?["backgroundTile"]), (int)LevelSettingsEditor.Number(entry?["palette"]))] = entry?["path"]?.ToString();
            }
            catch (Exception error) when (report != null && ProjectDiagnostics.Recoverable(error)) { Report("resources/index.json", error); }
        var names = new HashSet<string>(document.Project.Layers.Select(l => l.Tilemap));
        foreach (var asset in document.Assets.Where(a => a.Key.StartsWith("tilemaps/")))
            try { names.Add(ProjectStorage.ReadJsonAsset(asset.Value)["name"]!.ToString()); }
            catch (Exception error) when (report != null && ProjectDiagnostics.Recoverable(error)) { Report(asset.Key, error); }
        foreach (string name in names)
            try { previews[name] = new(document.Assets, name); }
            catch (Exception error) when (report != null && ProjectDiagnostics.Recoverable(error)) { Report(name, error); previews[name] = TilemapPreview.Empty(name); }
        SpriteProps = new(document, report);
    }
    private PalettePreview StartAnimation()
    {
        if (animation != null) return animation;
        var maps = new MapAnimationPreview(document, Preview, report);
        MapAnimation = maps.HasTracks ? maps : null;
        return animation = new PalettePreview(document, report);
    }

    internal void MoveTarget(CameraPreview camera, double x, double y)
    {
        StartAnimation().MoveTarget(camera, x, y, (state, rows) => SelectResources(state, rows));
    }

    internal void SelectResources(LevelResourceState? state, byte? writtenRows = null)
    {
        string? snapshot = null; PreviewWarning = null;
        var metadata = document.Project.Metadata;
        var defaults = new LevelResourceState((int)LevelSettingsEditor.Number(metadata["objectTile"]), (int)LevelSettingsEditor.Number(metadata["backgroundTile"]), (int)LevelSettingsEditor.Number(metadata["palette"]));
        if (state.HasValue && state.Value != defaults && !resourceIndex.TryGetValue(state.Value, out snapshot))
            PreviewWarning = $"Resource state {state.Value.Key} is not included in this project; showing base graphics.";
        // Aliased snapshots and repeated selectors can still overwrite live animation colors.
        if (snapshot == currentSnapshot && writtenRows.GetValueOrDefault() == 0) return;
        var assets = new Dictionary<string, byte[]>(document.Assets);
        if (snapshot != null)
        {
            try
            {
                if (!assets.TryGetValue(snapshot, out var bytes)) throw new InvalidDataException("Missing snapshot asset.");
                using var stream = new MemoryStream(bytes); using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
                foreach (var entry in archive.Entries.Where(e => e.FullName.StartsWith("palettes/") || e.FullName.StartsWith("tilesets/") || e.FullName.StartsWith("tilemaps/")))
                {
                    if (entry.Length > 64 * 1024 * 1024) throw new InvalidDataException("Oversized snapshot entry.");
                    using var content = entry.Open(); using var output = new MemoryStream(); content.CopyTo(output); assets[entry.FullName] = output.ToArray();
                }
            }
            catch (Exception e) when (e is IOException or InvalidDataException)
            { PreviewWarning = "Cannot preview resource snapshot: " + e.Message; return; }
        }
        var next = new Dictionary<string, TilemapPreview>();
        foreach (string name in previews.Keys)
            try { next[name] = new(assets, name); }
            catch (Exception error) when (report != null && ProjectDiagnostics.Recoverable(error)) { Report(name, error); next[name] = TilemapPreview.Empty(name); }
        foreach (var image in images.Values) image.Dispose(); images.Clear();
        foreach (var entry in animated.Values) entry.Image.Dispose();
        animated.Clear();
        if (animation != null)
        {
            if (writtenRows is byte rows && PreviewWarning == null)
            {
                try { animation.RetainRows(previews, rows); }
                catch (Exception error) when (report != null && ProjectDiagnostics.Recoverable(error))
                { Report("palettes", error); animation.RebindPalettes(); }
            }
            else animation.RebindPalettes();
        }
        previews.Clear(); foreach (var pair in next) previews.Add(pair.Key, pair.Value);
        currentSnapshot = snapshot;
        Generation++;
    }
    public IEnumerable<string> Names => previews.Keys.OrderBy(k => k);
    public TilemapPreview Preview(string name)
    {
        if (previews.TryGetValue(name, out var preview)) return preview;
        if (report == null) throw new KeyNotFoundException("Missing tilemap: " + name);
        Report(name, new InvalidDataException("Tilemap is unavailable."));
        return previews[name] = TilemapPreview.Empty(name);
    }

    internal void ResetAnimation(ViewportSurface surface)
    {
        animation = null;
        MapAnimation = null;
        DropAnimated(surface, -1);
    }

    private void DropAnimated(ViewportSurface surface, int dirty)
    {
        foreach (var pair in animated.Where(p => dirty == -1 || (p.Value.Banks & dirty) != 0).ToArray())
        {
            surface.Forget(pair.Value.Image);
            pair.Value.Image.Dispose();
            animated.Remove(pair.Key);
        }
    }

    internal bool AdvanceAnimation(CameraPreview camera, ViewportSurface surface, int ticks, CameraRegion? viewport = null)
    {
        if (ticks <= 0) return false;
        var palettes = StartAnimation();
        int dirty = 0;
        if (palettes.HasTracks)
            for (int i = 0; i < ticks; i++) dirty |= palettes.Advance(camera);
        if (dirty != 0) DropAnimated(surface, dirty);
        // Changed map IDs simply select other cached bitmaps, including any live palette overrides.
        bool changed = MapAnimation?.Advance(ticks, viewport) == true;
        return dirty != 0 || changed;
    }

    public Bitmap? Get(string tilemap, int id, bool down = true, bool up = true, bool? background = null)
    {
        var preview = Preview(tilemap);
        if (id < 0 || id >= preview.Count)
            return null;
        bool animate = background.HasValue && animation?.HasOverrides == true;
        var key = (tilemap, id, down, up, background.GetValueOrDefault());
        if (animate && animated.TryGetValue(key, out var cached)) return cached.Image;
        if (animate || !images.TryGetValue((tilemap, id, down, up), out var bitmap))
        {
            uint[] pixels;
            int banks = 0;
            try
            {
                if (animate)
                {
                    foreach (var row in preview.Maps[id]!["cells"]!.AsArray())
                    foreach (var cell in row!.AsArray())
                        banks |= 1 << (cell!["palette"]?.GetValue<int>() ?? 0);
                }
                pixels = preview.Pixels(id, down, up, !animate ? null :
                    key.Item5 ? animation!.Background : animation!.Foreground);
            }
            catch (Exception error) when (report != null && ProjectDiagnostics.Recoverable(error))
            { Report(tilemap + " / map " + id, error); pixels = new uint[256]; }
            bitmap = new(16, 16, PixelFormat.Format32bppArgb);
            var data = bitmap.LockBits(new(0, 0, 16, 16), ImageLockMode.WriteOnly, bitmap.PixelFormat);
            try
            {
                Marshal.Copy(pixels.Select(p => unchecked((int) p)).ToArray(), 0, data.Scan0, 256);
            }
            finally { bitmap.UnlockBits(data); }
            if (animate) animated.Add(key, (bitmap, banks));
            else images.Add((tilemap, id, down, up), bitmap);
        }
        return bitmap;
    }
    public void Dispose()
    {
        SpriteProps.Dispose();
        foreach (var entry in animated.Values) entry.Image.Dispose();
        animated.Clear();
        foreach (var image in images.Values)
            image.Dispose();
        images.Clear();
    }
}
