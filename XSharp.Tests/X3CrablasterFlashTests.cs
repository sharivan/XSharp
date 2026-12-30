using XSharp.Engine;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // $07:B733 and $07:B73F both skip $07:B743. Only the ordinary
    // surviving hit clears the palette bits for the current submission.
    [Theory]
    [InlineData(1, 0, 0, 6)]
    [InlineData(2, 0, 0, 6)]
    [InlineData(3, 1, 8, 6)]
    [InlineData(6, 4, 8, 6)]
    [InlineData(7, 5, 4, 0)]
    [InlineData(12, 10, 4, 0)]
    public void CrablasterKeepsItsColorsOnShellBreakAndDefeat(int hp, int left, int action, int palette)
    {
        var (actor, drill) = PrepareCrablasterContact(false);
        actor.Health = hp;
        var normal = actor.PaletteName;
        drill.Hit(actor);
        Assert.Equal((FixedSingle)left, actor.Health);
        Assert.Equal((byte)palette, actor.OriginalObjectPalette);
        Assert.Equal(palette == 0 ? "flashingPalette" : normal, actor.PaletteName);
        Assert.Equal(action, actor.ActionCode);
        if (palette != 0) return;
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        Assert.Equal(normal, actor.PaletteName);
    }

    [Fact]
    public void CrablasterFlashesBelowFiveWhenTheShellIsAlreadyGone()
    {
        var (actor, drill) = PrepareCrablasterContact(false);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        actor.Health = 6;
        drill.Hit(actor);
        for (int i = 0; i < 2; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.True(actor.ShellBroken);
        drill.Hurt(actor, 2);
        Assert.Equal((FixedSingle)2, actor.Health);
        Assert.Equal((byte)0, actor.OriginalObjectPalette);
        Assert.Equal("flashingPalette", actor.PaletteName);
    }

    [Fact]
    public void CrablasterQuietRetirementReportsTheNonzeroAction()
    {
        PrepareCrablasterHost();
        engine.Camera.Size = (256, 224);
        var actor = SpawnCrablaster((160, 96));
        engine.Camera.LeftTop = (0, 129);
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        Assert.True(actor.Retiring);
        Assert.Equal(2, actor.ActionCode);
        Assert.Equal((byte)6, actor.OriginalObjectPalette);
    }
}
