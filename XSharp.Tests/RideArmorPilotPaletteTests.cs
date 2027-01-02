using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class PilotPaletteSheet : SpriteSheet
    {
        public List<Palette> Bindings { get; } = [];

        public override Frame AddFrame(Box box, Box hitbox)
        {
            var frame = CreateFrame(frames.Count, box, hitbox, null!, false);
            Bindings.Add(CurrentPalette);
            frames.Add(frame);
            return frame;
        }
    }

    [Fact]
    public void OnlyX2RideArmorPilotEquipmentUsesTheExtraIndexWhileCroppingAllArmorPoses()
    {
        using var normal = new AnimationPalette("x1NormalPalette");
        using var target = new AnimationPalette("private");
        normal.SetColors(0, Player.PALETTE);
        Mock.Get(engine).Protected().Setup<Palette>("CreatePalette", ItExpr.IsAny<ITexture>(), -1,
            ItExpr.IsAny<string>(), 17).Returns(target);
        using var sheet = new PilotPaletteSheet { CurrentPalette = normal };
        engine.BuildNativePlayerArmorGraphics(sheet);
        Assert.Same(normal, sheet.CurrentPalette);
        Assert.Equal(18, sheet.Bindings.Count(p => p == target));
        Assert.All(sheet.Bindings, p => Assert.True(p == normal || p == target));
        foreach (var cell in Enum.GetValues<PilotCell>())
        {
            Assert.True(engine.TryGetRideArmorPilotLayers(cell, ArmorLoadout.Empty, out var blue));
            Assert.Same(normal, sheet.Bindings[blue.Base.Index]);
            foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
            {
                var armor = new ArmorLoadout { Helmet = new(game), Arms = new(game), Body = new(game) };
                Assert.True(engine.TryGetRideArmorPilotLayers(cell, armor, out var layers));
                foreach (var frame in new[] { layers.Base, layers.Arms, layers.Body })
                    Assert.Same(game == OriginalGame.X2 ? target : normal, sheet.Bindings[frame.Index]);
            }
        }
    }

    [Fact]
    public void X2RideArmorPilotKeepsItsNativeBrownAlongsideBothAtlasWhitesWithoutChangingTheSharedPalette()
    {
        using var data = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules/ArmorCapsulePalettesX2.json"));
        var row = X2CapsulePalettes.Read(data).Programs.Single(p => p.Resource == 0x100).Writes.Single();
        Assert.Equal(0x05B100, row.SourceAddress);
        Assert.Equal(0x90, row.Destination);
        int word = row.Colors[1];
        var brown = new Color((word & 31) << 3, (word >> 5 & 31) << 3, (word >> 10 & 31) << 3, 255);
        Assert.Equal(new Color(112, 32, 8, 255), brown);

        using var normal = new AnimationPalette("x1NormalPalette");
        using var effect = new AnimationPalette("player effect");
        using var target = new AnimationPalette("private");
        normal.SetColors(0, Player.PALETTE);
        var projection = new BaseEngine.RideArmorPilotPalette(target, normal);
        Assert.Same(target, projection.Apply(normal));
        Assert.Equal(Player.PALETTE.Take(16), target.Pixels.Take(16));
        Assert.Equal(new Color(224, 224, 224, 255), target.GetColor(1));
        Assert.Equal(new Color(240, 240, 240, 255), target.GetColor(13));
        Assert.Equal(brown, target.GetColor(16));
        Assert.Equal(Color.Transparent, normal.GetColor(16));
        Assert.Equal(Color.Transparent, Player.PALETTE[16]);

        Assert.Same(target, projection.Apply(normal, rabbitHighlights: true));
        Assert.Equal(normal.GetColor(13), target.GetColor(1));
        Assert.Equal(brown, target.GetColor(16));
        Assert.Same(target, projection.Apply(normal));
        Assert.Equal(normal.GetColor(1), target.GetColor(1));

        // A flash replaces the same source OBJ color. Returning to normal
        // must restore the extra brown without keeping the flash's highlights.
        effect.SetColors(0, Player.PALETTE);
        effect.Pixels[1] = new Color(216, 248, 248, 255);
        effect.Pixels[5] = new Color(104, 176, 112, 255);
        Assert.Same(target, projection.Apply(effect));
        Assert.Equal(effect.Pixels.Take(16), target.Pixels.Take(16));
        Assert.Equal(effect.GetColor(1), target.GetColor(16));
        Assert.Same(target, projection.Apply(normal));
        Assert.Equal(brown, target.GetColor(16));
        Assert.Equal(Player.PALETTE.Take(16), target.Pixels.Take(16));
        Assert.Equal(Player.PALETTE, normal.Pixels.Take(Player.PALETTE.Length));
    }
}
