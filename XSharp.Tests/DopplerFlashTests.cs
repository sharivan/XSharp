using Moq;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class DopplerFlashTests
{
    private sealed class MemoryPalette : Palette
    {
        private readonly Color[] data = new Color[256];
        public MemoryPalette(Color value)
        {
            Texture = Mock.Of<ITexture>(t => t.Width == 256 && t.Height == 1);
            Array.Fill(data, value);
            Count = data.Length;
        }
        public override int LookupColor(Color color, int start, int count) => Array.IndexOf(data, color, start, count);
        public override Color GetColor(int index) => data[index];
        public override void SetColor(ITexture palette, int index, Color color)
        {
            data[index] = color;
            ContentRevision++;
        }
        protected override void SerializeContent(ISerializer serializer) => throw new NotSupportedException();
    }

    [Fact]
    public void OnlyTheLastThreeBackgroundPalettesRiseFromBlack()
    {
        var original = new Color(8, 128, 248, 255);
        var source = new MemoryPalette(original);
        var pass = new BaseEngine.HighwayPalette(new MemoryPalette(default), whiteStart: 16);
        var first = pass.ApplyFlash(source, new(0, StagePaletteDirection.FromBlack));
        Assert.Equal(new Color(0, 0, 0, 255), first.GetColor(80));
        var next = pass.ApplyFlash(source, new(2, StagePaletteDirection.FromBlack));
        Assert.Equal(new Color(8, 16, 16, 255), next.GetColor(127));
        Assert.Equal(original, next.GetColor(79));
        Assert.Equal(original, next.GetColor(128));
        Assert.Equal(original, source.GetColor(80));
        Assert.Equal(original, source.GetColor(127));
    }

    [Fact]
    public void ReturningFromWhiteClampsEachComponentAtItsOwnTarget()
    {
        var original = new Color(8, 128, 248, 255);
        var source = new MemoryPalette(original);
        var pass = new BaseEngine.HighwayPalette(new MemoryPalette(default), whiteStart: 0);
        var next = pass.ApplyFlash(source, new(1, StagePaletteDirection.FromWhite));
        Assert.Equal(new Color(240, 240, 248, 255), next.GetColor(1));
        Assert.Equal(original, source.GetColor(1));
        Assert.Equal(original, next.GetColor(16));
    }

    [Fact]
    public void SwitchingDirectionWithTheSameStepInvalidatesWithoutChangingTheAsset()
    {
        var source = new MemoryPalette(new Color(8, 128, 248, 255));
        var pass = new BaseEngine.HighwayPalette(new MemoryPalette(default), whiteStart: 0);
        var dark = new StagePaletteFlashStep(2, StagePaletteDirection.FromBlack);
        var white = new StagePaletteFlashStep(2, StagePaletteDirection.FromWhite);
        Assert.True(dark.IncludesObject(4));
        Assert.False(dark.IncludesObject(5));
        Assert.True(white.IncludesObject(4));
        Assert.True(white.IncludesObject(5));
        Assert.False(white.IncludesObject(3));
        Assert.False(white.IncludesObject(null));
        Assert.Equal(new Color(24, 144, 248, 255), pass.Apply(source, 2).GetColor(1));
        Assert.Equal(new Color(8, 16, 16, 255), pass.ApplyFlash(source, dark).GetColor(1));
        Assert.Equal(new Color(232, 232, 248, 255), pass.ApplyFlash(source, white).GetColor(1));
        var transparent = new Color(128, 32, 24, 0);
        source.SetColor(source.Texture, 1, transparent);
        Assert.Equal(transparent, pass.ApplyFlash(source, white).GetColor(1));
        Assert.Equal(transparent, pass.ApplyFlash(source, dark).GetColor(1));
        Assert.Equal(16, StagePaletteFlash.FromBlackDistance(source, 1, 1));
        Assert.Equal(28, StagePaletteFlash.Distance(source, 1, 1));
        Assert.Equal(31, StagePaletteFlash.FromBlackDistance(source, 0, 16));
        Assert.Equal(30, StagePaletteFlash.Distance(source, 0, 16));
        Assert.Same(source, pass.ApplyFlash(source, white with { Steps = 31 }));
        Assert.Same(source, pass.ApplyFlash(source, dark with { Steps = 31 }));
        Assert.Same(source, pass.Apply(source, 0));
    }

    [Fact]
    public void BlackCanBeRestrictedToObj4WhenThereWasNoBackgroundPreparation()
    {
        var original = new Color(248, 128, 8, 255);
        var source = new MemoryPalette(original);
        var step = new StagePaletteFlashStep(0, StagePaletteDirection.FromBlack, Background: false);
        var tile = new BaseEngine.HighwayPalette(new MemoryPalette(default), whiteStart: 16);
        var obj = new BaseEngine.HighwayPalette(new MemoryPalette(default), whiteStart: 0);
        Assert.True(step.Active);
        Assert.Same(source, tile.ApplyFlash(source, step));
        Assert.Equal(new Color(0, 0, 0, 255), obj.ApplyFlash(source, step).GetColor(15));
        Assert.Equal(original, source.GetColor(15));
    }

    [Fact]
    public void TheFinalBlackoutIncludesTheBackdropButTheRevealPreservesBgZero()
    {
        var original = new Color(8, 128, 248, 255);
        var source = new MemoryPalette(original);
        var pass = new BaseEngine.HighwayPalette(new MemoryPalette(default), whiteStart: 16);
        var darken = new StagePaletteFlashStep(2, StagePaletteDirection.ToBlack);
        var reveal = new StagePaletteFlashStep(2, StagePaletteDirection.FromBlackStage);
        var next = pass.ApplyFlash(source, darken);
        foreach (int index in new[] { 0, 15, 16, 79, 80, 127 })
            Assert.Equal(new Color(0, 112, 232, 255), next.GetColor(index));
        Assert.Equal(original, next.GetColor(128));
        Assert.False(darken.IncludesObject(4));
        Assert.False(darken.IncludesObject(5));
        Assert.False((darken with { Steps = 0 }).Active);
        Assert.True((darken with { Steps = 31 }).Active);
        next = pass.ApplyFlash(source, reveal);
        foreach (int index in new[] { 16, 79, 80, 127 })
            Assert.Equal(new Color(8, 16, 16, 255), next.GetColor(index));
        Assert.Equal(original, next.GetColor(0));
        Assert.Equal(original, next.GetColor(15));
        Assert.Equal(original, next.GetColor(128));
        Assert.Equal(original, source.GetColor(127));
        Assert.True(reveal.IncludesObject(4));
        Assert.True(reveal.IncludesObject(5));
        Assert.True((reveal with { Steps = 0 }).Active);
        Assert.False((reveal with { Steps = 31 }).Active);
        Assert.Equal((0, 1, 2), ((int)StagePaletteDirection.ToWhite, (int)StagePaletteDirection.FromBlack,
            (int)StagePaletteDirection.FromWhite));
    }
}
