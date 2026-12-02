using System.Text.Json;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Exporter.MegaEDX;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CapsulePlacementTests
{
    [Theory]
    [InlineData(1, X3CapsuleSequence.HelmetChip)] [InlineData(2, X3CapsuleSequence.Legs)]
    [InlineData(3, X3CapsuleSequence.ArmsChip)] [InlineData(4, X3CapsuleSequence.LegsChip)]
    [InlineData(5, X3CapsuleSequence.Body)] [InlineData(6, X3CapsuleSequence.BodyChip)]
    [InlineData(7, X3CapsuleSequence.Helmet)] [InlineData(8, X3CapsuleSequence.Arms)]
    [InlineData(10, X3CapsuleSequence.HyperChip)]
    public void NativePlacementBecomesAnAuthoredSequenceWithoutPackedFields(int stage, X3CapsuleSequence sequence)
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/Armor/x3-capsule-world-source.json")));
        var bytes = new Dictionary<int, byte>();
        foreach (var span in receipt.RootElement.GetProperty("source").EnumerateArray())
        {
            int start = Convert.ToInt32(span.GetProperty("address").GetString(), 16);
            var raw = Convert.FromHexString(span.GetProperty("bytes").GetString()!);
            for (int i = 0; i < raw.Length; i++) bytes[start + i] = raw[i];
        }
        int Read(int address) => bytes[address];
        var value = X3CapsulePlacement.Read(stage, Read, address => Read(address) | Read(address + 1) << 8);
        var expected = receipt.RootElement.GetProperty("stages").EnumerateArray().Single(s => s.GetProperty("stage").GetInt32() == stage);
        Assert.Equal(sequence.ToString(), value.Sequence);
        Assert.Equal(new Vector(expected.GetProperty("x").GetInt32(), expected.GetProperty("y").GetInt32()), value.Origin);
        Assert.Equal(expected.GetProperty("cameraX").GetInt32() == 0 ? null :
            new Vector(expected.GetProperty("cameraX").GetInt32(), expected.GetProperty("cameraY").GetInt32()), value.CameraTarget);
        var schema = EntitySchema.Describe("func_capsule_x3", typeof(ArmorCapsuleX3));
        Assert.Contains(schema.Properties, p => p.Name == "Sequence");
        Assert.Contains(schema.Properties, p => p.Name == "CameraTarget");
        Assert.DoesNotContain(schema.Properties, p => p.Name.Equals("subid", StringComparison.OrdinalIgnoreCase));
    }
}
