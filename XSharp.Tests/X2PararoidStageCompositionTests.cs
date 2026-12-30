using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2PararoidStageCompositionTests
{
    [Fact]
    public void TheOppositePlateStaysInFrontOfTheRearArmWhenTheChassisTurns()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(1, 1);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        int first = -1, observations = 0;
        bool settled = false;
        for (int tick = 0; tick < 1700; tick++)
        {
            int age = first < 0 ? -1 : tick - first;
            stage.Tick(age switch
            {
                < 0 => Keys.RIGHT,
                < 22 => Keys.NONE,
                < 105 => Keys.RIGHT,
                <= 127 => Keys.RIGHT | Keys.JUMP,
                _ => Keys.RIGHT
            });
            var insect = game.Entities.OfType<PararoidS38>().FirstOrDefault(s => s.Alive);
            if (!settled && insect is { Visible: true } &&
                insect.Assembly?.Opening.Phase == PararoidS38OpeningPhase.Settling)
            {
                CheckLanding(game, insect);
                settled = true;
            }
            if (game.Entities.OfType<PararoidS38CenterVisual>().FirstOrDefault(s => s.Alive && s.Visible) is not { } center)
                continue;
            // The seven parts are already present while the camera pans.
            // Count the turn from the first input accepted after landing.
            if (first < 0 && settled && !game.Player.InputLocked)
                first = tick + 1;
            if (age is not (0 or 264)) continue;
            CheckAssembly(game, center, age);
            if (++observations == 2) break;
        }
        Assert.True(settled);
        Assert.Equal(2, observations);
    }

    private static ITexture Cell(Sprite actor)
    {
        var animation = actor.CurrentAnimation;
        return actor.SpriteSheet.GetFrameSequence(animation.FrameSequenceName)[animation.CurrentFrame].Texture;
    }

    private static void CheckLanding(BaseEngine game, PararoidS38 insect)
    {
        var mock = Mock.Get(game);
        mock.Invocations.Clear();
        game.DrawWorldActors(insect.ObjectPlane);
        var texture = Cell(insect);
        var draw = Assert.Single(mock.Invocations, c => c.Method.Name == nameof(BaseEngine.RenderSprite)
            && ReferenceEquals(c.Arguments[0], texture));
        var pixels = X2IndexedActorPlane.Compose(game, draw);
        Assert.Equal(401, pixels.Count(p => p != 0));
        Assert.Equal(18, Foreground(game, pixels).Count(p => p != 0));
    }

    private static void CheckAssembly(BaseEngine game, PararoidS38CenterVisual center, int age)
    {
        var sides = game.Entities.OfType<PararoidS38Part>().Where(p => p.Alive).ToDictionary(p => p.Motion.Subtype);
        var limbs = game.Entities.OfType<PararoidS38Limb>().Where(p => p.Alive).ToDictionary(p => p.Motion.Subtype);
        Sprite[] parts = [limbs[10], limbs[8], sides[4], center, limbs[6], sides[2], limbs[0]];
        var queue = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        game.ObserveMovieDrawQueues(queue);
        Assert.Equal(parts, parts.OrderBy(p => queue[p].Order));
        foreach (var part in parts)
        {
            Assert.True(part.Visible);
            Assert.Equal(age == 0 ? Direction.LEFT : Direction.RIGHT, part.Direction);
            Assert.Equal((byte)4, part.ReleasedQueue);
            Assert.Equal(0, part.ObjectPlane);
        }
        var mock = Mock.Get(game);
        mock.Invocations.Clear();
        game.DrawWorldActors(0);
        int split = mock.Invocations.Count(c => c.Method.Name == nameof(BaseEngine.RenderSprite));
        game.DrawWorldActors(1);
        var calls = mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
        var textures = parts.Select(Cell).ToArray();
        var draws = calls.Where(c => textures.Contains(c.Arguments[0])).ToArray();
        Assert.Equal(textures, draws.Select(c => (ITexture)c.Arguments[0]));
        var partsOnly = X2IndexedActorPlane.Compose(game, draws);
        var arm = X2IndexedActorPlane.Compose(game, draws[1]);
        var plate = X2IndexedActorPlane.Compose(game, draws[2]);
        var below = X2IndexedActorPlane.Compose(game, calls[..split]);
        var high = Foreground(game, partsOnly);
        var above = X2IndexedActorPlane.Compose(game, calls[split..]);
        VerifyLayers(center, game, partsOnly, age);
        // The two poses put the far plate over the arm. Compare a visible
        // point with distinct colors after both actor passes and the high tiles.
        int witness = age == 0 ? 188 * 256 + 183 : 151 * 256 + 230;
        Assert.Equal(parts[1].Palette.GetColor(15).ToBgra(), arm[witness]);
        Assert.Equal(parts[2].Palette.GetColor(age == 0 ? 14 : 2).ToBgra(), plate[witness]);
        Assert.NotEqual(arm[witness], plate[witness]);
        Assert.Equal(plate[witness], partsOnly[witness]);
        Assert.Equal(plate[witness], below[witness]);
        Assert.Equal(0, high[witness]);
        Assert.Equal(0, above[witness]);

        int overlap = 0, visible = 0;
        for (int i = 0; i < plate.Length; i++)
        {
            if (plate[i] == 0 || arm[i] == 0 || plate[i] == arm[i] || partsOnly[i] != plate[i])
                continue;
            overlap++;
            if (high[i] == 0 && above[i] == 0 && below[i] == plate[i]) visible++;
        }
        Assert.Equal(age == 0 ? (50, 4) : (33, 33), (overlap, visible));
    }

    private static void VerifyLayers(PararoidS38CenterVisual center, BaseEngine game, int[] partsOnly, int age)
    {
        // Both sheets use the same row. Keep the actual facing and translate
        // the seven submissions to a fixed window around the chassis pivot.
        int x = (center.PixelOrigin.X - game.Camera.Left).Floor();
        int y = (center.PixelOrigin.Y - game.Camera.Top).Floor();
        var row = Enumerable.Range(1, 15).ToDictionary(i => center.Palette.GetColor(i).ToBgra(), i => (byte)i);
        var frame = new byte[128 * 128];
        for (int i = 0; i < partsOnly.Length; i++)
        {
            if (partsOnly[i] == 0) continue;
            int u = i % 256 - x + 64;
            int v = i / 256 - y + 64;
            Assert.InRange(u, 0, 127);
            Assert.InRange(v, 0, 127);
            frame[v * 128 + u] = row[partsOnly[i]];
        }
        string expected = age == 0
            ? "7BACF1455D8B69D602E37E06BD97C5D761114133FBD62989FFDD681F3B62123E"
            : "57F7161B7B324F3AD44555B022CB9E2BA6E0ACEA458FA64052848FEF611618DB";
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(frame)));
    }

    // The foreground's high cells are drawn between the two actor passes.
    // The level atlas has already applied both flips and the palette bank.
    private static int[] Foreground(BaseEngine game, int[] actors)
    {
        var grid = game.World.ForegroundLayout;
        var atlas = grid.Tilemap;
        Assert.True(grid.Visible && grid.UpLayerVisible);
        Assert.Equal((512, 512, Format.L8), (atlas.Width, atlas.Height, atlas.Format));
        int[] upper = new int[actors.Length];
        var data = atlas.LockRectangle();
        try
        {
            for (int i = 0; i < actors.Length; i++)
            {
                if (actors[i] == 0) continue;
                int x = i % 256 + game.Camera.Left.Floor();
                int y = i / 256 + game.Camera.Top.Floor();
                var map = grid.GetMapFrom((x, y));
                int u = (x - Consts.WORLD_OFFSET.X.Floor()) & 15;
                int v = (y - Consts.WORLD_OFFSET.Y.Floor()) & 15;
                if (map == null || !map[v >> 3, u >> 3].UpLayer) continue;
                Assert.InRange((int)map.ID, 0, 1023);
                int row = map.ID / 32 * 16 + v;
                int col = map.ID % 32 * 16 + u;
                int index = Marshal.ReadByte(data.DataPointer + row * data.Pitch + col);
                var color = grid.Palette.GetColor(index);
                if (color.A != 0) upper[i] = color.ToBgra();
            }
        }
        finally { atlas.UnlockRectangle(); }
        return upper;
    }
}
