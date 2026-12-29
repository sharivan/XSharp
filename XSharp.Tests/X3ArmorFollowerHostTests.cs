using System.Text.Json;
using XSharp.Engine.Demos;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3ArmorFollowerHostTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_MOVIES")]
    [InlineData("Frost Shield", 0, 13)]
    [InlineData("Catfish Stage (begin)", 240, 242)]
    public void TheFirstLiveAssemblyFollowsTheImportAndReadyControllers(string title, int first, int last)
    {
        string path = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!, title + ".bk2");
        var movie = Bk2MovieFile.Read(path);
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var engine = stage.Game;
        MovieSceneTrace.WaitForStand(engine, 1200);
        engine.Demo.StartPartialPlayback(movie);
        try
        {
            for (int i = 0; i <= last; i++)
            {
                if (i > 0) engine.AdvanceMovieLogic();
                Assert.Equal(i, engine.Demo.Position);
                var x = engine.Player;
                if (i < first)
                {
                    Assert.Null(x.X3Followers);
                    continue;
                }

                int count = engine.Entities.Count;
                var parts = Assert.IsType<X3ArmorFollowers>(x.X3Followers);
                Assert.Equal(new ushort[] { 0xAE8, 0xB28 }, parts.Active.Select(p => p.Address));
                string owner = $"entity:{x.Index}:1";
                JsonElement Trace() => JsonSerializer.SerializeToElement(MovieSceneActors.X3Armor(x, owner),
                    JsonSerializerOptions.Web);
                var trace = Trace();
                Assert.Equal(trace.GetRawText(), Trace().GetRawText());
                Assert.Equal(count, engine.Entities.Count);
                foreach (var part in parts.Active)
                {
                    Assert.Equal(1, part.Initialization);
                    Assert.Equal(1, part.Activation);
                    Assert.Equal(0x5D + part.Ordinal, part.Sheet);
                    Assert.Equal(x.Origin.X.RawValue & ~0xFFFF, part.X);
                    Assert.Equal(x.Origin.Y.RawValue & ~0xFFFF, part.Y);
                    var row = trace.GetProperty($"{owner}/armor/{part.Ordinal}");
                    Assert.Equal(part.Address, row.GetProperty("slot").GetInt32());
                    Assert.Equal(x.Index, row.GetProperty("state").GetProperty("parent").GetInt32());
                    var fields = row.GetProperty("nativeActor");
                    Assert.Equal(i >= 3, fields.GetProperty("submitted").GetBoolean());
                    Assert.Equal(first == 0 ? 0 : 60, fields.GetProperty("image").GetInt32());
                    Assert.Equal(first > 0 && i > first, fields.GetProperty("pending").GetBoolean());
                }
            }
        }
        finally
        {
            engine.Demo.StopPlayback();
        }
    }
}
