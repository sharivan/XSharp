using System.Text.Json;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CapsulePresentationTests
{
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void BodyAndParticleShareTheCompleteFourteenFrameNativeAssembly(bool enhanced)
    {
        var atlas = JsonSerializer.Deserialize<X3CapsulePresentation.Atlas>(File.ReadAllText(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/Capsules", X3CapsulePresentation.BodyName(enhanced) + ".json")))!;
        X3CapsulePresentation.ValidateBody(atlas);
        Assert.Equal(14, atlas.Frames.Length);
        Assert.InRange(atlas.Frames[12].Width, 1, 16);
        Assert.InRange(atlas.Frames[12].Height, 1, 16);
        Assert.Throws<InvalidDataException>(() => X3CapsulePresentation.ValidateBody(Read(ArmorParts.Legs)));
    }
    private static X3CapsulePresentation.Atlas Read(ArmorParts part) => JsonSerializer.Deserialize<X3CapsulePresentation.Atlas>(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules", X3CapsulePresentation.OverlayName(part) + ".json")))!;

    [Fact]
    public void HologramUsesItsOwnElevenFramesAndCannotAcceptARewardOverlayAtlas()
    {
        var atlas = JsonSerializer.Deserialize<X3CapsulePresentation.Atlas>(File.ReadAllText(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/Capsules/ArmorCapsuleHologramX3.json")))!;
        X3CapsulePresentation.ValidateHologram(atlas);
        Assert.Equal(11, atlas.Frames.Length);
        Assert.Throws<InvalidDataException>(() => X3CapsulePresentation.ValidateHologram(Read(ArmorParts.Helmet)));
        atlas.Frames[0].MissingTiles = [1];
        Assert.Throws<InvalidDataException>(() => X3CapsulePresentation.ValidateHologram(atlas));
    }

    [Theory]
    [InlineData(ArmorParts.Helmet)] [InlineData(ArmorParts.Arms)] [InlineData(ArmorParts.Body)] [InlineData(ArmorParts.Legs)]
    public void ExtractedOverlaysPassRuntimeValidationAndHaveCompleteEffectFrames(ArmorParts part)
    {
        var atlas = Read(part); X3CapsulePresentation.Validate(atlas, part);
        Assert.Equal(30, atlas.Frames.Length);
        Assert.All(atlas.Frames, frame => Assert.Empty(frame.MissingTiles));
        // Shared beam images are tall, whereas the reward marker is a small tile.
        Assert.True(atlas.Frames[20].Height > atlas.Frames[8].Height);
    }

    [Fact]
    public void InvalidIdentityPaletteOrUnresolvedGeometryCannotReachTexturePreparation()
    {
        var atlas = Read(ArmorParts.Helmet);
        Assert.Throws<InvalidDataException>(() => X3CapsulePresentation.Validate(atlas, ArmorParts.Arms));
        atlas.SpriteAssembly = 0x98;
        Assert.Throws<InvalidDataException>(() => X3CapsulePresentation.Validate(atlas, ArmorParts.Helmet));
        atlas = Read(ArmorParts.Helmet); atlas.Palette[0][0] = 256;
        Assert.Throws<InvalidDataException>(() => X3CapsulePresentation.Validate(atlas, ArmorParts.Helmet));
        atlas = Read(ArmorParts.Helmet); atlas.Frames[0].MissingTiles = [96];
        Assert.Throws<InvalidDataException>(() => X3CapsulePresentation.Validate(atlas, ArmorParts.Helmet));
        atlas = Read(ArmorParts.Helmet); atlas.Frames[0].Origin = [];
        Assert.Throws<InvalidDataException>(() => X3CapsulePresentation.Validate(atlas, ArmorParts.Helmet));
        atlas = Read(ArmorParts.Helmet); atlas.Frames[0].Width = 0;
        Assert.Throws<InvalidDataException>(() => X3CapsulePresentation.Validate(atlas, ArmorParts.Helmet));
    }
}
