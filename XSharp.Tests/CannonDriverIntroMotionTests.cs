using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverIntroMotionTests
{
    private sealed class Rig
    {
        internal CannonDriverIntroMotion Body { get; } = new((100.5, 200.25));
        internal bool Activated, Land, AllocateShot = true;
        internal List<byte> Pieces { get; } = [];
        internal List<CannonDriverLaunch> Shots { get; } = [];
        internal List<byte> Sounds { get; } = [];
        internal void Step(byte tick = 1)
        {
            Body.Advance(tick, Activated, p => { Pieces.Add(p); return false; }, () => false, () => 0,
            _ => Assert.Fail("Failed ambient allocation configured an object."), _ => { },
            _ => Land ? (FixedSingle) 220 : null, s => { Shots.Add(s); return AllocateShot; }, Sounds.Add);
        }

        internal void StartFlight()
        {
            Step();
            Activated = true;
            Step();
            Step();
            Assert.Equal(6, Body.Step);
        }
        internal void LandAndWait()
        {
            StartFlight();
            Land = true;
            Step();
            for (int i = 0; i < 120; i++)
                Step();
            Assert.Equal(10, Body.Step);
        }
    }

    [Fact]
    public void IntroWaitsForTheSceneSignalAndAttemptsAllEightPiecesEvenWhenThePoolIsFull()
    {
        var rig = new Rig();
        rig.Step();
        Assert.True(rig.Body.InitializesHealthAndCollider);
        Assert.Equal(2, rig.Body.Step);
        for (int i = 0; i < 70; i++)
            rig.Step();
        Assert.Empty(rig.Pieces);
        Assert.Equal(2, rig.Body.Step);
        rig.Activated = true;
        rig.Step();
        Assert.True(rig.Body.ClearsResourceFlags);
        Assert.Equal(4, rig.Body.Step);
        rig.Step();
        Assert.Equal(Enumerable.Range(0x8B, 8).Select(x => (byte) x), rig.Pieces);
        Assert.Equal(6, rig.Body.Step);
        Assert.Equal(512, rig.Body.Horizontal);
        Assert.Equal(512, rig.Body.Upward);
        Assert.Equal(64, rig.Body.Gravity);
        Assert.Equal(new Vector(100.5, 200.25), rig.Body.Origin);
    }

    [Fact]
    public void FlightSubtractsGravityBeforeMovementAndPreservesTheNativeFractions()
    {
        var rig = new Rig();
        rig.StartFlight();
        rig.Step();
        Assert.Equal(448, rig.Body.Upward);
        Assert.Equal(new Vector(102.5, 198.5), rig.Body.Origin);
        rig.Step();
        Assert.Equal(384, rig.Body.Upward);
        Assert.Equal(new Vector(104.5, 197), rig.Body.Origin);
        Assert.False(rig.Body.RequestsShake);
    }

    [Fact]
    public void LandingShakesThenWaits120UpdatesAndFiresOnlyOneLiveHeavyProjectile()
    {
        var rig = new Rig();
        rig.StartFlight();
        rig.Land = true;
        rig.Step();
        Assert.True(rig.Body.RequestsShake);
        Assert.Equal(120, rig.Body.Timer);
        Assert.Equal(8, rig.Body.Step);
        Assert.Equal(0, rig.Body.Horizontal);
        Assert.Equal(0, rig.Body.Upward);
        Assert.Equal(0, rig.Body.Gravity);
        Assert.Equal(new Vector(102.5, 220), rig.Body.Origin);
        for (int i = 0; i < 119; i++)
            rig.Step();
        Assert.Equal(8, rig.Body.Step);
        Assert.Equal(1, rig.Body.Timer);
        rig.Step();
        Assert.Equal(10, rig.Body.Step);
        Assert.Equal(45, rig.Body.HeavyTimer);
        for (int i = 0; i < 44; i++)
            rig.Step();
        Assert.Empty(rig.Shots);
        rig.Step();
        var shot = Assert.Single(rig.Shots);
        Assert.Equal(new Vector(70, 205), shot.Origin);
        Assert.Equal(-640, shot.Horizontal);
        Assert.Equal(new byte[] { 0x24 }, rig.Sounds);
        for (int i = 0; i < 300; i++)
            rig.Step();
        Assert.Single(rig.Shots);
        Assert.Equal(45, rig.Body.HeavyTimer);
        rig.Body.ReleaseHeavyProjectile();
        for (int i = 0; i < 44; i++)
            rig.Step();
        Assert.Single(rig.Shots);
        rig.Step();
        Assert.Equal(2, rig.Shots.Count);
    }

    [Fact]
    public void FailedHeavyAllocationWrapsItsByteTimerAndEmitsNoSound()
    {
        var rig = new Rig { AllocateShot = false };
        rig.LandAndWait();
        for (int i = 0; i < 45; i++)
            rig.Step();
        Assert.Single(rig.Shots);
        Assert.Equal(0, rig.Body.HeavyTimer);
        for (int i = 0; i < 255; i++)
            rig.Step();
        Assert.Single(rig.Shots);
        Assert.Equal(1, rig.Body.HeavyTimer);
        rig.Step();
        Assert.Equal(2, rig.Shots.Count);
        Assert.Empty(rig.Sounds);
        Assert.Equal(0, rig.Body.HeavyCount);
    }

    [Fact]
    public void AmbientAllocationPrecedesItsRngAndTheBurstEmitterRunsAfterTheAmbientEmitter()
    {
        var body = new CannonDriverIntroMotion((100.5, 200.25));
        var order = new List<string>();
        var effects = new List<Vector>();
        void Step(byte tick) => body.Advance(tick, true, _ => false, () => { order.Add("allocate"); return true; },
            () => { order.Add("rng"); return 31; }, p => { effects.Add(p); order.Add("ambient"); }, p => { effects.Add(p); order.Add("burst"); },
            _ => null, _ => false, _ => order.Add("sound"));
        Step(1);
        Step(1);
        Step(1);
        order.Clear();
        Step(16);
        Assert.Equal(new[] { "allocate", "rng", "rng", "ambient", "rng", "sound", "rng", "rng", "burst" }, order);
        Assert.Equal(new[] { new Vector(102, 202), new Vector(100, 200) }, effects);
    }

    [Fact]
    public void FailedAmbientAllocationConsumesNoRngAndUnscheduledCallsDoNotAllocate()
    {
        int allocations = 0;
        CannonDriverEffects.Ambient((100, 200), 4, () => { allocations++; return false; },
            () => throw new InvalidOperationException("Failed allocation drew RNG."), _ => Assert.Fail("Failed allocation configured an effect."));
        CannonDriverEffects.Ambient((100, 200), 5, () => throw new InvalidOperationException("Unscheduled allocation."), () => 0, _ => { });
        Assert.Equal(1, allocations);
    }
}
