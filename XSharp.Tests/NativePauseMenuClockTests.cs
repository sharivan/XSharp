using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Menus;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class NativePauseMenuClockTests
{
    private static NativePauseMenuTiming Timing(string game) => game switch
    { "X1" => NativePauseMenuTiming.X1, "X2" => NativePauseMenuTiming.X2, "X3" => NativePauseMenuTiming.X3, _ => throw new InvalidDataException() };
    private static Stream Resource(string name) => typeof(NativePauseMenuClockTests).Assembly.GetManifestResourceStream("Fixtures/" + name)!;
    [Theory]
    [InlineData("X1", "base"), InlineData("X1", "full")]
    [InlineData("X2", "base"), InlineData("X2", "full")]
    [InlineData("X3", "base"), InlineData("X3", "full")]
    public void BrightnessAndOpeningAdmissionMatchNativeNmiTrace(string game, string inventory)
    {
        using var reader = new StreamReader(Resource($"{game.ToLowerInvariant()}-{inventory}-menu-timing.csv")); _ = reader.ReadLine();
        var clock = new NativePauseMenuClock(Timing(game)); clock.Open();
        string transition = "opening";
        while (reader.ReadLine() is { } line)
        {
            string[] row = line.Split(','); int relative = int.Parse(row[1]);
            if (row[0] != transition) { clock.Close(); transition = row[0]; }
            if (relative != 0) clock.Advance();
            int originalBrightness = int.Parse(row[8]);
            Assert.Equal(originalBrightness == 128 ? 0 : originalBrightness, clock.Brightness);
            if (transition == "opening") Assert.Equal(int.Parse(row[9]) == (game == "X1" ? 4 : 2), clock.AcceptsMenuInput);
            var restored = new NativePauseMenuClock(Timing(game)); restored.Restore(clock.Snapshot);
            Assert.Equal(clock.Brightness, restored.Brightness); Assert.Equal(clock.SamplesMappedInput, restored.SamplesMappedInput);
        }
    }
    public sealed record UnpauseCase(string Game, string Action, string Style, int Offset, int? FirstActionFrame, int? FirstPositionChangeFrame);
    public static IEnumerable<object[]> UnpauseCases()
    {
        using var json = JsonDocument.Parse(Resource("native-menu-clocks.json"));
        foreach (var item in json.RootElement.GetProperty("Unpause").EnumerateArray()) yield return [item.Deserialize<UnpauseCase>()!];
    }
    [Theory, MemberData(nameof(UnpauseCases))]
    public void MappedHistoryGateMatchesOriginalHeldAndPulsedActions(UnpauseCase source)
    {
        var clock = new NativePauseMenuClock(Timing(source.Game)); clock.Restore(new(NativePauseMenuPhase.Active, 0)); clock.Close();
        bool previous = false; int? first = null;
        for (int frame = 0; frame < 96; frame++)
        {
            if (frame != 0) clock.Advance();
            bool held = frame >= source.Offset && (source.Style == "held" || frame == source.Offset);
            if (clock.Phase == NativePauseMenuPhase.Gameplay && held && !previous) first ??= frame;
            if (clock.SamplesMappedInput) previous = held;
        }
        Assert.Equal(source.FirstActionFrame, first);
    }
    public sealed record BrightnessCase(string Game, string Capture, int Brightness, string ExpectedBgraSha256, string OriginalPngSha256);
    public static IEnumerable<object[]> BrightnessCases()
    {
        using var json = JsonDocument.Parse(Resource("native-menu-clocks.json"));
        foreach (var item in json.RootElement.GetProperty("Brightness").EnumerateArray()) yield return [item.Deserialize<BrightnessCase>()!];
    }
    [Theory, MemberData(nameof(BrightnessCases))]
    public void MasterBrightnessMatchesOriginalFiveBitOutput(BrightnessCase source)
    {
        using var encoded = typeof(NativePauseMenuClockTests).Assembly.GetManifestResourceStream($"Menus/{source.Game}/equipment.xmenu")!;
        var package = SnesMenuPackage.Load(encoded);
        INativePauseMenuRaster raster = source.Game switch
        { "X1" => new X1PauseMenuRaster(package), "X2" => new X2PauseMenuRaster(package), _ => new X3PauseMenuRaster(package) };
        NativePauseMenuView view = source.Game switch
        { "X1" => new X1PauseMenuView(), "X2" => new X2PauseMenuView(), _ => new X3PauseMenuView() };
        uint[] pixels = new uint[256 * 224]; raster.Render(pixels, view); SnesMasterBrightness.Apply(pixels, source.Brightness);
        Assert.Equal(source.ExpectedBgraSha256, Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pixels.AsSpan()))));
    }
    [Fact]
    public void InvalidTransitionStatesAndBrightnessAreRejected()
    {
        var clock = new NativePauseMenuClock(NativePauseMenuTiming.X3);
        Assert.Throws<InvalidOperationException>(() => clock.Close());
        Assert.Throws<ArgumentException>(() => clock.Restore(new(NativePauseMenuPhase.Opening, 45)));
        Assert.Throws<ArgumentException>(() => clock.Restore(new((NativePauseMenuPhase)100, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => SnesMasterBrightness.Apply(new uint[1], 16));
    }
}
