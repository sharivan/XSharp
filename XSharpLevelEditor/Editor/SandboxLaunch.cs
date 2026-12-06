using System.Diagnostics;
using XSharp.LevelEditing;

namespace XSharp.Editor;

/// <summary>Resolves an installed or checkout host and builds a disposable runtime package, without changing the source project.</summary>
internal sealed record SandboxLaunch(ProcessStartInfo Start, string LevelPath, string LogPath)
{
    internal static SandboxLaunch Prepare(MapDocument document, string editorDirectory, string? repository, string? configuredExecutable)
    {
        string executable;
        if (!string.IsNullOrWhiteSpace(configuredExecutable))
        {
            executable = Path.GetFullPath(configuredExecutable);
            if (!File.Exists(executable)) throw new FileNotFoundException("XSHARP_SANDBOX_EXE does not point to an existing executable.", executable);
        }
        else
        {
            var candidates = new List<string> { Path.Combine(editorDirectory, "XSharp.LevelSandbox.exe"), Path.Combine(editorDirectory,"XSharp.LevelSandbox", "XSharp.LevelSandbox.exe"), Path.Combine(editorDirectory,"..", "XSharp.LevelSandbox", "XSharp.LevelSandbox.exe") };
            if (repository != null)
            {
                string[] configurations = editorDirectory.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Contains("Release") ? ["Release", "Debug"] : ["Debug", "Release"];
                foreach (string configuration in configurations)
                    candidates.Add(Path.Combine(repository, "XSharp.LevelSandbox", "bin", configuration, "net9.0-windows7.0", "XSharp.LevelSandbox.exe"));
            }
            executable = candidates.FirstOrDefault(File.Exists) ?? throw new FileNotFoundException("Cannot locate XSharp.LevelSandbox. Build the Sandbox, install it beside the editor, or set XSHARP_SANDBOX_EXE to its executable.");
            executable = Path.GetFullPath(executable);
        }
        string directory = Path.Combine(Path.GetTempPath(), "XSharpEditor", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        string output = Path.Combine(directory, Path.GetFileNameWithoutExtension(document.FilePath) + ".xlevel"), log = Path.Combine(directory, "sandbox.log");
        try { document.Build(output); }
        catch { if (File.Exists(output)) File.Delete(output); Directory.Delete(directory); throw; }
        string content = Path.GetDirectoryName(executable)!;
        if (!Directory.Exists(Path.Combine(content, "Assets")) && repository != null) content = Path.Combine(repository, "XSharp");
        var start = new ProcessStartInfo(executable) { WorkingDirectory = content, UseShellExecute = false, RedirectStandardError = true, RedirectStandardOutput = true };
        start.ArgumentList.Add("--level=" + output); start.ArgumentList.Add("--mute");
        start.ArgumentList.Add("--content-root=" + content); start.ArgumentList.Add("--editor-diagnostics=" + log);
        return new(start, output, log);
    }
    internal void Cleanup(bool keepLog)
    {
        try { File.Delete(LevelPath); if (!keepLog) File.Delete(LogPath); if (!keepLog) Directory.Delete(Path.GetDirectoryName(LevelPath)!); }
        catch (IOException) { }
    }
}
