using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed record SilentRecovery : CustomCommonAudioProfile
    {
        protected override NativeAudioCue CollectionOverride(CollectionAudioAction action) => null!;
    }

    private Probe PrepareRecoveryEffects()
    {
        var player = PrepareGroundSpark(false);
        Set("aliveEntities", new EntitySet<Entity>());
        Set("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
        Set("huds", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Engine.Entities.HUD.HUD>()).ToArray());
        engine.Camera.Size = (256, 224);
        engine.CommonAudio = new SilentRecovery();
        engine.HealthCapacity = 16;
        player.Health = 8;
        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if (fading.GetValue(engine) == null)
            fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
        return player;
    }

    private void FinishRecoveryContact(int amount)
    {
        engine.BeginEntityUpdateFrame();
        engine.StartHealthRecovering(amount);
        Assert.True(engine.Freezing);
        Assert.False(engine.DispatchingX3HealthRecovery);
        typeof(BaseEngine).GetMethod("CompleteLogicalFrame", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(engine, [true]);
    }

    private void AdvanceRecoveryClock()
    {
        engine.BeginEntityUpdateFrame();
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        frame.SetValue(engine, engine.FrameCounter + 1);
        typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(engine, null);
        engine.CompleteGameplaySpawns();
    }

    [Fact]
    public void IceKeepsItsSlotMotionAndRetirementAcrossTheRecoveryHold()
    {
        // The original four $37 slots are in the ordinary flight fixture.
        // Replay them from creation, then enter $00:DB34 through the item clock.
        var player = PrepareRecoveryEffects();
        RegisterFrostShield();
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "frost-fragments.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).Where(row => row[0] == 291).ToArray();
        int[] first = rows[0];
        var records = new byte[8192];
        for (int slot = 0; slot < first[1]; slot++) records[0x1818 + 32 * slot] = 1;
        foreach (int[] row in rows.Where(row => row[2] == 0))
        {
            records[0x181C + 32 * row[1]] = (byte)row[11];
            records[0x181F + 32 * row[1]] = (byte)row[12];
        }
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        pool.ImportInitialState(records);
        var rng = new RNG((ushort)first[10]);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, rng);
        for (int i = 0; i < 6; i++) rng.NextValue();

        var offset = new Vector(first[13] - 256, first[14] - 256);
        engine.Camera.LeftTop = new Vector(first[16], first[17]) - offset;
        engine.EmitFrostFragments((256, 256), Direction.RIGHT, 0, (byte)first[3]);
        engine.AdvanceAfterCameraControllers(false);
        var pieces = engine.Entities.OfType<X3FrostFragment>().ToArray();
        Assert.Equal(4, pieces.Length);
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var playerOrigin = player.Origin;
        for (int age = 0; age <= 67; age++)
        {
            var sample = rows.Where(row => row[2] == age).ToArray();
            var camera = new Vector(sample[0][16], sample[0][17]) - offset;
            if (age <= 57 || age == 67) engine.Camera.LeftTop = camera;
            if (age is > 0 and <= 58)
            {
                frame.SetValue(engine, (long)age);
                foreach (var piece in pieces) piece.PreThink();
            }

            if (age == 58)
                FinishRecoveryContact(2);
            else
            {
                if (age > 58) AdvanceRecoveryClock();
                if (age != 0 && !engine.Freezing)
                {
                    engine.AdvanceAfterCameraControllers(false);
                    foreach (var piece in pieces.Where(p => !p.MarkedToRemove)) piece.PostThink();
                }
            }

            Assert.Equal(camera, engine.Camera.LeftTop);
            Assert.Equal(playerOrigin, player.Origin);
            Assert.Equal(age is >= 58 and <= 66, engine.Freezing);
            Assert.Equal(sample.Length, pieces.Count(p => !p.MarkedToRemove));
            Assert.Equal(age >= 60, pool.IsVacant(3));
            foreach (int[] row in sample)
            {
                var piece = Assert.Single(pieces, p => p.NativeSlot.Address == 0x1818 + 32 * row[1]);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[6]), FixedSingle.FromSubpixels(row[7])), piece.Origin + offset);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[8]), FixedSingle.FromSubpixels(-row[9])), piece.Velocity);
                Assert.Equal(row[5] == 1, piece.Visible);
                Assert.Equal(row[4], piece.CurrentAnimation.CurrentFrame);
            }
        }
        Assert.Equal(10, (int)player.Health);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GroundSparkReadsTheHeldActionWhileDustWaitsForRelease(bool pending)
    {
        var player = PrepareRecoveryEffects();
        player.Dash(Direction.RIGHT, 1);
        var spark = X3GroundDashSpark.Emit(player);
        var dust = engine.CreateX3SmallEffect<X3DashDust>(player.PixelOrigin);
        dust.Spawn();
        if (!pending) engine.AdvanceAfterCameraControllers(false);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 10L);
        FinishRecoveryContact(1);
        Assert.True(spark.Alive);
        Assert.False(spark.MarkedToRemove);
        Assert.Equal(pending ? 4 : 3, spark.Remaining);
        Assert.Equal(pending, dust.Spawning);
        Vector anchor = dust.Origin;
        for (int visit = 1; visit <= 4; visit++)
        {
            AdvanceRecoveryClock();
            Assert.True(engine.DispatchingX3HealthRecovery);
            Assert.True(player.Dashing);
            Assert.True(spark.MarkedToRemove);
            Assert.Equal(anchor, dust.Origin);
            Assert.Equal(pending, dust.Spawning);
        }
        AdvanceRecoveryClock();
        Assert.False(engine.Freezing);
        Assert.True(engine.DispatchingX3HealthRecovery);
        Assert.True(player.Dashing);
        engine.AdvanceAfterCameraControllers(false);
        Assert.False(dust.Spawning);
        Assert.Equal(pending ? anchor : anchor - new Vector(0, FixedSingle.FromSubpixels(16)), dust.Origin);
    }

    [Fact]
    public void TheOrdinaryDustHeaderWaitsForTheFirstUnrestrictedVisit()
    {
        var player = PrepareRecoveryEffects();
        var pending = engine.CreateX3SmallEffect<X3DashDust>(player.PixelOrigin);
        pending.Spawn();
        var point = pending.Origin;
        FinishRecoveryContact(1);
        Assert.True(pending.Spawning);
        for (int i = 0; i < 4; i++)
        {
            AdvanceRecoveryClock();
            Assert.True(engine.Freezing);
            Assert.True(pending.Spawning);
            Assert.Equal(point, pending.Origin);
        }
        AdvanceRecoveryClock();
        Assert.False(engine.Freezing);
        // CompleteGameplaySpawns above admits the ordinary record before
        // the regular pre-think pass. The creation visit stays at age 0.
        pending.PreThink();
        engine.AdvanceAfterCameraControllers(false);
        pending.PostThink();
        Assert.False(pending.Spawning);
        Assert.Equal(point, pending.Origin);
        AdvanceRecoveryClock();
        pending.PreThink();
        engine.AdvanceAfterCameraControllers(false);
        pending.PostThink();
        Assert.Equal(point - new Vector(0, FixedSingle.FromSubpixels(16)), pending.Origin);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void UnrelatedFreezesAndCustomEffectSchedulingDoNotUseTheRestrictedTable(bool health, bool originalSlots)
    {
        var player = PrepareRecoveryEffects();
        player.Dash(Direction.RIGHT, 1);
        var spark = X3GroundDashSpark.Emit(player);
        engine.AdvanceAfterCameraControllers(false);
        engine.UseOriginalObjectSlots = originalSlots;
        if (health) engine.StartHealthRecovering(1);
        else engine.FreezeForUpdates(4, () => { });
        AdvanceRecoveryClock();
        Assert.True(spark.Alive);
        Assert.False(spark.MarkedToRemove);
        Assert.Equal(4, spark.Remaining);
    }
}
