#nullable enable
using System.Diagnostics;
using System.Text.Json;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class MissileProductionTests
{
    private sealed class NativeHostTheoryAttribute:TheoryAttribute
    {
        public NativeHostTheoryAttribute()
        {
            if(!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")))
                Skip="Provide complete host and native resources; Test-Regressions.ps1 prepares available fixtures.";
        }
    }
    [NativeHostTheory]
    [InlineData("dx9",false)] [InlineData("dx9",true)]
    [InlineData("direct3d11",false)] [InlineData("direct3d11",true)]
    [InlineData("opengl",false)] [InlineData("opengl",true)]
    public async Task ImportedStormEagleMapReceiverHandlesRealShotsStripsShakeAndFullSnapshot(string driver,bool originalSlots)
    {
        string root=Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")!;
        var start=new ProcessStartInfo("dotnet"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
        foreach(string key in start.Environment.Keys.Where(k=>k.StartsWith("XSHARP_",StringComparison.OrdinalIgnoreCase) && !k.StartsWith("XSHARP_TEST_",StringComparison.OrdinalIgnoreCase)).ToArray())start.Environment.Remove(key);
        start.ArgumentList.Add(Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")!);
        if(driver=="dx9"){start.ArgumentList.Add(Path.Combine(root,"Assets/Levels/X1/05.xlevel"));start.ArgumentList.Add("0");}
        else start.ArgumentList.Add("--native-sdl="+driver);
        foreach(string a in new[]{"--missile","--content-root="+root,"--asset-package="+Path.Combine(root,"XSharp.Assets.X1.dll")})start.ArgumentList.Add(a);
        if(originalSlots)start.ArgumentList.Add("--original-object-slots");
        using var process=Process.Start(start)!;Task<string> output=process.StandardOutput.ReadToEndAsync(),error=process.StandardError.ReadToEndAsync();
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(120));
        try{await process.WaitForExitAsync(timeout.Token);}catch(OperationCanceledException){process.Kill(entireProcessTree:true);await process.WaitForExitAsync();throw;}
        string stdout=await output,stderr=await error;Assert.True(process.ExitCode==0,stdout+stderr);
        using var json=JsonDocument.Parse(stdout.Split('\n',StringSplitOptions.RemoveEmptyEntries).Last(line=>line.StartsWith('{')));var row=json.RootElement;
        foreach(string field in new[]{"missile","nativePlacement","realBusterHit","invisibleReceiver","mapWrites","pairedCues","rngSchedule","tremorCleanup","preparedSounds","muted"})Assert.True(row.GetProperty(field).GetBoolean());
        Assert.Equal(originalSlots,row.GetProperty("originalSlots").GetBoolean());Assert.Equal(32,row.GetProperty("health").GetInt32());
        Assert.Equal(7,row.GetProperty("strips").GetInt32());Assert.Equal(20,row.GetProperty("snapshotFrames").GetInt32());
    }
}
