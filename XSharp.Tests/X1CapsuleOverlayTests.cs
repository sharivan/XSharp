using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X1CapsuleOverlayTests
{
    public static IEnumerable<object[]> Routes => from reward in Enum.GetValues<X1CapsuleReward>()
        from outbound in new[] { false, true } select new object[] { reward, outbound };

    [Theory, MemberData(nameof(Routes))]
    public void EverySourcePoseRewardMarkerAndTerminalUpdateSurviveBinaryAndJsonContinuation(X1CapsuleReward reward, bool outbound)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/x1-capsule-overlay-source.json")));
        var script = document.RootElement.GetProperty("scripts")[outbound ? 1 : 0];
        var expected = script.GetProperty("entries").EnumerateArray().SelectMany(e => Enumerable.Repeat(
            (Image: e.GetProperty("image").GetByte(), Flags: e.GetProperty("flags").GetByte()),
            (e.GetProperty("flags").GetByte() & 128) != 0 ? 1 : e.GetProperty("duration").GetInt32())).ToArray();
        var control = new X1ArmorCapsuleOverlayControl(reward, outbound);
        var initialize = control.Advance();
        Assert.True(initialize.InitializePresentation); Assert.False(initialize.Draw);
        int grants = 0, sounds = 0;
        foreach (var frame in expected)
        {
            var saved = JsonSerializer.Deserialize<X1ArmorCapsuleOverlayControl.State>(JsonSerializer.Serialize(control.Snapshot));
            var jsonCopy = new X1ArmorCapsuleOverlayControl(reward, outbound); jsonCopy.Restore(saved);
            using var stream = new MemoryStream(); using var binary = new BinarySerializer(stream);
            binary.WriteObject(control); stream.Position = 0;
            var binaryCopy = Assert.IsType<X1ArmorCapsuleOverlayControl>(binary.ReadObject()); binary.Resolve();
            var step = control.Advance();
            Assert.Equal(step, jsonCopy.Advance()); Assert.Equal(step, binaryCopy.Advance());
            Assert.True(step.Draw); Assert.Equal(frame.Image, step.Image); Assert.Equal(frame.Flags, step.AnimationFlags);
            Assert.Equal((frame.Flags & 64) != 0, step.RequestReward);
            Assert.InRange(X1CapsulePresentation.OverlayFrame(outbound, step.Image), 0, 30);
            if (step.RequestReward) grants++;
            if (step.SoundCommand.HasValue) { sounds++; Assert.Equal((byte)0x44, step.SoundCommand.Value); }
        }
        Assert.Equal(outbound ? 0 : 2, grants); Assert.Equal(outbound ? 0 : 1, sounds);
        Assert.Equal(reward == X1CapsuleReward.Hadouken, control.GrantsHadouken);
        Assert.True(control.Advance().Remove); Assert.False(control.Active);
        Assert.Equal(default, control.Advance());
    }

    [Theory]
    [InlineData(ArmorParts.Helmet)] [InlineData(ArmorParts.Arms)]
    [InlineData(ArmorParts.Body)] [InlineData(ArmorParts.Legs)]
    public void PreparedAtlasesRetainSeparateInboundOutboundResidencyAndAllTilesAreResolved(ArmorParts part)
    {
        string name = X1CapsulePresentation.OverlayName(part);
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules", name);
        var atlas = JsonSerializer.Deserialize<CapsuleAtlasMetadata>(File.ReadAllText(path + ".json"))!;
        CapsuleAtlasPresentation.Validate(atlas, X1CapsulePresentation.OverlayAssembly(part), 31, "X1");
        byte[] png = File.ReadAllBytes(path + ".png");
        int width = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16, 4)), height = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(20, 4));
        foreach (var frame in atlas.Frames)
        {
            Assert.InRange(frame.Left + frame.Width, 1, width); Assert.InRange(frame.Top + frame.Height, 1, height);
            Assert.Empty(frame.MissingTiles);
        }
        Assert.NotEqual(X1CapsulePresentation.OverlayFrame(false, 0), X1CapsulePresentation.OverlayFrame(true, 0));
    }
}
