#nullable enable
using System.Diagnostics;
using System.Text.Json;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class NativeSettingsResetTests
{
    private sealed class NativeGraphicsTheoryAttribute : TheoryAttribute
    {
        public NativeGraphicsTheoryAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")))
                Skip = "Provide XSHARP_TEST_GRAPHICS_HOST and XSHARP_TEST_LEVEL_SMOKE with built hosts/native audio; Test-Regressions.ps1 prepares them when available.";
        }
    }

    [NativeGraphicsTheory]
    [InlineData("direct3d11", "x1")]
    [InlineData("direct3d11", "x2")]
    [InlineData("direct3d11", "x3")]
    [InlineData("opengl", "x1")]
    [InlineData("opengl", "x2")]
    [InlineData("opengl", "x3")]
    public async Task NativeSettingsKeepTheirSkinAndNavigationAcrossDeviceRecreation(string driver, string game)
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")!;
        var start = new ProcessStartInfo("dotnet") { UseShellExecute=false, CreateNoWindow=true,
            RedirectStandardOutput=true, RedirectStandardError=true };
        // Reproduce the declared fixture, independent of a developer's launch-profile overrides.
        foreach (string key in start.Environment.Keys.Where(k=>k.StartsWith("XSHARP_",StringComparison.OrdinalIgnoreCase) &&
            !k.StartsWith("XSHARP_TEST_",StringComparison.OrdinalIgnoreCase)).ToArray()) start.Environment.Remove(key);
        start.ArgumentList.Add(Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")!);
        start.ArgumentList.Add("--native-sdl="+driver);start.ArgumentList.Add("--settings-reset");
        start.ArgumentList.Add("--native-pause-"+game);
        start.ArgumentList.Add("--content-root="+root);
        foreach(string source in new[]{"X1","X2","X3"})
            start.ArgumentList.Add("--asset-package="+Path.Combine(root,"XSharp.Assets."+source+".dll"));
        using var process=Process.Start(start)!;
        Task<string> output=process.StandardOutput.ReadToEndAsync(),error=process.StandardError.ReadToEndAsync();
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(120));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch(OperationCanceledException) { process.Kill(entireProcessTree:true);await process.WaitForExitAsync();throw; }
        string stdout=await output,stderr=await error;
        Assert.True(process.ExitCode==0,stdout+stderr);
        using var result=JsonDocument.Parse(stdout.Split('\n',StringSplitOptions.RemoveEmptyEntries).Last(line=>line.StartsWith('{')));
        Assert.True(result.RootElement.GetProperty("nativeSettingsReset").GetBoolean());
        Assert.True(result.RootElement.GetProperty("skinRetained").GetBoolean());
        Assert.True(result.RootElement.GetProperty("navigationRetained").GetBoolean());
        Assert.True(result.RootElement.GetProperty("muted").GetBoolean());
        Assert.Equal(game.ToUpperInvariant(),result.RootElement.GetProperty("game").GetString());
        Assert.Equal(driver,result.RootElement.GetProperty("driver").GetString());
        Assert.Equal(game=="x1" ? new[]{0x2C,0x2D} : new[]{0x1C,0x1D},
            result.RootElement.GetProperty("settingsSoundCues").EnumerateArray().Select(c=>c.GetInt32()).ToArray());
        Assert.Equal(0,result.RootElement.GetProperty("lateSoundPrecache").GetInt32());
    }
}
