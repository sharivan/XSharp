using XSharp.Bosses.X3;
using Xunit;
using Vector = XSharp.Math.Fixed.Geometry.Vector;
using Input = XSharp.Bosses.X3.ToxicSeahorseControl.Input;
using Move = XSharp.Bosses.X3.ToxicSeahorseControl.Move;

namespace XSharp.Tests;

public sealed class X3ToxicSeahorseControlTests
{
    private static readonly Input Room = new(72, (0, 0), EntryReady: true);

    private static byte NoDraw() => throw new InvalidOperationException("Unexpected random draw.");

    private static void Advance(ToxicSeahorseControl body, int count, Input? input = null)
    {
        for (int i = 0; i < count; i++)
            body.Step(input ?? Room, NoDraw);
    }

    [Fact]
    public void EntrySeparatesRoomSelectionAndArrivalFromTheFirstFall()
    {
        var rejected = new ToxicSeahorseControl((72, 0));
        Assert.True(rejected.Step(Room with { Rematch = true, RematchSlot = 6 }, NoDraw).Remove);
        Assert.True(rejected.Removed);
        Assert.False(rejected.Step(Room, NoDraw).BeginRoom);
        var cleared = new ToxicSeahorseControl((72, 0));
        Assert.True(cleared.Step(Room with { Cleared = true }, NoDraw).Remove);

        var body = new ToxicSeahorseControl((72.5, 80.25));
        var input = Room with { Rematch = true, RematchSlot = 7, Camera = (256, 128) };
        Assert.False(body.Step(input with { RoomBusy = true }, NoDraw).BeginRoom);
        Assert.True(body.Step(input, NoDraw).BeginRoom);
        body.Step(input with { EntryReady = false }, NoDraw);
        Assert.Equal(new Vector(72.5, 80.25), body.Origin);
        body.Step(input, NoDraw);
        Assert.True(body.FacingRight); // The tie is measured before the camera placement.
        Assert.Equal(new Vector(456.5, 96.25), body.Origin);
        Assert.Equal(new Vector(0, 3), body.Velocity);
        Assert.Equal((4, 2, 4, 8, 224), ((int) body.Action, (int) body.Substep, (int) body.Animation,
            (int) body.Pose, (int) body.FrameTime));
        Assert.Equal(0, body.Health);
        Assert.Equal(0x15, body.Receiver);
    }

    [Fact]
    public void IntroProbesBelowTheThresholdAndWaitsForTheMarkerAndLastHealthBeat()
    {
        var body = new ToxicSeahorseControl((80, 80));
        Advance(body, 2);
        var floor = Room with { Contact = 4, ResolvedOrigin = (200, 152) };
        Advance(body, 61, floor);
        Assert.Equal(new Vector(200, 151), body.Origin);
        Assert.Equal(2, body.Substep);
        Assert.True(body.Step(floor, NoDraw).ProbeTerrain);
        Assert.Equal(new Vector(200, 152), body.Origin);
        Assert.Equal(new Vector(0, 3), body.Velocity);
        Assert.Equal(20, body.Timer);
        Advance(body, 20);
        Assert.Equal(0x12, body.Animation);
        Advance(body, 1);
        Assert.Equal(0x16, body.Animation);
        Assert.Equal(3, body.FrameTime);
        Advance(body, 27);
        Assert.Equal(0, body.Flags);
        Advance(body, 1);
        Assert.Equal(0x80, body.Flags);
        Assert.Equal(6, body.Substep);
        Advance(body, 2);
        Assert.Equal(0, body.Health);
        Assert.Equal((byte) 0x15, body.Step(Room, NoDraw).Sound);
        Assert.Equal(1, body.Health);
        Advance(body, 62);
        Assert.Equal(32, body.Health);
        Advance(body, 1);
        Assert.Equal(0, body.Mode);
        Assert.True(body.Step(Room, () => 1).BeginFight);
        Assert.Equal(2, body.Mode);
        Assert.Equal(2, body.JumpsLeft);
        Assert.Equal(30, body.Timer);
    }

    private static ToxicSeahorseControl Active(byte draw = 0)
    {
        var body = new ToxicSeahorseControl((80, 80));
        Advance(body, 2);
        Advance(body, 62, Room with { Contact = 4 });
        Advance(body, 20 + 29 + 1 + 65);
        Assert.True(body.Step(Room, () => draw).BeginFight);
        return body;
    }

    [Fact]
    public void JumpWaitsForThePreviousMarkerThenIntegratesGravityBeforeDisplacement()
    {
        var body = Active();
        Advance(body, 1);
        Assert.Equal(new Vector(-2, -7), body.Velocity);
        Assert.False(body.FacingRight);
        Advance(body, 7);
        Assert.Equal(0x80, body.Flags);
        Assert.Equal(2, body.Substep);
        Advance(body, 1);
        Assert.Equal(new Vector(200, 154), body.Origin);
        Assert.Equal(4, body.Substep);
        Advance(body, 1);
        Assert.Equal(new Vector(198, 147.25), body.Origin);
        Assert.Equal(new Vector(-2, -6.75), body.Velocity);
        Advance(body, 27);
        Assert.Equal(3, body.Animation);
        Assert.Equal(new Vector(-2, 0), body.Velocity);
        Advance(body, 1);
        Assert.Equal(5, body.Animation);
        Assert.Equal(new Vector(-2, 0.25), body.Velocity);
        body.Step(Room with { Contact = 1 }, NoDraw);
        Assert.Equal(new Vector(140, 60.25), body.Origin);
        Assert.Equal(new Vector(0, 0.5), body.Velocity);
        Assert.Equal((byte) 0x42, body.Step(Room with { Contact = 5 }, NoDraw).Sound);
        Assert.Equal(6, body.Substep);
        Assert.Equal(0x12, body.Animation);
    }

    private static ToxicSeahorseControl Landed(byte damage = 0, byte draw = 0)
    {
        var body = Active(draw);
        Advance(body, 9 + 54);
        body.Step(Room with { Contact = 4, AcceptedDamage = damage }, NoDraw);
        Assert.Equal(new Vector(90, 154), body.Origin);
        Assert.Equal(new Vector(-2, 6.75), body.Velocity);
        Advance(body, 12);
        Assert.Equal(0x80, body.Flags);
        Assert.Equal(6, body.Substep);
        return body;
    }

    [Fact]
    public void LandingChecksTheJumpCountBeforeDrawingAndReusesTheZeroRoll()
    {
        var body = Landed(draw: 1);
        body.Step(Room, NoDraw);
        Assert.Equal(1, body.JumpsLeft);
        Assert.Equal(Move.Jump, body.CurrentMove);
        body = Landed();
        int draws = 0;
        body.Step(Room, () => { draws++; return 8; });
        Assert.Equal(1, draws);
        Assert.Equal(1, body.JumpsLeft);
        Assert.Equal(Move.Jump, body.CurrentMove);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void SixteenHpCallsTheSingleAllocatorOnceAndEntersRecovery(int slots)
    {
        var body = Landed(16);
        body.Step(Room, () => 1);
        Assert.Equal(Move.Single, body.CurrentMove);
        Advance(body, 9);
        Assert.Equal(1, body.Timer);
        var result = body.Step(Room with { FreeProjectiles = slots }, NoDraw);
        Assert.True(result.Allocate);
        Assert.Equal(slots == 1, result.FirstShot.HasValue);
        if (slots == 1)
            Assert.Equal(new ToxicSeahorseControl.Shot((90, 154), false, false, false), result.FirstShot);
        Assert.Null(result.SecondShot);
        Assert.False(body.Step(Room, NoDraw).Allocate);
        Advance(body, 29);
        Assert.Equal(8, body.Animation);
        Advance(body, 5);
        Assert.Equal(7, body.Animation);
        Advance(body, 30);
        Assert.Equal(Move.Recovery, body.CurrentMove);
        Assert.Equal(120, body.Timer);
        Advance(body, 119);
        body.Step(Room, () => 1);
        Assert.Equal(Move.Jump, body.CurrentMove);
        Assert.Equal(2, body.JumpsLeft);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void FifteenHpFiresThePairOnBitSixWithPartialPoolSuccess(int slots)
    {
        var body = Landed(17);
        body.Step(Room, () => 1);
        Assert.Equal(Move.Pair, body.CurrentMove);
        Advance(body, 13);
        Assert.Equal(0x40, body.Flags);
        var result = body.Step(Room with { FreeProjectiles = slots }, NoDraw);
        Assert.Equal((byte) 0x74, result.Sound);
        Assert.Equal(slots >= 1, result.FirstShot.HasValue);
        Assert.Equal(slots == 2, result.SecondShot.HasValue);
        if (slots >= 1)
            Assert.Equal(new ToxicSeahorseControl.Shot((58, 116), false, true, false), result.FirstShot);
        if (slots == 2)
            Assert.Equal(new ToxicSeahorseControl.Shot((58, 116), false, true, true), result.SecondShot);
        Assert.False(body.Step(Room, NoDraw).Allocate);
        Advance(body, 7 + 119);
        var draws = new Queue<byte>([0, 1]);
        body.Step(Room, draws.Dequeue);
        Assert.Empty(draws);
        Assert.Equal(2, body.JumpsLeft);
    }

    [Fact]
    public void FullHealthStillTakesTheBitFourClearDecisionAndThePairMirrorsOnAnIntegerTie()
    {
        var body = Landed();
        body.Step(Room, () => 1);
        Assert.Equal(32, body.Health);
        Advance(body, 10 + 30 + 5 + 30 + 119);
        body.Step(Room, () => 1);
        Assert.Equal(Move.Liquid, body.CurrentMove);

        body = Landed(17);
        body.Step(Room with { PlayerX = 90 }, () => 1);
        Advance(body, 13);
        var result = body.Step(Room with { FreeProjectiles = 2 }, NoDraw);
        Assert.Equal(new ToxicSeahorseControl.Shot((122, 116), true, true, false), result.FirstShot);
        Assert.Equal(new ToxicSeahorseControl.Shot((122, 116), true, true, true), result.SecondShot);
    }

    [Fact]
    public void LiquidCyclePollsThePaletteEveryFourthUpdateAndRestoresTheBodyRow()
    {
        var body = Landed(17);
        body.Step(Room, () => 1);
        Advance(body, 14 + 8 + 119);
        body.Step(Room, () => 1);
        Assert.Equal(Move.Liquid, body.CurrentMove);
        Advance(body, 1);
        Assert.Equal(0x0D, body.Receiver);
        Assert.Equal(4, body.ContactDamage);
        Advance(body, 3);
        Assert.True(body.Step(Room, NoDraw).PollPalette);
        var ready = Room with { PaletteComplete = true };
        Advance(body, 3, ready);
        Assert.Equal(2, body.Substep);
        Assert.Equal((byte) 0x70, body.Step(ready, NoDraw).Sound);
        Advance(body, 10 + 40);
        Assert.Equal(8, body.Substep);
        Assert.Equal(new Vector(90, 410), body.Origin);
        Advance(body, 119);
        Assert.Equal((byte) 0x71, body.Step(Room, () => 7).Sound);
        Assert.Equal(new Vector(200, 154), body.Origin);
        Advance(body, 28 + 10 + 3);
        Assert.Equal(0x0D, body.Receiver);
        Assert.True(body.Step(ready, () => 0).PollPalette);
        Assert.Equal(0x15, body.Receiver);
        Assert.Equal(2, body.ContactDamage);
        Assert.Equal(Move.Jump, body.CurrentMove);
    }

    [Theory]
    [InlineData(0x0D)]
    [InlineData(0x16)]
    [InlineData(0x21)]
    public void GroundedStaggerCountsFiftyUpdatesAfterSetupThenDeathHandsOffOnce(int column)
    {
        var body = Active();
        var hit = Room with { AcceptedDamage = 1, WeaponColumn = (byte) column };
        Assert.Equal((byte) 0x21, body.Step(hit, NoDraw).HitSound);
        Assert.Equal(Move.Stagger, body.CurrentMove);
        Assert.Equal(1, body.Receiver);
        Assert.Equal(60, body.Timer);
        Advance(body, 1);
        Assert.Equal(50, body.Timer);
        Advance(body, 49);
        Assert.Equal(Move.Stagger, body.CurrentMove);
        Advance(body, 1);
        Assert.Equal(Move.Jump, body.CurrentMove);
        Assert.Equal(1, body.JumpsLeft);
        Assert.True(body.Step(Room with { AcceptedDamage = 31 }, NoDraw).BeginDefeat);
        Assert.Equal(4, body.Mode);
        Assert.Equal(0, body.Health);
        Assert.False(body.Step(Room, NoDraw).BeginDefeat);
    }

    [Theory]
    [InlineData(9, 7, 4)]       // Hit while rising, land on the floor.
    [InlineData(9 + 29, 27, 5)] // Hit while falling, land against a wall.
    public void AirborneStaggerStartsTheCountdownOneUpdateAfterFloorCorrection(
        int jumpTicks, int fallTicks, int landingContact)
    {
        var body = Active();
        Advance(body, jumpTicks);
        Assert.Equal(4, body.Substep);
        body.Step(Room with { AcceptedDamage = 3, WeaponColumn = 0x0D }, NoDraw);
        Assert.Equal(Move.Stagger, body.CurrentMove);
        Assert.False(body.Step(Room, NoDraw).ProbeTerrain);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);

        // A side contact alone cannot release the airborne branch.
        for (int tick = 1; tick < fallTicks; tick++)
        {
            var step = body.Step(Room with { Contact = (byte) (tick == 1 ? 1 : 0) }, NoDraw);
            Assert.True(step.ProbeTerrain);
            Assert.True(body.Origin.Y < 154);
            Assert.Equal(50, body.Timer);
        }

        var floor = new Vector(body.Origin.X, 154);
        var landing = body.Step(Room with { Contact = (byte) landingContact, ResolvedOrigin = floor }, NoDraw);
        Assert.True(landing.ProbeTerrain);
        Assert.Null(landing.Sound);
        Assert.Equal(floor, body.Origin);
        Assert.Equal(50, body.Timer);

        Assert.False(body.Step(Room, NoDraw).ProbeTerrain);
        Assert.Equal(49, body.Timer);
        Advance(body, 48);
        Assert.Equal(Move.Stagger, body.CurrentMove);
        Assert.Equal(1, body.Timer);
        Assert.Equal(floor, body.Origin);
        Advance(body, 1);
        Assert.Equal(Move.Jump, body.CurrentMove);
        Assert.Equal(1, body.JumpsLeft);
        Assert.Equal(60, body.FlashTime);
    }

    [Fact]
    public void MidairSaveRestoresTheStoredVelocitiesAndTheNextAnimationDecision()
    {
        var body = Active();
        Advance(body, 9 + 28);
        var restored = BossSnapshot.Restore(body);
        for (int i = 0; i < 27; i++)
        {
            var input = Room with { Contact = (byte) (i == 26 ? 4 : 0) };
            body.Step(input, NoDraw);
            restored.Step(input, NoDraw);
            Assert.Equal((body.Origin, body.Velocity, body.Substep, body.Animation, body.Pose, body.FrameTime),
                (restored.Origin, restored.Velocity, restored.Substep, restored.Animation, restored.Pose, restored.FrameTime));
        }
    }
}
