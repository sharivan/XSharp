using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Neo = XSharp.Bosses.X2.X2NeoSigmaControl.Phase;
using Zero = XSharp.Bosses.X2.X2FinalZeroControl.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed partial class X2SigmaShaftTests
{
    private const string Program = "animations/palette-3B.json";

    // B275 CPU control. Hash the 15 visible little-endian BGR555 words of
    // each row selected from $05:F094..F133, excluding the transparent entry.
    private static readonly string[] Shaft =
    [
        "BE7C23234E021F8DB18FDDF16644D3EB925D8F675147F776829276EF5BB42F7F",
        "48DF7D210DC3157568A56DDEE499C0D7768BC041597D42268EC8A72D3AECD56C",
        "3A72C80C51E01FCF8CB8670CEDD8EE587AB74EFD01DD4EE21BEA582D26F6CC9C",
        "72E32EDA34AF130148A49B50A1A4FA8028B6B9005DE3C1B1DD507E465437CA43",
        "E5351EC86491CCD14A1A3FAD06CFB96EC3CCAC60CD0B2462565D1AD8CD152C38"
    ];

    private static ushort ColorWord(Palette palette, int slot)
    {
        var c = palette.GetColor(slot);
        return (ushort)(c.R >> 3 | (c.G >> 3) << 5 | (c.B >> 3) << 10);
    }

    private static string VisibleHash(Palette palette)
    {
        Span<byte> packed = stackalloc byte[30];
        for (int i = 0; i < 15; i++)
            BinaryPrimitives.WriteUInt16LittleEndian(packed[(2 * i)..], ColorWord(palette, 97 + i));
        return Convert.ToHexString(SHA256.HashData(packed));
    }

    private static int BandSum(Palette palette, int first)
    {
        int level = 0;
        for (int i = 1; i < 16; i++)
        {
            var c = palette.GetColor(first + i);
            level += (c.R >> 3) + (c.G >> 3) + (c.B >> 3);
        }
        return level;
    }

    private static void SkipDialogue(BaseEngine game)
    {
        foreach (var hud in game.Entities.OfType<X2CapsuleDialogueHUD>()) hud.InputOverride = Keys.START;
    }

    private sealed record PlaneSample(int Visit, string Bg1, string Bg2, int Visible, string Shade);

    private static Dictionary<int, PlaneSample> ReadPlanes([CallerFilePath] string source = "")
    {
        var path = Path.Combine(Path.GetDirectoryName(source)!, "..", "docs", "parity", "cloud-reviews",
            "b275-sigma-shaft-alignment.json");
        var samples = JsonSerializer.Deserialize<PlaneSample[]>(File.ReadAllBytes(path),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })!;
        return samples.ToDictionary(s => s.Visit);
    }

    // Sample the indexed atlas actually passed to RenderLayer, retaining
    // priority in bit 7. Transparent slots contribute zero regardless of row.
    private static byte[] Plane(Layout layout, int left, int top)
    {
        var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(layout.Tilemap);
        var pixels = new byte[256 * 224];
        for (int line = 0; line < 224; line++)
        {
            int y = top + 1 + line;
            for (int x = 0; x < 256; x += 16)
            {
                var map = layout.GetMapFrom(new Vector(left + x, y) + Consts.WORLD_OFFSET);
                if (map == null) continue;
                int start = (map.ID / 32 * 16 + (y & 15)) * texture.Pitch + map.ID % 32 * 16;
                for (int i = 0; i < 16; i++)
                {
                    int slot = texture.Bytes[start + i];
                    if ((slot & 15) != 0)
                        pixels[line * 256 + x + i] = (byte)(slot | (map[(y >> 3) & 1, i >> 3].UpLayer ? 128 : 0));
                }
            }
        }
        return pixels;
    }

    private static void CheckProjection(BaseEngine game, PlaneSample expected)
    {
        int y = game.Camera.LeftTop.Y.Floor();
        var a = Plane(game.World.ForegroundLayout, 3584, y);
        var b = Plane(game.World.BackgroundLayout, 1792, (y >> 1) + 128);
        Assert.Equal(expected.Bg1, Convert.ToHexStringLower(SHA256.HashData(a)));
        Assert.Equal(expected.Bg2, Convert.ToHexStringLower(SHA256.HashData(b)));
        var words = new byte[2 * a.Length];
        int count = 0;
        for (int i = 0; i < a.Length; i++)
        {
            // Mode 1, restricted to the two backgrounds. BG1 wins ties.
            bool fg = a[i] != 0 && (a[i] >= 128 || b[i] < 128);
            int slot = (fg ? a[i] : b[i]) & 127;
            if (slot is < 97 or > 111) continue;
            var palette = fg ? game.ForegroundPalette : game.BackgroundPalette;
            BinaryPrimitives.WriteUInt16LittleEndian(words.AsSpan(2 * count++), ColorWord(palette, slot));
        }
        Assert.Equal(expected.Visible, count);
        Assert.Equal(expected.Shade, Convert.ToHexStringLower(SHA256.HashData(words.AsSpan(0, 2 * count))));
    }

    private static void CheckLayerOrigins(BaseEngine game, int cameraY)
    {
        // $00:E07B shifts the camera before applying the checkpoint offset.
        // Inspect actual low and high submissions for each visible page.
        void Check(Layout grid, int x, int y, Palette palette, Action<int> draw)
        {
            for (int row = (y + 1) >> 8; row <= (y + 224) >> 8; row++)
            {
                var scene = Mock.Get(grid[row, x >> 8]);
                for (int layer = 0; layer < 2; layer++)
                {
                    scene.Invocations.Clear();
                    draw(layer);
                    Assert.Contains(scene.Invocations, i => i.Method.Name == "RenderLayer" &&
                        (int)i.Arguments[0] == layer && ReferenceEquals(i.Arguments[1], grid.Tilemap) &&
                        ReferenceEquals(i.Arguments[2], palette) && i.Arguments[^1] is Box box &&
                        box.Left == 3584 && box.Top == cameraY + (row << 8) - y + Consts.WORLD_OFFSET.Y);
                }
            }
        }

        var fg = game.World.ForegroundLayout;
        var bg = game.World.BackgroundLayout;
        Check(fg, 3584, cameraY, game.ForegroundPalette, fg.Render);
        Check(bg, 1792, (cameraY >> 1) + 128, game.BackgroundPalette, bg.Render);
    }

    // CPU visits following $29:C3D8. At D319 the $9E command takes ownership
    // without moving, then gravity accelerates again in the scripted descent.
    private static int FallDistance(int updates)
    {
        int n = System.Math.Min(updates, 23);
        return 32 * n * (n + 1) + 1472 * (updates - n);
    }

    private static int CheckMotion(Player p, X2NeoSigma neo, int d, int releaseX256, int held, int lowerSteps)
    {
        int walk = 256 * System.Math.Min(d - 1, 4) + 376 * System.Math.Clamp(d - 6, 0, 45);
        int air = 376 * System.Math.Max(0, System.Math.Min(d, held) - 52);
        int approach = 376 * System.Math.Clamp(d - 641, 0, lowerSteps);
        int x256 = releaseX256 + walk + air - approach;
        int first = System.Math.Clamp(d - 52, 0, 266);
        int second = System.Math.Max(0, d - 319);
        int y256 = System.Math.Min(3503 * 256, 447 * 256 + FallDistance(first) + FallDistance(second));
        Assert.Equal((d, x256, y256, d <= 50 || d >= 607),
            (d, p.Origin.X.RawValue >> 8, p.Origin.Y.RawValue >> 8, p.Landed));
        if (d is >= 318 and <= 640)
        {
            var pose = Assert.IsAssignableFrom<IPlayerPoseEffect>(neo).GetPlayerPose(p);
            if (d is 318 or 640) Assert.Null(pose);
            else
            {
                int offset = d < 608 ? 15 : 0;
                Assert.InRange(Assert.IsType<PlayerPoseOverlay>(pose).Base, offset, offset + 1);
                Assert.Equal(d < 608, p.Falling);
                Assert.Equal(d >= 608, p.Standing);
                Assert.True(p.InputLocked);
                Assert.Equal((0, System.Math.Min(1408, 64 * second)),
                    (p.Velocity.X.RawValue >> 8, p.Velocity.Y.RawValue >> 8));
            }
        }
        if (d == 1) Assert.Equal(Vector.NULL_VECTOR, p.Velocity);
        if (d >= 640)
        {
            // Action $3A retains the terminal speed even while grounded.
            // Accepting the horizontal target changes the pose, not $1A.
            bool walking = d >= 641 && d < 642 + lowerSteps;
            Assert.Equal((d, d == 640 ? 0 : -376, 1408), (d, p.Velocity.X.RawValue >> 8, p.Velocity.Y.RawValue >> 8));
            Assert.Equal(walking, p.Walking);
            Assert.Equal(walking ? Direction.LEFT : Direction.RIGHT, p.Direction);
        }
        if (d is 320 or 607) Assert.Equal(Neo.Descent, neo.Control.State);
        if (d == 608) Assert.Equal(Neo.Settle, neo.Control.State);
        return y256;
    }

    [Theory]
    [InlineData(3409, 52, 3648, 930128, 48, false)]
    [InlineData(3410, 54, 3649, 930008, 49, false)]
    [InlineData(3410, 54, 3649, 930008, 49, true)]
    public void AllPartsCorridorFollowsTheReleaseAndTheScriptedDescent(
        int startX, int held, int lockX, int releaseX256, int lowerSteps, bool exhaustSmallSlots)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        stage.LoadX2(5, 0, variant: StageVariant.X2Final);
        ((CampaignContext)game.GameManager.Context).ZeroParts = X2ZeroParts.All;
        var zero = Assert.Single(game.Entities.OfType<X2FinalZero>());
        for (int t = 0; t < 370; t++) stage.Tick();
        game.Player.Origin = (startX, 440);
        game.Camera.LeftTop = (3282, 272);
        for (int t = 0; t < 450; t++) stage.Tick();
        for (int t = 0; t < 5000 && zero.Control.State != Zero.Done; t++)
        {
            SkipDialogue(game);
            bool waiting = zero.Control.State == Zero.Waiting;
            stage.Tick(waiting ? Keys.RIGHT : Keys.NONE);
            if (waiting && zero.Control.State == Zero.Lock) Assert.Equal(lockX, game.Player.Origin.X.Floor());
        }
        Assert.Equal(Zero.Done, zero.Control.State);
        Assert.Equal(releaseX256, game.Player.Origin.X.RawValue >> 8);
        var neo = Assert.Single(game.Entities.OfType<X2NeoSigma>());
        var pool = SnesObjectPoolController.GetOrCreate(game, 0x1818, 32, 40).Pool;
        int blocked = 0, active = 0;
        PaletteAnimation? firstChild = null;
        var reference = ReadPlanes();
        Assert.Equal(new[] { 354, 367, 380, 393, 406, 554 }, reference.Keys.Order());
        int firstLight = 687 + lowerSteps;
        for (int d = 1; d <= firstLight + 60; d++)
        {
            SkipDialogue(game);
            if (exhaustSmallSlots && neo.Control.State == Neo.Darken)
            {
                Assert.Equal(320, d);
                while (pool.HasFree) Assert.True(pool.TryAllocate(5000 + blocked++, out _));
            }
            stage.Tick(d <= held ? Keys.RIGHT : Keys.NONE);
            // Free immediately. A failed native allocation must not be retried.
            while (blocked > 0) pool.Release(5000 + --blocked, Vector.NULL_VECTOR);
            int y256 = CheckMotion(game.Player, neo, d, releaseX256, held, lowerSteps);
            if (d < 354) continue;
            int k = d - 354;
            int cameraY = System.Math.Min(3328, (y256 >> 8) - 128);
            Assert.Equal(new Vector(3584, cameraY), game.Camera.LeftTop);
            if (k is 0 or 13 or 26 or 39 or 52 or 200 or 253 || d == firstLight)
                CheckLayerOrigins(game, cameraY);
            if (!exhaustSmallSlots && reference.TryGetValue(d, out var sample))
                CheckProjection(game, sample);
            int step = exhaustSmallSlots ? 0 : System.Math.Min(4, k / 13);
            Assert.Equal(Shaft[step], VisibleHash(game.ForegroundPalette));
            Assert.Equal(Shaft[step], VisibleHash(game.BackgroundPalette));
            var child = game.Entities.OfType<PaletteAnimation>().SingleOrDefault(a => a.Program == Program);
            if (child != null)
            {
                active++;
                firstChild ??= child;
                Assert.Same(firstChild, child);
                Assert.True(child.Alive);
                if (step > 0)
                {
                    Assert.Equal(new XSharp.Graphics.Color(0, 0, 40, 0), game.ForegroundPalette.GetColor(96));
                    Assert.Equal(new XSharp.Graphics.Color(0, 0, 40, 0), game.BackgroundPalette.GetColor(96));
                }
                Assert.Equal((step, 13 - System.Math.Min(k, 199) % 13), (child.AnimationFrame, child.Remaining));
            }
            if (d >= firstLight && (d - firstLight) % 15 == 0)
            {
                (int, int)[] light = [(75, 75), (275, 122), (365, 182), (476, 234), (610, 304)];
                foreach (var palette in new[] { game.ForegroundPalette, game.BackgroundPalette })
                    Assert.Equal(light[(d - firstLight) / 15], (BandSum(palette, 16), BandSum(palette, 80)));
            }
        }
        Assert.Equal(exhaustSmallSlots ? 0 : firstLight + 60 - 354 + 1, active);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DynamicSmallProgramArmsThenWaitsForLivePlayerInsideHalfOpenBounds(bool limited)
    {
        using var stage = new PackagedStage(limited);
        var game = stage.Game;
        stage.LoadX2(5, 0, levelTest: true, variant: StageVariant.X2Final);
        for (int i = 0; i < 370; i++) stage.Tick();
        var sigma = Assert.Single(game.Entities.OfType<X2NeoSigma>());
        var player = game.Player;
        X2BossRoom.SetRoom(new Box(3584, 3328, 256, 224));
        game.Camera.FocusOn = null!;
        game.Camera.NoConstraints = true;
        game.Camera.LeftTop = (3584, 3328);
        game.Camera.NoConstraints = false;
        game.CameraConstraintsBox = new Box(3584, 3328, 256, 224);
        player.Origin = (3632, 3503);
        if (!sigma.Alive && !sigma.Spawning) sigma.Spawn();
        for (int t = 0; t < 60 && sigma.Control.State != Neo.Darken; t++) stage.Tick();
        Assert.Equal(Neo.Darken, sigma.Control.State);
        Assert.DoesNotContain(game.Entities.OfType<PaletteAnimation>(), a => a.Program == Program);
        stage.Tick();
        Assert.Equal(Neo.Descent, sigma.Control.State);
        Assert.True(player.Landed && player.Standing);
        Assert.InRange(Assert.IsType<PlayerPoseOverlay>(sigma.GetPlayerPose(player)).Base, 0, 1);
        var actor = Assert.Single(game.Entities.OfType<PaletteAnimation>(), a => a.Program == Program);
        Assert.True(actor.Alive);
        Assert.Equal(new Vector(3712, 3328), actor.PixelOrigin);
        Assert.Equal(0, actor.Remaining);
        if (limited)
        {
            var pool = SnesObjectPoolController.GetOrCreate(game, 0x1818, 32, 40).Pool;
            Assert.True(pool.TryGetOwnedSlot(actor.Index, out var slot));
            Assert.Equal(slot.Address, actor.CameraEventSlotAddress);
        }

        void Visit(int x, int y, int remaining)
        {
            player.Origin = (x, y);
            actor.AdvanceSequence();
            Assert.Equal(remaining, actor.Remaining);
        }
        Visit(3583, 2048, 0);
        Visit(3584, 2047, 0);
        Visit(3584, 2048, 13);
        Visit(3839, 3199, 13);
        Visit(3838, 3200, 13);
        Visit(3838, 3199, 12);
        player.Health = 0;
        Visit(3712, 2100, 12);
    }
}
