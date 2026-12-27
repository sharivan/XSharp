using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.LevelEditing;

public static partial class ProjectStorage
{
    private const int MaxFileBytes = 64 * 1024 * 1024;
    private const int MaxAssetBytes = 256 * 1024 * 1024;
    private static readonly StringComparer Paths = StringComparer.OrdinalIgnoreCase;

    private static void WriteProject(Stream stream, LevelProject project)
    {
        JsonSerializer.Serialize(stream, project, LevelProject.JsonOptions);
        if (stream.Length > MaxFileBytes)
            throw new InvalidDataException("The saved level project would exceed the 64 MiB load limit.");
    }

    private static byte[] Fingerprint(string path)
    {
        using var stream = File.OpenRead(path);
        return SHA256.HashData(stream);
    }

    // A project can intentionally share source files with another project. Detect edits to
    // those files even when timestamps and file sizes happen to be unchanged.
    internal static Dictionary<string, byte[]> SourceVersions(LevelProject project, string path, IReadOnlyDictionary<string, byte[]> assets)
    {
        var versions = new Dictionary<string, byte[]>(Paths);
        if (File.Exists(path)) versions[path] = Fingerprint(path);
        foreach (var asset in project.Assets)
            if (assets.TryGetValue(asset.Entry, out var data))
                versions[AssetPath(path, asset)] = SHA256.HashData(data);
        return versions;
    }

    internal static string LocalAssetFile(string path, string entry) => Path.GetFileNameWithoutExtension(path) + ".assets/" + entry;

    private static LevelProject LocalCopy(LevelProject project, string path, IEnumerable<string> entries)
    {
        var references = entries.Select(entry => new ProjectAsset { Entry = entry, File = LocalAssetFile(path, entry) }).ToList();
        return project.WithAssets(references);
    }

    // Only generated destinations must be below the project. Explicit external links in
    // an existing document are supported for shared resource libraries.
    private static string LocalTarget(string path, ProjectAsset asset)
    {
        string target = AssetPath(path, asset);
        string root = Path.GetDirectoryName(path)!;
        for (string? part = target; !Paths.Equals(part, root); part = Path.GetDirectoryName(part))
        {
            if (part == null) throw new InvalidDataException($"Asset '{asset.Entry}' escapes its project directory.");
            try
            {
                if ((File.GetAttributes(part) & FileAttributes.ReparsePoint) != 0)
                    throw new IOException($"Cannot save a generated asset through a symbolic link or junction: '{part}'.");
            }
            catch (FileNotFoundException) { }
            catch (DirectoryNotFoundException) { }
        }
        return target;
    }

    /// <summary>Publishes a new project and its complete, self-contained resource tree. Never replaces an existing project.</summary>
    internal static void CreateProject(LevelProject project, string path, IReadOnlyDictionary<string, byte[]> assets, bool allowEmptyAssetDirectory = false)
    {
        path = Path.GetFullPath(path);
        string directory = Path.Combine(Path.GetDirectoryName(path)!, Path.GetFileNameWithoutExtension(path) + ".assets");
        if (File.Exists(path) || Directory.Exists(path) || File.Exists(directory) ||
            Directory.Exists(directory) && (!allowEmptyAssetDirectory || Directory.EnumerateFileSystemEntries(directory).Any()))
            throw new IOException("The project or its asset directory already exists. Choose a new project name.");
        var copy = LocalCopy(project, path, assets.Keys);
        copy.Validate();
        using var batch = new ProjectWriteBatch();
        long size = 0;
        foreach (var asset in copy.Assets)
            StageLocalAsset(batch, path, asset, assets[asset.Entry], ref size);
        batch.Stage(path, false, stream => WriteProject(stream, copy));
        batch.Commit();
        project.Assets = copy.Assets;
    }

    internal static void StageLocalAsset(ProjectWriteBatch batch, string path, ProjectAsset asset, byte[] bytes, ref long size)
    {
        CheckAssetSize(bytes.Length, ref size);
        batch.Stage(LocalTarget(path, asset), false, stream => stream.Write(bytes));
    }

    private static void CheckAssetSize(long length, ref long size)
    {
        if (length > MaxFileBytes || (size += length) > MaxAssetBytes)
            throw new InvalidDataException("Project assets exceed runtime package limits.");
    }

    internal static Dictionary<string, byte[]> SaveDocument(LevelProject project, string source, string path,
        IReadOnlyDictionary<string, byte[]> assets, Dictionary<string, byte[]> versions)
    {
        project.Validate();
        bool copy = !Paths.Equals(path, source);
        var result = copy ? new Dictionary<string, byte[]>(Paths) : new Dictionary<string, byte[]>(versions, Paths);
        var destinations = new HashSet<string>(Paths) { path };
        var protectedPaths = new HashSet<string>(versions.Keys, Paths) { source };
        var replaceable = new HashSet<string>(Paths);
        bool replaceProject = File.Exists(path);
        if (copy)
        {
            foreach (var asset in project.Assets)
            {
                if (!assets.ContainsKey(asset.Entry))
                    throw new IOException("Repair missing asset references before using Save As. The original project can still be saved in place.");
                protectedPaths.Add(AssetPath(source, asset));
            }
            if (protectedPaths.Contains(path))
                throw new IOException("Save As cannot overwrite a source asset.");
            if (replaceProject)
                foreach (var asset in Load(path).Assets)
                    replaceable.Add(AssetPath(path, asset));
        }
        else if (replaceProject) RequireUnchanged(path, Fingerprint(path));

        void RequireUnchanged(string target, byte[] current)
        {
            if (!versions.TryGetValue(target, out var known) || !known.AsSpan().SequenceEqual(current))
                throw new IOException($"'{target}' changed on disk. Use Save As to keep both versions or reopen the project.");
        }

        var output = copy ? LocalCopy(project, path, project.Assets.Select(a => a.Entry)) : project;
        using var batch = new ProjectWriteBatch();
        long size = 0;
        foreach (var asset in output.Assets)
        {
            if (!assets.TryGetValue(asset.Entry, out var bytes)) continue; // Keep unresolved references on in-place saves.
            CheckAssetSize(bytes.Length, ref size);
            string target = copy ? LocalTarget(path, asset) : AssetPath(path, asset);
            if (!destinations.Add(target) || copy && protectedPaths.Contains(target))
                throw new IOException($"Cannot overwrite another project source at '{target}'.");
            bool exists = File.Exists(target);
            if (copy && exists && !replaceable.Contains(target))
                throw new IOException($"Save As would overwrite an unrelated file at '{target}'. Choose a different project name.");
            byte[] next = SHA256.HashData(bytes);
            result[target] = next;
            if (exists)
            {
                byte[] current = Fingerprint(target);
                if (current.AsSpan().SequenceEqual(next)) continue;
                if (!copy) RequireUnchanged(target, current);
            }
            batch.Stage(target, exists, stream => stream.Write(bytes));
        }
        batch.Stage(path, replaceProject, stream =>
        {
            WriteProject(stream, output);
            stream.Position = 0;
            result[path] = SHA256.HashData(stream);
        });
        batch.Commit();
        if (copy)
            for (int i = 0; i < project.Assets.Count; i++)
                project.Assets[i].File = output.Assets[i].File;
        return result;
    }
}
