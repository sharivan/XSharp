using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("buster.json", false, 20, 80)]
    [InlineData("buster-strict.json", true, 30, 100)]
    public void X1BusterAssetsSelectTheSamePolicyAsTheirBuiltInProfiles(string file, bool strict, int semi, int full)
    {
        engine.RegisterAssetAssembly(typeof(X1BusterChargeTests).Assembly);
        var loaded = Assert.IsAssignableFrom<MegaManXBusterProfile>(engine.LoadBusterProfileAsset("Profiles/Tests/X1/" + file));
        Assert.Equal(strict, loaded.UseOriginalChargeRules);
        Assert.Equal(semi, loaded.MinimumChargeFrames);
        Assert.Equal(full, loaded.FullChargeFrames);
        Assert.Equal(strict ? BusterProfile.X1Strict : BusterProfile.X1, loaded);
    }
}
