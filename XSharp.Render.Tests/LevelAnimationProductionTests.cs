#nullable enable
using System.Diagnostics;
using System.Text.Json;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class LevelAnimationProductionTests
{
    private sealed class NativeHostTheoryAttribute : TheoryAttribute
    {
        public NativeHostTheoryAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")))
                Skip = "Provide the complete host; Test-Regressions.ps1 prepares available fixtures.";
        }
    }
    [NativeHostTheory]
    [InlineData("dx9")]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public async Task GatorPaletteScrollShakeAndFullSnapshotRunWithoutTheRom(string driver)
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")!;
        var start = new ProcessStartInfo("dotnet") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (string key in start.Environment.Keys.Where(k => k.StartsWith("XSHARP_", StringComparison.OrdinalIgnoreCase) && !k.StartsWith("XSHARP_TEST_", StringComparison.OrdinalIgnoreCase)).ToArray()) start.Environment.Remove(key);
        start.ArgumentList.Add(Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")!);
        if (driver == "dx9") { start.ArgumentList.Add(Path.Combine(root, "Assets/Levels/X2/08.xlevel")); start.ArgumentList.Add("0"); }
        else start.ArgumentList.Add("--native-sdl=" + driver);
        start.ArgumentList.Add("--level-animation"); start.ArgumentList.Add("--content-root=" + root);
        foreach (string game in new[] { "X1", "X2" }) start.ArgumentList.Add("--asset-package=" + Path.Combine(root, "XSharp.Assets." + game + ".dll"));
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync(); var error = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(120));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch (OperationCanceledException) { process.Kill(entireProcessTree: true); await process.WaitForExitAsync(); throw; }
        string stdout = await output; Assert.True(process.ExitCode == 0, stdout + await error);
        using var json = JsonDocument.Parse(stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries).Last(row => row.StartsWith('{')));
        foreach (string field in new[] { "levelAnimation", "palette", "backgroundScroll", "foregroundOnlyShake", "noRom", "muted" })
            Assert.True(json.RootElement.GetProperty(field).GetBoolean());
        Assert.Equal(80, json.RootElement.GetProperty("snapshotFrames").GetInt32());
    }
}
