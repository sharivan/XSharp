#nullable enable
using System.Diagnostics;
using System.Text.Json;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class LiftCannonProductionTests
{
    private sealed class NativeHostTheoryAttribute:TheoryAttribute
    {
        public NativeHostTheoryAttribute()
        {
            if(!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")) || !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")))
                Skip="Provide complete host and native resources; Test-Regressions.ps1 prepares these when available.";
        }
    }
    [NativeHostTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task NativeLiftCannonPartsShotsSaveResumeBoardingAndJumpWorkInTheCompleteHost(bool originalSlots)
    {
        string root=Environment.GetEnvironmentVariable("XSHARP_TEST_GRAPHICS_HOST")!;
        var start=new ProcessStartInfo("dotnet"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
        foreach(string key in start.Environment.Keys.Where(k=>k.StartsWith("XSHARP_",StringComparison.OrdinalIgnoreCase) && !k.StartsWith("XSHARP_TEST_",StringComparison.OrdinalIgnoreCase)).ToArray())start.Environment.Remove(key);
        foreach(string arg in new[]{Environment.GetEnvironmentVariable("XSHARP_TEST_LEVEL_SMOKE")!,"--penguin","0","--lift-cannon","--content-root="+root,"--asset-package="+Path.Combine(root,"XSharp.Assets.X1.dll")})start.ArgumentList.Add(arg);
        if(originalSlots)start.ArgumentList.Add("--original-object-slots");
        using var process=Process.Start(start)!;Task<string> output=process.StandardOutput.ReadToEndAsync(),error=process.StandardError.ReadToEndAsync();
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(120));
        try{await process.WaitForExitAsync(timeout.Token);}catch(OperationCanceledException){process.Kill(entireProcessTree:true);await process.WaitForExitAsync();throw;}
        string stdout=await output,stderr=await error;Assert.True(process.ExitCode==0,stdout+stderr);
        using var result=JsonDocument.Parse(stdout.Split('\n',StringSplitOptions.RemoveEmptyEntries).Last(line=>line.StartsWith('{')));var row=result.RootElement;
        foreach(string field in new[]{"liftCannon","sourceFactory","landed","stableCarry","jumpImpulse","ownerCleanup","preparedSounds","muted"})Assert.True(row.GetProperty(field).GetBoolean());
        Assert.Equal(originalSlots,row.GetProperty("originalSlots").GetBoolean());Assert.Equal(15,row.GetProperty("atlasFrames").GetInt32());
        Assert.Equal(4,row.GetProperty("gunHp").GetInt32());Assert.Equal(2,row.GetProperty("normalHits").GetInt32());Assert.Equal(32,row.GetProperty("saveResumeFrames").GetInt32());Assert.Equal(90,row.GetProperty("boardingUpdates").GetInt32());
    }
}
