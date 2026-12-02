using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using XSharp.LevelEditing;

namespace XSharp.Editor;

/// <summary>Disposable GDI adapter; the shared authoring API only produces ARGB pixels.</summary>
internal sealed class MapImages : IDisposable
{
    private readonly Dictionary<(string, int), Bitmap> images = [];
    private readonly Dictionary<string, TilemapPreview> previews = [];
    public MapImages(MapDocument document)
    {
        foreach (string tilemap in document.Assets.Where(a => a.Key.StartsWith("tilemaps/")).Select(a => ProjectStorage.ReadJsonAsset(a.Value)["name"]!.ToString()).Distinct())
            previews[tilemap] = new(document.Assets, tilemap);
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
