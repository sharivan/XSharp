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
        EnterRoom(stage);
        for (int age = 0; age <= 264; age++)
        {
            stage.Tick(age switch
            {
                < 22 => Keys.NONE,
                < 105 => Keys.RIGHT,
                <= 127 => Keys.RIGHT | Keys.JUMP,
                _ => Keys.RIGHT
            });
            if (age is 0 or 264)
                CheckAssembly(stage.Game, Center(stage.Game), age);
        }
    }

    private static PararoidS38CenterVisual Center(BaseEngine game) =>
        Assert.Single(game.Entities.OfType<PararoidS38CenterVisual>().Where(s => s.Alive && s.Visible));

    private static void EnterRoom(PackagedStage stage)
    {
        stage.LoadX2(1, 1);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        bool settled = false;
        for (int tick = 0; tick < 1700; tick++)
        {
            stage.Tick(Keys.RIGHT);
            var insect = game.Entities.OfType<PararoidS38>().FirstOrDefault(s => s.Alive);
            if (!settled && insect is { Visible: true } &&
                insect.Assembly?.Opening.Phase == PararoidS38OpeningPhase.Settling)
            {
                CheckLanding(game, insect);
                settled = true;
            }
            // All seven parts are already present during the camera pan.
            if (settled && !game.Player.InputLocked && game.Entities.OfType<PararoidS38CenterVisual>().Any(s => s.Alive && s.Visible))
                return;
        }
        Assert.Fail("The first S-38 encounter did not release control.");
    }

    [Fact]
    public void TheAssembledChassisDrawsBothArmsInOrderDuringItsRiseAndFirstAttacks()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        EnterRoom(stage);
        var game = stage.Game;
        var start = game.Camera.LeftTop; // The stage scroll has a separate impact shake.
        using var projected = new MemoryStream();
        using var projectedPlayer = new MemoryStream();
        using var screenWriter = new BinaryWriter(projected);
        using var screenPlayer = new BinaryWriter(projectedPlayer);
        using var parts = new MemoryStream();
        using var player = new MemoryStream();
        using var bodyWriter = new BinaryWriter(parts);
        using var playerWriter = new BinaryWriter(player);
        // linux_x2_pararoid_floor.py. Producers 1776..2269 after control returns.
        for (int age = 0; age < 494; age++)
        {
            // Start the attack comparison with the observed generator word
            // from the end of emergence. The small debris draws are separate.
            if (age == 264)
                game.RNG.UpdateSeed(0x8D7B);
            var buttons = (game.Player.PixelOrigin.X - game.Camera.Left).Floor() < 74 ? Keys.RIGHT : Keys.NONE;
            if ((age + 16) % 22 < 10)
                buttons |= Keys.SHOT;
            stage.Tick(buttons);
            int shake = age is >= 377 and <= 405 && (age & 1) != 0 ? 2 : 0;
            Assert.Equal(start, game.Camera.LeftTop);
            // A headless update defers sampling until the first effect or draw.
            var view = game.EffectCameraLeftTop;
            Assert.Equal(shake, (view.Y - start.Y).Floor());
            Assert.Equal(shake, (game.Camera.EventScroll.Y - start.Y).Floor());
            Assert.Equal(shake / 2, game.BackgroundShakeOffset.Y.Floor());
            var center = Center(game);
            var (_, draws, _, _, layer) = Observe(game, center, Direction.LEFT);
            bodyWriter.Write((center.PixelOrigin.X - start.X).Floor());
            bodyWriter.Write((center.PixelOrigin.Y - start.Y).Floor());
            var image = Indices(center, game, layer);
            bodyWriter.Write(image);
            screenWriter.Write((center.PixelOrigin.X - view.X).Floor());
            screenWriter.Write((center.PixelOrigin.Y - view.Y).Floor());
            screenWriter.Write(image);
            screenPlayer.Write((game.Player.PixelOrigin.X - view.X).Floor());
            screenPlayer.Write((game.Player.PixelOrigin.Y - view.Y).Floor());
            screenPlayer.Write(game.Player.Health.Floor());
            playerWriter.Write((game.Player.PixelOrigin.X - start.X).Floor());
            playerWriter.Write((game.Player.PixelOrigin.Y - start.Y).Floor());
            playerWriter.Write(game.Player.Health.Floor());

            if (age is 370 or 483)
            {
                // Chest over the far arm at 2146. Near arm over the chest at 2259.
                var (front, back, x, y) = age == 370 ? (3, 1, 116, 129) : (4, 3, 156, 101);
                int p = y * 256 + x;
                int winner = X2IndexedActorPlane.Compose(game, draws[front])[p];
                int hidden = X2IndexedActorPlane.Compose(game, draws[back])[p];
                Assert.NotEqual(0, hidden);
                Assert.NotEqual(0, winner);
                Assert.NotEqual(hidden, winner);
                Assert.Equal(center.Palette.GetColor(age == 370 ? 4 : 15).ToBgra(), winner);
                Assert.Equal(center.Palette.GetColor(age == 370 ? 15 : 14).ToBgra(), hidden);
                Assert.Equal(winner, layer[p]);
                Assert.Equal(0, Foreground(game, layer)[p]);
            }
        }
        Assert.Equal("6499246C7E4E514220360AA72560ACA9AB3A2467655ED92EE51ADEE366ECC276",
            Convert.ToHexString(SHA256.HashData(projected.ToArray())));
        Assert.Equal("65853F109EEF2D0F613875B1A58683FF83F672B1A334C12312079BD2EC88F6BC",
            Convert.ToHexString(SHA256.HashData(projectedPlayer.ToArray())));
        Assert.Equal("90655B94050ED28F66BE3A990F63C54FE2E6179A0AE09D82DDCEDE7E61707068",
            Convert.ToHexString(SHA256.HashData(parts.ToArray())));
        Assert.Equal("9F31E3BC498B57944CCC67A4DC77A22253B2A0F03C072B5F4F25D0A728309FF1",
            Convert.ToHexString(SHA256.HashData(player.ToArray())));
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

    private static (Sprite[] Parts, IInvocation[] Draws, IInvocation[] Calls, int Split, int[] Layer)
        Observe(BaseEngine game, PararoidS38CenterVisual center, Direction facing)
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
            Assert.Equal(facing, part.Direction);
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
        return (parts, draws, calls, split, X2IndexedActorPlane.Compose(game, draws));
    }

    private static void CheckAssembly(BaseEngine game, PararoidS38CenterVisual center, int age)
    {
        var (parts, draws, calls, split, partsOnly) = Observe(game, center, age == 0 ? Direction.LEFT : Direction.RIGHT);
        var arm = X2IndexedActorPlane.Compose(game, draws[1]);
        var plate = X2IndexedActorPlane.Compose(game, draws[2]);
        var below = X2IndexedActorPlane.Compose(game, calls[..split]);
        var high = Foreground(game, partsOnly);
        var above = X2IndexedActorPlane.Compose(game, calls[split..]);
        var frame = Indices(center, game, partsOnly);
        string expected = age == 0
            ? "7BACF1455D8B69D602E37E06BD97C5D761114133FBD62989FFDD681F3B62123E"
            : "57F7161B7B324F3AD44555B022CB9E2BA6E0ACEA458FA64052848FEF611618DB";
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(frame)));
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

    private static byte[] Indices(PararoidS38CenterVisual center, BaseEngine game, int[] partsOnly)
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
        return frame;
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
