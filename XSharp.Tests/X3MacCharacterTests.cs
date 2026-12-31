using System.Reflection;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3MacCharacterTests
{
    private const string EntryAtlas = "B81C2F518D98D02EB426A2F5D47B1C25478547ED4C42FB34A0A96D7A47714339";
    private const string ResidentAtlas = "B1CEC3F489251A66535831A28EBE64A4C6F9B6B6FA112C7DBF50EC6B0D1654BD";
    private const string EntryRoom = "E5FD2ADDC598A0CB66A17A2AA7E434AF8E2CB7A8E9F9138C2FD5BD07CE5ADC1D";
    private const string ResidentRoom = "1B942FFB3AC937489295C96A471B0AC9402E2398D8029A558BB06769306FE86E";
    private const string LaterRoom = "00BDB9D47B099C2087BD42D88349FEB8319CBFC0713093A4DD398002BB6974CB";
    private const string ResidentBack = "F92D503F9392F86CE3DE5AF40E931FA543119E8AEF77C97E531E8118CE791003";

    private static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));

    private static byte[] Pixels(BaseEngine game, bool back = false)
    {
        var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(back ? game.BackgroundTilemap : game.ForegroundTilemap);
        var pixels = new byte[512 * 512];
        for (int row = 0; row < 512; row++)
            texture.Bytes.AsSpan(row * texture.Pitch, 512).CopyTo(pixels.AsSpan(row * 512));
        return pixels;
    }

    private static byte[] Scene(BaseEngine game, bool back = false)
    {
        // Read the actual selected texture through the live map IDs.
        // The native scene at (24,2) is number 11 in the X3 directory.
        Layout layout = back ? game.World.BackgroundLayout : game.World.ForegroundLayout;
        byte[] atlas = Pixels(game, back);
        byte[] pixels = new byte[256 * 256];
        int firstX = back ? 14 : 24, firstY = back ? 5 : 2;
        for (int row = 0; row < 16; row++)
        for (int col = 0; col < 16; col++)
        {
            int id = layout.GetMapAtCell(firstY * 16 + row, firstX * 16 + col)?.ID ?? 0;
            for (int y = 0; y < 16; y++)
                atlas.AsSpan((id / 32 * 16 + y) * 512 + id % 32 * 16, 16)
                    .CopyTo(pixels.AsSpan((row * 16 + y) * 256 + col * 16));
        }
        return pixels;
    }

    private static string MapPalette(BaseEngine game, bool back)
    {
        var palette = back ? game.BackgroundPalette : game.ForegroundPalette;
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        for (int i = 96; i < 128; i++) writer.Write(palette.GetColor(i).ToRgba());
        return Hash(bytes.ToArray());
    }

    private static void Admit(BaseEngine game, int left, int top, int width, int height, int eventX, int x, int y, bool scanAhead = false)
    {
        var camera = game.Camera;
        var scanner = Assert.Single(game.Entities.OfType<CameraEventSpawner>());
        var bounds = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        var room = new Box(left, top, width, height);
        bounds.OnCameraConstraintsRequested(room);
        game.Player.Origin = (x, y);
        game.Player.Velocity = Vector.NULL_VECTOR;
        int edge = eventX - camera.Width.Floor();
        // The camera scanner visits each crossed event column. Do not
        // jump straight from the palette column to the entry lock.
        int last = scanAhead ? left : edge;
        for (int at = edge - 1; at <= last; at++)
        {
            camera.SetOrigin(camera.Origin + new Vector(at, top) - camera.LeftTop, false);
            scanner.OnCameraUpdated();
        }
        camera.SetOrigin(camera.Origin + new Vector(left, top) - camera.LeftTop, false);
        bounds.CompleteDoorScroll(true);
        bounds.CompleteDoorScroll(false);
        Assert.True(bounds.TrySetSceneBounds(room, out _));
    }

    [MacRoomFact]
    public void TheHandoffKeepsTheArenaResidentBeforeAndThroughoutTheDoor() => Verify(null);

    [MacRoomFact]
    public void TheStageOwnsTheHandoffWhenX1Visits() => Verify(PlayerProfile.X1Strict);

    [MacRoomFact]
    public void EverySelectorCanUseTheIntermediateAtlasAndRebuildItAfterADeviceReset()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(0, 1);
        var game = stage.Game;
        var root = game.CurrentLevelPackage!;
        var loader = Assert.IsType<JsonLevelLoader>(typeof(BaseEngine)
            .GetField("customLevel", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(game));
        game.RequestX3MacCharacters();
        var resident = new HashSet<LevelResourceState>();
        foreach (var row in root.AvailableResourceStates.Where(s => s.BackgroundTile == 0))
        {
            game.ObjectTile = row.ObjectTile;
            game.Palette = row.Palette;
            var state = row with { BackgroundTile = 1 };
            Assert.Equal(state, game.CurrentResourceState);
            Assert.Equal(ResidentAtlas, Hash(Pixels(game)));
            Assert.Equal(ResidentAtlas, Hash(Pixels(game, true)));
            resident.Add(state);
        }
        Assert.Equal(56, resident.Count);
        loader.ApplyGraphics(game);
        Assert.Equal(ResidentRoom, Hash(Scene(game)));
        Assert.Equal(ResidentBack, Hash(Scene(game, true)));
        game.BackgroundTile = 0;
        Assert.Equal(EntryAtlas, Hash(Pixels(game)));
        game.BackgroundTile = 2;
        Assert.Equal(LaterRoom, Hash(Scene(game)));
    }

    [MacRoomFact]
    public void APackageWithoutTheOptionalBankDoesNotSelectAMissingSnapshot()
    {
        const string path = "Objects/X3/MacCharacters.bin";
        using var stage = new PackagedStage(true, nativeCameraBounds: true) { IncludeStageObject = p => p != path };
        var objects = (System.Collections.IDictionary)typeof(EnemyContentRegistry)
            .GetField("objectAssets", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(stage.Game.Content)!;
        objects.Remove(path);
        stage.LoadX3(0, 1);
        var game = stage.Game;
        bool exported = game.CurrentLevelPackage!.AvailableResourceStates.Any(row => row.BackgroundTile == 1);
        game.RequestX3MacCharacters();
        var loader = Assert.IsType<JsonLevelLoader>(typeof(BaseEngine)
            .GetField("customLevel", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(game));
        loader.ApplyGraphics(game);
        Assert.Equal(exported ? 1 : 0, game.BackgroundTile);
        Assert.Equal(exported ? ResidentAtlas : EntryAtlas, Hash(Pixels(game)));
    }

    private static void Verify(PlayerProfile? profile)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true) { ProfileOverride = profile };
        X3MacStageTests.Arrival(stage);
        var game = stage.Game;
        var player = game.Player;
        var mac = Assert.Single(game.Entities.OfType<Mac>());
        Assert.Equal(EntryAtlas, Hash(Pixels(game)));
        Assert.Equal(EntryAtlas, Hash(Pixels(game, true)));
        var baseline = Scene(game);
        Assert.Equal(EntryRoom, Hash(baseline));
        Admit(game, 4288, 1536, 1344, 224, mac.ProximitySpawnOrigin.X.Floor(), 4352, 1711);
        int start = -1, sent = -1;
        for (int t = 0; t < 2150 && !mac.Body.Completed; t++)
        {
            stage.Tick(Keys.SHOT);
            if (mac.Fixed?.LoadObjects == true)
            {
                start = t;
                Assert.Equal(0, game.BackgroundTile);
            }
            if (mac.Fixed?.LoadBackground == true)
            {
                Assert.Equal(-1, sent);
                sent = t;
                Assert.True(start >= 0);
                // $90 reserves 17 display intervals before the three
                // object-reader grants measured in isolation.
                Assert.Equal(start + 20, sent);
                Assert.Equal(1, game.BackgroundTile);
                Assert.Equal(ResidentAtlas, Hash(Pixels(game)));
                Assert.Equal(ResidentAtlas, Hash(Pixels(game, true)));
            }
        }

        Assert.True(mac.Body.Completed && player.PlayingX3Zero && !player.InputLocked);
        Assert.True(sent > start);
        Assert.Equal(1, game.BackgroundTile);
        var image = Scene(game);
        Assert.Equal(ResidentRoom, Hash(image));
        Assert.Equal(ResidentBack, Hash(Scene(game, true)));
        int[] changed = Enumerable.Range(0, image.Length).Where(i => baseline[i] != image[i]).ToArray();
        Assert.Equal(30752, changed.Length);
        Assert.Equal(5757, changed.Count(i => (baseline[i] & 15) == 0 && (image[i] & 15) != 0));
        // Native camera positions. Clip the 256×224 display without
        // assuming that this engine reaches each column on the same tick.
        foreach (var (left, visible) in new[] { (5902, 0), (5905, 145), (5961, 7638), (6023, 16407), (6084, 24564), (6128, 30752) })
            Assert.Equal(visible, changed.Count(i => i / 256 < 224 && 6144 + i % 256 < left + 256));

        // Continue from the independent door seed, with the foreground
        // already resident. Check both directions of marker 74.
        game.ObjectTile = 4;
        game.Palette = 4;
        Admit(game, 5888, 512, 512, 224, 6016, 6015, 679, scanAhead: true);
        stage.Tick();
        stage.Tick();
        Assert.Equal(4, game.Palette);
        foreach (int palette in new[] { 5, 4, 5 })
        {
            player.Origin = (palette == 5 ? 6016 : 6015, 679);
            stage.Tick();
            Assert.Equal(palette, game.Palette);
            foreach (bool back in new[] { false, true })
            {
                Assert.Equal(palette == 5 ? "F921EF4E3E20B61834C032D2C51BB673F3DA4AB476547A01B0253B4E9F9678B5" :
                    "3BB4C3CFA6679383CE4F3638B9B479AD62D813B047AA6F0A170E134B8E2ED23D", MapPalette(game, back));
                Assert.Equal(ResidentAtlas, Hash(Pixels(game, back)));
            }
        }

        var room = Assert.Single(game.Entities.OfType<X3RescueScene>());
        Assert.True(room.Alive || room.Spawning, $"{room.ProximitySpawnOrigin} {game.Camera.LeftTop}");
        bool partial = false;
        for (int i = 0; i < 530 && room.Fighter?.Active != true; i++)
        {
            stage.Tick(player.CrossingBossDoor || room.BlocksRoomDoor ? Keys.NONE : Keys.RIGHT);
            Assert.Equal(1, game.BackgroundTile);
            if (partial || game.Camera.Left.Floor() is < 5905 or >= 6144) continue;
            partial = true;
            Assert.Equal(ResidentAtlas, Hash(Pixels(game)));
            var sliding = Scene(game);
            Assert.True(changed.All(i => sliding[i] == image[i]));
        }
        Assert.True(partial && room.Fighter?.Active == true,
            $"{partial} {player.Origin} {game.Camera.LeftTop} {room.Phase} {room.Alive} {room.Fighter?.Body.Phase}");
        Assert.Equal(ResidentRoom, Hash(Scene(game)));
        game.ObjectTile = 5;
        Assert.Equal(ResidentRoom, Hash(Scene(game)));
        game.BackgroundTile = 2;
        Assert.Equal(LaterRoom, Hash(Scene(game)));
        game.ReloadLevel(0, 1);
        Assert.Equal(0, game.BackgroundTile);
        Assert.Equal(EntryRoom, Hash(Scene(game)));
    }
}
