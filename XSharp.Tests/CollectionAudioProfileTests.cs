using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class CollectionAudioProfileTests
{
    [Theory]
    [InlineData("x1", OriginalGame.X3, OriginalGame.X1, 0x0C, 0x28, 0x29)]
    [InlineData("x2", OriginalGame.X1, OriginalGame.X2, 0x15, 0x1A, 0x19)]
    [InlineData("x3", OriginalGame.X1, OriginalGame.X3, 0x15, 0x1A, 0x19)]
    [InlineData("custom", OriginalGame.X2, OriginalGame.X2, 0x15, 0x1A, 0x19)]
    public void CollectionCuesResolveIndependentlyOfTheStage(string profile, OriginalGame stage, OriginalGame game,
        byte fill, byte life, byte upgrade)
    {
        var audio = CommonAudioProfile.FromName(profile);
        Assert.Equal(new(game, fill), audio.ResolveCollection(CollectionAudioAction.HealthFill, stage));
        Assert.Equal(new(game, fill), audio.ResolveCollection(CollectionAudioAction.WeaponEnergyFill, stage));
        Assert.Equal(new(game, life), audio.ResolveCollection(CollectionAudioAction.ExtraLife, stage));
        Assert.Equal(new(game, upgrade), audio.ResolveCollection(CollectionAudioAction.HeartTank, stage));
        Assert.Equal(new(game, upgrade), audio.ResolveCollection(CollectionAudioAction.SubTank, stage));
        Assert.Equal(new(game, game == OriginalGame.X1 ? (byte) 0x0D : (byte) 0x16),
            audio.ResolveCollection(CollectionAudioAction.SubTankFill, stage));
        Assert.Equal(new(game, game == OriginalGame.X1 ? (byte) 0x2B : (byte) 0x17),
            audio.ResolveCollection(CollectionAudioAction.SubTankFull, stage));
    }

    [Fact]
    public void CustomCollectionCuesAreIndependentAndRoundTripWithTheAudioProfile()
    {
        CommonAudioProfile profile = new CustomCollectionAudioProfile
        {
            HeartTank = new(OriginalGame.X1, 0x29),
            SubTank = new(OriginalGame.X3, 0x19, "Alternate")
        };
        profile.Validate();
        using var bytes = new MemoryStream();
        using (var writer = new BinaryWriter(bytes, System.Text.Encoding.UTF8, true))
        using (var output = new EngineBinarySerializer(writer))
            output.WriteValue(typeof(CommonAudioProfile), profile);
        bytes.Position = 0;
        using var reader = new BinaryReader(bytes);
        using var input = new EngineBinarySerializer(reader);
        var restored = Assert.IsAssignableFrom<CommonAudioProfile>(input.ReadValue(typeof(CommonAudioProfile)));
        Assert.Equal(profile, restored);
        Assert.Equal(new(OriginalGame.X1, 0x29), restored.ResolveCollection(CollectionAudioAction.HeartTank, OriginalGame.X2));
        Assert.Equal(new(OriginalGame.X3, 0x19, "Alternate"), restored.ResolveCollection(CollectionAudioAction.SubTank, OriginalGame.X2));
    }

    [Fact]
    public void ReserveCueOverridesKeepTheCollectionProfileFields()
    {
        CommonAudioProfile profile = new CustomReserveAudioProfile
        {
            SourceGame = OriginalGame.X2,
            SubTank = new(OriginalGame.X3, 0x19),
            SubTankFill = new(OriginalGame.X1, 0x0D),
            SubTankFull = new(OriginalGame.X1, 0x2B, "Alternate")
        };
        profile.Validate();
        using var bytes = new MemoryStream();
        using (var writer = new BinaryWriter(bytes, System.Text.Encoding.UTF8, true))
        using (var output = new EngineBinarySerializer(writer))
            output.WriteValue(typeof(CommonAudioProfile), profile);
        bytes.Position = 0;
        using var reader = new BinaryReader(bytes);
        using var input = new EngineBinarySerializer(reader);
        var restored = Assert.IsType<CustomReserveAudioProfile>(input.ReadValue(typeof(CommonAudioProfile)));
        Assert.Equal(profile, restored);
        Assert.Equal(restored.SubTank, restored.ResolveCollection(CollectionAudioAction.SubTank, OriginalGame.X1));
        Assert.Equal(restored.SubTankFill, restored.ResolveCollection(CollectionAudioAction.SubTankFill, OriginalGame.X1));
        Assert.Equal(restored.SubTankFull, restored.ResolveCollection(CollectionAudioAction.SubTankFull, OriginalGame.X1));
        Assert.Contains(restored.SubTankFull, restored.DeclaredCues());
    }
}
