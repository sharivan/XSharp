using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class NativeSoundInspectorTests
{
    private static RomImage Fixture(string hex, int game = 0)
    {
        byte[] data = new byte[0x80000];
        Convert.FromHexString(hex).CopyTo(data, 0);
        return new(data, RomImage.Profiles[game]);
    }

    [Theory]
    [InlineData(0, "A93822A2888060", 0x8088A2)]
    [InlineData(1, "A92E221E850060", 0x00851E)]
    [InlineData(2, "A942222B800160", 0x01802B)]
    public void IdentifiesEachGamesQueueAndPreservesTheOriginalInstructionContext(int game, string hex, int target)
    {
        var rom = Fixture(hex, game);
        var result = NativeSoundInspector.InspectEntry(rom, 0x808000);
        var call = Assert.Single(result.Calls);
        Assert.Equal(0x808002, call.Address); Assert.Equal(target, call.Target);
        Assert.Equal(Convert.ToByte(hex.Substring(2, 2), 16), call.AdjacentConstant);
        Assert.Contains(call.Context, instruction => instruction.Address == 0x808000 && instruction.Mnemonic == "LDA");
        Assert.Equal(rom.Sha1, result.RomSha1);
    }

    [Fact]
    public void DynamicAccumulatorAndOtherGamesQueuesAreNotAssignedConstantCommands()
    {
        var result = NativeSoundInspector.InspectEntry(Fixture("A50B22A28880A913221E850060"), 0x808000);
        var call = Assert.Single(result.Calls);
        Assert.Null(call.AdjacentConstant);
    }

    [Fact]
    public void ModeChangesRetainWideLoadsWithoutTruncatingThemToSoundIds()
    {
        var result = NativeSoundInspector.InspectEntry(Fixture("C220A9341222A28880E220A9555CCD8880"), 0x808000);
        Assert.Equal(2, result.Calls.Count);
        Assert.Null(result.Calls[0].AdjacentConstant);
        Assert.Equal(0x55, result.Calls[1].AdjacentConstant);
    }

    [Fact]
    public void UnsupportedComputedFlowRetainsDiagnosticsRatherThanClaimingSilence()
    {
        var result = NativeSoundInspector.InspectEntry(Fixture("DC0080"), 0x808000);
        Assert.Empty(result.Calls);
        Assert.NotEmpty(result.Diagnostics);
    }

    [Fact]
    public void InvalidObjectIdsAreRejectedBeforeReadingATable()
    {
        var rom = Fixture("60");
        Assert.Throws<ArgumentOutOfRangeException>(() => NativeSoundInspector.InspectObject(rom, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => NativeSoundInspector.InspectObject(rom, 0x6B));
    }
}
