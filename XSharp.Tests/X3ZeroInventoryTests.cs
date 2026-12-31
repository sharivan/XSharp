using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Menus;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Enemies.X3;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3ZeroInventoryTests
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static NativePauseMenuView View(BaseEngine game) =>
        (NativePauseMenuView)typeof(BaseEngine).GetMethod("GetNativePauseView", Private)!.Invoke(game, null)!;

    private static uint[] Frame(BaseEngine game, NativePauseMenuView view)
    {
        typeof(BaseEngine).GetMethod("ComposeNativeMenuEntities", Private)!.Invoke(game, [view]);
        return ((uint[])typeof(BaseEngine).GetField("nativePausePixels", Private)!.GetValue(game)!).ToArray();
    }

    private static void CheckAvatar(BaseEngine game, NativePauseMenuView view, OriginalGame source, uint[] frame)
    {
        var menu = (INativePauseMenuComposition)typeof(BaseEngine).GetField("nativePauseRaster", Private)!.GetValue(game)!;
        var expected = new uint[256 * 224];
        menu.Begin(view);
        foreach (var part in menu.Elements)
            if (part.Part != NativeMenuPart.Avatar || source == OriginalGame.X3)
                menu.Draw(part, view);
        menu.Complete(expected, view);
        // Independently submit the native $4A cell through the OBJ painter.
        // The source actor may be normalized to another facing by the host.
        const string key = "Objects/X3/ZeroBody.bin";
        using var data = new BinaryReader(typeof(Mac).Assembly.GetManifestResourceStream(key) ??
            typeof(X3ZeroInventoryTests).Assembly.GetManifestResourceStream(key)!);
        var colors = new uint[256];
        for (int i = 0; i < 16; i++) colors[144 + i] = SnesTileRenderer.Color(data.ReadUInt16());
        var tiles = new byte[65536];
        int count;
        while ((count = data.ReadByte()) != 0)
            data.BaseStream.ReadExactly(tiles.AsSpan(data.ReadByte() * 32, count * 32));
        var objects = new byte[544];
        for (int i = 1; i < 512; i += 4) objects[i] = 240;
        int x = source == OriginalGame.X1 ? 128 : 208;
        int y = source == OriginalGame.X1 ? 160 : source == OriginalGame.X2 ? 33 : 49;
        count = data.ReadByte();
        Assert.Equal(7, count);
        for (int i = 0; i < count; i++)
        {
            int flags = data.ReadByte();
            objects[i * 4] = (byte)(x + data.ReadSByte());
            objects[i * 4 + 1] = (byte)(y + data.ReadSByte());
            objects[i * 4 + 2] = data.ReadByte();
            objects[i * 4 + 3] = (byte)(0x22 | flags & 0xC0);
            if ((flags & 32) != 0) objects[512 + i / 4] |= (byte)(2 << (i % 4 * 2));
        }
        SnesTileRenderer.Objects(expected, 256, 224, tiles, colors, objects, 0, 0);
        Assert.Equal(expected, frame);
    }

    [MacRoomFact]
    public void X1Pilot() => Exercise(PlayerProfile.X1Strict, "homing_torpedo", true);

    [MacRoomFact]
    public void X2Pilot() => Exercise(PlayerProfile.X2, "crystal_hunter", true);

    [MacRoomFact]
    public void X2PilotWithDynamicSlots() => Exercise(PlayerProfile.X2, "crystal_hunter", false);

    [MacRoomFact]
    public void X3Pilot() => Exercise(PlayerProfile.X3, "frost_shield", false);

    private static void Exercise(PlayerProfile profile, string id, bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true) { ProfileOverride = profile };
        X3MacStageTests.Arrival(stage);
        var game = stage.Game;
        var player = game.Player;
        var owner = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        var source = profile.SourceGame!.Value;
        Assert.Equal(source, game.PauseMenu.SourceGame);
        game.EquipArmor(ArmorLoadout.FromParts(ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Body | ArmorParts.Legs, source));
        var armor = game.PlayerArmorEquipment;
        if (source == OriginalGame.X2)
            foreach (string extra in new[] { "bubble_splash", "spin_wheel", "strike_chain", "speed_burner" })
                game.TryUnlockWeapon(extra);
        game.TryUnlockWeapon(id);
        Assert.True(game.TrySetWeaponEnergy(id, 13));
        Assert.True(game.TrySelectWeapon(id));
        var session = game.GameManager.Context;
        var inventory = session.WeaponEnergy.OrderBy(pair => pair.Key).ToArray();
        var x = View(game);
        Assert.Contains(x.WeaponEnergy, energy => energy >= 0);
        Assert.Equal(15, x.ArmorMask);
        void Enter()
        {
            Assert.True(player.TryLockSceneInput(owner));
            Assert.True(player.TryEnterX3IntroZero(owner, player.Origin));
            player.ReleaseSceneInput(owner);
        }

        Enter();
        stage.Tick(Keys.START);
        Assert.True(game.Paused);
        for (int i = 0; i < 90 && game.NativePausePhase != NativePauseMenuPhase.Active; i++) stage.Tick();
        Assert.Equal(NativePauseMenuPhase.Active, game.NativePausePhase);
        var zero = View(game);
        Assert.Equal(28, zero.HealthCapacity);
        Assert.Equal(28, zero.Health);
        Assert.All(zero.WeaponEnergy, energy => Assert.Equal(-1, energy));
        Assert.Equal(0, zero.ArmorMask);
        Assert.Empty(game.UnlockedSpecialWeapons);
        var frame = Frame(game, zero);
        CheckAvatar(game, zero, source, frame);
        stage.Tick(); // active frame zero still belongs to the opening fade
        foreach (var key in new[] { Keys.DOWN, Keys.UP, Keys.RWS, Keys.LWS })
        {
            stage.Tick(key);
            // The optional host settings panel takes 39 calls to slide in or out.
            for (int i = 0; i < (key is Keys.LWS or Keys.RWS ? 40 : 1); i++) stage.Tick();
            var current = View(game);
            Assert.Equal(0, current.Cursor);
            Assert.Equal(0, current.PreviewWeapon);
            Assert.Equal(frame, Frame(game, current));
        }
        stage.Tick(Keys.START);
        for (int i = 0; i < 350 && game.Paused; i++) stage.Tick();
        Assert.False(game.Paused);
        foreach (var key in new[] { Keys.LWS, Keys.RWS, Keys.LWS | Keys.RWS, Keys.WEAPON, Keys.SHOT })
        {
            stage.Tick(key);
            stage.Tick();
            Assert.True(player.PlayingX3Zero);
            Assert.Null(game.SelectedSpecialWeapon);
            Assert.False(game.TrySelectWeapon(id));
        }
        Assert.Equal(inventory, session.WeaponEnergy.OrderBy(pair => pair.Key));
        // A loaded host snapshot can still contain X's selection.
        session.SelectedWeaponId = id;
        Assert.Null(game.SelectedSpecialWeapon);
        Assert.False(game.TryFireSelectedWeapon(player));
        Assert.False(game.TryFireSelectedWeapon(player, true));
        session.SelectedWeaponId = null;
        Assert.True(player.TryLockSceneInput(owner));
        Vector captive = player.Origin;
        Assert.True(player.TryRestoreX3IntroPilot(owner, ref captive));
        Assert.True(player.TryFinishX3Intro(owner));
        player.ReleaseSceneInput(owner);
        CheckRestored();
        Enter();
        Assert.True(player.TryLockSceneInput(owner));
        player.CancelX3Intro(owner);
        player.ReleaseSceneInput(owner);
        CheckRestored();
        Enter();
        player.Die();
        for (int i = 0; i < 210 && player.PlayingX3Zero; i++) stage.Tick();
        CheckRestored();

        void CheckRestored()
        {
            Assert.False(player.PlayingX3Zero);
            Assert.Equal(armor, game.PlayerArmorEquipment);
            Assert.Equal(id, game.SelectedSpecialWeapon?.Id);
            Assert.Equal(inventory, session.WeaponEnergy.OrderBy(pair => pair.Key));
        }
    }
}
