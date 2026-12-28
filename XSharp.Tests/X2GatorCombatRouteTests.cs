using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2GatorCombatRouteTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void StartingEquipmentSurvivesTwoHitsAndEscapesTheBite(bool originalSlots, bool fire)
    {
        using var stage = new PackagedStage(originalSlots);
        var (player, boss, scroll) = Enter(stage);
        using var approach = new MemoryStream();
        using var entry = new BinaryWriter(approach);
        using var motion = new MemoryStream();
        using var output = new BinaryWriter(motion);
        using var speeds = new MemoryStream();
        using var velocity = new BinaryWriter(speeds);
        // Same pad stream and little-endian fields as test_x2_gator_route.py.
        // Leave both actors and the generator untouched from READY onwards.
        for (int t = 3; t <= 1850; t++)
        {
            var keys = t switch
            {
                >= 20 and <= 97 => Keys.RIGHT,
                >= 1226 and <= 1261 => (t & 1) == 0 ? Keys.RIGHT : Keys.LEFT,
                _ => Keys.NONE
            };
            if (fire && t is >= 1288 and <= 1290) keys |= Keys.RIGHT;
            if (fire && t is >= 1290 and <= 1432) keys |= Keys.SHOT;
            stage.Tick(keys);
            if (t <= 539)
            {
                entry.Write((ushort)(player.ControllerVelocity.X.RawValue >> 8));
                entry.Write((ushort)(-player.ControllerVelocity.Y.RawValue >> 8));
            }
            if (t < 539) continue;
            var c = boss.Control;
            Assert.Equal(t is >= 1135 and <= 1275, c.Captured);
            Assert.Equal(t < 831 ? 16 : t < 1744 ? 14 : 12, player.Health.Floor());
            Assert.Equal(fire && t >= 1445 ? 30 : 32, c.Health);
            if (fire && t is 1289 or 1290)
            {
                Assert.True(player.PreWalking);
                Assert.Equal((FixedSingle)1, player.ControllerVelocity.X);
            }
            if (t is 831 or 1744) Assert.False(player.TakingDamage);
            if (t is 832 or 1745) Assert.True(player.TakingDamage);
            if (t == 842)
                Assert.Equal(FixedSingle.FromSubpixels(-138), player.Velocity.X);
            if (t == 843)
                Assert.Equal(FixedSingle.FromSubpixels(3862 * 256 + 242), player.Origin.X);
            if (t is >= 1135 and <= 1276)
            {
                Assert.Equal(62, (player.Origin.X.RawValue >> 8) & 255);
                Assert.Equal(192, (player.Origin.Y.RawValue >> 8) & 255);
            }
            WriteMotion(output, stage.Game, boss, scroll);
            velocity.Write((ushort)(player.ControllerVelocity.X.RawValue >> 8));
            velocity.Write((ushort)(-player.ControllerVelocity.Y.RawValue >> 8));
        }
        Assert.Equal(fire ? "8d4ca366acc19a2a65ad90dd6ce7d6b97561a1d2a1e237385f7105204ff56ce7"
                          : "38d49288e158fc25e0a49ba7b1e678de377a4ccfbf24168105c43029ca80f9df",
            Convert.ToHexStringLower(SHA256.HashData(motion.ToArray())));
        Assert.Equal("fefc51e177552212112c8f90e12fd9102f059861cc70aeb2efce1724d3460307",
            Convert.ToHexStringLower(SHA256.HashData(approach.ToArray())));
        Assert.Equal(fire ? "627bab658a0f0c4355edf1f2d11a157ec740846750bc42433bddd833f3163506"
                          : "ce0ebc9d88c27c8647c00886b3f49eb2f210a664dadab1dcee5adbc79d97043c",
            Convert.ToHexStringLower(SHA256.HashData(speeds.ToArray())));
    }

    internal static (Player Player, WheelGator Boss, BackgroundScroll Scroll) Enter(
        PackagedStage stage, ArmorParts equipment = ArmorParts.None)
    {
        stage.LoadX2(8, 3);
        var game = stage.Game;
        game.RNG.UpdateSeed(0x634B);
        if (equipment != ArmorParts.None)
            game.EquipArmor(ArmorLoadout.FromParts(equipment, OriginalGame.X2));
        var boss = Assert.Single(game.Entities.OfType<WheelGator>());
        var scroll = Assert.Single(game.Entities.OfType<BackgroundScroll>());
        for (int f = 0; f < 500; f++)
        {
            stage.Tick();
            if (game.Player is { Alive: true, PlayerSpawning: true } p && p.Origin.Y.Floor() == 1288)
                break;
        }
        var player = game.Player;
        Assert.True(player.PlayerSpawning);
        Assert.Equal(1288, player.Origin.Y.Floor());
        return (player, boss, scroll);
    }

    internal static void WriteMotion(BinaryWriter output, BaseEngine game, WheelGator boss, BackgroundScroll scroll)
    {
        var player = game.Player;
        var c = boss.Control;
        output.Write((ushort)(byte)ILogicClockSource.GetTick(scroll));
        output.Write(game.RNG.Value);
        output.Write((uint)(player.Origin.X.RawValue >> 8));
        output.Write((uint)(player.Origin.Y.RawValue >> 8));
        output.Write((ushort)player.Health.Floor());
        output.Write((uint)c.X256);
        output.Write((uint)c.Y256);
        output.Write((ushort)c.Health);
        output.Write((ushort)boss.CurrentAnimation.CurrentFrame);
        output.Write((ushort)(c.Captured ? 1 : 0));
        output.Write((ushort)scroll.BackgroundCameraPosition.X.Floor());
        output.Write((ushort)c.Horizontal);
        output.Write((ushort)c.Upward);
    }
}
