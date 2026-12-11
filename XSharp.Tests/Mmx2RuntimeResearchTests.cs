using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed class Mmx2RuntimeResearchTests
{
    [Fact]
    public void ExposesUniqueRevisionPinnedSymbolsWithoutOpeningARomOrDevice()
    {
        var symbols = Mmx2RuntimeResearch.GetSymbols(Mmx2RuntimeResearch.RomSha256.ToLowerInvariant());
        Assert.Equal(symbols.Count, symbols.Select(s => s.Name).Distinct().Count());
        Assert.Equal(0x7E09D6u, symbols.Single(s => s.Name == "Rng.Seed").Address);
        Assert.Equal(0x08CB42u, symbols.Single(s => s.Name == "Rng.Advance").Address);
        Assert.Equal("s16le-positive-up", symbols.Single(s => s.Name == "Player.VelocityY").Encoding);
        Assert.Equal(3, symbols.Single(s => s.Name == "Player.PositionX").Bytes);
        Assert.Equal(0x7E1E66u, symbols.Single(s => s.Name == "Camera.EffectiveMinX").Address);
        Assert.Equal(0x7E1E6Eu, symbols.Single(s => s.Name == "Camera.RequestedMinX").Address);
        Assert.Equal(0x7E0A03u, symbols.Single(s => s.Name == "Player.ResolvedContacts").Address);
        Assert.Equal(0x7E0A36u, symbols.Single(s => s.Name == "Player.PreviousContacts").Address);
        Assert.Equal(0x08BA14u, symbols.Single(s => s.Name == "Player.DashJumpRequest").Address);
        Assert.Equal(0x08CDE2u, symbols.Single(s => s.Name == "Collision.WorldFloorProbes").Address);
        Assert.Equal(0x7E0A07u, symbols.Single(s => s.Name == "Player.FloorProbeExtensionInhibit").Address);
        Assert.Equal(0x7E1F2Eu, symbols.Single(s => s.Name == "Collision.PlayerPhaseFlag").Address);
        Assert.Equal(0x08BA57u, symbols.Single(s => s.Name == "Player.WallSlideRequest").Address);
        Assert.Equal(0x7E0A27u, symbols.Single(s => s.Name == "Player.IdleResumeOrWallKickDirection").Address);
        Assert.Equal(0x7E1E62u, symbols.Single(s => s.Name == "Camera.BoundaryTransitionStep").Address);
        Assert.Equal(0x7E1E64u, symbols.Single(s => s.Name == "Camera.FollowMovementCap").Address);
        Assert.Equal(0x00E166u, symbols.Single(s => s.Name == "Camera.AdvanceRequestedLimits").Address);
        Assert.Equal(0x01F1BBu, symbols.Single(s => s.Name == "Palette.Actor").Address);
        Assert.Equal(0x08C92Bu, symbols.Single(s => s.Name == "Palette.Advance").Address);
        Assert.Equal(0x03EA4Bu, symbols.Single(s => s.Name == "Stage.GatorPresentation").Address);
        Assert.Equal(0x03F55Du, symbols.Single(s => s.Name == "Stage.Stage07OverlayController").Address);
        Assert.Equal(0x05833Bu, symbols.Single(s => s.Name == "Stage.Stage07OverlayPaletteProgram").Address);
        Assert.Equal(0x7E1F38u, symbols.Single(s => s.Name == "Graphics.QueuedWorkCounter").Address);
        Assert.All(symbols.Where(s => s.Kind == "Ram"), s => Assert.InRange(s.Address, 0x7E0000u, 0x7E1FFFu));
    }

    [Theory]
    [InlineData("")]
    [InlineData("mmx2-us-1.0")]
    [InlineData("BDF02761180720AB88DEEB5AD0DE162019FDBF54D87DFDAEF569337B9CBD415A")]
    public void RejectsUnverifiedRevisions(string hash)
    {
        Assert.Throws<ArgumentException>(() => Mmx2RuntimeResearch.GetSymbols(hash));
    }
}
