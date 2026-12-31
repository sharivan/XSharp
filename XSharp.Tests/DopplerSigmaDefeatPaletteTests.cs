using System.Reflection;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DopplerSigmaDefeatPaletteTests
{
    private sealed class KaiserArtAttribute : FactAttribute
    {
        public KaiserArtAttribute()
        {
            var names = typeof(DopplerSigmaDefeatPaletteTests).Assembly.GetManifestResourceNames();
            if (!names.Contains("Objects/X3/DopplerSigma.bin") || !names.Contains("Objects/X3/DopplerKaiser.bin"))
                Skip = "Requires both forms of the final-room actor.";
        }
    }

    [KaiserArt]
    public void KaiserKeepsTheHullOnTheTileRampAndReleasesObj2BeforeTheLastMapStep()
    {
        using var stage = new PackagedStage(true);
        stage.LoadX3(13, 0, levelTest: true);
        var game = stage.Game;
        var body = Assert.Single(game.Entities.OfType<DopplerSigma>());
        body.Alive = true;
        Assert.True(game.TryBeginPlacedBoss(body, false));
        var opening = new DopplerSigmaOpening(true);
        typeof(DopplerSigmaOpening).GetProperty(nameof(opening.Combat))!.SetValue(opening, true);
        typeof(DopplerSigma).GetProperty(nameof(body.Opening))!.SetValue(body, opening);
        var row = game.GetPaletteByName("X3.DopplerKaiser.BG2");
        var hull = new DopplerSigmaHull { Palette = row };
        body.Palette = row; // Same input, different ramps.
        var ordinary = game.GetPaletteByName("X3DefeatEffects");
        var burst = new BossDefeatExplosion { Palette = ordinary };
        var original = Enumerable.Range(1, 15).Select(row.GetColor).ToArray();

        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        var display = typeof(BaseEngine).GetMethod("BeginHighwayLighting", hidden)!;
        var counter = typeof(Boss).GetProperty(nameof(body.ExplodingFrameCounter))!;
        typeof(Boss).GetProperty(nameof(body.Exploding))!.SetValue(body, true);
        // Isolate palette selection. Run the actual hide, release, and second
        // delay once the periodic emitter has stopped.
        var differences = new List<(int Visit, string Layer)>();
        for (int visit = 152; visit <= 702; visit++)
        {
            if (visit <= 642) counter.SetValue(body, visit);
            else if (visit <= 673) typeof(DopplerSigma).GetMethod("OnThink", hidden)!.Invoke(body, null);
            else typeof(DopplerSigma).GetMethod("AdvanceExit", hidden)!.Invoke(body, [null]);

            typeof(BaseEngine).GetProperty("RenderForegroundPalette", hidden)!.SetValue(game, null);
            display.Invoke(game, null);
            if ((visit is >= 153 and < 673) != (game.WorldSpritePalette(burst) != ordinary))
                differences.Add((visit, "burst"));
            if ((visit is >= 154 and < 674) != (game.RenderForegroundPalette != null))
                differences.Add((visit, "map"));
            var (tiles, actors) = X2DefeatPalette.At(visit - 154);
            var expectedHull = original.ToArray();
            var expectedArmor = original.ToArray();
            tiles.Apply(expectedHull);
            actors.Apply(expectedArmor);
            var selectedHull = game.WorldSpritePalette(hull);
            var selectedArmor = game.WorldSpritePalette(body);
            if (!expectedHull.SequenceEqual(Enumerable.Range(1, 15).Select(selectedHull.GetColor)))
                differences.Add((visit, "hull"));
            if (!expectedArmor.SequenceEqual(Enumerable.Range(1, 15).Select(selectedArmor.GetColor)))
                differences.Add((visit, "armor"));
        }
        Assert.True(differences.Count == 0, string.Join(", ", differences.GroupBy(d => d.Layer)
            .Select(g => $"{g.Key} differed on {g.Count()} visits starting at {g.First().Visit}")));
    }
}
