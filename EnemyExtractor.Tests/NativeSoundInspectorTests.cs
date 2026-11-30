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
        Assert.Equal(0x808002, call.Address);
        Assert.Equal(target, call.Target);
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

    [Theory]
    [InlineData(0, 0x80F793, "A93322A2888060")]
    [InlineData(1, 0x80FA37, "A92E221E850060")]
    [InlineData(2, 0x80F8D8, "A942222B800160")]
    public void SameIdInEnemyAndProjectilePoolsResolvesIndependentHandlers(int game, int table, string code)
    {
        byte[] data = new byte[0x80000];
        int Offset(int address) => ((address >> 16) & 127) * 32768 + (address & 32767);
        void Pointer(int address, ushort value) => System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(Offset(address)), value);
        Pointer(table + 0x17 * 2, 0x9000);
        Pointer(RomImage.Profiles[game].Logic + 0x17 * 2, 0x9010);
        Convert.FromHexString("2200808160").CopyTo(data, Offset(0x809000));
        Convert.FromHexString("2210808160").CopyTo(data, Offset(0x809010));
        Convert.FromHexString(code).CopyTo(data, Offset(0x818000));
        data[Offset(0x818010)] = 0x6B;
        var rom = new RomImage(data, RomImage.Profiles[game]);
        var projectile = NativeSoundInspector.InspectEnemyProjectile(rom, 0x17);
        var enemy = NativeSoundInspector.InspectObject(rom, 0x17);
        Assert.Equal("enemy-projectile", projectile.Pool);
        Assert.Equal(table, projectile.PointerTable);
        Assert.Equal(0x809000, projectile.Trampoline);
        Assert.Equal(0x818000, projectile.Entry);
        Assert.Equal(Convert.ToByte(code.Substring(2, 2), 16), Assert.Single(projectile.Code!.Calls).AdjacentConstant);
        Assert.Equal("enemy", enemy.Pool);
        Assert.Equal(0x818010, enemy.Entry);
        Assert.Empty(enemy.Code!.Calls);
        Assert.Null(enemy.Diagnostic);
        Assert.Null(projectile.Diagnostic);
    }

    [Theory]
    [InlineData("6B", false)]
    [InlineData("5C008081", true)]
    [InlineData("2200807E", true)]
    public void ProjectileReturnAndInvalidTrampolinesRetainPoolAndDiagnostic(string trampoline, bool invalid)
    {
        byte[] data = new byte[0x80000];
        data[0x7793] = 0;
        data[0x7794] = 0x90; // X1 projectile 00, valid local alias slot.
        Convert.FromHexString(trampoline).CopyTo(data, 0x1000);
        var result = NativeSoundInspector.InspectEnemyProjectile(new(data, RomImage.Profiles[0]), 0);
        Assert.Equal("enemy-projectile", result.Pool);
        Assert.Equal(0x80F793, result.PointerTable);
        Assert.Null(result.Entry);
        Assert.Null(result.Code);
        Assert.NotNull(result.Diagnostic);
        if (!invalid)
            Assert.Contains("shared/body helpers still require separate review", result.Diagnostic);
        else
            Assert.DoesNotContain("Immediate-return", result.Diagnostic);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0x33)]
    public void ProjectileIdsCannotReadPastTheReviewedPointerTable(int id)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NativeSoundInspector.InspectEnemyProjectile(Fixture("60"), id));
    }
}
