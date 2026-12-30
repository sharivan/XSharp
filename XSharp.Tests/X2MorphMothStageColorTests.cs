using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;
using Phase = XSharp.Bosses.X2.MorphMothControl.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2MorphMothStageColorTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheWindowIncludesTheFootOnTheNearSide(bool right)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(1, 4);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        game.EquipArmor(ArmorLoadout.FromParts((ArmorParts)15, OriginalGame.X2));
        int rays = 0;
        for (int i = 0; i < 2400; i++)
        {
            var boss = game.Boss as MorphMoth;
            var x = game.Player;
            var keys = boss == null || boss.Control.State == Phase.Inactive ? Keys.RIGHT : Keys.NONE;
            // Shorten the cocoon fight. Let the controller choose the wing,
            // body and beam poses and update the existing sprite in place.
            if (boss?.Control.State == Phase.StartSwing)
                typeof(MorphMothControl).GetProperty(nameof(MorphMothControl.Health))!.SetValue(boss.Control, (byte)11);
            if (x?.Alive == true && boss?.Control.Adult == true)
            {
                x.Invincible = true;
                // Choose a side, then cross over to clamp the aim to vertical.
                if (boss.Control.State == Phase.StartBeam) x.Origin = (right ? 5350 : 5147, x.Origin.Y);
                if (boss.Control.State == Phase.Aim) x.Origin = (right ? 5147 : 5350, x.Origin.Y);
            }
            stage.Tick(keys);
            if (boss?.ActiveBeam is not { } beam)
            {
                if (rays == 0) continue;
                Assert.False(game.ConfigureX2WorldColor());
                break;
            }
            Assert.True(game.ConfigureX2WorldColor());
            if (rays == 3) CheckPass(game, boss, beam);
            rays++;
        }
        Assert.Equal(16, rays);
    }

    private static void CheckPass(BaseEngine game, MorphMoth boss, X2Beam beam)
    {
        Assert.Equal((128, 3), (beam.Heading, beam.RgbMask));
        Assert.Equal((4, 2, 4), ((int)boss.OriginalObjectPalette!, (int)boss.OriginalObjectPriority!, (int)boss.ReleasedQueue!));
        Assert.Equal(game.Player.ObjectPlane, boss.ObjectPlane);
        Assert.True(boss.Priority < game.Player.Priority);
        using var capture = new SnesPassCapture(game, 256, 224);
        var calls = Mock.Get(game).Invocations;
        IInvocation[] Drawings() => calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)
            && ReferenceEquals(c.Arguments[1], boss.Palette)).ToArray();

        int[]? after = null;
        bool pending = false;
        capture.Read = (_, pixels) =>
        {
            var draws = Drawings();
            if (draws.Length == 0) return;
            Assert.Equal(2, draws.Length);
            X2IndexedActorPlane.Compose(game, draws).CopyTo(pixels, 0);
            pending = true;
        };
        capture.Upload = texture =>
        {
            if (!pending) return;
            Assert.Null(after);
            pending = false;
            after = new int[256 * 224];
            var surface = texture.LockRectangle();
            try
            {
                for (int y = 0; y < 224; y++)
                    Marshal.Copy(surface.DataPointer + y * surface.Pitch, after, y * 256, 256);
            }
            finally { texture.UnlockRectangle(); }
        };

        calls.Clear();
        capture.Call("RenderSnesSprites", boss.ObjectPlane, true);
        Assert.NotNull(after);
        var drawings = Drawings();
        var expected = X2IndexedActorPlane.Compose(game, drawings);
        var indices = new byte[256 * 224];
        var body = X2IndexedActorPlane.Compose(game, [drawings[^1]], indices);

        // The original X2 object worker and Cx4 rows are checked separately
        // in test_x2_moth_beam.py. Keep the body's image distinct from wings.
        bool right = boss.Control.Right;
        int cx = (boss.PixelOrigin.X - game.Camera.Left).Floor();
        int cy = (boss.PixelOrigin.Y - game.Camera.Top).Floor();
        var crop = new byte[80 * 80];
        for (int y = 0; y < 80; y++)
            Array.Copy(indices, (cy - 40 + y) * 256 + cx - 40, crop, y * 80, 80);
        Assert.Equal(right ? "02FD980D38120DA4A9FA6EF018BB58427382D8A7DD31D80D1C23854A8EEF94C6"
                           : "D59CDFCC16065F7D4F23C1EB591E612E09751F7E548420F35B04BAEDBACC1C4A",
            Convert.ToHexString(SHA256.HashData(crop)));

        int left = cx + (right ? 6 : -20);
        int count = 0, feet = 0;
        for (int y = cy + 7; y < 223; y++)
        for (int x = left; x < left + 16; x++)
        {
            int i = y * 256 + x;
            if (body[i] != 0)
            {
                count++;
                if (y >= cy + 16) feet++;
            }
            if (expected[i] == 0) continue;
            int red = expected[i] >> 19 & 31;
            expected[i] = unchecked((int)0xFF00FFFF) | (red << 3 | red >> 2) << 16;
        }
        Assert.Equal((right ? 198 : 207, 135), (count, feet));
        Assert.Equal(expected, after);
    }
}
