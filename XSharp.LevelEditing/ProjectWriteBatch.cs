namespace XSharp.LevelEditing;

/// <summary>
/// Prepare every file next to its destination before publishing the project manifest last.
/// Keep replaced sources until the whole batch succeeds. This provides rollback on I/O
/// errors, not a cross-volume transaction in the event of a process or power failure.
/// </summary>
internal sealed class ProjectWriteBatch : IDisposable
{
    private sealed record Pending(string Target, string Temporary, string? Backup);
    private readonly List<Pending> files = [];
    private readonly Stack<string> createdDirectories = [];
    private bool committed;

    private void EnsureDirectory(string path)
    {
        if (Directory.Exists(path)) return;
        if (Path.GetDirectoryName(path) is { } parent) EnsureDirectory(parent);
        Directory.CreateDirectory(path);
        createdDirectories.Push(path);
    }

    internal void Stage(string target, bool replace, Action<Stream> write)
    {
        if (Directory.Exists(target) || !replace && File.Exists(target))
            throw new IOException($"Choose a different project name. '{target}' is already in use.");
        string directory = Path.GetDirectoryName(target)!;
        EnsureDirectory(directory);
        string staging = Path.Combine(directory, "." + Guid.NewGuid().ToString("N"));
        var file = new Pending(target, staging + ".tmp", replace ? staging + ".bak" : null);
        using var stream = new FileStream(file.Temporary, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);
        files.Add(file);
        write(stream);
    }

    internal void Commit()
    {
        int published = 0;
        try
        {
            foreach (var file in files)
            {
                if (Directory.Exists(file.Target))
                    throw new IOException($"Cannot publish a file at the directory '{file.Target}'.");
                if (file.Backup == null) File.Move(file.Temporary, file.Target);
                else File.Replace(file.Temporary, file.Target, file.Backup);
                published++;
            }
            committed = true;
        }
        catch (Exception failure)
        {
            List<Exception> errors = [];
            while (published != 0)
            {
                var file = files[--published];
                try
                {
                    if (file.Backup == null) File.Delete(file.Target);
                    else File.Move(file.Backup, file.Target, true);
                }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                {
                    errors.Add(new IOException($"Could not restore '{file.Target}'. Backup: {file.Backup ?? "(new file)"}.", error));
                }
            }
            if (errors.Count != 0)
                throw new IOException("Project save failed. " + string.Join(" ", errors.Select(e => e.Message)),
                    new AggregateException(errors.Prepend(failure)));
            throw;
        }
    }

    public void Dispose()
    {
        // A cleanup failure must not report a successfully published project as unsaved.
        static void Cleanup(Action remove)
        {
            try { remove(); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        }
        foreach (var file in files)
        {
            Cleanup(() => File.Delete(file.Temporary));
            if (committed && file.Backup != null) Cleanup(() => File.Delete(file.Backup));
        }
        if (!committed)
            foreach (string directory in createdDirectories)
                Cleanup(() => Directory.Delete(directory)); // Never delete an untracked file.
    }
}
