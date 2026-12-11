#nullable enable
using System.Diagnostics;
using System.Text.Json;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class GodRecoveryProductionTests
{
    private sealed class NativeHostFactAttribute : FactAttribute
    {
        public NativeHostFactAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")))
                Skip = "Provide the complete host and native resources; Test-Regressions.ps1 prepares available fixtures.";
        }
    }

    [NativeHostFact]
    public async Task GodRecoveryRestoresItsTileAnchorThroughACompleteEngineSnapshotAndKeepsNormalPhysics()
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")!;
        var start = new ProcessStartInfo("dotnet") { UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (string key in start.Environment.Keys.Where(k => k.StartsWith("XSHARP_", StringComparison.OrdinalIgnoreCase) &&
            !k.StartsWith("XSHARP_TEST_", StringComparison.OrdinalIgnoreCase)).ToArray()) start.Environment.Remove(key);
        foreach (string arg in new[] { Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")!, "--penguin", "0",
            "--god-abyss", "--content-root=" + root, "--asset-package=" + Path.Combine(root, "XSharp.Assets.X1.dll") })
            start.ArgumentList.Add(arg);
        using var process = Process.Start(start)!;
        Task<string> output = process.StandardOutput.ReadToEndAsync(), error = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(120));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch (OperationCanceledException) { process.Kill(entireProcessTree: true); await process.WaitForExitAsync(); throw; }
        string stdout = await output, stderr = await error;
        Assert.True(process.ExitCode == 0, stdout + stderr);
        using var result = JsonDocument.Parse(stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries).Last(line => line.StartsWith('{')));
        foreach (string field in new[] { "godRecovery", "snapshotAnchor", "healthPreserved", "mapSupport", "normalJump", "muted" })
            Assert.True(result.RootElement.GetProperty(field).GetBoolean());
    }
}
