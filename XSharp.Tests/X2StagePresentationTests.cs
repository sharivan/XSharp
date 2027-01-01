using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2StagePresentationTests
{
    private sealed class Admission : IX2StageAdmission
    {
        public byte? TaskCounter { get; set; } = 254;
        public bool Held { get; set; }
        public bool Advance(Keys pad) => throw new InvalidOperationException();
    }

    [Theory]
    [InlineData(true, 1, true)]
    [InlineData(true, 2, false)]
    [InlineData(false, 1, false)]
    public void X2StagePresentationAcceptsOnlyTheSameReadyHandoff(bool same, int step, bool inherited)
    {
        using var stage = new PackagedStage(true);
        var game = stage.Game;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        var ready = new Mock<IX2ReadyAdmission>();
        ready.SetupGet(r => r.TaskCounter).Returns((byte)12);
        var previous = game.PrepareX2StagePresentation(null, ready.Object);
        if (!same)
            ready = new Mock<IX2ReadyAdmission>();
        var player = new Admission { TaskCounter = (byte)(12 + step) };
        ready.SetupGet(r => r.PlayerRequested).Returns(true);
        ready.SetupGet(r => r.TaskCounter).Returns(player.TaskCounter);
        Assert.Same(previous, game.PrepareX2StagePresentation(player, ready.Object));
        Assert.Equal(inherited, !ReferenceEquals(pass.StageTarget, previous.RenderTarget));
        game.ReleaseX2StagePresentation();
    }

    [Fact]
    public void X2StagePresentationChangesOnlyOnAConsecutiveTask()
    {
        using var stage = new PackagedStage(true);
        var game = stage.Game;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        var owner = new Admission();
        var primary = game.PrepareX2StagePresentation(owner);
        Assert.Same(primary.RenderTarget, pass.StageTarget);
        owner.TaskCounter = 255;
        Assert.Same(primary, game.PrepareX2StagePresentation(owner));
        var pending = pass.StageTarget;
        Assert.NotSame(primary.RenderTarget, pending);
        owner.Held = true;
        Assert.Same(primary, game.PrepareX2StagePresentation(owner));
        Assert.Same(pending, pass.StageTarget);
        owner.Held = false;
        owner.TaskCounter = 0;
        var spare = game.PrepareX2StagePresentation(owner);
        Assert.Same(pending, spare.RenderTarget);
        Assert.Same(primary.RenderTarget, pass.StageTarget);
        Assert.Same(spare, game.PrepareX2StagePresentation(owner));
        owner.TaskCounter = 2;
        Assert.Same(primary, game.PrepareX2StagePresentation(owner));
        Mock.Get(spare).Verify(t => t.Dispose(), Times.Once);
        owner.TaskCounter = 3;
        Assert.Same(primary, game.PrepareX2StagePresentation(owner));
        Assert.NotSame(primary.RenderTarget, pass.StageTarget);
        Assert.Same(primary, game.PrepareX2StagePresentation(new Admission { TaskCounter = 4 }));
        Assert.Same(primary.RenderTarget, pass.StageTarget);
        Mock.Get(primary).Verify(t => t.Dispose(), Times.Never);
    }

    [Theory]
    [InlineData("pause")]
    [InlineData("restore")]
    [InlineData("load")]
    public void X2StagePresentationDropsThePendingSurfaceOnTransition(string transition)
    {
        using var stage = new PackagedStage(true);
        var game = stage.Game;
        stage.LoadX2(3, 1);
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        var owner = new Admission();
        var primary = game.PrepareX2StagePresentation(owner);
        owner.TaskCounter = 255;
        Assert.Same(primary, game.PrepareX2StagePresentation(owner));
        Assert.NotSame(primary.RenderTarget, pass.StageTarget);

        switch (transition)
        {
            case "pause":
                game.PauseGame();
                game.ContinueGame();
                break;
            case "restore":
                var host = (IDemoStateHost)game;
                // The mock host exists only in memory.
                Assembly? ResolveHost(object? _, ResolveEventArgs e) =>
                    e.Name == game.GetType().Assembly.FullName ? game.GetType().Assembly : null;
                AppDomain.CurrentDomain.AssemblyResolve += ResolveHost;
                try { host.RestoreDemoState(host.CaptureDemoState()); }
                finally { AppDomain.CurrentDomain.AssemblyResolve -= ResolveHost; }
                break;
            case "load":
                game.LoadLevel(3, 0);
                break;
        }
        Assert.Same(primary.RenderTarget, pass.StageTarget);
        owner.TaskCounter = 0;
        Assert.Same(primary, game.PrepareX2StagePresentation(owner));
        Assert.Same(primary.RenderTarget, pass.StageTarget);
    }
}
