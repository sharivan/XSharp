using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class PaletteEffectProbe : Entity, IPlayerPaletteEffect
    {
        public string? Selected { get; set; }
        public string GetPlayerPaletteName(Player player) => Selected!;
        protected override XSharp.Math.Fixed.Geometry.Box GetHitbox() => XSharp.Math.Fixed.Geometry.Box.EMPTY_BOX;
    }

    [Fact]
    public void LastLivePaletteProviderWinsWithoutChangingTheUnderlyingEquipmentPalette()
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteEffectProbe).AssemblyQualifiedName!] =
            new(typeof(PaletteEffectProbe)) { Called = true };
        var player = Target(); player.PaletteName = "equipment";
        PaletteEffectProbe Spawn(string? palette)
        {
            var actor = engine.Entities.Create<PaletteEffectProbe>().Target;
            actor.Selected = palette; actor.Spawn(); actor.NotifySpawn(); actor.PostSpawn(); return actor;
        }
        var first = Spawn("scene1"); var second = Spawn("scene2"); var empty = Spawn(null);
        Assert.Equal("scene2", engine.GetPlayerPaletteEffect(player));
        Assert.Equal("equipment", player.PaletteName);
        second.Kill(); Assert.Equal("scene1", engine.GetPlayerPaletteEffect(player));
        first.Alive = false; Assert.Null(engine.GetPlayerPaletteEffect(player));
        Assert.Equal("equipment", player.PaletteName);
    }
}
