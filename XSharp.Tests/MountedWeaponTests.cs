using System.Reflection;
using XSharp.Engine.Content;
using XSharp.Engine.Menus;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe MountedWeaponPilot(bool rabbit)
    {
        Probe player;
        if (rabbit) player = BoardRabbit().Player;
        else
        {
            using var trace = OpenRideTrace();
            byte[] ram = new byte[8192];
            trace.ReadExactly(ram);
            player = ImportOccupiedRide(ram).Player;
        }
        return player;
    }

    [Theory]
    [InlineData(OriginalGame.X1, "homing_torpedo")]
    [InlineData(OriginalGame.X2, "crystal_hunter")]
    public void MountedArmorAcceptsTheNativePauseSelectionWithoutReleasingThePilot(OriginalGame game, string weapon)
    {
        var player = MountedWeaponPilot(game == OriginalGame.X2);
        var vehicle = player.MountedVehicle;
        var session = InventoryManager(demo: false).Context;
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.HealthCapacity = player.Health = 16;
        engine.PauseMenu = PauseMenuProfile.FromName(game.ToString());
        engine.RegisterSpecialWeapon(new(weapon, "Test", 28, 1) { SourceGame = game }, _ => false);
        Assert.True(engine.TryUnlockWeapon(weapon));

        engine.PauseGame();
        var clock = (NativePauseMenuClock)typeof(BaseEngine).GetField("nativePauseClock",
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        clock.Restore(new(NativePauseMenuPhase.Active, 1));
        engine.UpdatePauseMenu(Keys.DOWN);
        engine.UpdatePauseMenu(Keys.START);
        Assert.Equal(NativePauseMenuPhase.Closing, engine.NativePausePhase);
        Assert.Equal(weapon, session.SelectedWeaponId);
        Assert.Same(vehicle, player.MountedVehicle);
        Assert.True(player.InputLocked);
        Assert.False(player.Visible);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MountedArmorCyclesWeaponsWithoutUnlockingXAndKeepsTheSelectionAfterExit(bool rabbit)
    {
        var player = MountedWeaponPilot(rabbit);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("weapons", new LevelDefinition("test", () => new MemoryStream())));
        engine.RegisterSpecialWeapon(new("alpha", "Alpha", 28, 1), _ => true);
        engine.RegisterSpecialWeapon(new("beta", "Beta", 28, 1), _ => true);
        engine.TryUnlockWeapon("alpha");
        engine.TryUnlockWeapon("beta");
        Assert.True(engine.TrySelectWeapon("alpha"));
        player.Tick(Keys.RWS);
        Assert.Equal("beta", engine.SelectedSpecialWeapon?.Id);
        player.Tick(Keys.RWS);
        Assert.Equal("beta", engine.SelectedSpecialWeapon?.Id);
        player.Tick(Keys.RWS | Keys.LWS);
        Assert.Null(engine.SelectedSpecialWeapon);
        player.Tick(Keys.NONE);
        player.Tick(Keys.LWS);
        Assert.Equal("beta", engine.SelectedSpecialWeapon?.Id);
        Assert.True(player.InputLocked);
        Assert.False(player.Visible);
        player.DismountVehicle(Vector.NULL_VECTOR);
        Assert.Equal("beta", engine.SelectedSpecialWeapon?.Id);
    }

    [Theory]
    [InlineData(Direction.LEFT)]
    [InlineData(Direction.RIGHT)]
    public void RabbitDrawsThePilotOverTheChassis(Direction facing)
    {
        using var chassis = new PilotSheet();
        using var art = new PilotSheet();
        var (player, armor) = BoardRabbit(chassis);
        engine.BuildNativePlayerArmorGraphics(art);
        engine.Camera.LeftTop = (0, 160);
        player.Palette = Mock.Of<Palette>();
        armor.Direction = facing;
        var mock = Mock.Get(engine);
        mock.Invocations.Clear();
        armor.Render(null!);
        var calls = mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
        Assert.Equal(2, calls.Length);
        Assert.Same(player.Palette, calls[1].Arguments[1]);
    }
}
