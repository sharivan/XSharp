using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaLayerTests
{
    private static readonly string[] RiseImages =
    [
        "280F4AD9A2EB2542383018D6B5BDB41F69013E8C234C0AF7096C952B3379D855",
        "D93F77C5C80A40C032D9356C803597CDA4A6FBAB8F2DD162A0768822B09A5371",
        "9FE62BBC65FBC7874F8320F330DB3C25B46748C8A196A1C57562E950A3AB183D"
    ];

    private static int SurfaceImage(BaseEngine game, DopplerSigmaAscent ascent)
    {
        var calls = Mock.Get(game).Invocations;
        calls.Clear();
        game.World.RenderBackground(1, ascent);
        var call = Assert.Single(calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)));
        Assert.Same(game.BackgroundPalette, call.Arguments[1]);
        var image = Assert.IsAssignableFrom<ITexture>(call.Arguments[0]);
        Assert.Equal((256, 88), (image.Width, image.Height));
        byte[] data = new byte[image.Width * image.Height];
        var pixels = image.LockRectangle();
        try
        {
            for (int y = 0; y < image.Height; y++)
                Marshal.Copy(IntPtr.Add(pixels.DataPointer, y * pixels.Pitch), data, y * image.Width, image.Width);
        }
        finally { image.UnlockRectangle(); }
        string hash = Convert.ToHexString(SHA256.HashData(data));
        Assert.Contains(hash, RiseImages);
        return Array.IndexOf(RiseImages, hash);
    }

    [FinalRoom]
    [InlineData(true, false, false)]
    [InlineData(true, false, true)]
    [InlineData(false, false, true)]
    [InlineData(false, true, false)]
    [InlineData(true, true, true)]
    public void TheRiseStartsWithoutAClimbAndKeepsMovingThroughRecoil(bool slots, bool climb, bool armor)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true) { IncludePlayerBanks = true };
        var game = stage.Game;
        var body = BeginCap(stage, false);
        var player = game.Player;
        if (armor)
        {
            var part = new ArmorPartEquipment(OriginalGame.X3);
            var full = new ArmorLoadout { Helmet = part, Arms = part, Legs = part, Body = part };
            game.GameManager.Context.ArmorEquipment = full;
            Assert.Equal(full, game.PlayerArmorEquipment);
        }
        player.Hurt(body, 32);
        for (int i = 0; i < 2200 && !body.Fighting; i++) stage.Tick(Keys.SHOT);
        Assert.True(body.Kaiser && body.Fighting);
        player.Hurt(body, 32);
        for (int i = 0; i < 1600 && body.Alive; i++) stage.Tick(Keys.SHOT);
        Assert.False(body.Alive);
        // Walk to the right half of the room before event $20 starts.
        for (int i = 0; i < 400 && !game.Entities.OfType<DopplerSigmaAscent>().Any(); i++)
            stage.Tick(i < 79 ? Keys.RIGHT : Keys.NONE);
        var ascent = Assert.Single(game.Entities.OfType<DopplerSigmaAscent>());
        player.Invincible = false;
        var images = new List<int>();
        bool recoiled = false;
        for (int i = 0; i < 1274; i++)
        {
            var input = !climb ? Keys.NONE : i % 42 < 21 ? Keys.RIGHT | Keys.JUMP : Keys.RIGHT;
            stage.Tick(input);
            Assert.Equal(2560 - System.Math.Clamp(i - 249, 0, 1024), game.Camera.Top.Floor());
            recoiled |= player.TakingDamage;
            if (i is >= 221 and <= 288)
            {
                int frame = SurfaceImage(game, ascent);
                // Another draw must not advance the six-visit transfer.
                if (i % 6 == 0) Assert.Equal(frame, SurfaceImage(game, ascent));
                images.Add(frame);
            }
        }

        if (!climb) Assert.True(recoiled);
        Assert.Equal(1536, game.Camera.Top.Floor());
        Assert.Equal(3, images.Distinct().Count());
        for (int i = 6; i < images.Count; i++)
            Assert.Equal((images[i-6] + 1) % 3, images[i]);
    }
}
