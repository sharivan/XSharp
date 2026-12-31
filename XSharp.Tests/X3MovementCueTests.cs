using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1", OriginalGame.X1, false)]
    [InlineData("x2", OriginalGame.X2, false)]
    [InlineData("x3", OriginalGame.X3, false)]
    [InlineData("x1", OriginalGame.X1, true)]
    [InlineData("x2", OriginalGame.X2, true)]
    [InlineData("x3", OriginalGame.X3, true)]
    public void X3MovementCuesRequestOneDashForEitherControllerPath(string profile, OriginalGame game, bool command)
    {
        var player = CommandPlayer(profile, game);
        PutCommandPlayerOnFloor(player);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        if (command)
        {
            player.Tick(Keys.RIGHT);
            player.ConfirmFloorContact();
            player.Tick(Keys.NONE);
            player.ConfirmFloorContact();
        }
        Keys keys = command ? Keys.RIGHT : Keys.DASH;
        player.Tick(keys);
        Assert.True(player.Dashing);
        player.ConfirmFloorContact();
        player.Tick(keys);
        if (game != OriginalGame.X3) Assert.Empty(requests);
        else
        {
            var dash = Assert.Single(requests);
            Assert.Equal(OriginalGame.X3, dash.Game);
            Assert.Equal(10, dash.Command);
            Assert.Equal(0, dash.ChannelIndex);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3MovementCuesAdmitTheNewDashBeforeTheFirstJumpUpdate(bool held)
    {
        var player = CommandPlayer("x3", OriginalGame.X3);
        PutCommandPlayerOnFloor(player);
        if (held) player.PushKeys(Keys.DASH);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        player.Tick(Keys.DASH | Keys.JUMP);
        Assert.Equal(held ? Array.Empty<byte>() : new byte[] { 10 }, requests.Select(r => r.Command));
        player.Tick(Keys.DASH | Keys.JUMP);
        Assert.Equal(held ? new byte[] { 8 } : new byte[] { 10, 8 }, requests.Select(r => r.Command));
    }

    [Theory]
    [InlineData("x1", OriginalGame.X1)]
    [InlineData("x2", OriginalGame.X2)]
    [InlineData("x3", OriginalGame.X3)]
    public void X3MovementCuesRequestLandingOnlyOnContact(string profile, OriginalGame game)
    {
        var player = CommandPlayer(profile, game);
        PutCommandPlayerOnFloor(player);
        player.Origin -= (0, 3);
        player.Fall();
        player.Velocity = (0, 1);
        player.ClearFloorContact();
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        for (int i = 0; i < 8; i++) player.Tick(Keys.NONE);
        Assert.True(player.Landed);
        if (game != OriginalGame.X3) Assert.Empty(requests);
        else
        {
            var landing = Assert.Single(requests);
            Assert.Equal(OriginalGame.X3, landing.Game);
            Assert.Equal(9, landing.Command);
            Assert.Equal(0, landing.ChannelIndex);
        }
    }

    [Theory]
    [InlineData("x1", OriginalGame.X1)]
    [InlineData("x2", OriginalGame.X2)]
    [InlineData("x3", OriginalGame.X3)]
    public void X3MovementCuesRequestChargeResetOnlyForANewSpecialWeapon(string profile, OriginalGame game)
    {
        var player = CommandPlayer(profile, game);
        PutCommandPlayerOnFloor(player);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        foreach (string id in new[] { "weapon-a", "weapon-b" })
        {
            engine.RegisterSpecialWeapon(new(id, id, 28, 0), _ => false);
            Assert.True(engine.TryUnlockWeapon(id));
        }
        void Switch(Keys keys, string? expected)
        {
            TickOnlyWeaponInput(player, keys);
            Assert.Equal(expected, engine.SelectedSpecialWeapon?.Id);
            TickOnlyWeaponInput(player, keys);
            TickOnlyWeaponInput(player, Keys.NONE);
        }
        Switch(Keys.LWS, "weapon-b");
        Switch(Keys.LWS, "weapon-a");
        Switch(Keys.LWS, null);
        Assert.True(engine.TrySelectWeapon("weapon-b"));
        Switch(Keys.LWS | Keys.RWS, null);
        if (game != OriginalGame.X3) Assert.Empty(requests);
        else
        {
            Assert.Equal(2, requests.Count);
            Assert.All(requests, request =>
            {
                Assert.Equal(OriginalGame.X3, request.Game);
                Assert.Equal(3, request.Command);
                Assert.Equal(0, request.ChannelIndex);
            });
        }
    }
}
