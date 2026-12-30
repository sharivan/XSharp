using Moq;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using Xunit;
using Mode = XSharp.Bosses.X2.OverdriveOstrichControl.State;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2OstrichCrystalHunterStageTests
{
    [Fact]
    public void TheSecondCrystalShotCatchesOstrichOnTheSlopeAfterTheArenaBeam()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(7, 3);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        for (int i = 0; i < 1100 && (!game.BossBattle || game.Player is not { Alive: true, InputLocked: false }); i++)
            stage.Tick();
        var boss = Assert.Single(game.Entities.OfType<OverdriveOstrich>(), b => b.Alive);
        var control = boss.Control;
        Assert.Equal((Mode.Run, 0, 32), (control.Mode, control.Step, boss.Health.Floor()));
        Assert.True(game.TryUnlockWeapon(BaseEngine.CrystalHunterWeaponId));
        Assert.True(game.TrySelectWeapon(BaseEngine.CrystalHunterWeaponId));

        // The first shot misses during the windup. As soon as that projectile
        // retires, fire again. The ostrich has started running down the slope.
        IEnumerable<X2CrystalHunterWeapon> Shots() => game.Entities.OfType<X2CrystalHunterWeapon>()
            .Where(s => (s.Spawning || s.Alive) && !s.MarkedToRemove);
        stage.Tick(Keys.SHOT);
        Assert.Single(Shots());
        for (int i = 0; i < 45; i++) stage.Tick();
        Assert.Empty(Shots());
        Assert.Equal((Mode.Run, 6, 32), (control.Mode, control.Step, boss.Health.Floor()));
        var cues = new List<NativeSoundRequest>();
        game.NativeSoundRequested += cues.Add;
        stage.Tick(Keys.SHOT);
        Assert.Single(Shots());
        for (int i = 0; i < 12; i++) stage.Tick();
        Assert.Equal((Mode.Recoil, 0, 29, 59), (control.Mode, control.Step, boss.Health.Floor(), control.HitTimer));
        Assert.Equal(new byte[] { 0x20, 0x21 }, cues.Select(c => c.Command));
        Assert.Equal((byte)0x21, cues[0].SupersededBy);
        Assert.Null(cues[1].SupersededBy);
        Assert.All(cues, cue =>
        {
            Assert.Equal(OriginalGame.X2, cue.Game);
            Assert.Equal("Common", cue.Context);
            Assert.Equal(cues[0].Frame, cue.Frame);
        });
        Assert.Empty(game.Entities.OfType<OverdriveIce>());
        stage.Tick();
        Assert.Equal((Mode.Recoil, 4, 65), (control.Mode, control.Step, control.Timer));
        var follower = Assert.Single(game.Entities.OfType<OverdriveIce>());
        Assert.Equal(4, follower.Subtype);
        Assert.False(follower.Visible);
        // Count from the hit. The independent sparkle starts drawing two
        // updates later and stays in front during the one ordinary-color visit.
        for (int elapsed = 2; elapsed <= 65; elapsed++)
        {
            stage.Tick();
            Assert.Equal(elapsed == 59 ? "X2.OverdriveOstrich" : "X2.OverdriveOstrich.Frozen", boss.PaletteName);
            Assert.Equal(66 - elapsed, control.Timer);
            if (elapsed is 2 or 5 or 58 or 59 or 60 or 64 or 65)
                CheckSparkles(game, boss, follower, elapsed switch { 2 or 58 or 65 => 87, 64 => 53, _ => 44 });
        }

        stage.Tick();
        Assert.Equal(Mode.Volley, control.Mode);
        CheckSparkles(game, boss, follower, 87);
        var shards = game.Entities.OfType<OverdriveIce>().Where(i => i != follower).OrderBy(i => i.NativeSlot).ToArray();
        Assert.Equal(new[] { 0x8E, 0x8E, 0x8F, 0x8F, 0x8F }, shards.Select(i => i.Subtype));
        Assert.All(shards, shard => Assert.False(shard.Visible));
        stage.Tick();
        Assert.Equal(new[] { true, false, true, false, true }, shards.Select(s => s.Visible));
        stage.Tick();
        Assert.Equal(new[] { false, true, false, true, false }, shards.Select(s => s.Visible));
    }

    private static void CheckSparkles(BaseEngine game, OverdriveOstrich boss, OverdriveIce ice, int expected)
    {
        Assert.True(ice.Visible);
        Assert.Equal("X2.OverdriveOstrich.Sparkle", ice.PaletteName);
        var mock = Mock.Get(game);
        mock.Invocations.Clear();
        game.DrawWorldActors(boss.ObjectPlane);
        var draws = mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
        var body = Assert.Single(draws, i => ReferenceEquals(i.Arguments[1], boss.Palette));
        var sparkle = Assert.Single(draws, i => ReferenceEquals(i.Arguments[1], ice.Palette));
        Assert.True(Array.IndexOf(draws, body) < Array.IndexOf(draws, sparkle));
        var bodyPixels = X2IndexedActorPlane.Compose(game, body);
        var combined = X2IndexedActorPlane.Compose(game, body, sparkle);
        Assert.Equal(expected, bodyPixels.Zip(combined).Count(pair => pair.First != pair.Second));
    }
}
