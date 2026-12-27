using XSharp.Engine.Graphics;

namespace XSharp.LevelEditing;

/// <summary>Registers an exported animation, its sibling sheet and optional placement as one undoable edit.</summary>
public static class SpriteAnimationAssets
{
    private static string Entry(string path) => "animations/" + Path.GetFileName(path);

    /// <summary>Check before exporting, including missing project sources that File.Exists would overlook.</summary>
    public static void CheckTarget(MapDocument document, string manifestPath, bool attach, bool place = false)
    {
        if (place && !attach)
            throw new InvalidDataException("Attach the sprite animation to the project before placing it.");
        if (place && document.Project.Entities.Count >= LevelProject.MaxEntities)
            throw new InvalidDataException($"Placing a sprite would exceed the {LevelProject.MaxEntities} entity limit.");

        string manifest = Path.GetFullPath(manifestPath);
        if (!SpriteAnimationManifest.IsEntryName(Entry(manifest)))
            throw new ArgumentException("Choose an animation file with a valid name and the .xanim extension.");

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

    /// <summary>Link importer outputs. Undo detaches both files and the optional prop, leaving the exports intact.</summary>
    public static void Attach(MapDocument document, string manifestPath, ProjectEntity? entity = null, EntityClassDefinition? definition = null)
    {
        CheckTarget(document, manifestPath, attach: true, place: entity != null);
        if (definition != null && (definition.Name != entity?.ClassName || definition.RuntimeClass != "prop_sprite"))
            throw new InvalidDataException("The definition must match the placed entity class and target prop_sprite.");

        string manifest = Path.GetFullPath(manifestPath);
        string sheet = Path.ChangeExtension(manifest, ".png");
        long remaining = 256 * 1024 * 1024 - document.Assets.Values.Sum(a => a.LongLength);
        byte[] Read(string path, int limit)
        {
            using var stream = File.OpenRead(path);
            long size = stream.Length;
            if (size > limit || size > remaining)
                throw new InvalidDataException("Adding this animation would exceed the runtime package size limits.");
            remaining -= size;
            var data = new byte[(int) size];
            stream.ReadExactly(data);
            if (stream.ReadByte() != -1)
                throw new InvalidDataException($"The animation file '{path}' changed while being read.");
            return data;
        }
        byte[] json = Read(manifest, 16 * 1024 * 1024);
        string image = SpriteAnimationLibrary.ImageName(json);
        if (!image.Equals(Path.GetFileName(sheet), StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("The animation must reference its sibling PNG with the same base name.");

        // A copy may change the casing of either filename. Prefer the declared sibling
        // on case-sensitive disks and keep its exact spelling in the runtime package.
        string declaredSheet = Path.Combine(Path.GetDirectoryName(manifest)!, image);
        if (File.Exists(declaredSheet)) sheet = declaredSheet;
        byte[] png = Read(sheet, 64 * 1024 * 1024);
        SpriteAnimationLibrary.ValidatePair(json, png);

        var assets = new[]
        {
            (Reference: new ProjectAsset { Entry = Entry(manifest), File = manifest }, Data: json),
            (Reference: new ProjectAsset { Entry = Entry(declaredSheet), File = sheet }, Data: png)
        };
        // Validate a prospective project before touching either the document or its history.
        var project = document.Project;
        var proposed = project.WithAssets([.. project.Assets, .. assets.Select(a => a.Reference)]);
        bool addDefinition = definition != null && project.EntityClasses.All(c => c.Name != definition.Name);
        if (addDefinition) proposed.EntityClasses = [.. project.EntityClasses, definition!];
        if (entity != null) proposed.Entities = [.. project.Entities, entity];
        proposed.Validate();
        if (entity != null)
        {
            var data = new Dictionary<string, byte[]>(document.Assets);
            foreach (var item in assets) data.Add(item.Reference.Entry, item.Data);
            if (SpriteAnimationLibrary.Resolve(proposed, data, entity)?.Entry != Entry(manifest))
                throw new InvalidDataException("Place a prop_sprite that references the newly attached animation.");
        }

        var sprite = entity == null ? null : LevelProject.Clone(entity);
        var adapter = addDefinition ? LevelProject.Clone(definition!) : null;
        void Add()
        {
            string folder = Path.GetDirectoryName(document.FilePath)!;
            var files = assets.Select(a => Path.GetRelativePath(folder, a.Reference.File).Replace('\\', '/')).ToArray();
            for (int i = 0; i < assets.Length; i++)
            {
                var (reference, data) = assets[i];
                reference.File = files[i];
                project.Assets.Add(reference);
                document.Assets.Add(reference.Entry, data);
            }
            if (adapter != null) project.EntityClasses.Add(LevelProject.Clone(adapter));
            if (sprite != null) project.Entities.Add(LevelProject.Clone(sprite));
        }
        void Remove()
        {
            if (sprite != null) project.Entities.RemoveAll(e => e.Id == sprite.Id);
            if (adapter != null) project.EntityClasses.RemoveAll(c => c.Name == adapter.Name);
            foreach (var (reference, _) in assets)
            {
                // Save As can move the project and all attached files between Undo and Redo.
                reference.File = ProjectStorage.AssetPath(document.FilePath, reference);
                project.Assets.Remove(reference);
                document.Assets.Remove(reference.Entry);
            }
        }
        document.Edit(sprite == null ? "Add sprite animation" : "Add and place sprite animation", Remove, Add);
    }
}
