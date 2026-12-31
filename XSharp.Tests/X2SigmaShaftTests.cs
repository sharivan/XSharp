using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Neo = XSharp.Bosses.X2.X2NeoSigmaControl.Phase;
using Zero = XSharp.Bosses.X2.X2FinalZeroControl.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SigmaShaftTests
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

    private static string VisibleHash(Palette palette)
    {
        Span<byte> packed = stackalloc byte[30];
        for (int i = 0; i < 15; i++)
        {
            var c = palette.GetColor(97 + i);
            int word = c.R >> 3 | (c.G >> 3) << 5 | (c.B >> 3) << 10;
            BinaryPrimitives.WriteUInt16LittleEndian(packed[(2 * i)..], (ushort)word);
        }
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

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AllPartsCorridorDarkensOnEligibleVisitsWithoutRetimingArenaLighting(bool exhaustSmallSlots)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        stage.LoadX2(5, 0, variant: StageVariant.X2Final);
        ((CampaignContext)game.GameManager.Context).ZeroParts = X2ZeroParts.All;
        var zero = Assert.Single(game.Entities.OfType<X2FinalZero>());
        for (int t = 0; t < 370; t++) stage.Tick();
        game.Player.Origin = (3410, 440);
        game.Camera.LeftTop = (3282, 272);
        for (int t = 0; t < 450; t++) stage.Tick();
        for (int t = 0; t < 5000 && zero.Control.State != Zero.Done; t++)
        {
            SkipDialogue(game);
            stage.Tick(zero.Control.State == Zero.Waiting ? Keys.RIGHT : Keys.NONE);
        }
        Assert.Equal(Zero.Done, zero.Control.State);
        var neo = Assert.Single(game.Entities.OfType<X2NeoSigma>());
        var pool = SnesObjectPoolController.GetOrCreate(game, 0x1818, 32, 40).Pool;
        int blocked = 0, active = 0;
        PaletteAnimation? firstChild = null;
        for (int d = 1; d <= 783; d++)
        {
            SkipDialogue(game);
            if (exhaustSmallSlots && neo.Control.State == Neo.Darken)
            {
                Assert.Equal(320, d);
                while (pool.HasFree) Assert.True(pool.TryAllocate(5000 + blocked++, out _));
            }
            stage.Tick(d <= 54 ? Keys.RIGHT : Keys.NONE);
            // Free immediately. A failed native allocation must not be retried.
            while (blocked > 0) pool.Release(5000 + --blocked, Vector.NULL_VECTOR);
            if (d == 320) Assert.Equal(Neo.Descent, neo.Control.State);
            if (d < 342) continue;
            int k = d - 342;
            int y = System.Math.Min(3503, 2051 + (23 * k + 1) / 4);
            Assert.Equal((y, System.Math.Min(3328, y - 128)),
                (game.Player.PixelOrigin.Y.Floor(), game.Camera.LeftTop.Y.Floor()));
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
            if (d >= 723 && (d - 723) % 15 == 0)
            {
                (int, int)[] light = [(75, 75), (275, 122), (365, 182), (476, 234), (610, 304)];
                foreach (var palette in new[] { game.ForegroundPalette, game.BackgroundPalette })
                    Assert.Equal(light[(d - 723) / 15], (BandSum(palette, 16), BandSum(palette, 80)));
            }
        }
        Assert.Equal(exhaustSmallSlots ? 0 : 442, active);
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
