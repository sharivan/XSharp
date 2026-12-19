using System.IO.Compression;
using System.Text.Json;
using Xunit;

namespace XSharp.Tests;

public sealed class HighwayCollapseExportTests
{
    [X1RomFact]
    public void EveryHighwaySectionExportsItsOwnReachableMapEdits()
    {
        var writer = new XSharp.Exporter.LevelWriter();
        writer.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!, 0);
        using var memory = new MemoryStream();
        writer.Save(memory);
        memory.Position = 0;
        using var zip = new ZipArchive(memory);
        using var entities = JsonDocument.Parse(zip.GetEntry("entities/entities.json")!.Open());
        var actors = entities.RootElement.EnumerateArray().ToArray();
        var pieces = actors.Where(e => e.GetProperty("ClassName").GetString() == "func_collapsing_road").ToArray();
        string[] sections = ["LowerLeft", "LowerLeft", "UpperLeft", "UpperRight", "Center", "RightEnd",
            "LeftEnd", "Center", "RightEnd", "UpperRight"];
        Assert.Equal(sections.Length, pieces.Length);
        var names = new HashSet<string>();
        for (int i = 0; i < pieces.Length; i++)
        {
            var p = pieces[i].GetProperty("Properties");
            Assert.Equal(sections[i], p.GetProperty("Section").GetString());
            Assert.False(p.TryGetProperty("subid", out _));
            Assert.True(p.GetProperty("SpawnOnCameraColumn").GetBoolean());
            Assert.False(p.GetProperty("Respawnable").GetBoolean());
            var outputs = pieces[i].GetProperty("Outputs").EnumerateArray().ToArray();
            int[] expected = sections[i] switch
            {
                "Center" => [32, 24, 24, 16],
                "RightEnd" or "LeftEnd" => [32, 24, 16],
                _ => [16]
            };
            Assert.Equal(expected.Length, outputs.Length);
            for (int j = 0; j < expected.Length; j++)
            {
                var output = outputs[j];
                Assert.Equal("OnCollapse", output.GetProperty("output").GetString());
                Assert.Equal("ApplyVariant", output.GetProperty("input").GetString());
                string target = output.GetProperty("target").GetString()!;
                Assert.StartsWith(p.GetProperty("targetname").GetString() + "_", target);
                Assert.True(names.Add(target));
                var patch = Assert.Single(actors.Where(e => e.GetProperty("ClassName").GetString() == "env_map_patch")
                    .Select(e => e.GetProperty("Properties")), props => props.GetProperty("targetname").GetString() == target);
                Assert.Equal(expected[j], patch.GetProperty("MapReplacements").GetString()!.Split(';').Length);
                string variant = patch.GetProperty("Variant").GetString()!;
                var definition = Enumerable.Range(3, 9).Select(XSharp.Enemies.X1.HighwayCollapse.Patch)
                    .First(entry => entry.Variant == variant);
                var cells = XSharp.Engine.Entities.Logical.MapPatch.Parse(patch.GetProperty("MapReplacements").GetString()!);
                Assert.Equal(4, cells.GroupBy(cell => cell.Y).Count());
                foreach (var row in cells.GroupBy(cell => cell.Y))
                    Assert.Equal(Enumerable.Range(0, definition.Width).Select(x => definition.Offset + 16 * x),
                        row.Select(cell => cell.X));
            }
        }
    }
}
