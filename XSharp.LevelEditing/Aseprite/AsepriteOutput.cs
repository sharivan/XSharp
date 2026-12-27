namespace XSharp.LevelEditing;

/// <summary>Stages both files next to the destination and publishes the manifest last.</summary>
internal static class AsepriteOutput
{
    internal static void CheckDestinations(string source, AsepriteDocument document, string manifest, string sheet, bool overwrite)
    {
        foreach (string path in new[] { manifest, sheet })
        {
            var target = new FileInfo(path);
            if (Directory.Exists(path) || target.LinkTarget is not null)
                throw new IOException($"The output must be a regular file: {path}");
            if (!target.Exists)
                continue;
            if (!overwrite)
                throw new IOException($"Output already exists: {path}");

            string output = PhysicalPath(target);
            bool Replaces(string? input) => input is not null &&
                string.Equals(output, PhysicalPath(new(input)), StringComparison.OrdinalIgnoreCase);
            if (Replaces(source) || Replaces(document.ImagePath) ||
                (File.Exists(document.OverriddenImagePath) && Replaces(document.OverriddenImagePath)))
                throw new IOException($"The output would replace an Aseprite source file. Choose a different destination: {path}");
        }
    }

    // Resolve directory links as well as file links. A JSON export and its intended destination
    // can refer to the same PNG through different directory aliases.
    private static string PhysicalPath(FileInfo file)
    {
        string path = file.ResolveLinkTarget(returnFinalTarget: true)?.FullName ?? file.FullName;
        string directory = Path.GetPathRoot(path)!;
        string relative = Path.GetDirectoryName(path)![directory.Length..];
        foreach (string segment in relative.Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries))
        {
            var child = new DirectoryInfo(Path.Combine(directory, segment));
            directory = child.ResolveLinkTarget(returnFinalTarget: true)?.FullName ?? child.FullName;
        }
        return Path.Combine(directory, Path.GetFileName(path));
    }

    internal static string? Publish(string manifest, byte[] json, string sheet, byte[] png, bool overwrite)
    {
        string folder = Path.GetDirectoryName(manifest)!;
        Directory.CreateDirectory(folder);
        using var lease = new FileStream(manifest + ".lock", FileMode.CreateNew, FileAccess.Write, FileShare.None,
            bufferSize: 1, FileOptions.DeleteOnClose);
        string prefix = Path.Combine(folder, ".xanim-" + Guid.NewGuid().ToString("N"));
        string stagedManifest = prefix + ".json.tmp", stagedSheet = prefix + ".png.tmp", backup = prefix + ".png.bak";
        try
        {
            Stage(stagedManifest, json);
            Stage(stagedSheet, png);
            bool replacing = overwrite && File.Exists(sheet);
            if (replacing)
                File.Replace(stagedSheet, sheet, backup);
            else
                File.Move(stagedSheet, sheet);
            try
            {
                File.Move(stagedManifest, manifest, overwrite);
            }
            catch (Exception publishError)
            {
                try
                {
                    if (replacing)
                        File.Move(backup, sheet, overwrite: true);
                    else
                        File.Delete(sheet);
                }
                catch (Exception rollbackError)
                {
                    // Keep the backup intact so a second filesystem failure is recoverable.
                    string action = replacing ? $"Restore the previous PNG from {backup}." : $"Check the new PNG at {sheet}.";
                    throw new IOException($"The manifest and PNG rollback both failed. {action}",
                        new AggregateException(publishError, rollbackError));
                }
                throw;
            }

            if (replacing)
            {
                try { File.Delete(backup); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    return $"Both files were published. The previous PNG remains at {backup}. {ex.Message}";
                }
            }
            return null;
        }
        finally
        {
            File.Delete(stagedManifest);
            File.Delete(stagedSheet);
        }
    }

    private static void Stage(string path, byte[] data)
    {
        using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        stream.Write(data);
        stream.Flush(flushToDisk: true);
    }
}
