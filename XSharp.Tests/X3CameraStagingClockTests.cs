using System.Security.Cryptography;
using System.Text.Json;

using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CameraStagingClockTests
{
    internal static (byte[] Ram, X3Cx4Program Program) Setup()
    {
        var ram = X3MeterClockTests.Setup([21, 22, 8, 14, 0x57, 2, 2]);
        Convert.FromHexString("0100FCB174017F01").CopyTo(ram, 0x40);
        Convert.FromHexString("000030B7B502BF02").CopyTo(ram, 0x90);
        // A single synthetic group, one object and one sprite component.
        var image = new byte[0x70000];
        Convert.FromHexString("02000400070000000000FF").CopyTo(image, 0x40623);
        Convert.FromHexString("00900D").CopyTo(image, 0x68000);
        Convert.FromHexString("00A00D").CopyTo(image, 0x69000);
        image[0x6A000] = 1;
        return (ram, new(image));
    }

    [Fact]
    public void CameraAndLoaderUseTheSamePhaseWithoutChangingTheOldSingleTaskContract()
    {
        var (ram, program) = Setup();
        var copy = ram.ToArray();
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(0);
        var result = X3TaskReturnClock.GrantStagingFromCameraEvents(clock, ram, [], program);
        Assert.Equal(7, result.Grant.Request);
        Assert.Single(result.Records);
        Assert.Equal(1, result.Command.Work.Examined);
        var independent = SnesNtscCpuClock.FromNonInterlacedPowerOn(0);
        independent.AdvanceCpuWork(result.CpuToYield);
        Assert.Equal(result.YieldAt, independent.MasterCycles);
        Assert.Equal(result.Grant, X3TaskReturnClock.GrantStaging(independent, ram, program.Image.Span));
        Assert.Equal(clock.MasterCycles, independent.MasterCycles);
        Assert.Equal(copy, ram);
        Assert.Throws<NotSupportedException>(() => X3TaskReturnClock.AcknowledgeFromCameraEvents(
            SnesNtscCpuClock.FromNonInterlacedPowerOn(0), ram, [], program));
    }

    [Fact]
    public void MissingLoadersAndInterruptedScansLeaveTheIncomingClockAlone()
    {
        var (ram, program) = Setup();
        void Reject(long time)
        {
            var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(time);
            Assert.Throws<NotSupportedException>(() =>
                X3TaskReturnClock.GrantStagingFromCameraEvents(clock, ram, [], program));
            Assert.Equal(time, clock.MasterCycles);
        }
        Reject(224 * 1364 + 1320);
        ram[0x40] = 0;
        Reject(0);
        Assert.Throws<ArgumentException>(() =>
            X3TaskReturnClock.GrantStagingFromCameraEvents(new(), ram, [], program));
    }

    private static string Capture => Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK") ?? "",
        "staging.jsonl");

    private sealed class PrivateCameraFact : FactAttribute
    {
        public PrivateCameraFact()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")) ||
                !Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK")) || !File.Exists(Capture))
                Skip = "Run x3_staging_work.py with the private X3 USA image and captures.";
        }
    }

    private sealed record Visit(string Key, int Sample, long Camera, byte[] Memory, byte[] Links, long Yield,
        long Clear, long Grant, int Request, int Device, int Pages, int Reads);

    [PrivateCameraFact]
    public void AllStagingGrantsFollowThePredictedEventScanAndCommand()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("65B03268AFAC296330E8FF8D60DD0825879E13ED658B37713C034A3BD074F1D7",
            Convert.ToHexString(SHA256.HashData(image)));
        using var stream = File.OpenRead(Capture);
        Assert.Equal("EA6750683BE2C51A680E3E55749BFBA91E51040F8E21C4F1CAA9141FA1D4F7D8",
            Convert.ToHexString(SHA256.HashData(stream)));
        stream.Position = 0;
        using var reader = new StreamReader(stream);
        var samples = new HashSet<(string, int)>();
        while (reader.ReadLine() is string line)
        {
            var row = JsonSerializer.Deserialize<Visit>(line)!;
            Assert.True(samples.Add((row.Key, row.Sample)));
            var markers = X3EventClockTests.Catfish;
            Assert.Equal(markers.Length, row.Links.Length);
            var live = markers.Select((entry, i) => entry with { Linked = row.Links[i] != 0 }).ToArray();
            var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(row.Camera);
            var result = X3TaskReturnClock.GrantStagingFromCameraEvents(clock, row.Memory, live, new(image));
            Assert.Equal((row.Device, row.Pages, row.Reads),
                (result.Command.Work.DeviceCycles, result.Command.PageReads, result.Command.CommandReads));
            Assert.Equal((row.Yield, row.Clear, row.Grant, row.Request),
                (result.YieldAt, result.Grant.PostClearedAt, clock.MasterCycles, result.Grant.Request));
        }
        Assert.Equal(42, samples.Count);
    }
}
