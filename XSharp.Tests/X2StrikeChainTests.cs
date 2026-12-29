using XSharp.Engine.Entities;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, true, 0)]
    [InlineData(128, true, 0)]
    [InlineData(0, true, 16)]
    [InlineData(128, true, 16)]
    [InlineData(128, false, 0)]
    public void X2StrikeChainRowSevenDrawsBeforeCheckingItemSlots(ushort seed, bool bounded, int occupied)
    {
        PrepareEventSpawning();
        Type expected = seed == 0 ? typeof(SmallHealthRecover) : typeof(SmallAmmoRecover);
        PrepareDropSheet(expected);
        engine.UseOriginalObjectSlots = bounded;
        var pool = bounded ? SnesObjectPoolController.GetOrCreate(engine, 0x1518, 0x30, 16).Pool : null;
        if (pool != null)
        {
            Assert.True(pool.TryAllocate(9000, out _));
            pool.Release(9000, (0.25, 0.75));
            for (int i = 0; i < occupied; i++) Assert.True(pool.TryAllocate(9000 + i, out _));
        }
        engine.RNG.UpdateSeed(seed);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        IX2StrikeChainWorld shot = new X2StrikeChainWeapon { Charged = true };
        shot.DropItem((125.875, 94.5));
        Assert.Equal(1, draws);
        if (occupied == 16)
        {
            Assert.Empty(engine.Entities.OfType<Item>());
            return;
        }
        var item = Assert.Single(engine.Entities.OfType<Item>());
        Assert.IsType(expected, item);
        Assert.Equal(bounded ? new Vector(125.25, 94.75) : new Vector(125, 94), item.Origin);
        Assert.Equal(Consts.ITEM_DURATION_FRAMES, item.DurationFrames);
        if (pool == null) return;
        Assert.True(pool.TryGetOwnedSlot(item.Index, out var slot));
        Assert.Equal(0x1518, slot.Address);
        item.Kill();
        Assert.False(pool.TryGetOwnedSlot(item.Index, out _));
    }

    private sealed class ChainTarget : Enemy
    {
        protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-9, -9), (9, 9));
        public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
    }

    [Theory]
    [InlineData(false, 14)]
    [InlineData(true, 17)]
    public void X2StrikeChainClosesBothTipEdgesAgainstANinePixelTarget(bool charged, int edge)
    {
        var shot = new X2StrikeChainWeapon { Charged = charged, Origin = (125, 94) };
        shot.Control.Begin(shot.Origin, true, charged);
        var enemy = new ChainTarget();
        foreach (Vector axis in new Vector[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
        {
            enemy.Origin = shot.Origin + axis * edge;
            Assert.True(shot.CanHit(enemy));
            enemy.Origin += axis;
            Assert.False(shot.CanHit(enemy));
        }
    }

    [Theory]
    [InlineData(false, 1, false, 6)]
    [InlineData(true, 1, false, 6)]
    [InlineData(true, 1, true, 8)]
    [InlineData(true, 2, false, 8)]
    public void X2StrikeChainSelectsLethalOnlyForAnAcceptedLastPoint(bool charged, int hp, bool immune, int selector)
    {
        var shot = new X2StrikeChainWeapon { Charged = charged, Origin = (125, 94) };
        shot.Control.Begin(shot.Origin, true, charged);
        var enemy = new ChainTarget { Health = hp, Invincible = immune };
        shot.NotifyHit(enemy, 1);
        Assert.Equal(selector, shot.Control.Snapshot.Routine);
        Assert.Equal(selector == 6, shot.Control.CanDamage);
    }
}

public sealed class X2StrikeChainTests
{
    private sealed class World : IX2StrikeChainWorld
    {
        public X2StrikeChainPlayer Player { get; set; } = new(new(100, 100), 100, new(18, -14), true, true);
        public byte Contact, Material;
        public bool Grab;
        public int Probes, GrabAttempts, Releases, Pulls, Stops, Carries;
        public Vector LastCarried;
        public List<Vector> Drops { get; } = [];
        public void DropItem(Vector origin) => Drops.Add(origin);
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
    [Theory]
    [InlineData(false, false, 8)]
    [InlineData(false, true, 4)]
    [InlineData(true, false, 8)]
    [InlineData(true, true, 4)]
    public void FirstContactUsesThePhaseCommittedOnTheLaunchMarker(bool charged, bool reflected, byte selector)
    {
        var world = new World();
        world.Player = world.Player with { GunOffset = new(25, -6) };
        var chain = new X2StrikeChainControl();
        chain.Begin((125, 94), true, charged);
        for (int visit = 1; visit <= (charged ? 12 : 3); visit++) chain.Step(world);
        Assert.Equal(2, chain.Snapshot.Phase);
        Assert.Equal(charged ? 2 : 0, chain.Snapshot.SavedPhase);
        chain.Hit(reflected);
        Assert.Equal(selector, chain.Snapshot.Routine);
        Assert.Equal(0, chain.Snapshot.Phase);
        chain.Step(world);
        Assert.Equal(charged ? 16 : 128, chain.EnergyDebit);
        Assert.Equal(charged ? 2 : 10, chain.Snapshot.Routine);
        Assert.Equal(charged ? 2 : 0, chain.Snapshot.Phase);
        Assert.Equal(charged ? 17 : 16, chain.Snapshot.Timer);
        Assert.Equal(new Vector(charged ? 131 : 125, 94), chain.Origin);
        Assert.Equal(charged, chain.CanDamage);
        Assert.Null(chain.SoundRequested);
        Assert.Empty(world.Drops);
        chain.Step(world);
        Assert.Equal(charged, chain.Alive);
        Assert.Equal(0, chain.EnergyDebit);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LethalContactRetainsPhaseAndOnlyChargedRequestsAnItemBeforeMoving(bool charged)
    {
        var world = new World();
        var chain = Extended(world, charged);
        var before = chain.Origin;
        chain.HitLethal();
        Assert.Equal(6, chain.Snapshot.Routine);
        Assert.Equal(2, chain.Snapshot.Phase);
        chain.Step(world);
        Assert.Equal(charged ? 16 : 128, chain.EnergyDebit);
        Assert.Equal(before.X + (charged ? 6 : 0), chain.Origin.X);
        Assert.True(chain.CanDamage);
        Assert.Null(chain.SoundRequested);
        chain.Step(world);
        Assert.Equal(0, chain.EnergyDebit);
        if (charged) Assert.Equal(before, Assert.Single(world.Drops));
        else Assert.Empty(world.Drops);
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
