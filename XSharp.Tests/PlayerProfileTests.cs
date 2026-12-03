using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class PlayerProfileTests
{
    [Theory]
    [InlineData("x1", OriginalGame.X1, typeof(MegaManXPlayerProfile))]
    [InlineData("x1-strict", OriginalGame.X1, typeof(StrictMegaManXPlayerProfile))]
    [InlineData("x2", OriginalGame.X2, typeof(MegaManX2PlayerProfile))]
    [InlineData("x3", OriginalGame.X3, typeof(MegaManX3PlayerProfile))]
    public void BundleSelectsMatchingPhysicsBusterAudioAndRoundTripsItsData(string name, OriginalGame game, Type type)
    {
        var profile = PlayerProfile.FromName(name);
        profile.Validate();
        Assert.IsType(type, profile);
        Assert.Equal(game, profile.SourceGame);
        Assert.Equal(name == "x1-strict" ? "x1" : name, profile.Physics.Name);
        Assert.Equal(game, profile.Buster.SourceGame);
        Assert.Equal(game, profile.Audio.SourceGame);
        var engine = new Mock<BaseEngine>().Object;
        engine.PlayerProfile = profile;
        Assert.Equal(profile.Physics, engine.PlayerPhysics);
        Assert.Equal(profile.Buster, engine.PlayerBuster);
        Assert.Equal(profile.Audio, engine.CommonAudio);
        Assert.Equal(game, engine.PauseMenu.SourceGame);
        engine.PauseMenu = PauseMenuProfile.Custom;
        engine.PlayerBuster = BusterProfile.Custom;
        Assert.Equal(profile.Physics, engine.PlayerPhysics);
        Assert.Equal(BusterProfile.Custom, engine.PlayerBuster);
        Assert.Equal(PauseMenuProfile.Custom, engine.PauseMenu);
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, true))
        using (var output = new EngineBinarySerializer(writer))
            output.WriteValue(typeof(PlayerProfile), profile);
        stream.Position = 0;
        using var reader = new BinaryReader(stream);
        using var input = new EngineBinarySerializer(reader);
        Assert.Equal(profile, input.ReadValue(typeof(PlayerProfile)));
    }
    [Theory]
    [InlineData("x1"), InlineData("x2"), InlineData("x3")]
    public void RestoringPlayerBundleRetainsIndependentHostMenuUntilItsOwnEnvelopeIsRead(string name)
    {
        var engine = new Mock<BaseEngine>().Object;
        var menu = PauseMenuProfile.X3 with
        {
            Name = "independent-host-menu"
        };
        engine.PauseMenu = menu;
        typeof(BaseEngine).GetMethod("ApplyPlayerProfile", System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.Invoke(engine, [PlayerProfile.FromName(name), false]);
        Assert.Same(menu, engine.PauseMenu);
        engine.PlayerProfile = PlayerProfile.FromName(name);
        Assert.Equal(PlayerProfile.FromName(name).PauseMenu, engine.PauseMenu);
    }
    [Fact]
    public void CustomBundleRetainsHostPhysicsUnlessItExplicitlySuppliesOne()
    {
        var engine = new Mock<BaseEngine>().Object;
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        engine.PlayerProfile = PlayerProfile.Custom;
        Assert.Equal(PlayerPhysicsProfile.MegaManX3, engine.PlayerPhysics);
        var custom = new CustomPlayerProfile { Name = "custom-x", Physics = PlayerPhysicsProfile.MegaManX2 with { JumpSpeed = 6 }, Buster = BusterProfile.X1 };
        engine.PlayerProfile = custom;
        Assert.Equal(custom.Physics, engine.PlayerPhysics);
        Assert.Equal(BusterProfile.X1, engine.PlayerBuster);
        Assert.True(custom.UsesLegacyVisualProjection);
        Assert.Throws<ArgumentException>(() => (custom with { SpriteSheetName = "" }).Validate());
        Assert.Throws<ArgumentException>(() => PlayerProfile.FromName("missing"));
    }
}
