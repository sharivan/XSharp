#nullable enable
using System.Diagnostics;
using System.Text.Json;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class HotarionProductionTests
{
    private sealed class NativeHostTheoryAttribute : TheoryAttribute
    {
        public NativeHostTheoryAttribute()
        {
            if(!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")))
                Skip="Test-Regressions.ps1 prepares the complete host when external assets are available.";
        }
    }

    [NativeHostTheory]
    [InlineData("dx9",false)]
    [InlineData("dx9",true)]
    [InlineData("direct3d11",false)]
    [InlineData("direct3d11",true)]
    [InlineData("opengl",false)]
    [InlineData("opengl",true)]
    public async Task NativeFireflyFlightTrailsWindowsAndDeathSurviveSaveResume(string driver,bool originalSlots)
    {
        string root=Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")!;
        var start=new ProcessStartInfo("dotnet"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
        foreach(string key in start.Environment.Keys.Where(k=>k.StartsWith("XSHARP_",StringComparison.OrdinalIgnoreCase) &&
            !k.StartsWith("XSHARP_TEST_",StringComparison.OrdinalIgnoreCase)).ToArray())start.Environment.Remove(key);
        start.ArgumentList.Add(Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")!);
        if(driver=="dx9")
        {
            start.ArgumentList.Add(Path.Combine(root,"Assets/Levels/X1/06.xlevel"));start.ArgumentList.Add("0");
        }
        else start.ArgumentList.Add("--native-sdl="+driver);
        start.ArgumentList.Add("--hotarion");start.ArgumentList.Add("--content-root="+root);
        start.ArgumentList.Add("--asset-package="+Path.Combine(root,"XSharp.Assets.X1.dll"));
        if(originalSlots)start.ArgumentList.Add("--original-object-slots");
        using var process=Process.Start(start)!;
        Task<string> output=process.StandardOutput.ReadToEndAsync(),error=process.StandardError.ReadToEndAsync();
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(120));
        try{await process.WaitForExitAsync(timeout.Token);}
        catch(OperationCanceledException){process.Kill(entireProcessTree:true);await process.WaitForExitAsync();throw;}
        string stdout=await output,stderr=await error;Assert.True(process.ExitCode==0,stdout+stderr);
        using var result=JsonDocument.Parse(stdout.Split('\n',StringSplitOptions.RemoveEmptyEntries).Last(line=>line.StartsWith('{')));
        var data=result.RootElement;Assert.True(data.GetProperty("hotarion").GetBoolean());
        Assert.Equal(20,data.GetProperty("saveResumeFrames").GetInt32());Assert.Equal(18,data.GetProperty("collapseUpdates").GetInt32());
        Assert.Equal(0,data.GetProperty("flightRngDraws").GetInt32());Assert.Equal(1,data.GetProperty("deathRngDraws").GetInt32());
        Assert.Equal(1,data.GetProperty("lightCues").GetInt32());Assert.Equal(1,data.GetProperty("explosionCues").GetInt32());
        Assert.True(data.GetProperty("preparedSounds").GetBoolean());Assert.True(data.GetProperty("muted").GetBoolean());
        Assert.Equal(originalSlots,data.GetProperty("originalSlots").GetBoolean());
        Assert.True(data.GetProperty("changedPixels").GetInt32()>2000);
        Assert.True(data.GetProperty("playerPixels").GetInt32()>100);
        Assert.True(data.GetProperty("enemyPixels").GetInt32()>100);
        Assert.True(data.GetProperty("hudPixels").GetInt32()>100);
        Assert.True(data.GetProperty("windowPixels").GetInt32()>100);
    }
}
