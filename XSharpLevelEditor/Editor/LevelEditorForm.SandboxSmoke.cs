using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunSandboxResolverSmoke(string root)
    {
        string folder = Path.Combine(root, "Sandbox package with spaces"); Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, "Launch.xproject"); ProjectTemplate.Create(path);
        string executable = Path.Combine(folder, "XSharp.LevelSandbox.exe"); File.WriteAllText(executable, "resolver fixture");
        var document = MapDocument.Open(path);
        var launch = SandboxLaunch.Prepare(document, folder, null, null);
        try
        {
            if (launch.Start.FileName != executable || !launch.Start.ArgumentList.Contains("--level=" + launch.LevelPath) || !launch.Start.ArgumentList.Contains("--mute") || !File.Exists(launch.LevelPath))
                throw new InvalidOperationException("Packaged Sandbox launch did not preserve argument boundaries or create a runtime level.");
            if (launch.Start.WorkingDirectory != folder || !launch.Start.RedirectStandardError)
                throw new InvalidOperationException("Sandbox launch did not capture errors or select its content directory.");
        }
        finally { launch.Cleanup(false); }
        try { SandboxLaunch.Prepare(document, folder, null, Path.Combine(folder, "missing.exe")); throw new InvalidOperationException("Missing configured host was ignored."); }
        catch (FileNotFoundException) { }
    }
    internal static string RunSandboxLaunchSmoke(string? source)
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-sandbox-launch-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(root);
        try
        {
            string path = source ?? Path.Combine(root, "Test map.xproject"); if (source == null) ProjectTemplate.Create(path);
            using var form = new LevelEditorForm(null, new RecentProjectStore(Path.Combine(root,"recent.json")),new WindowStateStore(Path.Combine(root,"window.json")));
            form.catalog = EditorCatalog.Load(); form.LoadProject(path);
            if (source == null)
                form.document!.AddEntity(new ProjectEntity { ClassName="original_object",X=400,Y=160,
                    Properties=new(){["game"]="X1",["id"]=0x51,["subid"]=0} }); // Regression: core Ray Bit factory, not an optional roster entry.
            var launch = SandboxLaunch.Prepare(form.document!,AppContext.BaseDirectory,FindRepository(),Environment.GetEnvironmentVariable("XSHARP_SANDBOX_EXE"));
            launch.Start.ArgumentList.Add("--editor-smoke-frames=120"); launch.Start.ArgumentList.Add("--renderer=dx9");
            var task = form.ExecuteSandbox(launch);
            var timeout = System.Diagnostics.Stopwatch.StartNew();
            while (!task.IsCompleted && timeout.Elapsed.TotalSeconds < 45) { Application.DoEvents(); Thread.Sleep(5); }
            if (!task.IsCompleted) throw new TimeoutException("Sandbox initialization did not finish in 45 seconds.");
            int exit = task.GetAwaiter().GetResult();
            if (exit != 0) throw new InvalidOperationException(string.Join(Environment.NewLine,form.reportedDiagnostics.Select(d=>d.Message)));
            return "Sandbox editor launch passed: source project built; actual DX9 Sandbox initialized and rendered 120 muted frames without showing a window; process exit and cleanup completed. Source="+path;
        }
        finally { Directory.Delete(root, true); }
    }
}
