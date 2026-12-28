using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("custom", false)] [InlineData("x1", false)] [InlineData("x1-strict", true)]
    [InlineData("x2", false)] [InlineData("x3", false)]
    public void PenguinBootsPresenceRequiresTheStrictPlayerWithoutDash(string profile, bool present)
    {
        typeof(XSharp.Engine.BaseEngine).GetProperty(nameof(XSharp.Engine.BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("capsule", new LevelDefinition("test", () => new MemoryStream())));
        engine.PlayerProfile = PlayerProfile.FromName(profile);
        var capsule = new ArmorCapsule { Game = OriginalGame.X1, Part = ArmorParts.Legs, RequireStrictX1Dash = true };
        Assert.Equal(present, capsule.PlayerMeetsPresenceRequirement);
        Assert.False(capsule.CanRestoreX1Body(released: true));
        if (present)
        {
            engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X1));
            Assert.False(capsule.PlayerMeetsPresenceRequirement);
            Assert.True(capsule.CanRestoreX1Body(released: true));
            engine.EquipArmor(ArmorLoadout.Empty);
            Assert.True(capsule.PlayerMeetsPresenceRequirement);
        }
        capsule.RequireStrictX1Dash = false;
        Assert.True(capsule.PlayerMeetsPresenceRequirement); // Authored capsules remain configurable.
    }
}
