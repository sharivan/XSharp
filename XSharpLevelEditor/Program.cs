namespace XSharp.Editor;

internal static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        if (args.FirstOrDefault() == "--import-aseprite")
        {
            Environment.ExitCode = AsepriteImportCommand.Run(args, System.Console.Out, System.Console.Error);
            return;
        }

        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        if (args.FirstOrDefault() == "--self-test-aseprite")
        {
            string log = args.ElementAtOrDefault(1) ?? Path.Combine(Path.GetTempPath(), "xsharp-editor-aseprite-smoke.log");
            try { File.WriteAllText(log, AsepriteImportForm.RunSmoke()); }
            catch (Exception error) { File.WriteAllText(log, error.ToString()); Environment.ExitCode = 1; }
            return;
        }
        if (args.FirstOrDefault() == "--self-test-sandbox")
        {
            string log = args.ElementAtOrDefault(1) ?? Path.Combine(Path.GetTempPath(), "xsharp-editor-sandbox.log");
            try { File.WriteAllText(log, LevelEditorForm.RunSandboxLaunchSmoke(args.ElementAtOrDefault(2))); }
            catch (Exception error) { File.WriteAllText(log, error.ToString()); Environment.ExitCode = 1; }
            return;
        }
        if (args.FirstOrDefault() == "--self-test-rendering")
        {
            string log = args.ElementAtOrDefault(1) ?? Path.Combine(Path.GetTempPath(), "xsharp-editor-rendering.log");
            try { File.WriteAllText(log, LevelEditorForm.RunRenderingSmoke(args.Contains("--require-hardware"))); }
            catch (Exception error) { File.WriteAllText(log, error.ToString()); Environment.ExitCode = 1; }
            return;
        }
        if (args.FirstOrDefault() == "--self-test-music")
        {
            string log = Path.Combine(Path.GetTempPath(), "xsharp-editor-music-smoke.log");
            try
            {
                File.WriteAllText(log, MusicPickerForm.RunSmoke(args.Contains("--device")));
            }
            catch (Exception error) { File.WriteAllText(log, error.ToString()); Environment.ExitCode = 1; }
            return;
        }
        if (args.FirstOrDefault() == "--build-dev-library")
        {
            DevTileLibrary.Build(args[1], args[2]);
            return;
        }
        if (args.FirstOrDefault() == "--self-test-load")
        {
            string log = args[2];
            try { File.WriteAllText(log, LevelEditorForm.RunProjectLoadSmoke(args[1])); }
            catch (Exception error) { File.WriteAllText(log, error.ToString()); Environment.ExitCode = 1; }
            return;
        }
        if (args.FirstOrDefault() == "--self-test")
        {
            string log = args.ElementAtOrDefault(1) ?? Path.Combine(Path.GetTempPath(), "xsharp-editor-smoke.log");
            try
            {
                File.WriteAllText(log, LevelEditorForm.RunSmoke());
            }
            catch (Exception error) { File.WriteAllText(log, error.ToString()); Environment.ExitCode = 1; }
            return;
        }
        Application.Run(new LevelEditorForm(args.FirstOrDefault()));
    }
}
