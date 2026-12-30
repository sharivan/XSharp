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
    private sealed class FullStage : TheoryAttribute
    {
        public FullStage()
        {
            var names = typeof(DopplerSigmaStageTests).Assembly.GetManifestResourceNames();
            if (!names.Contains("Objects/X3/DopplerSigma.bin") || !names.Contains("Objects/X3/DopplerKaiser.bin") ||
                !names.Contains("Objects/X3/DopplerHatch.bin") || !names.Contains("Objects/X3/DopplerRise.bin"))
                Skip = "Requires the final-room actors and the rising background.";
        }
    }

    [FullStage]
    [InlineData(true)]
    [InlineData(false)]
    public void TheHatchAdmitsOneBodyAndBothFormsUseTheSameRoomAndEnemyRecord(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true);
        stage.LoadX3(13, 0, levelTest: true);
        var engine = stage.Game;
        if (originalSlots)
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
        bool OwnsSlot() => originalSlots &&
            CameraEventSpawner.X3EnemySlots.Pool.TryGetOwnedSlot(body.Index, out var slot) && slot.Address == address;
        if (originalSlots)
        {
            Assert.InRange(address, 0x0D18, 0x1098);
            Assert.True(OwnsSlot());
            // Exhaust both optional pools only for a direct request, then
            // allow the ordinary messages and the later event to run.
            void WhileFull(SnesObjectPoolController slots, Action request)
            {
                var held = new List<int>();
                while (slots.Pool.HasFree)
                {
                    int owner = int.MaxValue - held.Count;
                    Assert.True(slots.Pool.TryAllocate(owner, out _));
                    held.Add(owner);
                }
                Assert.NotEmpty(held);
                int count = engine.Entities.Count;
                request();
                Assert.Equal(count, engine.Entities.Count);
                Assert.False(slots.Pool.HasFree);
                foreach (int owner in held) slots.Pool.ReleaseController(owner);
            }
            const System.Reflection.BindingFlags hidden = System.Reflection.BindingFlags.NonPublic;
            WhileFull(SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40), () =>
                typeof(DopplerSigma).GetMethod("Speak", hidden | System.Reflection.BindingFlags.Instance)!
                    .Invoke(body, [(byte)0x32]));
            WhileFull(SnesObjectPoolController.X3StageControllers(engine), () =>
                Assert.False(Assert.IsType<bool>(typeof(DopplerSigmaAscent)
                    .GetMethod("TryEnter", hidden | System.Reflection.BindingFlags.Static)!.Invoke(null, null))));
        }
        else Assert.Equal(0, address);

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
            Assert.Equal(originalSlots, OwnsSlot());
            Assert.Equal(address, body.CameraEventSlotAddress);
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
        var records = engine.Entities.OfType<DopplerSigmaPart>().Where(p => p.Alive)
            .Select(p => p.CameraEventSlotAddress).ToArray();
        if (originalSlots)
        {
            Assert.DoesNotContain(body.CameraEventSlotAddress, records);
            Assert.Equal(3, records.Distinct().Count());
            Assert.All(records, slot => Assert.InRange((int)slot, 0x0D18, 0x1098));
        }
        else Assert.All(records, slot => Assert.Equal(0, (int)slot));
        Assert.Single(engine.Entities.OfType<DopplerSigmaWindow>(), w => w.Alive);
        player.Hurt(body, 32);
        Assert.True(body.Exploding);
        for (int i = 0; i < 1600 && body.Alive; i++) stage.Tick(Keys.SHOT);
        Assert.False(body.Alive);
        Assert.False(OwnsSlot());
        Assert.False(player.InputLocked);
        Assert.Single(engine.Entities.OfType<DopplerSigmaVirus>());
        for (int i = 0; i < 400 && !engine.Entities.OfType<DopplerSigmaAscent>().Any(); i++) stage.Tick();
        var ascent = Assert.Single(engine.Entities.OfType<DopplerSigmaAscent>());
        Assert.True(engine.X3RiseAvailable);
        player.Invincible = false;
        int startHealth = player.Health.Floor();
        for (int i = 0; i < 1274; i++)
        {
            // Measure the first hit, then isolate camera and platform
            // motion from further knockback on the rest of the climb.
            if (i == 274) player.GodMode = true;
            stage.Tick();
            int cameraY = 2560 - System.Math.Clamp(i - 249, 0, 1024);
            int top = 2560 - System.Math.Clamp(i - 248, 0, 1024);
            Assert.Equal((cameraY, top, top), (engine.Camera.Top.Floor(), ascent.Control.Top, engine.CameraConstraintsBox.Top.Floor()));
            Assert.Equal(System.Math.Min(i, 247), ascent.Control.Background.Y.Floor());
            Assert.Equal(startHealth - (i < 241 ? 0 : 1), player.Health.Floor());
            if (i == 0) continue;
            var bands = engine.Entities.OfType<DopplerSigmaSurface>();
            var surface = Assert.Single(bands, a => !a.SolidBand);
            var solid = Assert.Single(bands, a => a.SolidBand);
            Assert.Equal(cameraY + 196 + System.Math.Max(0, 249 - i), surface.Control.Y);
            Assert.Equal(cameraY + 240, solid.Control.Y);
            if (i == 241)
            {
                Assert.True(surface.Control.Submitted);
                Assert.Equal(2735, player.Origin.Y.Floor());
                Assert.False(player.TakingDamage);
            }
            if (i == 242) Assert.True(player.TakingDamage);
        }
        Assert.Equal(4, ascent.Control.Step);
        Assert.Equal(1536, engine.Camera.Top.Floor());
        Assert.Equal(Direction.DOWN, Assert.Single(engine.Entities.OfType<DopplerSigmaSurface>(),
            a => a.SolidBand).GetPlayerSolidContact(player).BlockingSides);
        player.GodMode = false;
    }
}
