using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2WeaponHudResetTests
{
    [Theory]
    [InlineData(OriginalGame.X1, "homing_torpedo")]
    [InlineData(OriginalGame.X2, "spin_wheel")]
    [InlineData(OriginalGame.X3, "triad_thunder")]
    public void ASelectedWeaponUsesTheReplacementTextureOnTheFirstDrawAfterReset(OriginalGame source, string id)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        switch (source)
        {
            case OriginalGame.X1: stage.LoadX1(8, 1); break;
            case OriginalGame.X2: stage.LoadX2(4, 1); break;
            case OriginalGame.X3: stage.LoadX3(1, 0); break;
        }
        var game = stage.Game;
        for (int i = 0; i < 330; i++) stage.Tick();
        game.TryUnlockWeapon(id);
        Assert.True(game.TrySelectWeapon(id));
        stage.Tick();
        var weapon = game.SelectedSpecialWeapon;
        var before = game.WeaponHudIcon(weapon);
        Assert.NotNull(before);
        Assert.NotNull(before.Texture);
        var oldMeter = game.GetSpriteSheetByName("X2 Weapon Meter").GetFrame((int)BaseEngine.X2MeterPiece.Filled);

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        object? Invoke(string name) => typeof(BaseEngine).GetMethod(name, flags)!.Invoke(game, null);
        for (int reset = 0; reset < 2; reset++)
        {
            using ((IDisposable)Invoke("BeginAssetPrecache")!)
            {
                Invoke("DisposeDevice");
                Assert.Null(game.WeaponHudIcon(weapon));
                Invoke("RecallPrecacheActions");
                foreach (var entity in game.Entities)
                    if (entity is Sprite sprite) sprite.OnDeviceReset();
            }
            var after = game.WeaponHudIcon(weapon);
            Assert.NotNull(after);
            Assert.NotSame(before, after);
            Assert.NotSame(before.Texture, after.Texture);
            Assert.Equal(before.SourceBox, after.SourceBox);
            var hud = Assert.Single(game.AliveEntities.OfType<WeaponEnergyHUD>());
            var calls = Mock.Get(game).Invocations;
            calls.Clear();
            hud.Render(game);
            Assert.Contains(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite) && ReferenceEquals(c.Arguments[0], after.Texture));
            Assert.DoesNotContain(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite) && ReferenceEquals(c.Arguments[0], before.Texture));
            var meter = game.GetSpriteSheetByName("X2 Weapon Meter").GetFrame((int)BaseEngine.X2MeterPiece.Filled);
            Assert.NotSame(oldMeter.Texture, meter.Texture);
            var palette = game.GetPaletteByName($"{source} Weapon Meter" + id);
            Assert.NotNull(palette);
            Assert.Contains(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite) &&
                ReferenceEquals(c.Arguments[0], meter.Texture) && ReferenceEquals(c.Arguments[1], palette));
            Assert.DoesNotContain(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite) && ReferenceEquals(c.Arguments[0], oldMeter.Texture));
            oldMeter = meter;
            before = after;
        }
    }
}
