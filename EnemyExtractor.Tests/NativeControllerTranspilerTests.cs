using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class NativeControllerTranspilerTests
{
    private static (RomImage Rom, NativeControllerRecipe Recipe) Fixture(byte[] code, int[]? calls = null)
    {
        var bytes = new byte[0x8000];
        code.CopyTo(bytes, 0);
        var rom = new RomImage(bytes, RomImage.Profiles[0]);
        return (rom, new(rom.Sha1, "Tests.Generated", "Control", 0x86,
            [new("Step", 0x808000)], [new(0x808000, code.Length)], [], calls ?? []));
    }

    [Fact]
    public void EmitsWidthsBranchTargetsOriginalBytesAndSourceIdentity()
    {
        var (rom, recipe) = Fixture(Convert.FromHexString("C220A98000E220F002A90160"));
        string code = NativeControllerTranspiler.Generate(rom, recipe);
        Assert.Contains("s.Load(0x80);", code);
        Assert.Contains("s.SetWidths(0x20, false)", code);
        Assert.Contains("if (s.Zero) goto L80800B", code);
        Assert.Contains("// A9 80 00  LDA #$0080", code);
        Assert.Contains(rom.Sha1, code);
        Assert.Contains("instruction budget exceeded", code);
        Assert.DoesNotContain(code.Split('\n'), line => line.EndsWith(' ') || line.EndsWith('\t'));
    }

    [Theory]
    [InlineData("EA60")] // NOP is not part of the reviewed initial subset.
    [InlineData("280060")] // Unknown restored widths.
    [InlineData("FC008060")] // Computed call extent must be reviewed separately.
    [InlineData("2200808160")] // Undeclared shared service.
    [InlineData("C20860")] // Decimal/other status changes are not supported.
    [InlineData("C22060")] // Native entry contract must be restored on exit.
    [InlineData("800160")] // Flow leaves the reviewed span.
    public void RejectsUnsupportedInstructionsServicesAndEscapingFlow(string hex)
    {
        var (rom, recipe) = Fixture(Convert.FromHexString(hex));
        Assert.Throws<InvalidDataException>(() => NativeControllerTranspiler.Generate(rom, recipe));
    }

    [Fact]
    public void DeclaredCallIsAnExplicitHostBoundary()
    {
        var (rom, recipe) = Fixture(Convert.FromHexString("2200808160"), [0x818000]);
        Assert.Contains("s.Invoke(host, 0x818000)", NativeControllerTranspiler.Generate(rom, recipe));
    }

    [Fact]
    public void RejectsRomRevisionMismatchBeforeWritingSource()
    {
        var (rom, recipe) = Fixture([0x60]);
        Assert.Throws<InvalidDataException>(() => NativeControllerTranspiler.Generate(rom, recipe with { RomSha1 = new('0', 40) }));
    }

    [Fact]
    public void RefusesConflictingWidthsAtTheSameAddress()
    {
        var (rom, recipe) = Fixture(Convert.FromHexString("F002C220A9000060"));
        Assert.Throws<InvalidDataException>(() => NativeControllerTranspiler.Generate(rom, recipe));
    }

    [Fact]
    public void RejectsIncompleteRecipeDocumentsBeforeEmittingCode()
    {
        var (rom, recipe) = Fixture([0x60]);
        Assert.Throws<InvalidDataException>(() => NativeControllerTranspiler.Generate(rom, recipe with { Calls = null! }));
        Assert.Throws<InvalidDataException>(() => NativeControllerTranspiler.Generate(rom, recipe with { Namespace = null! }));
        Assert.Throws<InvalidDataException>(() => NativeControllerTranspiler.Generate(rom, recipe with { Code = [null!] }));
    }
}
