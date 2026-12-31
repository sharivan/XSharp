using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaLayerTests
{
    private sealed record PlayerMotion(int Shift, int End, string Digest);

    [FinalRoom]
    [InlineData(49, 0, 45)]
    [InlineData(0, -256, 0)]
    [InlineData(20, 0, 768)]
    public void LethalContactKeepsTheAirOrWallSpeedWhilePhysicsIsSuspended(int shift, int vx, int vy)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        CapturedFight(stage, 3);
        PreviousSlot(game, 4, 0, 0);
        var player = game.Player;
        var route = Assert.Single(Read<PlayerMotion[]>("death"), r => r.Shift == shift);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> motion = stackalloc byte[16];
        for (int t = 1; t <= route.End; t++)
        {
            stage.Tick(WallRoute(t, shift));
            var at = Raw(player.Origin);
            var speed = Raw(player.ControllerVelocity);
            BinaryPrimitives.WriteInt32LittleEndian(motion, at.X);
            BinaryPrimitives.WriteInt32LittleEndian(motion[4..], at.Y);
            BinaryPrimitives.WriteInt32LittleEndian(motion[8..], speed.X);
            BinaryPrimitives.WriteInt32LittleEndian(motion[12..], speed.Y);
            hash.AppendData(motion);
            Assert.Equal(t == route.End && shift != 20 ? 0 : 3, player.Health.Floor());
        }
        Assert.Equal((vx, vy), Raw(player.ControllerVelocity));
        Assert.Equal(route.Digest, Convert.ToHexStringLower(hash.GetHashAndReset()));
        if (shift == 20)
        {
            Assert.False(player.Dying);
            Assert.Equal(player.Velocity, player.ControllerVelocity);
            return;
        }

        var held = player.Origin;
        for (int t = 0; t <= 45; t++)
        {
            if (t > 0) stage.Tick(WallRoute(route.End + t, shift));
            Assert.True(player.Dying);
            Assert.Equal(t < 30, player.Freezed);
            Assert.Equal(t < 31, player.Alive);
            Assert.Equal(t >= 30, game.DyingEffectActive);
            Assert.Equal(held, player.Origin);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
            Assert.Equal((vx, vy), Raw(player.ControllerVelocity));
            if (t < 30)
            {
                Assert.Equal("Dying", player.CurrentAnimationName);
                Assert.Equal(t, player.CurrentAnimation.CurrentFrame);
            }
        }

        if (shift != 49) return;
        bool spawn = false;
        for (int t = 0; t < 520; t++)
        {
            stage.Tick();
            var next = game.Player;
            if (next == player || next is not { Alive: true }) continue;
            Assert.False(next.Dying);
            Assert.Equal(next.Velocity, next.ControllerVelocity);
            spawn |= next.PlayerSpawning;
            if (next.Standing) break;
        }
        Assert.True(spawn);
        Assert.NotSame(player, game.Player);
        Assert.True(game.Player.Standing);
        Assert.Equal(16, game.Player.Health.Floor());
        Assert.Equal(Vector.NULL_VECTOR, game.Player.ControllerVelocity);
        Assert.Equal(13, game.CurrentStage);
        Assert.Equal(0, game.CurrentCheckpoint.Point);
    }

    [FinalRoom]
    [InlineData(6, 2, -595, 2)]
    [InlineData(6, 2, -595, 1)]
    [InlineData(9, 3, 192, 3)]
    [InlineData(9, 3, 192, 1)]
    public void LethalContactRetainsBodyAndProjectileRegistersAtTheP04Thresholds(int id, int damage, int vy, int hp)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        CapturedFight(stage, hp);
        var player = stage.Game.Player;
        player.Velocity = (0, vy / 256.0);
        Enemy source = id == 6 ? new Crablaster { Alive = true }
            : new CrablasterShot { Alive = true, Side = 1, SlotAddress = 0x13D8 };
        Assert.True(source.OwnsPlayerCollisionPass);
        source.Hurt(player, damage);
        Assert.True(player.Dying);
        Assert.Equal(0, player.Health.Floor());
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal((0, vy), Raw(player.ControllerVelocity));
    }

    [FinalRoom]
    [InlineData(true)]
    [InlineData(false)]
    public void LethalContactDoesNotAlterTheSurvivingOrDirectDeathPaths(bool survive)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        CapturedFight(stage, 16);
        var player = stage.Game.Player;
        PreviousSlot(stage.Game, 4, 0, 0);
        for (int t = 1; t <= 148; t++) stage.Tick(WallRoute(t, 49));
        Assert.Equal((0, -19), Raw(player.ControllerVelocity));
        if (!survive)
        {
            player.Die();
            Assert.True(player.Dying);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
            Assert.Equal(Vector.NULL_VECTOR, player.ControllerVelocity);
            return;
        }
        stage.Tick(WallRoute(149, 49));
        Assert.Equal(8, player.Health.Floor());
        Assert.False(player.Dying);
        Assert.False(player.TakingDamage);
        Assert.Equal((0, 45), Raw(player.ControllerVelocity));
        Assert.Equal(player.Velocity, player.ControllerVelocity);
        stage.Tick(WallRoute(150, 49));
        Assert.True(player.TakingDamage);
        Assert.Equal((138, -512), Raw(player.ControllerVelocity));
        Assert.Equal(player.Velocity, player.ControllerVelocity);
    }

    private sealed class OwnContact(OriginalGame source, bool owns = true) : Enemy, INativeRecoilContact
    {
        public override bool OwnsPlayerCollisionPass => owns;
        public OriginalGame RecoilGame => source;
    }

    [FinalRoom]
    [InlineData(OriginalGame.X2, true, true)]
    [InlineData(OriginalGame.X3, false, true)]
    [InlineData(OriginalGame.X3, true, false)]
    public void LethalContactRequiresTheNativeX3ActorPass(OriginalGame source, bool owns, bool early)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        CapturedFight(stage, 1);
        var player = stage.Game.Player;
        stage.Game.UpdatePlayerPhysicsBeforeActors = early;
        player.Velocity = (-1, 45 / 256.0);
        new OwnContact(source, owns) { Alive = true }.Hurt(player, 2);
        Assert.True(player.Dying);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(Vector.NULL_VECTOR, player.ControllerVelocity);
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    public void LethalContactLeavesEarlierGamesAtRest(OriginalGame source)
    {
        using var stage = new PackagedStage(true);
        if (source == OriginalGame.X1) stage.LoadX1(9, 0);
        else stage.LoadX2(12, 1, levelTest: true);
        var game = stage.Game;
        for (int t = 0; t < 600 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; t++)
            stage.Tick();
        var player = game.Player;
        Assert.Equal(source, game.CurrentGame);
        Assert.True(player.Alive);
        player.Invincible = false;
        player.Health = 1;
        player.Velocity = (-1, 45 / 256.0);
        new OwnContact(source) { Alive = true }.Hurt(player, 2);
        Assert.True(player.Dying);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(Vector.NULL_VECTOR, player.ControllerVelocity);
    }
}
