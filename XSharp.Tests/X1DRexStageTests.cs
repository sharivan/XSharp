using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1DRexStageTests
{
    internal static DRexRoom Enter(PackagedStage stage)
    {
        stage.LoadX1(11, 5, levelTest: true);
        var game = stage.Game;
        var room = Assert.IsType<DRexRoom>(game.Boss);
        for (int t = 0; t < 330; t++) stage.Tick();
        for (int t = 0; t < 900 && !room.Alive; t++)
        {
            game.Player.Invincible = true;
            stage.Tick(Keys.RIGHT);
        }
        Assert.True(room.Alive);
        Assert.Equal(new Vector(4352, 512), game.Camera.LeftTop);
        return room;
    }

    [Fact]
    public void FortressTracksFollowAlignmentAndHealthRelease()
    {
        using var stage = new PackagedStage(false);
        var room = Enter(stage);
        var audio = stage.Game.GetSoundChannelByIndex(3);
        long before = audio.PlaybackRevision;
        var requests = new List<(int, OriginalGame, byte)>();
        int t = 0;
        stage.Game.NativeMusicRequested += (game, cue) => requests.Add((t, game, cue));
        for (t = 1; t <= 248; t++)
        {
            stage.Tick();
            int expected = t switch { < 35 => 0, < 242 => 1, _ => 2 };
            Assert.Equal(expected, requests.Count);
            Assert.Equal(before + expected, audio.PlaybackRevision);
            if (t == 35)
            {
                Assert.Equal(LowerAction.Align, room.Platform.Action);
                Assert.Equal(40, room.Platform.Ticks);
            }
            if (t == 241) Assert.True(room.Platform.Filling);
            if (t == 242)
            {
                Assert.Equal(LowerAction.Pause, room.Platform.Action);
                Assert.Equal(32, room.Platform.Health);
                Assert.False(stage.Game.Player.InputLocked);
            }
        }
        Assert.Equal([(35, OriginalGame.X1, (byte)0x23), (242, OriginalGame.X1, (byte)0x24)], requests);
    }

    [Fact]
    public void DefeatFadesTheFortressTrackAfterTheHoldAndStopsItBeforeLeaving()
    {
        using var stage = new PackagedStage(true);
        var room = Enter(stage);
        var game = stage.Game;
        for (int t = 1; t <= 245; t++) stage.Tick();
        var head = Assert.IsType<DRexHead>(room.Head);
        var music = game.GetSoundChannelByIndex(3);
        game.PlayerGodMode = true;
        game.Player.Hurt(head, 32);
        for (int t = 1; t <= 41; t++)
        {
            stage.Tick();
            Assert.Equal(1, room.StageMusicGain);
        }
        for (int i = 0; i < 12; i++) stage.Tick();
        Assert.InRange(room.StageMusicGain, 0.01f, 0.999f);
        for (int i = 0; i < 240; i++) stage.Tick();
        Assert.Equal(0, room.StageMusicGain);
        for (int i = 0; i < 400 && room.Alive && !room.MarkedToRemove; i++) stage.Tick();
        Assert.True(!room.Alive || room.MarkedToRemove);
        Assert.False(music.Playing);
    }

    [Fact]
    public void JawAppearsAfterSetupAndCoversLowTerrainAtRest()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        var room = Enter(stage);
        for (int t = 0; t <= 245; t++)
        {
            if (t > 0) stage.Tick();
            Assert.True(room.ControlsBackground);
            Assert.Equal(t >= 34, room.BackgroundVisible);
            if (t < 34)
                Assert.Equal(new Vector(t < 17 ? 722 : 978, 408 - t % 17 * 16), room.BackgroundCameraPosition);
            if (t == 34) Assert.Equal(new Vector(978, 152), room.BackgroundCameraPosition);
            if (t == 35) Assert.Equal(new Vector(530, 176), room.BackgroundCameraPosition);
            if (t >= 200) Assert.Equal(new Vector(530, -1), room.BackgroundCameraPosition);
        }

        // At rest the third BG2 scene carries 3,276 opaque pixels, all on
        // the high plane and above low BG1. A two-scene repeat loses them.
        var game = stage.Game;
        var scroll = XSharp.Engine.World.BackgroundLayout.FindScroll();
        Assert.Same(room, scroll);
        Assert.False(scroll.RepeatHorizontally);
        var layout = game.World.BackgroundLayout;
        int ink = 0;
        for (int y = 0; y < 256; y += 8)
        for (int x = 512; x < 1024; x += 8)
        {
            var tile = layout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?[y / 8 % 2, x / 8 % 2];
            if (tile?.Tile == null) continue;
            int opaque = tile.Tile.Data.Count(index => index != 0);
            if (opaque == 0) continue;
            Assert.True(tile.UpLayer);
            Assert.Equal(5, tile.Palette);
            ink += opaque;
        }
        Assert.Equal(3276, ink);
        Assert.Equal(new[] { BaseEngine.LowerPass.Bg2Low, BaseEngine.LowerPass.Obj0,
            BaseEngine.LowerPass.Bg1Low, BaseEngine.LowerPass.Obj1, BaseEngine.LowerPass.Bg2High },
            BaseEngine.LowerPasses(scroll.UpperBackgroundOverTerrain).ToArray());
    }

    [Theory]
    [InlineData("Blast", 0x85CAE0)]
    [InlineData("Charge", 0x85CB00)]
    [InlineData("Jaw", 0x85F0A0)]
    [InlineData("JawHit", 0x85B7E0)]
    [InlineData("JawCharge", 0x85F0C0)]
    public void ColorRowsUseTheStageElevenTransfers(string variant, int address)
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp", "Assets", "ROMs", "ShittyDash.mmx"));
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", rom.Sha1);
        using var row = typeof(DRexRoom).Assembly.GetManifestResourceStream($"X1Fortress.A0.{variant}.bin");
        Assert.NotNull(row);
        Assert.Equal(32, row.Length);
        var colors = new byte[32];
        row.ReadExactly(colors);
        Assert.Equal(rom.Read(address, colors.Length), colors);
    }

    [Fact]
    public void BothProjectileSlotsUseTheBlastPalette()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        var room = Enter(stage);
        for (int t = 1; t <= 245; t++) stage.Tick();
        var game = stage.Game;
        Assert.True(DRexShot.Fire(room, room.Head!.Origin + (0, 26)));
        var first = Assert.Single(game.Entities.OfType<DRexShot>());
        Assert.True(DRexShot.Fire(room, first.Origin, first));
        var parts = game.Entities.OfType<DRexShot>().ToArray();
        Assert.Equal(2, parts.Length);
        Assert.All(parts, shot =>
        {
            Assert.Equal((byte)5, shot.OriginalObjectPalette);
            Assert.Equal((byte)2, shot.OriginalObjectPriority);
            Assert.Equal("DRexBlast", shot.PaletteName);
            Assert.True(shot.MirrorAnimationFromDirection);
            Assert.Equal(Direction.LEFT, shot.Direction);
            Assert.Equal(Direction.RIGHT, shot.DefaultDirection);
        });
        Assert.Equal((byte)4, room.Head.OriginalObjectPalette);
        // Compare opaque pixels, including overlapping cannon pieces, after
        // the packaged L8 crop. The second count distinguishes OBJ 5 from 4.
        var normal = room.Head.Palette;
        var blast = first.Palette;
        Assert.NotNull(normal);
        Assert.NotNull(blast);
        Assert.NotSame(normal, blast);
        Assert.Same(normal, first.SpriteSheet.CurrentPalette);
        foreach (var (image, opaque, changed) in new[]
        {
            (7, 148, 140), (8, 74, 70), (11, 692, 550), (13, 692, 550),
            (15, 24, 20), (18, 188, 108), (19, 828, 660), (20, 810, 594), (21, 794, 590)
        })
        {
            var frame = first.SpriteSheet.GetFrame(image);
            var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(frame.Texture);
            Assert.Equal(XSharp.Graphics.Format.L8, texture.Format);
            int ink = 0, different = 0, visible = 0, visibleChanges = 0;
            for (int y = 0; y < texture.Height; y++)
            for (int x = 0; x < texture.Width; x++)
            {
                byte index = texture.Bytes[y * texture.Pitch + x];
                if (index == 0) continue;
                ink++;
                bool changedColor = normal.GetColor(index).ToBgra() != blast.GetColor(index).ToBgra();
                if (changedColor) different++;
                int dx = frame.BoundingBox.Left.Floor() + x;
                if (first.MirrorAnimationFromDirection && first.Direction != first.DefaultDirection) dx = -1 - dx;
                if (dx < 0) continue;
                visible++;
                if (changedColor) visibleChanges++;
            }
            Assert.Equal((image, opaque, changed), (image, ink, different));
            // The last sample in the original is centered on the left screen edge.
            if (image == 21) Assert.Equal((402, 298), (visible, visibleChanges));
        }
    }

    [Fact]
    public void CannonAlternatesTheHeadAndJawTogetherAndLeavesTheShotOnRowFive()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        var room = Enter(stage);
        var game = stage.Game;
        game.PlayerGodMode = true;
        game.RNG.UpdateSeed(0x1234);
        for (int t = 0; t < 2400 && room.Head?.Control.Shoot != true; t++) stage.Tick();
        var head = Assert.IsType<DRexHead>(room.Head);
        Assert.True(head.Control.Shoot);
        Assert.Null(head.Control.JawWrite);
        for (int t = 1; t <= 121; t++)
        {
            stage.Tick();
            bool pulse = t < 120 && (game.Player.X1LogicCounter & 1) != 0;
            var row = pulse ? DRexColor.Charge : DRexColor.Normal;
            Assert.Equal(row, head.Control.Color);
            Assert.Equal(t <= 120 ? row : (DRexColor?)null, head.Control.JawWrite);
            Assert.Equal((byte)row, head.OriginalObjectPalette);
            Assert.Same(game.GetPaletteByName(pulse ? "DRexCharge" : "DRex"), head.Palette);
            var jaw = game.GetPaletteByName(pulse ? "DRexJawCharge" : "DRexJaw");
            for (int index = 0; index < 16; index++)
                Assert.Equal(jaw.GetColor(index), game.BackgroundPalette.GetColor(80 + index));
            var shots = game.Entities.OfType<DRexShot>().Where(s => s.Alive).ToArray();
            Assert.NotEmpty(shots);
            Assert.All(shots, shot =>
            {
                Assert.Same(game.GetPaletteByName("DRexBlast"), shot.Palette);
                Assert.Equal(Direction.LEFT, shot.Direction);
            });
        }
    }

    [Fact]
    public void HeadHitLeadsTheJawAndRejectsDamageThroughExpiry()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        var room = Enter(stage);
        var game = stage.Game;
        for (int t = 1; t <= 245; t++) stage.Tick();
        var head = Assert.IsType<DRexHead>(room.Head);
        var player = game.Player;
        game.PlayerGodMode = true;
        var baseRow = head.Palette;
        Assert.NotNull(baseRow);
        Assert.Same(baseRow, head.SpriteSheet.CurrentPalette);
        var previous = Enumerable.Range(80, 16).Select(game.BackgroundPalette.GetColor).ToArray();
        player.Hurt(head, 1);
        for (int t = 246; t <= 306; t++)
        {
            if (t is 247 or 248 or 305 or 306) player.Hurt(head, 1);
            stage.Tick();
            Assert.Equal(31, head.Control.Health);
            Assert.Equal(306 - t, head.Control.Hurt);
            bool hit = t == 246 || (t & 1) != 0;
            Assert.Equal((byte)(hit ? 0 : 4), head.OriginalObjectPalette);
            Assert.Same(hit ? game.GetPaletteByName("flashingPalette") : baseRow, head.Palette);
            var jaw = game.GetPaletteByName(hit ? "DRexJawHit" : "DRexJaw");
            for (int index = 0; index < 16; index++)
                Assert.Equal(t == 246 ? previous[index] : jaw.GetColor(index), game.BackgroundPalette.GetColor(80 + index));
        }
        player.Hurt(head, 1);
        stage.Tick();
        Assert.Equal(30, head.Control.Health);
        Assert.Equal(60, head.Control.Hurt);
    }
}
