using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class PlayerWeaponSchedulingTests
{
    private sealed record RecoveryCueProbe : CustomCommonAudioProfile
    {
        public Action? Award { get; set; }

        protected override NativeAudioCue? CollectionOverride(CollectionAudioAction action)
        {
            if (action == CollectionAudioAction.HealthFill) Award?.Invoke();
            return null;
        }
    }

    // Change HP independently of the death controller, as in the $01:D8C7 probe.
    private void SupplyRecoveryHealth(int hp) => typeof(Sprite).GetMethod("InitializeHealth",
        BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(player, [(FixedSingle)hp]);

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(7)]
    [InlineData(8)]
    public void X3HealthRecoveryAbortsBeforeTheNextCountdownAndCannotReviveX(int lostAt)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.HealthCapacity = 16;
        player.Health = 8;
        var cues = new RecoveryCueProbe();
        engine.CommonAudio = cues;
        int awards = 0;
        cues.Award = () => awards++;
        player.Heal(2);
        for (int visit = 1; visit <= lostAt + 2; visit++)
        {
            engine.BeginEntityUpdateFrame();
            if (visit == lostAt) SupplyRecoveryHealth(0);
            AdvanceScreenClock();
            Assert.Equal(visit < lostAt ? 8 + visit / 4 : 0, (int) player.Health);
            Assert.Equal(System.Math.Min(visit, lostAt - 1) / 4, awards);
            Assert.Equal(visit <= lostAt, engine.Freezing);
            Assert.Equal(visit == lostAt + 1, engine.IsPlayerUpdateHeld(player));
            Assert.Equal(visit <= lostAt + 1, engine.DispatchingX3HealthRecovery);
        }
    }

    [Theory]
    [InlineData(15)]
    [InlineData(16)]
    [InlineData(17)]
    public void X3HealthRecoveryClampsOnTheDueAwardAndReleasesAfterThePlayerPass(int injected)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.HealthCapacity = 16;
        player.Health = 8;
        var cues = new RecoveryCueProbe();
        engine.CommonAudio = cues;
        var awards = new List<int>();
        cues.Award = () => awards.Add((int) player.Health);
        player.Heal(8);
        SupplyRecoveryHealth(injected);
        for (int visit = 1; visit <= 6; visit++)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
            Assert.Equal(visit < 4 ? injected : 16, (int) player.Health);
            Assert.Equal(visit < 4 ? Array.Empty<int>() : new[] { 16 }, awards);
            Assert.Equal(visit < 5, engine.Freezing);
            Assert.Equal(visit == 5, engine.IsPlayerUpdateHeld(player));
        }
    }

    // The named release targets the in-memory Moq host directly. Its dynamic
    // assembly has no loadable file. Resolve only that host from this test.
    private sealed class RecoverySerializer(Stream stream, Type host) : EngineBinarySerializer(stream)
    {
        public override Type ResolveTypeName(string name) =>
            name == host.AssemblyQualifiedName ? host : base.ResolveTypeName(name);
    }

    // Exercise the five fields of BaseEngine's existing freeze block. The
    // captured budget and current visit must survive the same delegate reader.
    private void RestoreRecoveryClock()
    {
        using var stream = new MemoryStream();
        using var serializer = new RecoverySerializer(stream, engine.GetType());
        var original = engine.OnFreezeComplete;
        serializer.WriteBool(engine.Freezing);
        serializer.WriteInt(engine.FreezingFrames);
        serializer.WriteDelegate(original);
        serializer.WriteInt(engine.FreezeFrameCounter);
        serializer.WriteInt(engine.FreezingFrameCounter);
        stream.Position = 0;
        engine.FreezeForUpdates(9);
        engine.BeginEntityUpdateFrame();
        foreach (string field in new[] { nameof(engine.Freezing), nameof(engine.FreezingFrames),
            nameof(engine.OnFreezeComplete), nameof(engine.FreezeFrameCounter), nameof(engine.FreezingFrameCounter) })
            serializer.DeserializeProperty(field, typeof(BaseEngine), engine);
        Assert.NotSame(original, engine.OnFreezeComplete);
        Assert.Equal(stream.Length, stream.Position);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public void X3HealthRecoveryStillRecognizesTheAwardAfterCallbackRestore(int restoredAt)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.HealthCapacity = 16;
        player.Health = 8;
        player.Heal(2);
        for (int visit = 1; visit <= restoredAt; visit++)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
        }
        RestoreRecoveryClock();
        Assert.True(engine.DispatchingX3HealthRecovery);
        SupplyRecoveryHealth(0);
        engine.BeginEntityUpdateFrame();
        AdvanceScreenClock();
        Assert.True(engine.Freezing);
        engine.BeginEntityUpdateFrame();
        AdvanceScreenClock();
        Assert.False(engine.Freezing);
        Assert.Equal(0, (int) player.Health);
    }

    [Theory]
    [InlineData(8, 2, 8)]
    [InlineData(15, 8, 4)]
    public void X3HealthRecoveryKeepsTheFinalAwardAndReleaseAfterEveryRestore(int initial, int amount, int last)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.HealthCapacity = 16;
        player.Health = initial;
        var cues = new RecoveryCueProbe();
        engine.CommonAudio = cues;
        int awards = 0;
        cues.Award = () => awards++;
        player.Heal(amount);
        for (int visit = 0; visit <= last; visit++)
        {
            RestoreRecoveryClock();
            Assert.True(engine.Freezing);
            Assert.Equal(visit == last ? 1 : 4, engine.FreezingFrames);
            Assert.Equal(1 + visit % 4, engine.FreezingFrameCounter);
            Assert.Equal(visit != 0, engine.DispatchingX3HealthRecovery);
            AdvanceScreenClock();
            Assert.Equal(initial + (visit + 1) / 4, (int) player.Health);
            Assert.Equal((visit + 1) / 4, awards);
            Assert.Equal(visit < last, engine.Freezing);
            Assert.Equal(visit == last, engine.IsPlayerUpdateHeld(player));
            Assert.True(engine.DispatchingX3HealthRecovery);
        }
        engine.BeginEntityUpdateFrame();
        AdvanceScreenClock();
        Assert.False(engine.DispatchingX3HealthRecovery);
        Assert.False(engine.IsPlayerUpdateHeld(player));
    }

    [Theory]
    [InlineData(8, 9)]
    [InlineData(15, 5)]
    public void X3HealthRecoveryAdvancesTheChargePaletteThroughTheReleaseVisit(int initial, int release)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.HealthCapacity = 16;
        player.Health = initial;
        Set("precachedPalettesByName", new Dictionary<string, int>());
        var entry = new SnesBusterChargeControl.State(201, 10, 1, 2, 6, 2, 2);
        player.RestoreNativeBusterCharge(entry, 4);
        player.Heal(2);
        for (int visit = 1; visit <= release; visit++)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
            int next = (visit & 2) == 0 ? 6 : 4;
            Assert.Equal(entry with { PaletteTimer = (byte)(2 - (visit & 1)), PaletteIndex = (byte)next },
                player.NativeBusterChargeState);
            Assert.Equal(next ^ 2, player.AppliedChargePalette);
            Assert.Equal(initial + visit / 4, (int)player.Health);
            Assert.Equal(visit < release, engine.Freezing);
            Assert.Equal(visit == release, engine.IsPlayerUpdateHeld(player));
        }
    }

    [Fact]
    public void X3HealthRecoveryDoesNotClaimAnotherProfileOrAnUnrelatedFreeze()
    {
        engine.HealthCapacity = 16;
        foreach (var profile in new[] { PlayerProfile.X1Strict, PlayerProfile.X2, PlayerProfile.Custom })
        {
            engine.PlayerProfile = profile;
            player.Health = 8;
            player.Heal(1);
            for (int visit = 1; visit <= 5; visit++)
            {
                engine.BeginEntityUpdateFrame();
                AdvanceScreenClock();
                Assert.Equal(visit < 5, engine.Freezing);
                int award = profile == PlayerProfile.X2 ? 4 : 5;
                Assert.Equal(visit < award ? 8 : 9, (int) player.Health);
                Assert.Equal(profile == PlayerProfile.X2 && visit == 5, engine.IsPlayerUpdateHeld(player));
                Assert.False(engine.DispatchingX3HealthRecovery);
            }
        }
        engine.PlayerProfile = PlayerProfile.X3;
        engine.StartHeartTankAcquiring();
        for (int visit = 1; visit <= 90; visit++)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
            Assert.False(engine.DispatchingX3HealthRecovery);
        }
        SupplyRecoveryHealth(0);
        int calls = 0;
        engine.FreezeForUpdates(4, () => calls++);
        for (int visit = 1; visit <= 4; visit++)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
            Assert.Equal(visit < 4, engine.Freezing);
            Assert.False(engine.DispatchingX3HealthRecovery);
        }
        Assert.Equal(1, calls);
    }

    public sealed class RecoveryDrop : XSharp.Engine.Entities.Items.SmallHealthRecover
    {
        public Action? Collect { get; set; }
        protected override void OnCreate() { }
        protected override void OnFrame() => Collect?.Invoke();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FrostMovieHealthPickupWindowsMatchEveryHpAndPlayerTick(bool explicitPhase)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerWeaponsAfterPlayer = explicitPhase;
        PrepareScreenClock();
        RecoveryDrop drop = engine.Entities.Create<RecoveryDrop>();
        drop.Alive = true;
        alive.Add(drop);
        Shot shot = engine.Entities.Create<Shot>();
        shot.SetShooter(player);
        shot.Alive = true;
        alive.Add(shot);
        int completions = 0;
        shot.Complete = () => completions++;
        var windows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures/X3/health-recovery.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).GroupBy(row => row[0]).ToArray();
        Assert.Equal(new[] { 349, 763, 3962, 4035, 4363 }, windows.Select(w => w.Key));
        foreach (var window in windows)
        {
            var entry = window.First();
            engine.HealthCapacity = entry[3];
            player.Health = entry[2];
            shot.LateWeaponPass = entry[6] != 0;
            drop.Collect = () => { player.Heal(entry[4]); drop.Collect = null; };
            bool previousGate = false;
            foreach (var row in window)
            {
                engine.BeginEntityUpdateFrame();
                if (row[1] != window.Key)
                    AdvanceScreenClock();
                int before = shot.Updates;
                if (!engine.Freezing)
                {
                    engine.AdvanceEntityControllers(false);
                    if (engine.CanUpdateGameplayEntity(shot))
                        engine.CompleteEntityPostThink(shot);
                }
                bool held = row[6] != 0 ? row[5] != 0 : previousGate;
                Assert.Equal(before + (held ? 0 : 1), shot.Updates);
                Assert.Equal(shot.Updates, completions);
                Assert.Equal(row[2], (int)player.Health);
                Assert.Equal(row[5] != 0, engine.Freezing);
                Assert.Equal(previousGate && !engine.Freezing, engine.IsPlayerUpdateHeld(player));
                Assert.Equal(previousGate, engine.DispatchingX3HealthRecovery);
                Assert.False(engine.DispatchingX3HeartTank);
                previousGate = row[5] != 0;
            }
        }
    }
}
