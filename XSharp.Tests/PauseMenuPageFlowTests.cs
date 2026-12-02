using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class PauseMenuPageFlowTests
{
    [Theory]
    [InlineData("custom")]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void BuiltInProfilesHaveNoZeroSelectionOrImplicitHostPages(string name)
    {
        var profile = PauseMenuProfile.FromName(name);
        Assert.False(profile.ZeroSelectionEnabled);
        var flow = new PauseMenuPageFlow(profile);
        Assert.False(flow.TryMove(1));
        Assert.False(flow.TryMove(-1));
        Assert.Equal("equipment", flow.CurrentPageId);
        Assert.False(flow.IsTransitioning);
    }

    [Fact]
    public void OptionalX3PagesReuseNativeThreePixelMovementAnd115PixelClamp()
    {
        var profile = PauseMenuProfile.X3 with
        {
            ExtensionPages = [new("input", "Controls"), new("graphics", "Graphics")]
        };
        var flow = new PauseMenuPageFlow(profile);
        Assert.True(flow.TryMove(1));
        Assert.Equal("input", flow.TargetPageId);
        for (int tick = 1; tick <= 38; tick++)
        {
            flow.Advance();
            Assert.Equal(-3 * tick, flow.Offset);
            Assert.True(flow.IsTransitioning);
            Assert.False(flow.TryMove(-1));
        }
        flow.Advance();
        Assert.False(flow.IsTransitioning);
        Assert.Equal("input", flow.CurrentPageId);
        Assert.True(flow.TryMove(-1));
        flow.Advance();
        Assert.Equal(3, flow.Offset);
        var snapshot = flow.Snapshot;
        var restored = new PauseMenuPageFlow(profile);
        restored.Restore(snapshot);
        for (int tick = 1; tick <= 38; tick++)
        {
            flow.Advance();
            restored.Advance();
            Assert.Equal(flow.Snapshot, restored.Snapshot);
        }
        Assert.Equal("equipment", flow.CurrentPageId);
        Assert.False(flow.IsTransitioning);
        Assert.False(profile.ZeroSelectionEnabled);
        Assert.Empty(PauseMenuProfile.X3.ExtensionPages);
    }

    [Fact]
    public void CustomPagesCanSwitchImmediatelyAndRejectInvalidOrMismatchedStates()
    {
        var profile = PauseMenuProfile.Custom with
        {
            ExtensionPages = [new("graphics", "Graphics")]
        };
        var flow = new PauseMenuPageFlow(profile);
        Assert.True(flow.TryMove(1));
        Assert.Equal("graphics", flow.CurrentPageId);
        Assert.False(flow.IsTransitioning);
        Assert.False(flow.TryMove(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => flow.TryMove(0));
        Assert.Throws<ArgumentException>(() => flow.Restore(new(0, 1, 0)));
        Assert.Throws<ArgumentException>(() => flow.Restore(new(1, 1, 3)));
        var native = new PauseMenuPageFlow(PauseMenuProfile.X3 with
        {
            ExtensionPages = profile.ExtensionPages
        });
        foreach (var state in new[] { new PauseMenuPageFlow.State(0, 1, 3), new(0, 1, -116), new(0, 1, -1), new(0, 2, 0) })
            Assert.Throws<ArgumentException>(() => native.Restore(state));
    }

    [Theory]
    [InlineData("zero")]
    [InlineData("equipment")]
    [InlineData("")]
    [InlineData(" input ")]
    public void PageIdsMustBeExplicitAndCannotReserveTheCharacterSwitch(string id)
    {
        Assert.Throws<ArgumentException>(() => (PauseMenuProfile.X3 with { ExtensionPages = [new(id, "Page")] }).Validate());
        Assert.Throws<ArgumentException>(() => (PauseMenuProfile.X3 with { ExtensionPages = [new("input", "Controls"), new("input", "Duplicate")] }).Validate());
    }
}
