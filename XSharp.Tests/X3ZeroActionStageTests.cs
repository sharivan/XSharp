using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3ZeroActionStageTests
{
    private sealed record Capture(string[] Selectors, string[] Damage);
    private static Capture Read([CallerFilePath] string file = "")
    {
        var path = Path.Combine(Path.GetDirectoryName(file)!, "..", "docs", "parity", "cloud-reviews",
            "b446-zero-actions.json");
        return JsonSerializer.Deserialize<Capture>(File.ReadAllBytes(path),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })!;
    }

    [MacRoomFact]
    public void EveryPlayableSelectorMatchesTheOriginalIncludingRelativeLoops()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        X3ZeroCellStageTests.Start(stage, true);
        var selectors = Read().Selectors;
        Assert.Equal(0x88, selectors.Length);
        for (int i = 0; i < selectors.Length; i++)
        {
            var animation = new NativeSpriteAnimation();
            animation.Set(X3ZeroPoseControl.Scripts, i, X3ZeroPresentation.Read);
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            for (int t = 0; t < 320; t++)
            {
                writer.Write(animation.Frame);
                writer.Write(animation.Remaining);
                writer.Write(animation.Flags);
                writer.Write(animation.ScriptAddress);
                animation.Advance(0x3F0000, X3ZeroPresentation.Read);
            }
            Assert.Equal(selectors[i], Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
        }
    }

    private static void Record(BinaryWriter writer, Player player, X3ZeroPresentation actor)
    {
        writer.Write((ushort)player.PixelOrigin.X.Floor());
        writer.Write((ushort)player.PixelOrigin.Y.Floor());
        writer.Write((byte)actor.Image);
        writer.Write(player.Direction == Direction.RIGHT);
        writer.Write((byte)player.Health.Floor());
    }

    [ZeroShotTheory]
    [InlineData(OriginalGame.X1, false, false)]
    [InlineData(OriginalGame.X2, true, false)]
    [InlineData(OriginalGame.X3, false, false)]
    [InlineData(OriginalGame.X3, true, false)]
    [InlineData(OriginalGame.X3, false, true)]
    [InlineData(OriginalGame.X3, true, true)]
    public void ThePinkShotInterruptsFireOnTheNextVisitAndRestoresTheRightPose(
        OriginalGame source, bool right, bool armor)
    {
        var profile = source switch
        {
            OriginalGame.X1 => PlayerProfile.X1Strict,
            OriginalGame.X2 => PlayerProfile.X2,
            _ => PlayerProfile.X3
        };
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true) { ProfileOverride = profile };
        var player = X3ZeroCellStageTests.Start(stage, right);
        var game = stage.Game;
        var actor = Assert.Single(game.Entities.OfType<X3ZeroPresentation>());
        var frames = game.GetSpriteSheetByName(Player.X3ZeroBodySheet).GetFrameSequence("Original");
        var renderer = Mock.Get(game);
        player.Origin = (2656, 1191);
        for (int i = 0; i < 3; i++) stage.Tick();
        if (armor) game.EquipArmor(ArmorParts.Body, new(OriginalGame.X3));
        player.Invincible = false;
        int sign = right ? 1 : -1;
        Assert.NotNull(X3MacBattleShot.Fire(new(0, player.PixelOrigin + (-9 * sign, -2), new Vector(sign, 0))));
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        int recovery = armor ? 23 : 32;
        for (int t = 0; t < 42; t++)
        {
            stage.TickAndRender(t == 0 ? Keys.SHOT : Keys.NONE);
            Record(writer, player, actor);
            int expected = t switch
            {
                <= 1 => 49,
                <= 5 => 51,
                < 18 => 52 + (t - 6) / 2 % 2,
                _ when t < recovery - 1 => 52,
                _ when t <= recovery => 51,
                _ when t == recovery + 1 => 49,
                _ => 0
            };
            if (armor && t >= 2 && t <= recovery) expected += 26;
            Assert.Equal(expected, actor.Image);
            Assert.Equal(t >= 2 && t < recovery, player.TakingDamage);
            Assert.Equal(t < 2 ? right : !right, player.Direction == Direction.RIGHT);
            if (t >= recovery) continue; // protection can skip alternate draws
            var call = Assert.Single(renderer.Invocations, c => c.Method.Name == nameof(BaseEngine.RenderSprite) &&
                ReferenceEquals(c.Arguments[0], frames[expected].Texture));
            Assert.Equal(t < 2 ? (float)sign : -sign, Assert.IsType<Matrix>(call.Arguments[4]).M11);
        }
        Assert.Equal(Read().Damage[(armor ? 2 : 0) + (right ? 1 : 0)], Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
        Assert.Same(profile, game.PlayerProfile);
        Assert.Equal(profile.Physics, game.PlayerPhysics);
    }
}
