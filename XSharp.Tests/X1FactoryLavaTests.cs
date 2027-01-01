using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1FactoryLavaTests
{
    private static void Position(PackagedStage stage, int left)
    {
        var game = stage.Game;
        stage.LoadX1(4, 1);
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        game.Camera.FocusOn = null!;
        game.Camera.NoConstraints = true;
        game.Camera.StopMoving();
        game.Camera.LeftTop = (left, 512);
        game.Player.NoClip = true;
        game.Player.Invincible = true;
        game.Player.Origin = (left + 56, 624);
        game.Player.Velocity = Vector.NULL_VECTOR;
        game.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
        game.CompleteGameplaySpawns();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TwoSeparateDropsUseTheFactoryPaletteAndStopBeforeContact(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        Position(stage, 5744);
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        void Check(Sprite actor, int frame, int pixels)
        {
            Assert.Equal((byte)5, actor.OriginalObjectPalette);
            Assert.Equal(frame, actor.CurrentAnimation.CurrentFrame);
            raster.StartActorPlane();
            actor.Render(null!);
            var bytes = raster.Scanout();
            int count = 0;
            for (int i = 0; i < bytes.Length; i += 3)
                if ((bytes[i] | bytes[i + 1] | bytes[i + 2]) != 0) count++;
            Assert.Equal(pixels, count);
        }
        for (int t = 0; t <= 124; t++)
        {
            stage.Tick();
            var emitter = Assert.Single(game.Entities.OfType<FactoryLava>(), e => e.Alive && e.Origin.X == 5760);
            switch (t)
            {
                case 0: Check(emitter, 2, 54); break;
                case 24: Check(emitter, 3, 54); break;
                case 28: Check(emitter, 4, 54); break;
                case 37: Check(emitter, 5, 66); break;
                case 46: Check(emitter, 6, 104); break;
                case 56: Check(emitter, 7, 38); break;
            }
            var drops = game.Entities.OfType<FactoryLavaDrop>().Where(d => d.Alive && d.Visible && !d.MarkedToRemove).ToArray();
            if (t < 59 || t == 124)
            {
                Assert.Empty(drops);
                continue;
            }
            var drop = Assert.Single(drops, d => d.Origin.X == 5760);
            if (t < 119)
            {
                var right = Assert.Single(drops, d => d.Origin.X == 5952);
                Assert.Equal(t < 84 ? 2 : 0, right.ContactDamage.Floor());
            }
            Assert.Equal(t < 89 ? 2 : 0, drop.ContactDamage.Floor());
            int n = System.Math.Min(29, t - 59);
            Assert.Equal(591 * 65536 + n * (n + 1) * 8192, drop.Origin.Y.RawValue);
            switch (t)
            {
                case 59: Check(drop, 0, 76); break;
                case 89: Check(drop, 9, 64); break;
                case 96: Check(drop, 10, 104); break;
                case 102: Check(drop, 11, 176); break;
                case 107: Check(drop, 12, 172); break;
                case 111: Check(drop, 13, 104); break;
                case 117: Check(drop, 14, 96); break;
                case 123: Check(drop, 15, 40); break;
            }
        }
    }

    [Theory]
    [InlineData(6144, 84, 714)]
    [InlineData(6592, 78, 665)]
    [InlineData(6752, 84, 698)]
    [InlineData(6880, 84, 698)]
    public void LaterEmittersProbeBeforeMoving(int x, int impact, int y)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        Position(stage, x - 128);
        for (int i = 0; i < impact; i++) stage.Tick();
        var drop = Assert.Single(stage.Game.Entities.OfType<FactoryLavaDrop>(), d => d.Alive && d.Origin.X == x);
        Assert.Equal(2, drop.ContactDamage.Floor());
        var last = drop.Origin;
        stage.Tick();
        Assert.Equal(0, drop.ContactDamage.Floor());
        Assert.Equal(last, drop.Origin);
        Assert.Equal(y, last.Y.Floor());
    }

    [Theory]
    [InlineData(0, 135)]
    [InlineData(1, 97)]
    [InlineData(2, 97)]
    [InlineData(3, 135)]
    public void FullProjectileBankStillConsumesOneDrawAndRunsCooldown(ushort seed, int interval)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        Position(stage, 5744);
        var game = stage.Game;
        stage.Tick();
        var emitter = Assert.Single(game.Entities.OfType<FactoryLava>(), e => e.Alive && e.Origin.X == 5760);
        var bank = SnesObjectPoolController.GetOrCreate(game, 0x1428, 64, 8).Pool;
        for (int i = 0; i < 8; i++) Assert.True(bank.TryAllocate(10000 + i, out _));
        int draws = 0;
        game.RNG.UpdateSeed(seed);
        game.RNG.Advanced += (_, _) => draws++;
        void Visit()
        {
            emitter.PreThink();
            emitter.DoFrame();
            emitter.PostThink();
        }
        for (int i = 1; i <= 58; i++) Visit();
        Assert.Equal(1, draws);
        Assert.Empty(game.Entities.OfType<FactoryLavaDrop>());
        bank.Release(10000, Vector.NULL_VECTOR);
        for (int i = 1; i < interval; i++) Visit();
        Assert.Equal(1, draws);
        Assert.True(bank.HasFree);
        Visit();
        Assert.Equal(2, draws);
        Assert.False(bank.HasFree);
    }
}
