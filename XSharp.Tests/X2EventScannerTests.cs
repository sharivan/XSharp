using XSharp.Enemies.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2EventScannerTests
{
    [Fact]
    public void AllSixOriginalScriverAllocationsEnterTheScannerOnTheObservedUpdate()
    {
        foreach (var row in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "scriver-event-activation-gap.csv"))
            .Skip(1).Select(line => line.Split(',').Select(ushort.Parse).ToArray()))
        {
            var scanner = new X2EventScanner();
            scanner.Reset(row[1], row[2]);
            bool contains = scanner.Step(row[3], row[4]).Any(band => band.Contains(row[5], row[6]));
            Assert.True(contains == (row[7] != 0), $"Native event scanner update {row[0]}.");
        }
    }

    [Fact]
    public void HorizontalMotionWithinAColumnDoesNotScanTheVisibleBoxAgain()
    {
        var scanner = new X2EventScanner();
        scanner.Reset(100, 50);
        Assert.Empty(scanner.Step(127, 50));
        Assert.Equal(new[] { new X2EventScanBand(384, 18, 288) }, scanner.Step(128, 50));
        Assert.Equal(new[] { new X2EventScanBand(96, 18, 288) }, scanner.Step(127, 50));
    }

    [Fact]
    public void VerticalBandsWrapCoordinatesAndKeepTheirUpperBoundaryExclusive()
    {
        var scanner = new X2EventScanner();
        scanner.Reset(0, 1);
        var bands = scanner.Step(0, 0);
        Assert.Equal(10, bands.Length);
        Assert.False(bands[0].Contains(65520, 65520)); // Invalid native column outside 0..8191.
        Assert.True(bands[1].Contains(0, 65535));
        Assert.False(bands[1].Contains(0, 0));
        Assert.False(bands[1].Contains(0, 65503));
    }

    [Fact]
    public void SavingPreservesThePreviousCameraAndAvoidsAnExtraBootstrapScan()
    {
        var scanner = new X2EventScanner();
        scanner.Reset(5376, 121);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(scanner);
        stream.Position = 0;
        var restored = (X2EventScanner) serializer.ReadObject();
        Assert.Equal(scanner.Step(5376, 120), restored.Step(5376, 120));
        Assert.Empty(restored.Step(5376, 120));
    }
}
