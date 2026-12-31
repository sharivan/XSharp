using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Neo = XSharp.Bosses.X2.X2NeoSigmaControl.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2NeoSigmaFightTests
{
    private static X2NeoSigma Enter(PackagedStage stage)
    {
        var game = stage.Game;
        stage.LoadX2(5, 0, levelTest: true, variant: StageVariant.X2Final);
        for (int i = 0; i < 370; i++) stage.Tick();
        var sigma = Assert.Single(game.Entities.OfType<X2NeoSigma>());
        var player = game.Player;
        // Isolate the two lower-room contacts from the preceding Zero encounter.
        X2BossRoom.SetRoom(new Box(3584, 3328, 256, 224));
        game.Camera.FocusOn = null!;
        game.Camera.NoConstraints = true;
        game.Camera.LeftTop = (3584, 3328);
        game.Camera.NoConstraints = false;
        game.CameraConstraintsBox = new Box(3584, 3328, 256, 224);
        player.Origin = (3632, 3503);
        if (!sigma.Alive && !sigma.Spawning) sigma.Spawn();
        for (int t = 0; t < 1200 && sigma.Control.State != Neo.Fight; t++)
        {
            foreach (var hud in game.Entities.OfType<X2CapsuleDialogueHUD>()) hud.InputOverride = Keys.START;
            stage.Tick();
        }
        Assert.Equal(Neo.Fight, sigma.Control.State);
        Assert.Same(sigma, game.Boss);
        Assert.False(player.InputLocked);
        return sigma;
    }

    [Theory]
    [InlineData(false, Direction.LEFT, false, true)]
    [InlineData(true, Direction.LEFT, false, true)]
    [InlineData(false, Direction.RIGHT, false, false)]
    [InlineData(true, Direction.RIGHT, false, false)]
    [InlineData(false, Direction.LEFT, true, true)]
    [InlineData(true, Direction.LEFT, true, false)]
    public void SlashCarriesXOffTheFloorThenReboundsFromTheWallIntoTheCeiling(
        bool right, Direction facing, bool body, bool limited)
    {
        using var stage = new PackagedStage(limited);
        var sigma = Enter(stage);
        var game = stage.Game;
        var player = game.Player;
        player.Origin = (3712, 3503);
        player.Direction = facing;
        if (body) game.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        if (right)
            typeof(X2NeoSigmaControl).GetProperty(nameof(sigma.Control.X256))!.SetValue(sigma.Control, 3648 << 8);
        game.RNG.UpdateSeed(0);
        int sign = right ? 1 : -1;
        // Facing decides recoil direction independently of the claw's travel.
        int dx = facing == Direction.LEFT ? 138 : -138;
        int damage = body ? 1 : 2;
        int releaseX = (3712 - 32 * sign) * 256 + (18 * dx & 255);
        int recoilY = (body ? 3365 : 3364) * 256 + 192;
        int fall = body ? 66 : 75;
        int land = body ? 87 : 91;
        for (int t = 0; t <= land; t++)
        {
            stage.Tick();
            if (t == 9)
            {
                var claw = Assert.Single(game.Entities.OfType<X2NeoSigmaWeapon>(), x => x.Alive && x.Mode == 0);
                Assert.Equal(new Vector(26 * sign, 8), claw.Hitbox.Center - claw.Origin);
            }
            if (t == 10) Assert.IsType<X2NeoSigmaWeapon>(player.CaptureOwner);
            Assert.Equal(t is >= 10 and <= 43, player.IsCaptured);
            Assert.Equal(t < 25 ? 16 : t < 44 ? 16 - damage : 16 - 2 * damage, player.Health.Floor());
            if (t <= 10) Assert.Equal(new Vector(3712, 3503), player.Origin);
            else if (t < 24)
                Assert.Equal(new Vector(3712 + sign * 8 * (t - 10), 3487 - 4 * (t - 10)), player.Origin);
            else if (t <= 25)
                Assert.Equal(new Vector(right ? 3817 : 3606, 3431), player.Origin);
            else if (t <= 43)
            {
                int age = t - 26;
                var point = new Vector(3712 + sign * 8 * (39 - t), System.Math.Max(3362, 3431 - 4 * (t - 25)));
                Assert.Equal(point, player.PixelOrigin);
                Assert.Equal((dx * age & 255, 32 * age * (age + 1) & 255),
                    (player.Origin.X.RawValue >> 8 & 255, player.Origin.Y.RawValue >> 8 & 255));
            }
            else if (t <= 45)
                Assert.Equal((releaseX, recoilY), (player.Origin.X.RawValue >> 8, player.Origin.Y.RawValue >> 8));

            if (t >= 45 && t < fall)
            {
                Assert.True(player.TakingDamage);
                int age = t - 45;
                Assert.Equal(age + 1, player.TakingDamageFrameCounter);
                int speed = (body ? -256 : -512) + age * 64;
                if (age > 0) recoilY += speed;
                if ((recoilY >> 8) < 3362) recoilY = 3362 * 256 + (recoilY & 255);
                Assert.Equal((releaseX + age * dx, recoilY, dx, speed),
                    (player.Origin.X.RawValue >> 8, player.Origin.Y.RawValue >> 8,
                     player.Velocity.X.RawValue >> 8, player.Velocity.Y.RawValue >> 8));
                if (t == 45 || t == fall - 1)
                    Assert.Equal(body ? 0x4D : 0x33, player.NativeRecoilPresentation!.Value.Image);
            }
            if (t >= fall)
            {
                Assert.Equal(releaseX + dx * (fall - 46), player.Origin.X.RawValue >> 8);
                if (t == fall) Assert.Equal(recoilY, player.Origin.Y.RawValue >> 8);
                if (t < land) Assert.True(player.Falling);
                else Assert.True(player.Landing);
                if (t >= land - 1) Assert.Equal(3503, player.PixelOrigin.Y.Floor());
            }
        }
    }

    [Theory]
    [InlineData(2, 25)]
    [InlineData(4, 44)]
    public void LethalImpactEndsCaptureWithoutSchedulingARecoil(int health, int impact)
    {
        using var stage = new PackagedStage(true);
        Enter(stage);
        var player = stage.Game.Player;
        player.Origin = (3712, 3503);
        player.Health = health;
        stage.Game.RNG.UpdateSeed(0);
        for (int t = 0; t < impact; t++) stage.Tick();
        Assert.True(player.IsCaptured);
        Assert.Equal(2, player.Health.Floor());
        stage.Tick();
        Assert.False(player.IsCaptured);
        Assert.True(player.Dying);
        stage.Tick();
        Assert.True(player.Dying);
        Assert.False(player.TakingDamage);
    }

    [Fact]
    public void BeamChargeAddsRedAndGreenOnlyToUpperObjectBanksAndClearsBeforeFiring()
    {
        using var stage = new PackagedStage(true);
        var sigma = Enter(stage);
        var game = stage.Game;
        game.Player.Origin = (3712, 3503);
        sigma.Control.ReceiveAppliedDamage(17);
        game.RNG.UpdateSeed(8);
        var color = (SnesWindowColorFrame)typeof(BaseEngine).GetField("snesColor",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(game)!;
        for (int t = 0; t <= 77; t++)
        {
            stage.Tick();
            int level = t <= 31 ? t : System.Math.Max(0, 31 - 2 * (t - 31));
            Assert.Equal(X2NeoSigmaControl.Attack.Beam, sigma.Control.Action);
            Assert.Equal(level, sigma.Control.Charge);
            Assert.Equal(t < 47 ? 0 : 27, sigma.Control.Receiver);
            Assert.Equal((byte)4, sigma.OriginalObjectPalette);
            Assert.Equal("X2.Final.Sigma", sigma.PaletteName);
            Assert.Equal(level > 0, game.ConfigureX2WorldColor());
            if (t == 77) Assert.Single(game.Entities.OfType<X2NeoSigmaWeapon>(), x => x.Alive && x.Mode == 2);
            if (level == 0) continue;
            Assert.Equal(0x13, color.MainScreen);
            Assert.Equal((0, 16, level, level, 0),
                ((int)color.MathSelect, (int)color.MathEnable, (int)color.Red, (int)color.Green, (int)color.Blue));
            foreach (var layer in System.Enum.GetValues<SnesColorLayer>())
            {
                const int source = unchecked((int)0xFF304008);
                int[] pixels = [source, 0, source];
                color.Apply(pixels, 3, 1, layer);
                int Add(int n)
                {
                    int value = System.Math.Min(31, n + level);
                    return value << 3 | value >> 2;
                }
                int expected = layer switch
                {
                    SnesColorLayer.Bg3 or SnesColorLayer.Bg4 => 0,
                    SnesColorLayer.ObjectHigh => unchecked((int)0xFF000008) | Add(6) << 16 | Add(8) << 8,
                    _ => source
                };
                Assert.Equal(new[] { expected, 0, expected }, pixels);
            }
        }
    }
}
