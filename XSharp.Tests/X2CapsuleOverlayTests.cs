using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2CapsuleOverlayTests
{
    public static IEnumerable<object[]> Routes() =>
        from part in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs }
        from outbound in new[] { false, true } select new object[] { part, outbound };

    [Theory, MemberData(nameof(Routes))]
    public void SourceInstructionsAgreeOnEveryPoseRewardGraphicsSwitchAndRetirement(ArmorParts part, bool outbound)
    {
        int index = Array.IndexOf(new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs }, part);
        var native = new NativeX2CapsuleOverlayMachine(index, outbound);
        var control = new X2ArmorCapsuleOverlayControl(part, outbound);
        int rewards = 0, sounds = 0, frames = 0;
        while (control.Active || !native.Removed)
        {
            Assert.True(frames++ < 200);
            native.Advance();
            var step = control.Advance();
            if (step.RequestReward) rewards++;
            if (step.SoundCommand.HasValue) { sounds++; Assert.Equal((byte)0x2B, step.SoundCommand.Value); }
            Assert.Equal((native.Draw, native.Removed, native.Rewards, native.Sounds),
                (step.Draw, !control.Active, rewards, sounds));
            if (step.Draw)
            {
                Assert.Equal(native.Image, step.Image); Assert.Equal(native.Flags, step.AnimationFlags);
                Assert.Equal(native.ClearPalette, step.ClearPaletteBits);
                Assert.Equal((byte)(outbound || step.Image <= 8 ? 0x94 + index : 0x98), native.Graphics);
            }
            var json = new X2ArmorCapsuleOverlayControl(part, outbound);
            json.Restore(JsonSerializer.Deserialize<X2ArmorCapsuleOverlayControl.State>(JsonSerializer.Serialize(control.Snapshot)));
            Assert.Equal(control.Snapshot, json.Snapshot);
            using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
            binary.WriteObject(control); bytes.Position = 0;
            var copy = Assert.IsType<X2ArmorCapsuleOverlayControl>(binary.ReadObject()); binary.Resolve();
            Assert.Equal(control.Snapshot, copy.Snapshot);
        }
        Assert.Equal(outbound ? 0 : 2, rewards);
        Assert.Equal(outbound ? 0 : 1, sounds);
    }

    [Theory]
    [InlineData("Helmet", 0x8D)] [InlineData("Arms", 0x8E)]
    [InlineData("Body", 0x8F)] [InlineData("Legs", 0x90)]
    public void ExtractedOverlayAtlasesHaveCompleteTilesAndSeparateOutboundZero(string part, int assembly)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules/ArmorCapsule" + part + "OverlayX2");
        var atlas = JsonSerializer.Deserialize<CapsuleAtlasMetadata>(File.ReadAllText(path + ".json"))!;
        CapsuleAtlasPresentation.Validate(atlas, assembly, 31, "X2");
        byte[] png = File.ReadAllBytes(path + ".png");
        int width = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16, 4)), height = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(20, 4));
        foreach (var frame in atlas.Frames)
        {
            Assert.Empty(frame.MissingTiles);
            Assert.InRange(frame.Left + frame.Width, 1, width); Assert.InRange(frame.Top + frame.Height, 1, height);
        }
        Assert.Equal(31, atlas.Frames.Length);
    }
}
