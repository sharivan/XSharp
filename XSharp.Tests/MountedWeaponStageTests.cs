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
                int[] meterColors = rabbit ? [0x404D, 0x4157, tracer ? 0x08F7 : 0x08FC] : [0x52F1, 0x03D6, 0x6F91];
                Assert.Contains(draws, draw => draw.Arguments[1] is Palette row && Word(row, 11) == meterColors[w]);
            }
        }

        stage.Tick(Keys.UP);
        stage.Tick(Keys.UP | Keys.JUMP);
        for (int i = 0; i < 5 && player.MountedVehicle != null; i++) stage.Tick();
        Assert.Null(player.MountedVehicle);
        Assert.Equal(weapons[2], game.SelectedSpecialWeapon?.Id);
        Assert.Equal(colors[2], Word(player.Palette, 9));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AllX1AndX3MetersUseTheSelectedObjRowForBothHalvesOfAPartialBar(bool x3)
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        if (x3)
            stage.LoadX3(1, 0);
        else
            stage.LoadX1(8, 1);
        var game = stage.Game;
        for (int t = 0; t < 330; ++t) stage.Tick();
        if (x3)
            game.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3, true));

        string[] weapons = x3
            ? ["acid_burst", "parasitic_bomb", "triad_thunder", "spinning_blade", "ray_splasher",
               "gravity_well", "frost_shield", "tornado_fang", "hyper_charge"]
            : ["homing_torpedo", "chameleon_sting", "rolling_shield", "fire_wave",
               "storm_tornado", "electric_spark", "boomerang_cutter", "shotgun_ice"];
        // CPU and native tile probes in test_mounted_weapon_selection.py.
        int[] fills = x3
            ? [0x620C, 0x4388, 0x2108, 0x129C, 0x0318, 0x608C, 0x039C, 0x011C, 0x031F]
            : [0x52F1, 0x03D6, 0x621F, 0x39FF, 0x7699, 0x2FFC, 0x66D4, 0x6F91];
        var hud = Assert.Single(game.AliveEntities.OfType<WeaponEnergyHUD>());
        var calls = Mock.Get(game).Invocations;
        for (int i = 0; i < weapons.Length; ++i)
        {
            string id = weapons[i];
            if (id != "hyper_charge") Assert.True(game.TryUnlockWeapon(id), id);
            Assert.True(game.TrySelectWeapon(id), id);
            Assert.True(game.TrySetWeaponEnergy(id, game.SelectedSpecialWeapon.EnergyCapacity / 2));
            hud.RefreshWeaponEnergy();
            Assert.Equal(14, hud.Value.Floor());
            calls.Clear();
            hud.Render(game);
            var draws = calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            var icon = game.WeaponHudIcon(game.SelectedSpecialWeapon);
            Assert.Contains(draws, c => ReferenceEquals(c.Arguments[0], icon.Texture));
            var bars = draws.Where(c => !ReferenceEquals(c.Arguments[0], icon.Texture)).ToArray();
            Assert.NotEmpty(bars);
            var palette = Assert.IsAssignableFrom<Palette>(bars[0].Arguments[1]);
            Assert.All(bars, c => Assert.Same(palette, c.Arguments[1]));
            int[] expected = x3 && id != "hyper_charge"
                ? [0x739C, fills[i], id == "triad_thunder" ? 0x5294 : 0x6318,
                   id == "triad_thunder" ? 0x318C : 0x4210, id == "tornado_fang" ? 0x1080 : 0x1084]
                : [0x7FFF, fills[i], 0x6318, 0x4631, 0x0C63];
            Assert.Equal(expected, new[] { 1, 11, 13, 14, 15 }.Select(slot => Word(palette, slot)));
            var pieces = game.GetSpriteSheetByName("X2 Weapon Meter");
            for (int j = 0; j < 4; ++j)
                Assert.Contains(bars, c => ReferenceEquals(c.Arguments[0], pieces.GetFrame(j).Texture));
        }
    }

    [Theory]
    [InlineData(Keys.RWS)]
    [InlineData(Keys.LWS)]
    public void RabbitCyclesThroughAllTenSelectorsWithAnEmptyGigaCrush(Keys shoulder)
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        var game = stage.Game;
        var vehicle = X2CrystalBridgeStageTests.EnterRabbit(stage);
        for (int i = 0; i < 50; i++) stage.Tick();
        game.EquipArmor(ArmorLoadout.FromParts(
            ArmorParts.Helmet | ArmorParts.Body | ArmorParts.Arms | ArmorParts.Legs, OriginalGame.X2));

        // $08:BECC, $00:D5D1. See test_mounted_weapon_selection.py.
        string[] weapons = ["crystal_hunter", "bubble_splash", "silk_shot", "spin_wheel", "sonic_slicer",
            "strike_chain", "magnet_mine", "speed_burner", "giga_crush", "item_tracer"];
        int[] colors = [0x59A5, 0x01B1, 0x00F6, 0x1DC4, 0x28E8, 0x5CEF, 0x2908, 0x0452, 0x40C4, 0x40C4];
        int[] fills = [0x404D, 0x4157, 0x479C, 0x08F7, 0x08F7, 0x5E3D, 0x12FC, 0x08FC, 0x137F, 0x08F7];
        foreach (var id in weapons.Take(8))
        {
            Assert.True(game.TryUnlockWeapon(id));
            Assert.True(game.TrySetWeaponEnergy(id, game.GetWeaponEnergy(id) / 2));
        }
        var meter = Assert.Single(game.AliveEntities.OfType<WeaponEnergyHUD>());
        var calls = Mock.Get(game).Invocations;
        for (int n = 0; n <= weapons.Length; n++)
        {
            stage.Tick(shoulder);
            stage.Tick(Keys.NONE);
            Assert.Same(vehicle, game.Player.MountedVehicle);
            Assert.False(game.Player.Visible);
            if (n == weapons.Length)
            {
                Assert.Null(game.SelectedSpecialWeapon);
                Assert.False(meter.Visible);
                break;
            }

            int index = shoulder == Keys.RWS ? n : weapons.Length - 1 - n;
            Assert.Equal(weapons[index], game.SelectedSpecialWeapon?.Id);
            calls.Clear();
            vehicle.Render(game);
            var pilot = calls.Last(c => c.Method.Name == nameof(BaseEngine.RenderSprite));
            Assert.Equal(colors[index], Word(Assert.IsAssignableFrom<Palette>(pilot.Arguments[1]), 9));
            Assert.True(meter.Visible);
            Assert.Equal(index switch { 8 => 0, 9 => 28, _ => 14 }, meter.Value.Floor());
            calls.Clear();
            meter.Render(game);
            Assert.Contains(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite)
                && c.Arguments[1] is Palette row && Word(row, 11) == fills[index]);
        }
    }

    [Theory]
    [InlineData(Keys.RWS)]
    [InlineData(Keys.LWS)]
    public void RideArmorCyclesThroughAllWeaponsIncludingAnEmptyRollingShield(Keys shoulder)
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX1(8, 1);
        var game = stage.Game;
        for (int t = 0; t < 700 && game.Player?.MountedVehicle == null; t++)
            stage.Tick(game.Player is { Landed: true, InputLocked: false } ? Keys.LEFT : Keys.NONE);
        var vehicle = Assert.IsType<RideArmor>(game.Player.MountedVehicle);
        for (int i = 0; i < 50; i++) stage.Tick();

        string[] weapons = ["homing_torpedo", "chameleon_sting", "rolling_shield", "fire_wave",
            "storm_tornado", "electric_spark", "boomerang_cutter", "shotgun_ice"];
        // $81:99C9 and $80:D90B, test_mounted_weapon_selection.py.
        int[] colors = [0x2168, 0x1541, 0x209A, 0x0074, 0x3CCE, 0x014F, 0x2908, 0x79C7];
        int[] fills = [0x52F1, 0x03D6, 0x621F, 0x39FF, 0x7699, 0x2FFC, 0x66D4, 0x6F91];
        foreach (string id in weapons)
        {
            Assert.True(game.TryUnlockWeapon(id), id);
            Assert.True(game.TrySetWeaponEnergy(id, id == "rolling_shield" ? 0 : game.GetWeaponEnergy(id) / 2));
        }

        var rider = Assert.Single(game.AliveEntities.OfType<Sprite>(), s => s.GetType().Name == "RideArmorRider");
        var meter = Assert.Single(game.AliveEntities.OfType<WeaponEnergyHUD>());
        var calls = Mock.Get(game).Invocations;
        for (int i = 0; i <= weapons.Length; i++)
        {
            bool buster = i == weapons.Length;
            int index = shoulder == Keys.RWS ? i : weapons.Length - i - 1;
            foreach (Keys input in new[] { shoulder, Keys.NONE })
            {
                stage.Tick(input);
                Assert.Same(vehicle, game.Player.MountedVehicle);
                Assert.False(game.Player.Visible);
                Assert.Equal(buster ? null : weapons[index], game.SelectedSpecialWeapon?.Id);
                calls.Clear();
                rider.Render(game);
                var pilot = calls.Last(c => c.Method.Name == nameof(BaseEngine.RenderSprite));
                Assert.Equal(buster ? 0x40C4 : colors[index], Word(Assert.IsAssignableFrom<Palette>(pilot.Arguments[1]), 9));
                Assert.Equal(!buster, meter.Visible);
                if (buster) continue;
                Assert.Equal(index == 2 ? 0 : 14, meter.Value.Floor());
                calls.Clear();
                meter.Render(game);
                Assert.Contains(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite)
                    && c.Arguments[1] is Palette row && Word(row, 11) == fills[index]);
            }
        }
    }

    private static int Word(Palette palette, int index)
    {
        var color = palette.GetColor(index);
        return (color.R >> 3) | ((color.G >> 3) << 5) | ((color.B >> 3) << 10);
    }
}
