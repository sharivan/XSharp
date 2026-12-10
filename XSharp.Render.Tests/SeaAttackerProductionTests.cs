#nullable enable
using System.Diagnostics;
using System.Text.Json;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class SeaAttackerProductionTests
{
    private sealed class NativeHostTheoryAttribute : TheoryAttribute
    {
        public NativeHostTheoryAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")))
                Skip = "Test-Regressions.ps1 prepares the complete host when its external assets are available.";
        }
    }

    [NativeHostTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ImportedOctopusEmittersCreateNativeSeaAttackersAndRetainTheirStateAcrossSaveResume(bool originalSlots)
    {
        string root=Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")!;
        var start=new ProcessStartInfo("dotnet") { UseShellExecute=false, CreateNoWindow=true,
            RedirectStandardOutput=true, RedirectStandardError=true };
        foreach(string key in start.Environment.Keys.Where(k=>k.StartsWith("XSHARP_",StringComparison.OrdinalIgnoreCase) &&
            !k.StartsWith("XSHARP_TEST_",StringComparison.OrdinalIgnoreCase)).ToArray()) start.Environment.Remove(key);
        foreach(string arg in new[]{Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")!,Path.Combine(root,"Assets/Levels/X1/01.xlevel"),"0","--sea-attacker",
            "--content-root="+root,"--asset-package="+Path.Combine(root,"XSharp.Assets.X1.dll")}) start.ArgumentList.Add(arg);
        if(originalSlots)start.ArgumentList.Add("--original-object-slots");
        using var process=Process.Start(start)!;
        Task<string> output=process.StandardOutput.ReadToEndAsync(),error=process.StandardError.ReadToEndAsync();
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(120));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch(OperationCanceledException) { process.Kill(entireProcessTree:true);await process.WaitForExitAsync();throw; }
        string stdout=await output,stderr=await error;
        Assert.True(process.ExitCode==0,stdout+stderr);
        using var result=JsonDocument.Parse(stdout.Split('\n',StringSplitOptions.RemoveEmptyEntries).Last(line=>line.StartsWith('{')));
        var data=result.RootElement;
        Assert.True(data.GetProperty("seaAttacker").GetBoolean());
        Assert.True(data.GetProperty("paletteCrossing").GetBoolean());
        Assert.True(data.GetProperty("preparedSounds").GetBoolean());Assert.True(data.GetProperty("muted").GetBoolean());
        Assert.Equal(14,data.GetProperty("nativeFrames").GetInt32());
        Assert.Equal(5,data.GetProperty("emitters").GetInt32());
        Assert.Equal(3,data.GetProperty("group").GetInt32());
        Assert.Equal(80,data.GetProperty("saveResumeFrames").GetInt32());
        Assert.Equal(1,data.GetProperty("explosionCues").GetInt32());
        Assert.Equal(originalSlots,data.GetProperty("originalSlots").GetBoolean());
    }
}
