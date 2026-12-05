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
    private readonly Dictionary<(string, int), Bitmap> images = [];
    private readonly Dictionary<string, TilemapPreview> previews = [];
    private readonly MapDocument document;
    private readonly Dictionary<LevelResourceState, string?> resourceIndex = [];
    private string? currentSnapshot;
    internal string? PreviewWarning { get; private set; }
    public MapImages(MapDocument document)
    {
        this.document = document;
        if (document.Assets.TryGetValue("resources/index.json", out var index))
            foreach (var entry in JsonNode.Parse(index)!.AsArray())
                resourceIndex[new((int)LevelSettingsEditor.Number(entry?["objectTile"]), (int)LevelSettingsEditor.Number(entry?["backgroundTile"]), (int)LevelSettingsEditor.Number(entry?["palette"]))] = entry?["path"]?.ToString();
        foreach (string tilemap in document.Assets.Where(a => a.Key.StartsWith("tilemaps/")).Select(a => ProjectStorage.ReadJsonAsset(a.Value)["name"]!.ToString()).Distinct())
            previews[tilemap] = new(document.Assets, tilemap);
    }
    internal void SelectResources(LevelResourceState? state)
    {
        string? snapshot = null; PreviewWarning = null;
        var metadata = document.Project.Metadata;
        var defaults = new LevelResourceState((int)LevelSettingsEditor.Number(metadata["objectTile"]), (int)LevelSettingsEditor.Number(metadata["backgroundTile"]), (int)LevelSettingsEditor.Number(metadata["palette"]));
        if (state.HasValue && state.Value != defaults && !resourceIndex.TryGetValue(state.Value, out snapshot))
            PreviewWarning = $"Resource state {state.Value.Key} is not included in this project; showing base graphics.";
        if (snapshot == currentSnapshot) return;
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
        foreach (string name in previews.Keys) next[name] = new(assets, name);
        foreach (var image in images.Values) image.Dispose(); images.Clear();
        previews.Clear(); foreach (var pair in next) previews.Add(pair.Key, pair.Value);
        currentSnapshot = snapshot;
    }
    public IEnumerable<string> Names => previews.Keys.OrderBy(k => k);
    public TilemapPreview Preview(string name)
    {
        return previews[name];
    }

    public Bitmap? Get(string tilemap, int id)
    {
        var preview = Preview(tilemap);
        if (id < 0 || id >= preview.Count)
            return null;
        if (!images.TryGetValue((tilemap, id), out var bitmap))
        {
            bitmap = new(16, 16, PixelFormat.Format32bppArgb);
            var data = bitmap.LockBits(new(0, 0, 16, 16), ImageLockMode.WriteOnly, bitmap.PixelFormat);
            try
            {
                Marshal.Copy(preview.Pixels(id).Select(p => unchecked((int) p)).ToArray(), 0, data.Scan0, 256);
            }
            finally { bitmap.UnlockBits(data); }
            images.Add((tilemap, id), bitmap);
        }
        return bitmap;
    }
    public void Dispose()
    {
        foreach (var image in images.Values)
            image.Dispose();
        images.Clear();
    }
}
