#nullable enable
using System.Diagnostics;
using System.Text.Json;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class SceneFadeProductionTests
{
    private sealed class GraphicsHostTheoryAttribute : TheoryAttribute
    {
        public GraphicsHostTheoryAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")))
                Skip = "Provide built graphics host and level smoke; Test-Regressions.ps1 prepares these fixtures.";
        }
    }

    [GraphicsHostTheory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public async Task CompleteEngineFadesKeepTheSceneOnTheGpuWithoutSkippingLogic(string driver)
    {
        var start = new ProcessStartInfo("dotnet") { UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (string key in start.Environment.Keys.Where(k => k.StartsWith("XSHARP_", StringComparison.OrdinalIgnoreCase) &&
            !k.StartsWith("XSHARP_TEST_", StringComparison.OrdinalIgnoreCase)).ToArray()) start.Environment.Remove(key);
        foreach (string arg in new[] { Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")!,
            "--video-timing=" + driver, "--timing-fades", "--timing-frames=30", "--timing-skip-synthetic",
            "--content-root=" + Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")! }) start.ArgumentList.Add(arg);
        using var process = Process.Start(start)!;
        Task<string> output = process.StandardOutput.ReadToEndAsync(), error = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(120));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch (OperationCanceledException) { process.Kill(entireProcessTree: true); await process.WaitForExitAsync(); throw; }
        string stdout = await output, stderr = await error;
        Assert.True(process.ExitCode == 0, stdout + stderr);
        using var json = JsonDocument.Parse(stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries).Last(line => line.StartsWith('{')));
        var result = json.RootElement;
        Assert.True(result.GetProperty("fadeStress").GetBoolean());
        Assert.True(result.GetProperty("gpuColorLookup").GetBoolean());
        Assert.True(result.GetProperty("muted").GetBoolean());
        Assert.Equal(0, result.GetProperty("sceneReadbacks").GetInt64());
        Assert.Equal(0, result.GetProperty("partialUpdates").GetInt32());
        Assert.True(result.GetProperty("lookupDraws").GetInt64() >= 30);
        foreach (var sample in result.GetProperty("results").EnumerateArray())
            Assert.InRange(sample.GetProperty("completedUpdates").GetInt64(), 0, sample.GetProperty("frames").GetInt64());
    }
}
