using XSharp.Engine.Content;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CommandWindowCaptureTests
{
    private const string Captures = "XSHARP_TEST_X3_CAPTURES";
    private const string Climb = "Catfish Stage (climbing to body armor)";
    private const string Neons = "Catfish Stage (neons to heart tank)";

    [BizHawkCaptureTheory(Captures)]
    [InlineData("Catfish Stage (begin)", 1354, 1115, 3)]
    [InlineData(Climb, 1363, 1363, 12)]
    [InlineData("Catfish Stage (heart tank)", 481, 481, 5)]
    [InlineData(Neons, 701, 701, 11)]
    [InlineData("Frost Shield", 5515, 5515, 51)]
    [InlineData("Tornado Fang", 2035, 2035, 17)]
    public void X3DirectionEdgesFollowPlayerUpdatesAcrossCapturedMovies(
        string folder, int inputs, int samples, int windows)
    {
        // The Up match during arm firing (211) and the Up match during a
        // ground dash (95) both consume one parser tick without a new dash.
        (int Frame, int Remaining, bool Accepted)[] requests = folder switch
        {
            Climb => [(196, 6, true), (211, 5, false), (802, 3, true)],
            Neons => [(95, 2, false), (348, 5, true), (504, 5, true)],
            _ => []
        };
        string path = Path.Combine(Environment.GetEnvironmentVariable(Captures)!, folder);
        CommandWindowCapture.Verify(OriginalGame.X3, path, inputs, samples, windows, requests);
    }
}
