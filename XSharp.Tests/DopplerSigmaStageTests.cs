using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DopplerSigmaStageTests
{
    private sealed class FullStage : FactAttribute
    {
        public FullStage()
        {
            var names = typeof(DopplerSigmaStageTests).Assembly.GetManifestResourceNames();
            if (!names.Contains("Objects/X3/DopplerSigma.bin") || !names.Contains("Objects/X3/DopplerKaiser.bin") ||
                !names.Contains("Objects/X3/DopplerHatch.bin")) Skip = "Requires all three final-room object banks.";
        }
    }

    [FullStage]
    public void TheHatchAdmitsOneBodyAndBothFormsUseTheSameRoomAndEnemyRecord()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(13, 0, levelTest: true);
        var engine = stage.Game;
        Assert.Same(SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, OriginalGame.X3),
            SnesObjectPoolController.X3StageControllers(engine));
        var body = Assert.Single(engine.Entities.OfType<DopplerSigma>());
        Assert.False(body.Alive);
        Assert.Equal(new Vector(1984, 2576), body.Origin);
        Assert.False(engine.Content.TryCreate(OriginalGame.X3, 0x5F, engine, 0, default, out _));
        for (int i = 0; i < 400 && engine.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        DopplerHatchStageTests.Approach(stage);
        var player = engine.Player;
        player.Invincible = true;
        for (int i = 0; i < 110 && !body.Alive; i++) stage.Tick();
        Assert.True(body.Alive, $"Camera {engine.Camera.LeftTop}, player {player.Origin}");
        Assert.True(engine.FreezingSprites);
        Assert.False(body.Fighting);
        Assert.Equal(0x5E, body.Selector);
        int address = body.CameraEventSlotAddress;
        Assert.InRange(address, 0x0D18, 0x1098);
        bool OwnsSlot() => CameraEventSpawner.X3EnemySlots.Pool.TryGetOwnedSlot(body.Index, out var slot) &&
            slot.Address == address;
        Assert.True(OwnsSlot());

        void WaitForCombat(bool kaiser)
        {
            for (int i = 0; i < 2200 && body.Alive && !body.Fighting; i++) stage.Tick(Keys.SHOT);
            Assert.True(body.Fighting,
                $"Alive {body.Alive}, Kaiser {body.Kaiser}, action {body.Opening.Action}, step {body.Opening.Step}, " +
                $"health {body.Health}, locked {player.InputLocked}, position {player.Origin}, lens {engine.Camera.LeftTop}");
            Assert.Equal(kaiser, body.Kaiser);
            Assert.Equal(32, body.Health.Floor());
            // Compare the exposed rows on the actual placed actor before
            // an attack can reselect the guard or the temporary hit row.
            var lookup = typeof(DopplerSigma).GetMethod("BusterResponse",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
            byte[] expected = kaiser ? [128, 1, 2, 128] : [1, 1, 2, 1];
            var weapons = new byte[] { 0, 1, 3, 6 };
            Assert.Equal(expected, weapons.Select(id => Assert.IsType<byte>(lookup.Invoke(body, [id]))));
            Assert.True(OwnsSlot());
            Assert.False(player.InputLocked);
        }
        WaitForCombat(false);
        Assert.Single(engine.Entities.OfType<DopplerSigmaShot>(), s => s.Kind == 0);
        player.Hurt(body, 32);
        Assert.True(body.Exploding);
        WaitForCombat(true);
        Assert.Equal(0x5F, body.Selector);
        Assert.Same(body, Assert.Single(engine.Entities.OfType<DopplerSigma>()));
        Assert.Equal(new byte[] { 0, 2, 4 }, engine.Entities.OfType<DopplerSigmaPart>()
            .Where(p => p.Alive).Select(p => p.Kind).Order());
        Assert.Single(engine.Entities.OfType<DopplerSigmaWindow>(), w => w.Alive);
        player.Hurt(body, 32);
        Assert.True(body.Exploding);
        for (int i = 0; i < 1600 && body.Alive; i++) stage.Tick(Keys.SHOT);
        Assert.False(body.Alive);
        Assert.False(OwnsSlot());
        Assert.False(player.InputLocked);
        Assert.Single(engine.Entities.OfType<DopplerSigmaVirus>());
        for (int i = 0; i < 400 && !engine.Entities.OfType<DopplerSigmaAscent>().Any(); i++) stage.Tick();
        Assert.Single(engine.Entities.OfType<DopplerSigmaAscent>());
    }
}
