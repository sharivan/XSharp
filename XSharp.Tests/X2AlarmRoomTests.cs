using System.Runtime.InteropServices;
using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareAlarmSheets()
    {
        PrepareFacingSprite<BleckerSpotlight>("X2 Blecker Spotlight", "Original", 1);
        PrepareFacingSprite<BleckerFloor>("X2 Blecker Floor", "Original", 3);
    }

    [Theory]
    [InlineData("CentipedeSpotlight", 20, 1, 0, 48, "E1E9F8802ADC630B4A3B2F9CF7476DD6EF8635013D7A02C2BAC5B259456DD134")]
    [InlineData("CentipedeFloor", 18, 3, 0, 16, "0393B788A67D2B48D4FB6548B984732CD24D33F5B03894D53C2285D3F0C77461")]
    [InlineData("CentipedeFloor", 18, 3, 1, 16, "DF20BB70ADBF1A5CAB83DC157C5C7CAC55288D8760467FA9E25A3930C1665817")]
    [InlineData("CentipedeFloor", 18, 3, 2, 16, "376B6EA1E1216B5CB1E5F8A9C05F0622E2CE5162C736F067AB92647D903866BD")]
    public void X2AlarmRoomDecodesTheStageLoadSetAndExactAssemblyPivot(string name, int tiles,
        int frames, int image, int size, string expected)
    {
        using var stream = GetType().Assembly.GetManifestResourceStream($"Objects/X2/{name}.bin");
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        var colors = NativeObjectArt.ReadColors(reader);
        var group = NativeObjectArt.ReadGroup(reader, "Original", frames, reader.ReadBytes(tiles * 32), colors);
        Assert.Equal(stream.Length, stream.Position);
        var frame = group.Frames[image];
        Assert.Equal((size / 2, size / 2, size, size), (frame.X, frame.Y, frame.Width, frame.Height));
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(frame.Pixels.AsSpan()))));
    }

    [Fact]
    public void X2AlarmRoomShowsOnlyOddCounterPlusRouteInsideTheNarrowWindow()
    {
        RegisterBleckerRoom();
        PrepareAlarmSheets();
        var first = SpawnBleckerPlacement<BleckerSpotlight>(0x55, 0, (88, 110));
        var second = SpawnBleckerPlacement<BleckerSpotlight>(0x55, 1, (192, 110));
        var outside = SpawnBleckerPlacement<BleckerSpotlight>(0x55, 0, (287, 110));
        var automatic = SpawnBleckerPlacement<BleckerSpotlight>(0x55, 0x80, (128, 110));
        TickBlecker(first);
        TickBlecker(second);
        Assert.False(first.Visible);
        Assert.True(second.Visible);
        Assert.NotNull(second.CurrentAnimation);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 1L);
        TickBlecker(first);
        TickBlecker(second);
        TickBlecker(outside);
        TickBlecker(automatic);
        Assert.True(first.Visible);
        Assert.False(second.Visible);
        Assert.False(outside.Visible);
        Assert.False(outside.MarkedToRemove);
        Assert.False(automatic.Visible);
    }

    [Fact]
    public void X2AlarmRoomPublishesFourRedRampsToTheMapPlanesAndUpperObjectBanks()
    {
        RegisterBleckerRoom();
        PrepareAlarmSheets();
        Set("customLevel", new JsonLevelLoader(PalettePackage("X2", 5)));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)5);
        var automatic = SpawnBleckerPlacement<BleckerSpotlight>(0x55, 128, (80, 100));
        var light = SpawnBleckerPlacement<BleckerSpotlight>(0x55, 0, (125, 100));
        var floor = SpawnBleckerPlacement<BleckerFloor>(0x54, 2, (1096, 439));
        var block = SpawnBleckerPlacement<Blecker>(0x37, 0, (784, 287));
        Assert.Equal((byte?)6, light.OriginalObjectPalette);
        Assert.Equal((byte?)5, floor.OriginalObjectPalette);
        Assert.Equal((byte?)7, block.OriginalObjectPalette);
        bool Applied() => engine.ConfigureCentipedeAlarm();
        Assert.False(Applied());
        TickBlecker(automatic);
        Assert.False(Applied());
        for (int n = 0; n < 128; n++)
        {
            TickBlecker(automatic);
            int red = n & 31;
            Assert.Equal(red != 0, Applied());
            if (red == 0) continue;
            var frame = Get<SnesWindowColorFrame>("snesColor");
            Assert.Equal(red, frame.Red);
            foreach (var layer in new[] { SnesColorLayer.Bg1, SnesColorLayer.Bg2, SnesColorLayer.ObjectHigh,
                SnesColorLayer.ObjectLow, SnesColorLayer.Backdrop })
            {
                int[] pixel = [unchecked((int)0xFF182038)];
                frame.Apply(pixel, 1, 1, layer);
                // The existing color compositor expands five-bit results
                // to eight bits only on planes participating in the sum.
                int sum = System.Math.Min(31, 3 + red);
                int expected = layer is SnesColorLayer.ObjectLow or SnesColorLayer.Backdrop ?
                    unchecked((int)0xFF182038) : unchecked((int)0xFF002139) | ((sum << 3 | sum >> 2) << 16);
                Assert.Equal(expected, pixel[0]);
            }
        }
        TickBlecker(automatic);
        Assert.False(Applied());
    }

    [Fact]
    public void X2AlarmRoomKeepsSeparateEnemySlotsAndRejectsUnplacedFloorSelectors()
    {
        RegisterBleckerRoom();
        PrepareAlarmSheets();
        engine.UseOriginalObjectSlots = true;
        Set("customLevel", new JsonLevelLoader(PalettePackage("X2", 5)));
        foreach (var id in new ushort[] { 4, 128, 256 })
        {
            Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x54, engine, id, (32, 32), out var unsupported));
            Assert.Null(unsupported);
        }
        foreach (var id in new ushort[] { 0x55, 0x54 })
        {
            Assert.True(engine.Content.TryCreate(OriginalGame.X2, id, engine, 0, (64, 64), out var actor));
            Assert.True(Assert.IsAssignableFrom<ICameraEnemyMarker>(actor).RequiresEnemySlot);
            Assert.True(X2ActorDispatcher.AdmitCameraMarker(engine, actor));
            Assert.Equal(id == 0x55 ? 100 : 101, actor.ControllerPriority);
        }
    }

    [Fact]
    public void X2AlarmRoomDropsTheFourPlacedBlocksOnTheThirtiethDelayTickAndKeepsItsNeighbors()
    {
        using var graphics = new StageGraphics(engine);
        var level = PalettePackage("X2", 5);
        var loader = new JsonLevelLoader(level);
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, level);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, level.Stage);
        PrepareEventSpawning();
        loader.ApplyGeometry(engine);
        var world = engine.World.ForegroundLayout;
        Set("partition", new Partition<Entity>(world.BoundingBox, world.SceneRowCount, world.SceneColCount));
        RegisterBleckerRoom();
        PrepareAlarmSheets();
        var player = Target();
        player.Origin = (730, 376);
        engine.Camera.SetOrigin((978, 400), false);
        var light = SpawnBleckerPlacement<BleckerSpotlight>(0x55, 0, (825, 376));
        var actors = level.Entries["events/native.json"].EnumerateArray().Where(row =>
            row.GetProperty("type").GetInt32() == 3 && row.GetProperty("id").GetInt32() == 0x54)
            .OrderBy(row => row.GetProperty("subtype").GetInt32()).Select(row =>
                SpawnBleckerPlacement<BleckerFloor>(0x54, row.GetProperty("subtype").GetUInt16(),
                    (row.GetProperty("x").GetInt32(), row.GetProperty("y").GetInt32()))).ToArray();
        Assert.Equal(4, actors.Length);
        void Visit(int count)
        {
            for (int i = 0; i < count; i++)
                foreach (var actor in actors) TickBlecker(actor);
        }

        void CheckFloor(params int[] ids)
        {
            for (int i = 0; i < ids.Length; i++)
                Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", ids[i]), world.GetMapFrom((1040 + 16 * i, 432)));
        }

        Visit(8);
        Assert.All(actors, actor => Assert.False(actor.Visible));
        CheckFloor(68, 3, 3, 3, 3, 65);
        player.Origin = (826, 376);
        TickBlecker(light);
        Assert.True(BleckerSpotlight.AlarmRaised(engine));
        Visit(1);
        Assert.All(actors, actor => Assert.False(actor.Visible));
        Visit(1);
        Assert.All(actors, actor => Assert.True(actor.Visible));
        Visit(29);
        CheckFloor(68, 3, 3, 3, 3, 65);
        Visit(1);
        CheckFloor(68, 100, 37, 37, 106, 65);
        Assert.All(actors, actor => Assert.Equal(439, actor.Origin.Y.Floor()));
        typeof(Sprite).GetField("spriteCollider", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.Origin = (1060.625, 415.25);
        Visit(1);
        Assert.All(actors, actor => Assert.Equal(443 * 256 + 64, actor.Origin.Y.RawValue >> 8));
        Assert.Equal(new Vector(1060.625, 419.25), player.Origin);
        Assert.Equal(32, player.Health.Floor());
        Visit(14);
        Assert.All(actors, actor => Assert.Equal(529, actor.Origin.Y.Floor()));
        Visit(1);
        Assert.All(actors, actor => Assert.False(actor.MarkedToRemove));
        Visit(1);
        Assert.All(actors, actor => Assert.True(actor.MarkedToRemove));
        CheckFloor(68, 100, 37, 37, 106, 65);
    }
}
