using XSharp.Engine.Content;
using XSharp.Engine.Games;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3FusionEntryTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StandardDoorToBattleMatchesTheOfficersAndBothBackgrounds(bool visiting)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true) { ProfileOverride = visiting ? PlayerProfile.X2 : PlayerProfile.X3 };
        stage.LoadX3(10, 2, levelTest: true);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var player = game.Player;
        var boss = Assert.Single(game.Entities.OfType<Godkarmachine>());
        var door = game.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle && d.Origin.Y > 1792 && d.Origin.Y < 2048);
        for (int t = 0; t < 500 && (!player.Alive || !player.Landed || player.InputLocked || player.PlayerSpawning); t++)
            stage.Tick();
        if (visiting) game.EquipArmor(ArmorLoadout.FromParts(ArmorParts.Helmet | ArmorParts.Arms |
            ArmorParts.Legs | ArmorParts.Body, OriginalGame.X2));
        // Enter the reference at the checkpoint with the three $33 programs
        // on frame 3, six ticks left. No state corrections during playback.
        for (int t = 0; t < 44; t++) stage.Tick();
        var cycles = game.Entities.OfType<PaletteAnimation>().Where(a => a.Alive && !a.MarkedToRemove).ToArray();
        Assert.Equal(3, cycles.Length);
        Assert.All(cycles, c => Assert.Equal((3, 6), (c.AnimationFrame, c.Remaining)));
        player.AlignX3LogicClock(72);
        player.AlignX3TaskClock(0);

        var calls = Mock.Get(game).Invocations;
        var layers = new List<Layer>();
        foreach (var grid in new Layout[] { game.World.ForegroundLayout, game.World.BackgroundLayout })
        foreach (var scene in grid.Where(s => s != null).Distinct())
        {
            Mock.Get(scene).Protected().Setup("RenderLayer", ItExpr.IsAny<int>(), ItExpr.IsAny<ITexture>(),
                    ItExpr.IsAny<Palette>(), ItExpr.IsAny<FadingControl>(), ItExpr.IsAny<Box>())
                .Callback<int, ITexture, Palette, FadingControl, Box>((plane, atlas, pal, fade, box) =>
                    layers.Add(new Layer(scene, calls.Count, plane, atlas, pal, fade, box)));
        }

        using var doorImages = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var windowImages = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var panel = Assert.Single(game.Entities.OfType<BossDoorSprite>().Where(p => p.Door == door));
        byte[] panelImage = new byte[16 * 48 * 4], windowImage = new byte[256 * 224 * 4];
        using var motion = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var officers = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var room = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var textures = new HashSet<ITexture>();
        var indices = new byte[256 * 224];
        var screen = new int[256 * 224];
        var rgb = new byte[3 * screen.Length];
        var covered = 0;
        using var waitPlane = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var waitImages = new List<byte>();
        var playerFrames = new Dictionary<ITexture, byte>();
        void IncludeWait(string name, int index, byte image)
        {
            var frame = player.SpriteSheet.GetFrameSequence(name)[index];
            var texture = frame.Texture;
            if (visiting)
            {
                Assert.True(game.TryGetPlayerArmorLayers(frame, game.PlayerArmorEquipment, out var layers));
                Assert.NotSame(frame, layers.Base);
                Assert.NotNull(layers.Arms);
                Assert.NotNull(layers.Legs);
                Assert.NotNull(layers.Body);
                texture = layers.Base.Texture;
            }
            playerFrames[texture] = image;
        }
        var stand = player.SpriteSheet.GetFrameSequence("Stand");
        for (int i = 0; i < stand.Count; i++)
            IncludeWait("Stand", i, stand[i].SourceBox.Left.Floor() switch
            {
                226 => 0, 261 => 1, 295 => 2, _ => throw new InvalidOperationException("Unexpected idle pose")
            });
        IncludeWait("X3Talking", 0, 99);
        if (!visiting)
            IncludeWait("X3Talking", 1, 99);

        void Track(Sprite actor)
        {
            var pose = actor.CurrentAnimation;
            if (actor.Visible)
                textures.Add(actor.SpriteSheet.GetFrameSequence(pose.FrameSequenceName)[pose.CurrentFrame].Texture);
        }

        for (int n = 1230; n <= 2678; n++)
        {
            var keys = game.Camera.Left.Floor() != 5632 ? Keys.RIGHT : n % 6 < 2 ? Keys.JUMP : Keys.NONE;
            layers.Clear();
            if (n >= 2182) stage.TickAndRender(keys);
            else stage.Tick(keys);
            int mode = door.State switch
            {
                BossDoorState.OPENING => 4,
                BossDoorState.OPEN => 6,
                BossDoorState.CLOSING => 8,
                _ => n < 1554 ? 2 : 0
            };
            var state = boss.Control;
            Record(motion, game.Camera.Left.Floor(), game.Camera.Top.Floor(), player.X3TaskCounter, player.X3LogicCounter,
                player.Origin.X.RawValue >> 8, player.Origin.Y.RawValue >> 8, player.Velocity.X.RawValue >> 8,
                player.Velocity.Y.RawValue >> 8, boss.PausesX3PaletteCycles ? 1 : 0, mode);
            if (mode is 4 or 8)
            {
                calls.Clear();
                game.DrawWorldActors(0);
                game.DrawWorldActors(1);
                var animation = panel.CurrentAnimation;
                var texture = panel.SpriteSheet.GetFrameSequence(animation.FrameSequenceName)[animation.CurrentFrame].Texture;
                var call = Assert.Single(calls.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)
                    && ReferenceEquals(i.Arguments[0], texture)));
                var box = (Box)call.Arguments[3];
                var camera = game.ObserveForegroundScroll();
                Record(doorImages, mode, (box.Left - camera.X).Floor(), (box.Top - camera.Y).Floor());
                X3DopplerOverlay.AppendPixels(doorImages, panelImage, texture);
            }
            if (n is >= 1606 and < 2182)
            {
                var dialogue = game.Entities.OfType<X3CapsuleDialogueHUD>()
                    .SingleOrDefault(h => h.Alive && !h.MarkedToRemove && h.Visible);
                dialogue?.Render(game);
                X3DopplerOverlay.AppendPixels(windowImages, windowImage, dialogue?.SpriteSheet.GetFrame(0).Texture);
            }
            if (n == 1553) Assert.Equal(BossDoorState.CLOSING, door.State);
            if (n == 1554) Assert.Equal(BossDoorState.READY, door.State);
            if (n == 1572) Assert.Empty(game.Entities.OfType<GodkarmachinePart>().Where(p => p.Alive));
            if (n >= 1555)
            {
                if (n < 2182)
                {
                    calls.Clear();
                    player.Render(game);
                }
                var draws = calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite) &&
                    playerFrames.ContainsKey((ITexture)c.Arguments[0])).ToArray();
                Assert.NotEmpty(draws);
                var image = playerFrames[(ITexture)draws[^1].Arguments[0]];
                Assert.Equal(!visiting && image == 99 ? 2 : 1, draws.Length);
                if (n == 2678)
                {
                    // $05:8F83 releases the wait before the first combat draw.
                    Assert.False(player.InputLocked);
                    Assert.Null(boss.PlayerWaitImage);
                    Assert.Equal((byte)0, image);
                }
                waitImages.Add(image);
                if (!visiting)
                {
                    var pixels = X2IndexedActorPlane.Compose(game.ObserveForegroundScroll(), draws, null);
                    waitPlane.AppendData(MemoryMarshal.AsBytes(pixels.AsSpan()));
                }
            }
            if (n < 1574) continue;
            if (n == 1606) Assert.Equal(FusionPhase.Dialogue, state.Phase);
            if (n == 2182) Assert.Equal((FusionPhase.Merge, 0), (state.Phase, state.Timer));
            if (n == 2212) Assert.Equal(FusionPhase.Flash, state.Phase);
            if (n == 2277) Assert.Equal((FusionPhase.Reveal, 335), (state.Phase, state.Timer));
            if (n == 2612) Assert.Equal(FusionPhase.Filling, state.Phase);
            if (n == 2678) Assert.True(state.Fighting);
            if (n is >= 2181 and < 2550)
                Assert.All(cycles, c => Assert.Equal((2, 4), (c.AnimationFrame, c.Remaining)));
            if (n == 2550) Assert.All(cycles, c => Assert.Equal((2, 3), (c.AnimationFrame, c.Remaining)));
            if (n is >= 2277 and < 2612)
                Assert.Equal(1792 - System.Math.Clamp((n - 2295) * 16, 0, 256), boss.BackgroundCameraPosition.Y.Floor());

            textures.Clear();
            var view = game.ObserveForegroundScroll();
            if (n < 2277)
            {
                var pair = game.Entities.OfType<GodkarmachinePart>().Where(p => p.Alive && !p.MarkedToRemove)
                    .OrderBy(p => p.SpriteSheetName, StringComparer.Ordinal).ToArray();
                Assert.Equal(2, pair.Length);
                foreach (var part in pair)
                {
                    Track(part);
                    Record(officers, part.Origin.X.Floor(), part.Origin.Y.Floor(), System.Math.Abs(state.ArrivalY - 160),
                        -(state.ArrivalStep.RawValue >> 8), part.CurrentAnimation.CurrentFrame);
                }
                if (n < 2182)
                {
                    calls.Clear();
                    game.DrawWorldActors(0);
                    game.DrawWorldActors(1);
                }
                var actors = calls.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)
                    && textures.Contains((ITexture)i.Arguments[0])).ToArray();
                Array.Clear(indices);
                var pixels = X2IndexedActorPlane.Compose(view, actors, indices);
                covered += indices.Count(p => p != 0);
                officers.AppendData(indices);
                officers.AppendData(MemoryMarshal.AsBytes(pixels.AsSpan()));
            }
            else Track(boss);

            if (n < 2182) continue;
            Array.Clear(screen);
            int slot = 0;
            foreach (var call in calls.ToArray())
            {
                foreach (var layer in layers)
                    if (layer.Slot == slot) layer.Paint(screen, view);
                slot++;
                if (call.Method.Name == nameof(BaseEngine.RenderSprite) && textures.Contains((ITexture)call.Arguments[0]))
                {
                    var pixels = X2IndexedActorPlane.Compose(view, [call], null);
                    var fade = (FadingControl)call.Arguments[2];
                    for (int i = 0; i < screen.Length; i++)
                        if ((uint)pixels[i] >> 24 != 0)
                            screen[i] = FadingControl.Apply(Color.FromBgra(pixels[i]), fade).ToBgra();
                }
                else if (call.Method.Name == "FillRectangle" && (Color)call.Arguments[1] == Color.White)
                {
                    var r = (XSharp.Math.Geometry.RectangleF)call.Arguments[0];
                    Assert.InRange(r.Y, 0, 223);
                    Assert.InRange(r.Height, 1, 224 - r.Y);
                    int left = System.Math.Max(0, (int)r.X), right = System.Math.Min(256, (int)(r.X + r.Width));
                    for (int y = (int)r.Y; y < (int)(r.Y + r.Height); y++)
                        screen.AsSpan(y * 256 + left, right - left).Fill(Color.White.ToBgra());
                }
            }
            // Only X and the two gauge boxes are out of scope. Live window
            // writes also split the first 1..13 scanlines on the console.
            for (int i = 0; i < screen.Length; i++)
            {
                int x = i % 256, y = i / 256;
                bool mask = x is >= 9 and <= 22 && y is >= 44 and <= 95 ||
                    x is >= 13 and <= 42 && y is >= 157 and <= 190 ||
                    x is >= 233 and <= 246 && y is >= 12 and <= 95;
                var color = Color.FromBgra(mask ? 0 : screen[i]);
                rgb[i * 3] = (byte)(color.R >> 3);
                rgb[i * 3 + 1] = (byte)(color.G >> 3);
                rgb[i * 3 + 2] = (byte)(color.B >> 3);
            }
            room.AppendData(rgb);
        }
        Assert.Multiple(
            () => Assert.Equal("3A03C7CFC9A0C9582A19C4081574D6A4A0578A0DDB32565B8F085680C4CD8F90", Convert.ToHexString(doorImages.GetHashAndReset())),
            () => Assert.Equal("F971E25BBBF249C98B85B486F8253B1991B0B222274D836B7038E350D92ACE3A", Convert.ToHexString(windowImages.GetHashAndReset())));
        Assert.Equal(1124, waitImages.Count);
        Assert.Equal(80, waitImages.Count(i => i == 99));
        Assert.Equal("E57651A0F859689F10DBCE9BA0C957C084FB265175EB95F2DB53E20208268AC0",
            Convert.ToHexString(SHA256.HashData(CollectionsMarshal.AsSpan(waitImages))));
        if (!visiting)
            Assert.Equal("CA4019720B172B87DC0BE7AD6762B64C1A6485E15A77EDF0D98B2B708E4C8DF7",
                Convert.ToHexString(waitPlane.GetHashAndReset()));
        Assert.Equal(3032694, covered);
        Assert.Equal("CC8264B50B2209A7DBBC45EB17024C23E9FCA3EBBE3C7CA89FC1C97049584F6B", Convert.ToHexString(officers.GetHashAndReset()));
        // Compare the actual 497 images, including both sides of each register write.
        Assert.Equal("5F6E2F8FACA7C495FA4388D55438B4AE93A0D2B6EF2EE581C935C9F54F6404E6", Convert.ToHexString(room.GetHashAndReset()));
        Assert.Equal("E18C65ABD507821A12B058706356FC3EE07F198CC1963279FF9B9294F2E1A230", Convert.ToHexString(motion.GetHashAndReset()));
    }

    private static void Record(IncrementalHash hash, params int[] fields) =>
        hash.AppendData(MemoryMarshal.AsBytes(fields.AsSpan()));

    // Replay each real scene submission at 1:1. The atlas contains 16x16
    // maps, each quadrant has its own priority and transparent bank entry.
    private sealed record Layer(Scene Scene, int Slot, int Plane, ITexture Atlas, Palette Palette, FadingControl Fade, Box Box)
    {
        internal void Paint(int[] screen, Vector camera)
        {
            int left = (Box.Left - camera.X).Floor(), top = (Box.Top - camera.Y).Floor();
            if (left >= 256 || top >= 224 || left <= -256 || top <= -256) return;
            var data = Assert.IsType<LevelReaderTests.MemoryTexture>(Atlas);
            var colors = Enumerable.Range(0, Palette.Count)
                .Select(i => FadingControl.Apply(Palette.GetColor(i), Fade).ToBgra()).ToArray();
            for (int y = 0; y < 256; y += 8)
            for (int x = 0; x < 256; x += 8)
            {
                var map = Scene.GetMapFrom((x, y));
                var cell = map?[y / 8 % 2, x / 8 % 2];
                if (cell == null || cell.UpLayer != (Plane == 1)) continue;
                int src = (map.ID / 32 * 16 + (y & 8)) * data.Pitch + map.ID % 32 * 16 + (x & 8);
                for (int v = 0; v < 8; v++)
                for (int u = 0; u < 8; u++)
                {
                    int sx = left + x + u, sy = top + y + v;
                    if ((uint)sx >= 256 || (uint)sy >= 224) continue;
                    int index = data.Bytes[src + v * data.Pitch + u];
                    if (index != 0 && (uint)colors[index] >> 24 != 0)
                        screen[sy * 256 + sx] = colors[index];
                }
            }
        }
    }
}
