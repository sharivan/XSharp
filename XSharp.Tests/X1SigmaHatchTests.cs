using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.Velguarder;
using XSharp.Engine.Entities.Enemies.Bosses.Sigma;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1SigmaHatchTests
{
    [Fact]
    public void DefenseAndFullyLitClawsUseWholePoses()
    {
        using var level = new PackagedStage(true, keepFrames: true);
        level.LoadX1(12, 0);
        var shield = level.Game.GetSpriteSheetByName("JediSigma").GetFrameSequence("Defending")[0];
        var claw = level.Game.GetSpriteSheetByName("WolfSigma").GetFrameSequence("Hand")[4];
        Assert.Equal(new Vector(865, 20), shield.SourceBox.LeftTop);
        Assert.Equal(new Vector(48, 55), shield.SourceBox.RightBottom - shield.SourceBox.LeftTop);
        Assert.Equal(new Vector(1172, 211), claw.SourceBox.LeftTop);
        Assert.Equal(new Vector(32, 27), claw.SourceBox.RightBottom - claw.SourceBox.LeftTop);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FinalRoomChangesBossOnlyAfterThePreviousPhaseEnds(bool limited)
    {
        using var level = new PackagedStage(originalSlots: limited, keepFrames: true);
        level.LoadX1(12, 0);
        var game = level.Game;
        var x = game.Player;
        List<byte> music = [];
        List<byte> prompts = [];
        game.NativeMusicRequested += (source, id) => { if (source == OriginalGame.X1) music.Add(id); };
        for (int i = 0; i < 500; i++)
        {
            level.Tick();
            x = game.Player;
            if (x is { Alive: true, Landed: true, Standing: true }) break;
        }
        music.Clear(); // Ignore the stage theme before entering the room.
        var sigma = Assert.IsType<JediSigma>(game.Boss);
        for (int i = 0; i < 5; i++) level.Tick(Keys.JUMP);
        game.CameraConstraintsBox = new Box(0, 0, 256, 1760);
        game.Camera.SetOrigin((128, 264), false);
        x.Origin = (128, 217);
        for (int i = 0; i < 240 && !game.BossBattle; i++) level.Tick(Keys.JUMP);
        Assert.True(game.BossBattle);

        T Fight<T>() where T : Boss
        {
            for (int i = 0; i < 1200; i++)
            {
                var panel = game.Entities.OfType<X1CapsuleDialogueHUD>().FirstOrDefault(h => h.Alive);
                if (panel != null)
                {
                    Assert.True(x.InputLocked);
                    Assert.InRange(x.Origin.X.Floor(), 47, 49);
                    Assert.Equal(Direction.RIGHT, x.Direction);
                    Assert.Equal(208, sigma.Origin.X.Floor());
                    Assert.Equal(174, sigma.Origin.Y.Floor());
                    Assert.True(sigma.Visible);
                    if (prompts.LastOrDefault() != panel.InitialMessageId)
                        prompts.Add(panel.InitialMessageId.Value);
                }
                level.Tick(panel != null && i > 200 ? Keys.START : Keys.NONE);
                Assert.True(game.BossBattle);
                if (!x.InputLocked && game.Boss is { Alive: true } active && active.Health > 0)
                {
                    var current = Assert.IsType<T>(active);
                    Assert.Equal(32, current.Health.Floor());
                    Assert.True(current.HealthHUD.Visible);
                    Assert.False(current.Invincible);
                    return current;
                }
            }
            throw new InvalidOperationException($"Stalled in {game.Boss?.GetType().Name}, {game.Boss?.Health}, {sigma.State}");
        }

        var dog = Fight<Velguarder>();
        Assert.Equal(new byte[] { 0x12 }, prompts);
        Assert.Equal(new byte[] { 0x2E, 0x1E }, music);
        Assert.False(sigma.HealthHUD.Visible);
        var before = dog.Origin;
        for (int i = 0; i < 5; i++) level.Tick();
        Assert.True(dog.Origin.X < before.X && dog.Origin.Y < before.Y);
        x.Origin = (212, x.Origin.Y);
        dog.Health = 0;
        Assert.Same(sigma, Fight<JediSigma>());
        Assert.Equal(new byte[] { 0x12, 0x13 }, prompts);
        Assert.Equal(new byte[] { 0x2E, 0x1E, 0x23, 0x2A }, music);
        Assert.InRange(x.Origin.X.Floor(), 47, 49);
        Assert.False(dog.Alive);
        x.Invincible = true;
        bool slashed = false, resumed = false;
        for (int i = 0; i < 240; i++)
        {
            level.Tick();
            if (sigma.State == JediSigmaState.SLASHING) slashed = true;
            else if (slashed && sigma.State != JediSigmaState.IDLE) resumed = true;
        }
        Assert.True(slashed && resumed);
        sigma.Health = 0;
        for (int tick = 1; tick <= 460; tick++)
        {
            level.Tick();
            Assert.True(x.InputLocked);
            Assert.DoesNotContain((byte)0x2F, music);
            if (tick == 80) Assert.True(sigma.Exploding);
            if (tick == 380) Assert.False(sigma.Visible);
        }
        var wolf = Fight<WolfSigma>();
        Assert.Equal(new byte[] { 0x2E, 0x1E, 0x23, 0x2A, 0x2F, 0x2B }, music);
        Assert.False(sigma.Alive);
        Assert.Equal(new Vector(128, 62), wolf.Origin);
        Assert.Equal(60, wolf.InvincibilityFrames);
        x.Invincible = true;
        Assert.Equal(10, wolf.ContactDamage.Floor());
        Assert.True(wolf.OwnsPlayerCollisionPass);
        Assert.Equal(39, wolf.Hitbox.Center.Y.Floor());

        // $86:F199, column 9. Offer a new projectile on each side of the cooldown.
        void Shield(bool expectReflection)
        {
            var shield = game.Entities.Create<X1RollingShieldWeapon>(new
            {
                PlayerOwner = x, Origin = x.Origin, InitialDirection = Direction.RIGHT
            }).Target;
            shield.Spawn();
            level.Tick();
            Assert.True(shield.Alive);
            shield.ReflectionSoundGame = null;
            shield.Hurt(wolf, shield.BaseDamage);
            Assert.Equal(expectReflection, shield.ReflectionSoundGame.HasValue);
            shield.Kill();
        }
        Shield(false);
        Assert.Equal(30, wolf.Health.Floor());
        for (int i = 0; i < 58; i++) level.Tick();
        Shield(true);
        Assert.Equal(30, wolf.Health.Floor());
        Shield(false);
        Assert.Equal(28, wolf.Health.Floor());
        bool fired = false;
        for (int i = 0; i < 200; i++)
        {
            level.Tick();
            fired |= game.Entities.OfType<SigmaRoomShot>().Any(p => p.Alive && p.OwnerBoss.Target == wolf);
        }
        Assert.True(fired);
        Assert.True(wolf.Alive && game.BossBattle);
        wolf.Health = 0;
        for (int i = 0; i < 90 && !wolf.Exploding; i++) level.Tick();
        Assert.True(wolf.Exploding);
    }

    [Theory]
    [InlineData(108, 244, false)]
    [InlineData(128, 264, true)]
    [InlineData(148, 308, true)]
    public void SigmaDoorHoldsThroughFloorSealThenWalksXLeft(int startX, int cameraY, bool strict)
    {
        using var level = new PackagedStage(originalSlots: true, keepFrames: true)
        {
            ProfileOverride = strict ? null : Engine.Players.PlayerProfile.X1
        };
        level.LoadX1(12, 0);
        var game = level.Game;
        for (int t = 0; t < 500; t++)
        {
            level.Tick();
            if (game.Player is { Alive: true, Landed: true, Standing: true }) break;
        }
        var x = game.Player;
        var sigma = Assert.IsType<JediSigma>(game.Boss);
        for (int i = 0; i < 5; i++) level.Tick(Keys.JUMP);
        game.CameraConstraintsBox = new Box(0, 0, 256, 1536 + 224);
        game.Camera.SetOrigin((128, cameraY), false);
        x.Origin = (startX, 217);
        int held = -1, gate = -1, closing = -1, closed = -1, steps = 0;
        for (int t = 0; t < 240; t++)
        {
            var before = x.Origin;
            level.Tick(Keys.JUMP | (held < 0 ? Keys.NONE : Keys.RIGHT));
            if (held < 0 && !x.CrossingBossDoor) continue;
            if (held < 0) held = t;
            Assert.True(x.InputLocked);
            Assert.True(x.Alive && !x.Dying);
            Assert.InRange(x.Origin.Y.Floor(), 165, 192);
            if (gate < 0 && game.Camera.Top.Floor() == 0) gate = t;
            if (closing < 0 && sigma.Door.State == JediSigmaDoorState.CLOSING) closing = t;
            if (closed < 0 && sigma.Door.State == JediSigmaDoorState.CLOSED) closed = t;
            if (closed < 0)
            {
                Assert.True(x.CrossingBossDoor);
                if (t != held) Assert.Equal(before, x.Origin);
            }
            if (t == closing || t == closed)
            {
                for (int i = 0; i < 4; i++)
                {
                    var cell = new Vector(96 + i * 16, 208) + Consts.WORLD_OFFSET;
                    var map = game.World.ForegroundLayout.GetMapFrom(cell);
                    if (closed >= 0 || i is 0 or 3)
                        Assert.Same(game.ResolveLevelMap("ForegroundTilemap", 0x22 + i), map);
                    else
                        Assert.Equal(0, (int)(map?.CollisionData ?? 0));
                }
            }
            if (x.Walking && x.Origin.X < before.X)
            {
                Assert.True(x.Landed);
                Assert.Equal(FixedSingle.FromSubpixels(-376), x.Velocity.X);
                Assert.Equal(x.Velocity.X, x.Origin.X - before.X);
                steps++;
            }
            if (game.BossBattle) break;
        }
        Assert.True(held >= 0 && gate > held, $"held {held}, gate {gate}, closing {closing}, closed {closed}, {x.Origin}");
        Assert.InRange(closing - gate, 30, 31);
        Assert.Equal(16, closed - closing);
        Assert.True(steps > 0);
        Assert.True(game.BossBattle && x.Landed && !x.CrossingBossDoor);
        Assert.InRange(x.Origin.X.Floor(), 47, 49);
        Assert.Equal(Direction.RIGHT, x.Direction);
        Assert.Equal(Vector.NULL_VECTOR, game.Camera.LeftTop);
    }
}
