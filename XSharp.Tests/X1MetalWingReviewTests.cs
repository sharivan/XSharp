using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using MineCart = XSharp.Objects.X1.MineCart;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1MetalWingReviewTests
{
    private static ushort NoDraw() => throw new InvalidOperationException("Unexpected Metal Wing RNG draw.");

    [Theory]
    [InlineData(4, true, 99, 100, true)]
    [InlineData(5, true, 99, 100, false)]
    [InlineData(0, false, 99, 100, false)]
    [InlineData(0, true, 100, 100, false)]
    [InlineData(0, true, 101, 100, false)]
    [InlineData(0, true, -1, 100, false)]
    public void EntryRequiresACartRiderBehindTheWingAndFewerThanFiveOthers(
        int others, bool riding, int playerX, int wingX, bool allowed)
    {
        Assert.Equal(allowed, MetalWingControl.CanEnter(others, riding, playerX, wingX));
    }

    [Theory]
    [InlineData(68, 89, 0, false)]
    [InlineData(69, 89, 0, true)]
    [InlineData(131, 89, 0, true)]
    [InlineData(132, 89, 0, false)]
    [InlineData(100, 87, 0, false)]
    [InlineData(100, 88, 0, true)]
    [InlineData(100, 90, 1, true)]
    [InlineData(100, 91, 0, false)]
    [InlineData(100, 89, -1, false)]
    public void CartContactMatchesTheDeckEdgesAndIgnoresAnAscendingPlayer(
        int centerX, int bottom, int verticalSpeed, bool riding)
    {
        Box player = new Vector(centerX, bottom - 15) + new Box(-8, -15, 16, 30);
        Assert.Equal(riding, MetalWingControl.RidesCart(player, verticalSpeed, new Vector(100, 100)));
    }

    [Theory]
    [InlineData(0x007F, false)]
    [InlineData(0x0080, true)]
    [InlineData(0x0100, false)]
    public void PlacementDecodesOnlyTheHighBitOfTheLowByte(int source, bool brake)
    {
        Assert.Equal(brake, MetalWing.BrakesAtEntry((ushort) source));
    }

    [Theory]
    [InlineData(-65, 0, true)]
    [InlineData(-64, 0, false)]
    [InlineData(319, 287, false)]
    [InlineData(320, 0, true)]
    [InlineData(0, 288, true)]
    public void RetirementUsesIntegerCoordinatesBeforeBothFlightAndFall(int x, int y, bool outside)
    {
        Assert.Equal(outside, MetalWingControl.Outside(x, y, 0, 0));
    }

    [Fact]
    public void AccelerationHandoffMovesOnceMoreBeforeTheFirstSpeedLimitCheck()
    {
        var wing = new MetalWingControl();
        wing.Reset();
        Assert.Equal(22, wing.Animation.Frame);
        Assert.Equal(0, wing.Step(true, 100, 41, NoDraw));
        Assert.Equal(4, wing.Mode);
        Assert.Equal(0x047C, wing.Step(true, 100, 41, NoDraw));
        Assert.Equal(2, wing.Mode);
        for (int i = 1; i <= 12; i++)
            Assert.Equal(0x047C + i * 0x40, wing.Step(true, 105, 41, NoDraw));
        Assert.Equal(2, wing.Substate);
        Assert.Equal(0x80, wing.Animation.Flags);

        // $DC72 changes the selector but still falls through to $DC80, not $DC89.
        Assert.Equal(0x07BC, wing.Step(true, 105, 41, NoDraw));
        Assert.Equal(0x07BC, wing.VelocityX);
        Assert.Equal(2, wing.Mode);
        Assert.Equal(4, wing.Substate);
        Assert.Equal(0, wing.Animation.Frame);
        Assert.Equal(2, wing.Animation.Remaining);
        Assert.Equal(0x07FC, wing.Step(true, 105, 41, NoDraw));
        Assert.Equal(0x0680, wing.VelocityX);
        Assert.Equal(0, wing.Mode);
        Assert.Equal(4, wing.Substate);
        Assert.Equal(0x0680, wing.Step(true, 105, 41, NoDraw));
        Assert.Equal(255, wing.Timer);
        Assert.Equal(1, wing.Animation.Frame);
    }

    [Theory]
    [InlineData(40, 4)]
    [InlineData(41, 2)]
    public void BrakeTestsTheIntegerPositionAfterMovement(int cameraLeft, int expectedMode)
    {
        var wing = new MetalWingControl();
        wing.Reset();
        wing.Step(true, 100, cameraLeft, NoDraw);
        Assert.Equal(0x047C, wing.Step(true, 100, cameraLeft, NoDraw));
        Assert.Equal(expectedMode, wing.Mode);
    }

    [Theory]
    [InlineData(0, 59)]
    [InlineData(255, 185)]
    public void CruiseDrawsOnceAndSkipsMovementAtTimerExpiry(int draw, int movingTicks)
    {
        var wing = new MetalWingControl();
        wing.Reset();
        Assert.Equal(0x0480, wing.Step(false, 100, 0, () => (ushort) draw));
        Assert.Equal(movingTicks, wing.Timer);
        for (int i = 1; i < movingTicks; i++)
            Assert.Equal(0x0480, wing.Step(false, 100, 0, NoDraw));
        Assert.Equal(1, wing.Timer);
        Assert.Equal(0, wing.Step(false, 100, 0, NoDraw));
        Assert.Equal(4, wing.Mode);
    }

    [Fact]
    public void FallSamplesBeforeMovementAndStillMovesOnTheImpactTick()
    {
        var wing = new MetalWingControl();
        wing.Reset();
        Assert.True(wing.BeginDestruction());
        Assert.False(wing.BeginDestruction());
        Vector origin = new(100.75, 120.25);
        var probes = new List<(int X, int Y)>();
        var puffs = new List<(int Slot, Vector Position)>();
        int draws = 0;
        byte Sample(ushort x, ushort y)
        {
            probes.Add((x, y));
            return probes.Count == 1 ? (byte) 0x33 : (byte) 0x34;
        }
        void Emit(int slot, Vector position) => puffs.Add((slot, position));
        ushort Draw() { draws++; return 0xABCF; }

        Assert.True(wing.StepFall(ref origin, 8, () => 3, Draw, Emit, Sample));
        Assert.Equal((116, 136), Assert.Single(probes));
        Assert.Equal((3, new Vector(115, 120)), Assert.Single(puffs));
        Assert.Equal(1, draws);
        Assert.Equal(new Vector(105.1875, 120.3125), origin);
        Assert.Equal(0x0470, wing.VelocityX);
        Assert.Equal(0x10, wing.Downward);
        Assert.Equal(9, wing.Animation.Frame);
        Assert.Equal(2, wing.Animation.Remaining);
        Assert.Equal(2, wing.Mode);
        Assert.False(wing.BeginDestruction());
        Assert.True(wing.StepFall(ref origin, 9, () => throw new Exception(), NoDraw, Emit, Sample));
        Assert.Equal((121, 136), probes[1]);
        Assert.Equal(new Vector(109.5625, 120.4375), origin);
        Assert.Equal(4, wing.Mode);
        Assert.Equal(0x20, wing.Downward);
        Assert.False(wing.StepFall(ref origin, 16, () => throw new Exception(), NoDraw, Emit, Sample));
        Assert.Equal(new Vector(109.5625, 120.4375), origin);
        Assert.Equal(2, probes.Count);
        Assert.Single(puffs);
        wing.Reset();
        Assert.False(wing.Dying);
        Assert.Equal(0, wing.Downward);
        Assert.Equal(22, wing.Animation.Frame);
    }

    [Fact]
    public void MissingSmokeSlotsDoNotDrawAndMinimumSpeedOnlyAffectsStoredVelocity()
    {
        var wing = new MetalWingControl();
        wing.Reset();
        wing.BeginDestruction();
        Vector origin = new(10, 20);
        int requests = 0;
        int? Full() { requests++; return null; }
        for (int tick = 1; tick <= 41; tick++)
        {
            Vector before = origin;
            Assert.True(wing.StepFall(ref origin, tick, Full, NoDraw, (_, _) => throw new Exception(), (_, _) => 0));
            Assert.Equal(before + new Vector(FixedSingle.FromSubpixels(0x0480 - 16 * tick),
                FixedSingle.FromSubpixels(tick * 16)), origin);
            if (tick == 33)
            {
                Assert.Equal(11, wing.Animation.Frame);
                Assert.Equal(128, wing.Animation.Flags);
            }
            if (tick == 36)
            {
                Assert.Equal(9, wing.Animation.Frame);
                Assert.Equal(3, wing.Animation.Remaining);
            }
        }
        Assert.Equal(5, requests);
        Assert.Equal(0x0200, wing.VelocityX);
        Assert.Equal(0x0290, wing.Downward);
    }
}

public partial class CommonEnemyIntegrationTests
{
    // Supply the real admission condition for the shared lifecycle and combat fixtures.
    private void PrepareMetalWingRider()
    {
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(MineCart), typeof(LiftCannonSmoke) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var player = engine.Player ?? Target();
        player.Origin = (64, 100);
        MineCart cart = engine.Entities.Create<MineCart>();
        cart.Origin = (player.Origin.X, player.Hitbox.Bottom + 11);
        cart.CollisionData = CollisionData.SOLID;
        cart.Alive = true;
    }

    private void AssertMetalWingDestruction(MetalWing wing)
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((112, 112), (CollisionData) 0x34);
        wing.Break();
        wing.Break();
        Assert.False(wing.MarkedToRemove);
        Assert.True(wing.NativeState.Dying);
        Assert.Equal(0, wing.ContactDamage.Floor());
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        for (int i = 0; i < 2; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            wing.PreThink();
            wing.DoFrame();
            wing.PostThink();
            if (i == 0)
            {
                Assert.False(wing.MarkedToRemove);
                Assert.Equal(4, wing.NativeState.FlightMode);
                Assert.Equal(new Vector(104.4375, 100.0625), wing.Origin);
                Assert.Single(engine.Entities.OfType<ExplosionEffect>());
            }
        }
        Assert.True(wing.MarkedToRemove);
        Assert.Equal(0, wing.Health.Floor());
        Assert.Equal(2, engine.Entities.OfType<ExplosionEffect>().Count());
    }

    [Fact]
    public void MetalWingReviewRejectsPlacementWithoutACartEvenWhenPlayerIsBehind()
    {
        Prepare(typeof(MetalWing));
        Target().Origin = (64, 100);
        MetalWing wing = engine.Entities.Create<MetalWing>(new { Origin = new Vector(100, 100) });
        wing.Spawn();
        wing.CreateResources();
        wing.NotifySpawn();
        wing.PostSpawn();
        Assert.True(wing.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
    }
}
