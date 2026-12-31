using System.Buffers.Binary;
using XSharp.Enemies.X3;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3FrostArcReleaseTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Frost Shield")]
    public void OffscreenCommanderKeepsTheLastArcProjectionThroughTheNextReservation(string title)
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, title);
        var movie = Bk2MovieFile.Read(Path.Combine(root, "recording.bk2"));
        using var observations = File.OpenRead(Path.Combine(root, "scene-memory.bin"));
        using var stage = new PackagedStage(true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            var pool = SnesObjectPoolController.X3EnemyProjectiles(game).Pool;
            var ram = new byte[8192];
            for (int frame = 1; frame <= 733; frame++)
            {
                game.AdvanceMovieLogic();
                if (frame < 395) continue;
                Assert.Equal(frame, game.Demo.Position);
                observations.Position = frame * ram.Length;
                observations.ReadExactly(ram);
                // The pair reserves at 395. Its owner leaves at 396. Both
                // final projections are still required on 397. At 721 one
                // vacancy supplies the fractions for a new pair.
                for (ushort slot = 0x1358; slot <= 0x13D8; slot += 128)
                {
                    if (ram[slot] == 0)
                    {
                        var vacant = pool.VacantRecord((slot - 0x1318) / 64);
                        Assert.False(vacant.IsEmpty);
                        Assert.Equal((ram[slot + 4], ram[slot + 7]), (vacant[4], vacant[7]));
                        continue;
                    }
                    Assert.True(pool.TryGetOwner(slot, out int owner));
                    var arc = Assert.IsType<EarthCommanderArc>(game.Entities[owner]);
                    int x = BinaryPrimitives.ReadInt32LittleEndian(ram.AsSpan(slot + 4)) & 0xFFFFFF;
                    int y = BinaryPrimitives.ReadInt32LittleEndian(ram.AsSpan(slot + 7)) & 0xFFFFFF;
                    Assert.True(x == arc.Origin.X.RawValue >> 8 && y == arc.Origin.Y.RawValue >> 8,
                        $"Unexpected arc projection at {frame} / ${slot:X4}.");
                }
            }
        }
        finally
        {
            game.Demo.StopPlayback();
        }
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-1, 1)]
    [InlineData(1, 0)]
    public void EarthCommanderArcRetainsTheRetiredPositionAcrossAPlacementReset(int playerSide, int carry)
    {
        var (body, pair, _) = StartEarthPair(playerSide, true);
        PrepareEventSpawning();
        body.SpawnOnNear = true;
        body.Origin = (100 + FixedSingle.FromSubpixels(107), 110 + FixedSingle.FromSubpixels(25));
        body.Velocity = (0, FixedSingle.FromSubpixels(208));
        var projection = body.Origin + body.Velocity + (FixedSingle.FromSubpixels(carry), 0);
        body.RetireForProximity();
        FinishRemoval(body);
        Assert.True(body.KilledOnOffscreen);
        Assert.Equal(new Vector(100, 100), body.Origin);
        foreach (var arc in pair)
        {
            TickEarthCommander(arc);
            Assert.False(arc.Visible);
            Assert.Equal(projection, arc.Origin);
            TickEarthCommander(arc);
            Assert.True(arc.MarkedToRemove);
        }
    }
}
