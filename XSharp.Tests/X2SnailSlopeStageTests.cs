using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SnailSlopeStageTests
{
    [Theory]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public void DescendTheFirstIceRampFromReadyWithPadInput(bool originalSlots, bool burner)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true, nativeCameraBounds: true);
        var raster = X2StageRaster.Attach(stage.Game);
        stage.LoadX2(6, 0);
        var game = stage.Game;
        for (int t = 0; t < 700 && game.Player is not
            { Alive: true, State: PlayerState.STAND, InputLocked: false, Landed: true }; t++)
            stage.Tick();
        var player = game.Player;
        Assert.True(player.Landed && !player.InputLocked);
        game.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        const string weapon = BaseEngine.SpeedBurnerWeaponId;
        game.TryUnlockWeapon(weapon);
        Assert.True(game.TrySelectWeapon(weapon));
        Assert.True(game.TrySetWeaponEnergy(weapon, 12 * 256));

        // Hold through the opening shot and jump over the first step.
        // Let terrain contact build the drift without injecting a speed.
        Keys charge = burner ? Keys.SHOT : Keys.NONE;
        for (int t = 0; t < 580 && player.Origin.X < 715; t++)
        {
            player.Invincible = true;
            stage.Tick(charge | (t >= 120 ? Keys.RIGHT : Keys.NONE) |
                       (t is >= 311 and < 331 ? Keys.JUMP : Keys.NONE));
        }
        Assert.InRange(player.PixelOrigin.X.Floor(), 715, 720);
        Assert.True(player.Landed);
        Assert.Equal((burner ? 11 : 12) * 256, game.GetWeaponEnergy(weapon));
        X2SpeedBurnerWeapon flame = null;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        using var source = File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.Assets.X2", "Weapons", "SpeedBurnerAuraX2.png"));
        var atlas = CommonEnemyArtTests.ReadPng(source);

        void CheckFlame(int age)
        {
            // $BBF2. The third image is a transparent interval, even
            // while the aura remains active. The right-facing pass mirrors X.
            int frame = age switch { 0 or 1 => 1, 4 or 5 => 0, _ => 2 };
            raster.StartActorPlane(unchecked((int)0xFF010101));
            flame.Render(null!);
            var expected = new byte[256 * 224 * 3];
            Array.Fill(expected, (byte)1);
            var center = game.WorldVectorToScreen(flame.PixelOrigin, false);
            if (frame != 2)
            {
                for (int y = 0; y < (frame == 0 ? 32 : 40); y++)
                for (int x = 0; x < 56; x++)
                {
                    int at = 4 * (atlas.Width * y + 56 * frame + x);
                    if (atlas.Pixels[at + 3] == 0) continue;
                    int sx = (int)center.X + 30 - x, sy = (int)center.Y + y - 15;
                    if ((uint)sx >= 256 || (uint)sy >= 224) continue;
                    Array.Copy(atlas.Pixels, at, expected, (sy * 256 + sx) * 3, 3);
                }
            }
            var actual = raster.Scanout();
            Assert.True(actual.AsSpan().SequenceEqual(expected), $"Aura update {age}, image {frame}, center {center}");
        }

        if (burner)
        {
            // The release creates the flame. The next player pass uses its motion.
            stage.Tick(Keys.RIGHT);
            Assert.Equal((184768, 170052), (player.Origin.X.RawValue >> 8, player.Origin.Y.RawValue >> 8));
            flame = Assert.Single(game.Entities.OfType<X2SpeedBurnerWeapon>(), w => w.Charged && w.Alive);
            Assert.True(flame.GroundedStart && flame.Burning && flame.Visible);
            CheckFlame(0);
        }

        int speed = burner ? 1141 : 885;
        int edge = burner ? 6 : 7;
        for (int i = 0; i <= edge + 2; i++)
        {
            int previous = player.Origin.X.RawValue;
            stage.Tick(Keys.RIGHT | (burner ? Keys.NONE : Keys.DASH));
            // $08:C624 adds the previous slope velocity less eight. On
            // entering fall the slope alone moves X for one visit.
            int expected = i <= edge ? speed + 1016 : i == edge + 1 ? 1008 : speed + 1000;
            Assert.Equal(expected << 8, player.Origin.X.RawValue - previous);
            Assert.Equal(speed << 8, player.Velocity.X.RawValue);
            Assert.Equal(i < edge, player.Landed);
            Assert.Equal(i > edge, player.Falling);
            if (burner)
            {
                Assert.Equal(i <= edge, flame.Burning && flame.Visible);
                CheckFlame(i + 1);
                if (i <= edge) Assert.Equal(47 - i, (int)flame.BurningTimer);
            }
        }
        Assert.Equal((burner ? 8 : 12) * 256, game.GetWeaponEnergy(weapon));
    }
}
