using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class X2CapsuleArtTests
{
    [Theory]
    [InlineData(0)] [InlineData(2)]
    public void AnotherGameCannotCreateOrReplaceX2CapsuleAssets(int profile)
    {
        var rom = new RomImage(new byte[0x10000], RomImage.Profiles[profile]);
        string output = Path.Combine(Path.GetTempPath(), "xsharp-wrong-capsule-" + Guid.NewGuid().ToString("N"));
        Assert.Throws<InvalidDataException>(() => X2CapsuleArtExporter.Export(rom, output));
        Assert.False(Directory.Exists(output));
    }
}
