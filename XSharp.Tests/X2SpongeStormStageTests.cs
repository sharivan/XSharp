using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Enemies.X2;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SpongeStormStageTests
{
    // test_x2_sponge_pipe.py dispatches the player, weather projectile
    // and terrain on the stage map. X is relative to each ledge.
    [Theory]
    [InlineData(3216, 12, true, "F3EE8A83DD1208EB470F24C00D8FF043C76344AE88FA34D90F1BE357D4B93E12")]
    [InlineData(4384, 12, true, "F3EE8A83DD1208EB470F24C00D8FF043C76344AE88FA34D90F1BE357D4B93E12")]
    [InlineData(4000, 8, true, "2C27F273E8FC2831F5F514C29910C8C5569066A7485CA428EE56EE5391F707F2")]
    [InlineData(4000, 9, true, "AB9D78D1FD25A8A257D917C2595104536E7FB6CF6D4DC1C7976617E4FBCCDCC8")]
    [InlineData(4000, 10, true, "AB9D78D1FD25A8A257D917C2595104536E7FB6CF6D4DC1C7976617E4FBCCDCC8")]
    [InlineData(4000, 11, true, "FBB0E52E6B3D660B5F742EAEE1E8B11CDFD0C4E16673D7707AAA6BB6BBC73D42")]
    [InlineData(4000, 12, true, "F3EE8A83DD1208EB470F24C00D8FF043C76344AE88FA34D90F1BE357D4B93E12")]
    [InlineData(4000, 13, true, "743D6F3D88AD6BAC4A3183035C2F67C858042AB88F16B7994FF666FC0077B7B9")]
    [InlineData(4000, 14, true, "2DD85BC3EC5B775A96A9FAF88FA22AD0C19E1674B1DFA19B4FDBBB46512BFA28")]
    [InlineData(4000, 9, false, "AB9D78D1FD25A8A257D917C2595104536E7FB6CF6D4DC1C7976617E4FBCCDCC8")]
    [InlineData(4000, 12, false, "F3EE8A83DD1208EB470F24C00D8FF043C76344AE88FA34D90F1BE357D4B93E12")]
    [InlineData(4000, 13, false, "743D6F3D88AD6BAC4A3183035C2F67C858042AB88F16B7994FF666FC0077B7B9")]
    public void ReleasingDashInTheStormFindsTheUpperLipOrTheRamp(int edge, int held, bool limited, string digest)
    {
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(2, 0);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        for (int t = 0; t < 700 && game.Player is not
            { Alive: true, State: PlayerState.STAND, InputLocked: false, Landed: true }; t++)
            stage.Tick();
        var player = game.Player;
        var weather = Assert.Single(game.AliveEntities.OfType<WeatherSelectionController>());
        game.NoCameraConstraints = game.Camera.NoConstraints = true;
        player.Origin = (edge - 19, 368);
        game.Camera.SetOrigin(player.Origin, false);
        game.Camera.FocusOn = player;
        for (int t = 0, active = 0; t < 400; t++)
        {
            if (t == 3) weather.RequestClimate(10);
            stage.Tick();
            if (weather.MovesAir && t >= 6 && ++active == 4) break;
        }
        Assert.Single(game.AliveEntities.OfType<X2WeatherHelper>());
        Assert.True(player.Standing && player.Landed);
        using var trace = new MemoryStream();
        using var writer = new BinaryWriter(trace);
        for (int t = 0; t < 48; t++)
        {
            Assert.True(weather.MovesAir);
            stage.Tick(t < held ? Keys.DASH | Keys.RIGHT : Keys.NONE);
            writer.Write((player.Origin.X.RawValue >> 8) - edge * 256);
            writer.Write(player.Origin.Y.RawValue >> 8);
            writer.Write((short)(player.Velocity.X.RawValue >> 8));
            writer.Write((short)(player.Velocity.Y.RawValue >> 8));
            if (held >= 11 && t is >= 24 and <= 28)
            {
                Assert.True(player.Falling && !player.Landed);
                Assert.True(player.Origin.X.Floor() >= edge + 6);
            }
        }
        Assert.True(player.Standing && player.Landed);
        Assert.Equal(held <= 10 ? 367 : held == 14 ? 417 : 416, player.Origin.Y.Floor());
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(trace.ToArray())));
    }
}
