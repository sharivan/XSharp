using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1DRexPinTests
{
    [Theory]
    [InlineData(true, true, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(false, false, false)]
    public void BothWallsStopThePushAndCauseOnePinHit(bool slots, bool left, bool torso)
    {
        using var stage = new PackagedStage(slots);
        var room = X1DRexStageTests.Enter(stage);
        var game = stage.Game;
        var player = game.Player;
        game.RNG.UpdateSeed(0x1234);
        game.PlayerGodMode = true;
        if (torso) game.EquipArmor(new ArmorLoadout { Body = new ArmorPartEquipment(OriginalGame.X1) });
        int start = left ? 246 : 461, hit = left ? 466 : 626;
        int limit = left ? 23 : 232;
        for (int t = 1; t < start; t++) stage.Tick();
        player.Origin = (4352 + (left ? 30 : 226), 671);
        player.Direction = left ? Direction.RIGHT : Direction.LEFT;
        player.Velocity = Vector.NULL_VECTOR;
        game.PlayerGodMode = false;
        player.Invincible = false;
        int hp = player.Health.Floor();
        int hurt = torso ? 3 : 6;
        int[] recoil = torso ? [159, 159, 158, 157, 157, 157, 157, 158, 159] :
            [159, 159, 157, 155, 154, 153, 152, 152, 152, 152, 152, 152, 153, 154, 155, 157, 159];
        for (int visit = start; visit < hit + 52; visit++)
        {
            stage.Tick();
            int x = player.Origin.X.Floor() - 4352;
            int body = room.Platform.PixelsX - 4352;
            Assert.InRange(x, 23, 232);
            Assert.Equal((visit, visit < hit ? hp : hp - hurt), (visit, player.Health.Floor()));
            if (visit >= hit && visit - hit < recoil.Length)
                Assert.Equal((visit, recoil[visit - hit]), (visit, player.Origin.Y.Floor() - 512));
            if (visit < hit - 1 || visit > hit + 5) continue;
            Assert.Equal((visit, limit), (visit, x));
            if (visit == hit - 1)
            {
                Assert.False(player.TakingDamage);
                Assert.True(left ? player.BlockedLeft : player.BlockedRight);
            }
            if (visit == hit)
            {
                Assert.Equal(left ? 64 : 190, body);
                Assert.True(player.HadOpposingWallContacts);
                Assert.True(player.TakingDamage);
            }
        }
    }
}
