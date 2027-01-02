using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class MountedWeaponStageTests
{
    [Theory]
    [InlineData(false, ArmorParts.None)]
    [InlineData(false, ArmorParts.Legs)]
    [InlineData(false, ArmorParts.Helmet)]
    [InlineData(true, ArmorParts.None)]
    [InlineData(true, ArmorParts.Legs)]
    [InlineData(true, ArmorParts.Helmet)]
    public void ShoulderEdgesUpdateTheMountedPilotAndWeaponMeter(bool rabbit, ArmorParts parts)
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        var game = stage.Game;
        if (rabbit)
            X2CrystalBridgeStageTests.EnterRabbit(stage);
        else
        {
            stage.LoadX1(8, 1);
            for (int t = 0; t < 700 && game.Player?.MountedVehicle == null; t++)
                stage.Tick(game.Player is { Landed: true, InputLocked: false } ? Keys.LEFT : Keys.NONE);
            Assert.IsType<RideArmor>(game.Player.MountedVehicle);
        }

        var player = game.Player;
        var vehicle = player.MountedVehicle;
        Assert.NotNull(vehicle);
        for (int t = 0; t < 50; t++) stage.Tick();

        game.EquipArmor(ArmorLoadout.FromParts(parts, rabbit ? OriginalGame.X2 : OriginalGame.X1));
        string[] weapons = rabbit ? ["crystal_hunter", "bubble_splash", "speed_burner"]
            : ["homing_torpedo", "chameleon_sting", "shotgun_ice"];
        foreach (var id in weapons) Assert.True(game.TryUnlockWeapon(id), id);
        // The X2 helmet adds Item Tracer after Speed Burner.
        bool tracer = rabbit && parts == ArmorParts.Helmet;
        if (tracer) weapons[2] = "item_tracer";
        var meter = Assert.Single(game.AliveEntities.OfType<WeaponEnergyHUD>());
        Sprite pilot = rabbit ? vehicle :
            Assert.Single(game.AliveEntities.OfType<Sprite>().Where(s => s.GetType().Name == "RideArmorRider"));
        var mock = Mock.Get(game);
        Keys[] pad = [Keys.NONE, Keys.RWS, Keys.RWS, Keys.NONE, Keys.RWS, Keys.RWS | Keys.LWS, Keys.NONE, Keys.LWS];
        int[] order = [-1, 0, 0, 0, 1, -1, -1, 2];
        // OBJ1 color 9 after each selection, test_mounted_weapon_selection.py.
        int[] colors = rabbit ? [0x59A5, 0x01B1, tracer ? 0x40C4 : 0x0452] : [0x2168, 0x1541, 0x79C7];
        for (int t = 0; t < pad.Length; t++)
        {
            stage.Tick(pad[t]);
            int w = order[t];
            Assert.Same(vehicle, player.MountedVehicle);
            Assert.False(player.Visible);
            mock.Invocations.Clear();
            pilot.Render(null!);
            var calls = mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            Assert.Equal(w < 0 ? null : weapons[w], game.SelectedSpecialWeapon?.Id);
            Assert.NotEmpty(calls);
            var palette = Assert.IsAssignableFrom<Palette>(calls[^1].Arguments[1]);
            Assert.Equal(w < 0 ? 0x40C4 : colors[w], Word(palette, 9));
            mock.Invocations.Clear();
            meter.Render(game);
            var draws = mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            Assert.Equal(w >= 0, meter.Visible);
            if (w < 0)
                Assert.Empty(draws);
            else
            {
                Assert.NotEmpty(draws);
                Assert.Equal(28, meter.Value.Floor());
                if (rabbit)
                {
                    int[] meterColors = [0x404D, 0x4157, tracer ? 0x08F7 : 0x08FC];
                    Assert.Contains(draws, draw => draw.Arguments[1] is Palette row &&
                        row.Name == "X2 Weapon Meter" + weapons[w] && Word(row, 11) == meterColors[w]);
                }
            }
        }

        stage.Tick(Keys.UP);
        stage.Tick(Keys.UP | Keys.JUMP);
        for (int i = 0; i < 5 && player.MountedVehicle != null; i++) stage.Tick();
        Assert.Null(player.MountedVehicle);
        Assert.Equal(weapons[2], game.SelectedSpecialWeapon?.Id);
        Assert.Equal(colors[2], Word(player.Palette, 9));

        static int Word(Palette palette, int index)
        {
            var color = palette.GetColor(index);
            return (color.R >> 3) | ((color.G >> 3) << 5) | ((color.B >> 3) << 10);
        }
    }
}
