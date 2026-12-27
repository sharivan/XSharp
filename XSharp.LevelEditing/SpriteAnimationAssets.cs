using XSharp.Engine.Graphics;

namespace XSharp.LevelEditing;

/// <summary>Registers an exported animation and its sibling sheet as one undoable document edit.</summary>
public static class SpriteAnimationAssets
{
    private static string Entry(string path) => "animations/" + Path.GetFileName(path);

    /// <summary>Check before exporting, including missing project sources that File.Exists would overlook.</summary>
    public static void CheckTarget(MapDocument document, string manifestPath, bool attach)
    {
        string manifest = Path.GetFullPath(manifestPath);
        if (!Path.GetExtension(manifest).Equals(".xanim", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(manifest)))
            throw new ArgumentException("Choose an animation file with a name and the .xanim extension.");

        foreach (string file in new[] { manifest, Path.ChangeExtension(manifest, ".png") })
        {
            var comparer = StringComparer.OrdinalIgnoreCase;
            if (comparer.Equals(file, document.FilePath) ||
                document.Project.Assets.Any(a => comparer.Equals(file, ProjectStorage.AssetPath(document.FilePath, a))))
                throw new IOException($"The open project already references '{file}'. Choose a new output name.");
            string entry = Entry(file);
            if (attach && (document.Project.Assets.Any(a => comparer.Equals(a.Entry, entry)) ||
                document.Assets.Keys.Contains(entry, comparer)))
                throw new IOException($"The project already contains '{entry}'. Choose a new output name.");
        }
    }

    /// <summary>Link files produced by the importer. Undo removes both references and leaves both exports intact.</summary>
    public static void Attach(MapDocument document, string manifestPath)
    {
        CheckTarget(document, manifestPath, attach: true);
        string manifest = Path.GetFullPath(manifestPath);
        string sheet = Path.ChangeExtension(manifest, ".png");
        long jsonSize = new FileInfo(manifest).Length, pngSize = new FileInfo(sheet).Length;
        if (jsonSize > 16 * 1024 * 1024 || pngSize > 64 * 1024 * 1024 ||
            document.Assets.Values.Sum(a => a.LongLength) + jsonSize + pngSize > 256 * 1024 * 1024)
            throw new InvalidDataException("Adding this animation would exceed the runtime package size limits.");

        byte[] json = File.ReadAllBytes(manifest);
        var animation = SpriteAnimationManifest.Parse(json);
        if (animation.Image != Path.GetFileName(sheet))
            throw new InvalidDataException("The animation must reference its sibling PNG with the same base name.");
        byte[] png = File.ReadAllBytes(sheet);
        animation.ValidatePngHeader(png);

        var assets = new[]
        {
            (Reference: new ProjectAsset { Entry = Entry(manifest), File = manifest }, Data: json),
            (Reference: new ProjectAsset { Entry = Entry(sheet), File = sheet }, Data: png)
        };
        void Add()
        {
            string folder = Path.GetDirectoryName(document.FilePath)!;
            foreach (var (reference, data) in assets)
            {
                reference.File = Path.GetRelativePath(folder, reference.File).Replace('\\', '/');
                document.Project.Assets.Add(reference);
                document.Assets.Add(reference.Entry, data);
            }
        }
        void Remove()
        {
            foreach (var (reference, _) in assets)
            {
                // Save As can move the project and all attached files between Undo and Redo.
                reference.File = ProjectStorage.AssetPath(document.FilePath, reference);
                document.Project.Assets.Remove(reference);
                document.Assets.Remove(reference.Entry);
            }
        }
        document.Edit("Add sprite animation", Remove, Add);
    }
}
