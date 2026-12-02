using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class PauseMenuProfileTests
{
    [Fact]
    public void AssetDescriptorKeepsNativePolicyAndCreatesPortableOptionalPages()
    {
        var engine = new Mock<BaseEngine>().Object;
        engine.RegisterAssetAssembly(typeof(PauseMenuProfileTests).Assembly);
        var profile = engine.LoadPauseMenuAsset("Profiles/Tests/pause-menu-x3-extensions.json");
        Assert.IsType<MegaManX3PauseMenuProfile>(profile);
        Assert.Equal(OriginalGame.X3, profile.SourceGame);
        Assert.False(profile.ZeroSelectionEnabled);
        Assert.Equal("test-x3-extensions", profile.Name);
        Assert.Equal(new[] { "input", "graphics" }, profile.ExtensionPages.Select(page => page.Id));
        Assert.Equal(new PauseMenuPageSlide(115, 3), profile.ExtensionSlide);
        var flow = new PauseMenuPageFlow(profile);
        Assert.True(flow.TryMove(1));
        for (int update = 0; update < 39; update++)
            flow.Advance();
        Assert.Equal("input", flow.CurrentPageId);
        Assert.Equal("Pause", profile.Title);
    }

    [Theory]
    [InlineData("x1", OriginalGame.X1, typeof(MegaManXPauseMenuProfile))]
    [InlineData("x2", OriginalGame.X2, typeof(MegaManX2PauseMenuProfile))]
    [InlineData("x3", OriginalGame.X3, typeof(MegaManX3PauseMenuProfile))]
    public void NativeMenuIdentityIsIndependentAndProvidedByTheMatchingPlayerBundle(string name, OriginalGame game, Type type)
    {
        var menu = PauseMenuProfile.FromName(name);
        menu.Validate();
        Assert.IsType(type, menu);
        Assert.Equal(game, menu.SourceGame);
        Assert.Equal(menu, PlayerProfile.FromName(name).PauseMenu);
        var customized = menu with
        {
            Name = "custom-labels",
            Title = "Custom title"
        };
        Assert.Equal(game, customized.SourceGame);
        Assert.NotEqual(customized.Name, menu.Name);
        Assert.Equal(name, menu.Name);
    }

    [Fact]
    public void CustomMenuRemainsAvailableAndUnknownProfileFailsExplicitly()
    {
        Assert.Null(PauseMenuProfile.Custom.SourceGame);
        Assert.Equal(PauseMenuProfile.Custom, PlayerProfile.Custom.PauseMenu);
        Assert.Throws<ArgumentException>(() => PauseMenuProfile.FromName("missing"));
        Assert.Throws<ArgumentException>(() => (PauseMenuProfile.Custom with { Name = "" }).Validate());
    }
}
