using Moq;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaLayerTests
{
    [FinalRoom]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void TheLaserChoosesTheSideBeforeChargingAndPublishesTheWindowBackdrop(bool slots, bool above)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var body = BeginCap(stage);
        var player = game.Player;
        player.Hurt(body, 32);
        for (int i = 0; i < 2200 && !body.Fighting; i++) stage.Tick(Keys.SHOT);
        Assert.True(body.Fighting && body.Kaiser);
        player.GodMode = true;
        var window = Assert.Single(game.Entities.OfType<DopplerSigmaWindow>(), w => w.Alive);
        var scroll = (IBackgroundScrollSource)body;
        var battle = body.Battle;
        for (int i = 0; i < 1600 && battle.Action != 4; i++) stage.Tick();
        Assert.Equal((4, 0), (battle.Action, battle.Step));
        Assert.False(window.Control.Published);
        Assert.Null(scroll.BackdropColor);

        var requests = new List<NativeSoundRequest>();
        game.NativeSoundRequested += requests.Add;
        // Cross the threshold in both directions during the charge. Hold
        // neither position while the visible wedge expands or contracts.
        void Place(bool high)
        {
            player.Origin = (1840, high ? 2610 : 2735);
            player.Velocity = (0, 0);
        }
        Place(above);
        stage.Tick();
        Assert.Equal(above ? 10 : 14, battle.RightPart);
        for (int i = 0; i < 61; i++)
        {
            Place(!above);
            stage.Tick();
        }
        Assert.Equal(above ? 9 : 15, battle.RightPart);
        Assert.Equal(1, battle.Window);
        var cues = requests.Where(r => r.Game == OriginalGame.X3 && r.Command is 0x72 or 0x73).ToArray();
        Assert.Equal(new byte[] { 0x73, 0x72 }, cues.Select(r => r.Command));
        Assert.Equal(61, cues[1].Frame - cues[0].Frame);

        for (int i = 0; i < 110 && window.Control.Radius != 48; i++) stage.Tick();
        Assert.Equal(48, window.Control.Radius);
        Assert.True(window.Control.Published);
        var rows = Enumerable.Range(0, 224).Where(i =>
        {
            var (left, right) = window.BackgroundWindow(i);
            return left < right;
        }).ToArray();
        Assert.NotEmpty(rows);
        Assert.True(above ? rows.Max() <= 100 : rows.Min() >= 116);
        stage.TickAndRender(Keys.NONE);
        var color = new Color(128, 128, 224, 255);
        Assert.Equal(color, scroll.BackdropColor);
        Assert.Contains(Mock.Get(game).Invocations, i => i.Method.Name == "Clear" &&
            i.Arguments.Count == 1 && i.Arguments[0] is Color c && c == color);
        for (int i = 0; i < 180 && window.Control.Published; i++) stage.Tick();
        Assert.False(window.Control.Published);
        Assert.Null(scroll.BackdropColor);
        Assert.All(cues, cue => Assert.Equal("Overlay-61", cue.Context));
    }
}
