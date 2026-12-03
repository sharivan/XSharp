using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public sealed class ConfigurableCapsuleTests
{
    [Theory]
    [InlineData(OriginalGame.X1, ArmorParts.Body, false)]
    [InlineData(OriginalGame.X3, ArmorParts.Legs, false)]
    [InlineData(OriginalGame.X3, ArmorParts.Arms, true)]
    public void OneEntityExposesProfileRewardAndOutputsWithoutOptionalAssetGraphLeakage(OriginalGame game, ArmorParts part, bool enhanced)
    {
        var capsule = new ArmorCapsule { Game = game, Part = part, Enhanced = enhanced };
        Assert.Equal((game, part, enhanced), (capsule.Game, capsule.Part, capsule.Enhanced));
        var schema = EntitySchema.Describe("func_capsule", typeof(ArmorCapsule));
        foreach (string property in new[] { "Game", "Part", "Enhanced", "HyperChip", "DialogueMessage", "GrantUpgrade" })
            Assert.Contains(schema.Properties, p => p.Name == property);
        Assert.Contains(schema.Outputs, o => o.Name == "OnUpgradeGranted");
        Assert.Contains(schema.Outputs, o => o.Name == "OnAcquisitionFinished");
        Assert.Empty(EntityAssetDependencies.For(typeof(ArmorCapsule)));
    }
}
