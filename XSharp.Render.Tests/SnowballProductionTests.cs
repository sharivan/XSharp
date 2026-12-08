#nullable enable
using System.Diagnostics;
using System.Text.Json;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class SnowballProductionTests
{
    private sealed class NativeHostFactAttribute : FactAttribute
    {
        public NativeHostFactAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")))
                Skip = "Test-Regressions.ps1 prepares the complete host when its external assets are available.";
        }
    }

    [NativeHostFact]
    public async Task SnowballGrowsWithPreparedArtAndAudioAndRetainsHelpersAndRngAcrossSaveResume()
    {
        string root=Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")!;
        var start=new ProcessStartInfo("dotnet") { UseShellExecute=false, CreateNoWindow=true,
            RedirectStandardOutput=true, RedirectStandardError=true };
        foreach(string key in start.Environment.Keys.Where(k=>k.StartsWith("XSHARP_",StringComparison.OrdinalIgnoreCase) &&
            !k.StartsWith("XSHARP_TEST_",StringComparison.OrdinalIgnoreCase)).ToArray()) start.Environment.Remove(key);
        foreach(string arg in new[]{Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")!,"--penguin","0","--snowball",
            "--content-root="+root,"--asset-package="+Path.Combine(root,"XSharp.Assets.X1.dll")}) start.ArgumentList.Add(arg);
        using var process=Process.Start(start)!;
        Task<string> output=process.StandardOutput.ReadToEndAsync(),error=process.StandardError.ReadToEndAsync();
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(120));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch(OperationCanceledException) { process.Kill(entireProcessTree:true);await process.WaitForExitAsync();throw; }
        string stdout=await output,stderr=await error;
        Assert.True(process.ExitCode==0,stdout+stderr);
        using var result=JsonDocument.Parse(stdout.Split('\n',StringSplitOptions.RemoveEmptyEntries).Last(line=>line.StartsWith('{')));
        var data=result.RootElement;
        Assert.True(data.GetProperty("snowball").GetBoolean());
        Assert.True(data.GetProperty("dustSeen").GetBoolean());
        Assert.True(data.GetProperty("preparedSounds").GetBoolean());
        Assert.True(data.GetProperty("muted").GetBoolean());
        Assert.InRange(data.GetProperty("ticksToLarge").GetInt32(),1,140);
        int debris=data.GetProperty("debris").GetInt32();
        Assert.Contains(debris,new[]{6,8,10,12});
        Assert.Equal(debris*3,data.GetProperty("randomDraws").GetInt32());
        Assert.Equal(30,data.GetProperty("saveResumeFrames").GetInt32());
    }
}
