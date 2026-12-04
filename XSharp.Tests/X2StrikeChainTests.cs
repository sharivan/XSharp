using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2StrikeChainTests
{
    private sealed class World : IX2StrikeChainWorld
    {
        public X2StrikeChainPlayer Player { get; set; } = new(new(100, 100), 100, new(18, -14), true, true);
        public byte Contact, Material;
        public bool Grab;
        public int Probes, GrabAttempts, Releases, Pulls, Stops, Carries;
        public Vector LastCarried;
        public X2StrikeChainContact Probe(Vector origin, Vector velocity)
        { Probes++; return new(origin, Contact, Material, origin.X.Floor(), origin.Y.Floor()); }
        public bool TryGrab(Vector origin) { GrabAttempts++; bool result = Grab; Grab = false; return result; }
        public void Carry(Vector origin) { Carries++; LastCarried = origin; }
        public void Release() => Releases++;
        public void PullPlayer(Vector position)
        { Pulls++; Player = Player with { Origin = position, PreviousX = Player.Origin.X.Floor() }; }
        public void StopPlayerFall() => Stops++;
    }
    private static X2StrikeChainControl Extended(World world, bool charged = false, bool right = true)
    {
        world.Player = world.Player with { FacingRight = right, GunOffset = new(right ? 18 : -18, -14) };
        var chain = new X2StrikeChainControl();
        chain.Begin(world.Player.Origin + world.Player.GunOffset, right, charged);
        for (int i = 0; i < 20 && chain.Snapshot.Phase == 0; i++) chain.Step(world);
        Assert.Equal((byte)2, chain.Snapshot.Phase); Assert.True(chain.CreateRopeRequested);
        return chain;
    }
    [Theory]
    [InlineData(false, 3, 2)] [InlineData(true, 12, 15)]
    public void LaunchUsesNativeMarkerWithoutAdvancingTheInitialGraphicsDma(bool charged, int age, int image)
    {
        var world = new World(); var chain = new X2StrikeChainControl(); chain.Begin((118, 86), true, charged);
        Assert.Equal(charged ? null : (byte?)0x46, chain.SoundRequested);
        for (int i = 1; i < age; i++) { chain.Step(world); Assert.Equal((byte)0, chain.Snapshot.Phase); }
        chain.Step(world); Assert.Equal((byte)2, chain.Snapshot.Phase); Assert.Equal((byte)image, chain.Image);
        Assert.Equal(1, world.Probes); Assert.True(chain.RopeActive);
    }
    [Theory]
    [InlineData(false, true, 178)] [InlineData(false, false, 22)]
    [InlineData(true, true, 220)] [InlineData(true, false, -20)]
    public void RangeHasSeparateNativeTimersAndSignedSpeeds(bool charged, bool right, int tip)
    {
        var world = new World(); var chain = Extended(world, charged, right);
        int moves = charged ? 17 : 15;
        for (int i = 0; i < moves; i++) chain.Step(world);
        Assert.Equal(tip, chain.Origin.X.Floor());
        Assert.Equal(unchecked((ushort)tip), chain.Snapshot.X >> 8);
        Assert.Equal((byte)2, chain.Snapshot.Phase);
        chain.Step(world); Assert.Equal((byte)4, chain.Snapshot.Phase);
        Assert.Equal((right ? -1 : 1) * (charged ? 1536 : 1024), chain.Snapshot.Vx);
    }
    [Fact]
    public void ReturnUpdatesRefreshTheOuterDispatcherReferenceAndReachTheGun()
    {
        foreach (bool charged in new[] {false, true}) foreach (bool right in new[] {false, true})
        {
            var world = new World(); var chain = Extended(world, charged, right);
            for (int i=0; i<80 && chain.Alive; i++) chain.Step(world);
            Assert.False(chain.Alive); Assert.False(chain.RopeActive); Assert.Equal(1,world.Releases);
        }
    }
    [Fact]
    public void ReleasingShotRetractsOnlyTheOrdinaryChain()
    {
        var ordinaryWorld = new World(); var ordinary = Extended(ordinaryWorld);
        ordinaryWorld.Player = ordinaryWorld.Player with { ShotHeld = false }; ordinary.Step(ordinaryWorld);
        Assert.Equal((byte)4, ordinary.Snapshot.Phase); Assert.Equal(118, ordinary.Origin.X.Floor());
        var chargedWorld = new World(); var charged = Extended(chargedWorld, true);
        chargedWorld.Player = chargedWorld.Player with { ShotHeld = false }; charged.Step(chargedWorld);
        Assert.Equal((byte)2, charged.Snapshot.Phase); Assert.Equal(124, charged.Origin.X.Floor());
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void HorizontalWallLatchesAndPullsThePlayerWithoutReplacingItsAction(bool charged)
    {
        var world = new World { Contact = 1 };
        // Place the contact after launch, since overlap at launch cancels it.
        world.Contact = 0; var chain = Extended(world, charged);
        world.Contact = 1; chain.Step(world); chain.Step(world);
        Assert.Equal((byte)6, chain.Snapshot.Phase); Assert.Equal(charged ? 19 : 3, chain.Image);
        var hook = chain.Origin; chain.Step(world);
        Assert.Equal(1, world.Pulls); Assert.Equal(charged ? 106 : 104, world.Player.Origin.X.Floor());
        Assert.Equal(hook, chain.Origin); Assert.Equal(100, world.Player.Origin.Y.Floor());
        Assert.Equal(world.Player.Origin.X+18, chain.SegmentOrigin(0).X);
        world.Player = world.Player with { BlockedRight = true }; chain.Step(world);
        Assert.Equal(1, world.Stops); Assert.Equal((byte)10, chain.Snapshot.Routine);
    }
    [Theory]
    [InlineData(0x39)] [InlineData(0x3A)]
    public void ExcludedNativeMaterialsDoNotBecomeAnchors(byte material)
    {
        var world = new World(); var chain = Extended(world);
        world.Material = material; world.Contact = 1; chain.Step(world); chain.Step(world);
        Assert.Equal((byte)2, chain.Snapshot.Phase); Assert.Equal(0, world.Pulls);
    }
    [Fact]
    public void VerticalContactRetractsInsteadOfPulling()
    {
        var world = new World(); var chain = Extended(world); world.Contact = 4;
        chain.Step(world); chain.Step(world); Assert.Equal((byte)4, chain.Snapshot.Phase); Assert.Equal(0, world.Pulls);
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void ObstructedLaunchNeverAllocatesRope(bool charged)
    {
        var world = new World { Contact = 2 }; var chain = new X2StrikeChainControl(); chain.Begin((118,86), true, charged);
        for (int i = 0; i < 20 && chain.Snapshot.Routine != 10; i++) chain.Step(world);
        Assert.False(chain.RopeActive); Assert.False(chain.CreateRopeRequested);
        chain.Step(world); Assert.False(chain.Alive); Assert.Equal(1, world.Releases);
    }
    [Fact]
    public void NormalHitPaysHalfAPointAndRetiresWhileReflectionPaysAndResumes()
    {
        var world = new World(); var chain = Extended(world); chain.Hit(); chain.Step(world);
        Assert.Equal(128, chain.EnergyDebit); Assert.Equal((byte)10, chain.Snapshot.Routine);
        chain.Step(world); Assert.False(chain.Alive); Assert.Equal(0, chain.EnergyDebit);
        var reflected = Extended(world); reflected.Hit(true); reflected.Step(world);
        Assert.Equal(128, reflected.EnergyDebit); Assert.Equal((byte)2, reflected.Snapshot.Routine); Assert.True(reflected.Alive);
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void ChargedImpactDebitsOneSixteenthAndResumesTheSavedPhase(bool reflected)
    {
        var world = new World(); var chain = Extended(world, true); chain.Step(world);
        var before = chain.Origin; chain.Hit(reflected); chain.Step(world);
        Assert.Equal(16, chain.EnergyDebit); Assert.Equal(before.X + 6, chain.Origin.X);
        Assert.Equal(reflected ? (byte?)7 : null, chain.SoundRequested); Assert.True(chain.CanDamage);
    }
    [Fact]
    public void NormalChainGrabsOutgoingAndReleasesTheItemAtTermination()
    {
        var world = new World(); var chain = Extended(world); chain.Step(world);
        var tip = chain.Origin; world.Grab = true; chain.Step(world);
        Assert.True(chain.Snapshot.Carrying); Assert.Equal((byte)8, chain.Snapshot.Phase);
        chain.Step(world); Assert.Equal(tip, world.LastCarried); Assert.Equal(tip.X - 4, chain.Origin.X);
        chain.Cancel(world); Assert.Equal(1, world.Releases); Assert.False(chain.RopeActive);
    }
    [Fact]
    public void ChargedChainSearchesForItemsOnlyOnTheReturn()
    {
        var world = new World(); var chain = Extended(world, true); world.Grab = true;
        for (int i = 0; i < 18; i++) chain.Step(world);
        Assert.Equal(0, world.GrabAttempts); Assert.False(chain.Snapshot.Carrying);
        chain.Step(world); Assert.Equal(1, world.GrabAttempts); Assert.True(chain.Snapshot.Carrying);
    }
    [Theory]
    [InlineData(true)] [InlineData(false)]
    public void TurningOrEnteringAnInhibitedActionRetiresOnTheNextDispatcher(bool turn)
    {
        var world = new World(); var chain = Extended(world);
        world.Player = world.Player with { FacingRight = !turn, Inhibited = !turn };
        chain.Step(world); Assert.Equal((byte)10, chain.Snapshot.Routine); Assert.False(chain.Visible);
        chain.Step(world); Assert.False(chain.Alive); Assert.Equal(1, world.Releases);
    }
    [Fact]
    public void RopeUsesNativeUnsignedMidpointsAndWritesOnlyIntegerCoordinates()
    {
        var world = new World(); var chain = Extended(world);
        for (int i = 0; i < 15; i++) chain.Step(world);
        Assert.Equal(new[] {118,125,133,140,148,155,163,170,178}, Enumerable.Range(0,9).Select(i => chain.SegmentOrigin(i).X.Floor()));
        var fractional = new X2StrikeChainControl(); fractional.Begin((118,86), true, false, 123, 45);
        fractional.Step(world); Assert.Equal(123, fractional.Snapshot.X & 255); Assert.Equal(45, fractional.Snapshot.Y & 255);
        Assert.Throws<ArgumentOutOfRangeException>(() => chain.SegmentOrigin(9));
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void BinaryStateContinuesContactAnimationRopeAndResourceRequests(bool charged)
    {
        var world = new World(); var chain = Extended(world, charged); chain.Step(world);
        using var bytes = new MemoryStream(); using var serializer = new BinarySerializer(bytes);
        serializer.WriteObject(chain); bytes.Position = 0;
        var clone = (X2StrikeChainControl)serializer.ReadObject();
        for (int i = 0; i < 60; i++)
        {
            if (i == 3) { chain.Hit(true); clone.Hit(true); }
            chain.Step(world); clone.Step(world);
            Assert.Equal(chain.Snapshot, clone.Snapshot); Assert.Equal(chain.EnergyDebit, clone.EnergyDebit);
            Assert.Equal(chain.SoundRequested, clone.SoundRequested);
        }
    }
}
