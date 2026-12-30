using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2AirShotArmorTests
{
    [Fact]
    public void BothAirborneFollowUpsRetainTheX2ShadowsAndWhitesInTheTigerStage()
    {
        using var stage = new PackagedStage(true, keepFrames: true) { ProfileOverride = PlayerProfile.X2 };
        stage.LoadX3(8, 1);
        var game = stage.Game;
        var equipment = ArmorLoadout.FromParts(ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Legs | ArmorParts.Body,
            OriginalGame.X2);
        game.EquipArmor(equipment);
        var palette = game.GetPaletteByName(game.NormalPlayerPalette);
        Assert.Equal(new Color(112, 32, 8, 255), palette.GetColor(1));
        Assert.Equal(new Color(240, 240, 240, 255), palette.GetColor(13));

        string root = NativeLevelAnimationTests.Root;
        using var atlas = File.OpenRead(Path.Combine(root, "XSharp", "Assets", "Sprites", "X", "X.png"));
        var pixels = RgbSheetReader.ReadRgba(atlas, 1420, 3294);
        using var programs = File.OpenRead(Path.Combine(root, "XSharp.Assets.X2", "Capsules", "ArmorCapsulePalettesX2.json"));
        var colors = X2CapsulePalettes.Read(programs).Programs.Single(p => p.Resource == 0x100).Writes.Single().Colors;

        using var native = File.OpenRead(Path.Combine(root, "XSharp", "Assets", "Sprites", "X", "X2NativeArmorPoses.png"));
        var indexed = RgbSheetReader.ReadRgba(native, 1088, 320);
        Assert.True(game.TryGetNativePlayerArmorLayers(new(OriginalGame.X2, false, 94), equipment, out var first));
        foreach (var layer in new[] { first.Base, first.Body, first.Legs, first.Arms }) CheckNative(layer);

        void CheckNative(SpriteSheet.Frame layer)
        {
            var actual = Assert.IsType<LevelReaderTests.MemoryTexture>(layer.Texture);
            Assert.Equal((64, 64, Format.L8), (actual.Width, actual.Height, actual.Format));
            int left = (int)layer.SourceBox.Left, top = (int)layer.SourceBox.Top;
            for (int y = 0; y < actual.Height; ++y)
            for (int x = 0; x < actual.Width; ++x)
            {
                int p = 4 * (1088 * (top + y) + left + x);
                int index = actual.Bytes[y * actual.Pitch + x];
                if (indexed[p + 3] == 0) Assert.Equal(0, index);
                else Assert.Equal(new Color(indexed[p], indexed[p + 1], indexed[p + 2], indexed[p + 3]), Player.PALETTE[index]);
            }
        }

        foreach (bool buffered in new[] { false, true })
        {
            var control = new X2ArmFiringControl();
            control.Begin(true, true, buffered);
            Assert.Equal(buffered ? 0xA3B4 : 0xA3C8, control.Snapshot.Script);
            Assert.True(control.Step(false, false, false).DeferredMotion);
            int brown = 0, white = 0, emissions = 0;
            byte previous = 0;
            for (int tick = 0; tick <= 21; ++tick)
            {
                byte image = control.Image;
                Assert.Equal(tick < 2 ? 95 : tick < 7 ? 96 : tick < 9 ? 97 : 98, image);
                if (image != previous)
                {
                    previous = image;
                    var pose = new NativeArmorPose(OriginalGame.X2, false, image);
                    Assert.True(game.TryGetNativePlayerArmorLayers(pose, equipment, out var layers));
                    // The arm is already indexed. The other three pieces come from X.png.
                    CheckNative(layers.Arms);
                    Assert.True(game.TryGetNativePlayerArmorLayers(pose with { Game = OriginalGame.X3 },
                        equipment.With(ArmorParts.Arms, new(OriginalGame.X3)), out var mixed));
                    Assert.Equal(layers.Base.SourceBox, mixed.Base.SourceBox);
                    Assert.NotSame(layers.Arms.Texture, mixed.Arms.Texture);
                    CheckLayer(layers.Base);
                    CheckLayer(layers.Body);
                    CheckLayer(layers.Legs);
                }
                var result = control.Step(false, false, false);
                Assert.Equal(tick == 7 ? 2 : 0, result.Emit);
                Assert.Equal(tick == 21, result.Finished);
                if (result.Emit != 0) emissions++;
            }
            Assert.Equal((180, 230, 1), (brown, white, emissions));

            void CheckLayer(SpriteSheet.Frame layer)
            {
                var actual = Assert.IsType<LevelReaderTests.MemoryTexture>(layer.Texture);
                Assert.Equal(Format.L8, actual.Format);
                int left = (int)layer.SourceBox.Left, top = (int)layer.SourceBox.Top;
                for (int y = 0; y < actual.Height; ++y)
                for (int x = 0; x < actual.Width; ++x)
                {
                    int p = 4 * (1420 * (top + y) + left + x);
                    int index = actual.Bytes[y * actual.Pitch + x];
                    if (pixels[p + 3] == 0)
                    {
                        Assert.Equal(0, index);
                        continue;
                    }
                    int snes = (pixels[p] >> 3) | (pixels[p + 1] >> 3) << 5 | (pixels[p + 2] >> 3) << 10;
                    if (snes == 0x048E) brown++;
                    if (snes == 0x739C)
                    {
                        white++;
                        snes = 0x7BDE;
                    }
                    Assert.InRange(index, 1, 15);
                    Assert.Equal(snes, colors[index]);
                }
            }
        }
    }
}
