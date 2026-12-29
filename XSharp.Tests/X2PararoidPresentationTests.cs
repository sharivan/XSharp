using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(Direction.LEFT, false)]
    [InlineData(Direction.RIGHT, false)]
    [InlineData(Direction.LEFT, true)]
    [InlineData(Direction.RIGHT, true)]
    public void PararoidAssemblyPreservesTheSlotOrderWithinItsQueue(Direction facing, bool limited)
    {
        PrepareX2CameraPool(limited);
        var (_, components) = PreparePararoidPieces(draw: true);
        for (int turn = 0; turn < 2; turn++)
        {
            components.Advance((100 + turn, 100), facing, (byte)(turn == 0 ? 2 : 4));
            engine.CompleteGameplaySpawns();
            var sides = engine.Entities.OfType<PararoidS38Part>().ToDictionary(part => part.Motion.Subtype);
            var limbs = engine.Entities.OfType<PararoidS38Limb>().ToDictionary(limb => limb.Motion.Subtype);
            var center = Assert.Single(engine.Entities.OfType<PararoidS38CenterVisual>());
            var drawn = new Dictionary<Sprite, BaseEngine.MovieDraw>();
            engine.ObserveMovieDrawQueues(drawn);
            // $04:83CE allocates in the reverse of this painter's order.
            // A turn flips each part without swapping the two arm slots.
            Sprite[] backToFront = [limbs[10], limbs[8], sides[4], center, limbs[6], sides[2], limbs[0]];
            foreach (var part in backToFront)
            {
                Assert.True(part.Visible && part.Alive);
                Assert.Equal(facing, part.Direction);
                Assert.Equal((byte)4, part.ReleasedQueue);
                Assert.Equal(0, drawn[part].Layer);
                Assert.Equal(part.Priority, drawn[part].Order);
            }
            Assert.Equal(backToFront, backToFront.OrderBy(part => drawn[part].Order).ToArray());
            facing = facing == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
        }
    }

    private void AdvancePararoidEntry(PararoidS38 actor)
    {
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        frame.SetValue(engine, engine.FrameCounter + 1);
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        engine.CompleteGameplaySpawns();
    }

    [Theory]
    [InlineData(false, 98)]
    [InlineData(true, 99)]
    public void PararoidLandingUsesTheClockOnlyWhileTheFloorTimerIsNonzero(bool limited, byte seed)
    {
        var (actor, dispatcher) = PreparePararoidEntry(limited);
        dispatcher.AlignLogicClock(seed);
        var opening = actor.Assembly!.Opening;
        for (int n = 0; n < 300 && opening.Phase != PararoidS38OpeningPhase.Settling; n++)
            AdvancePararoidEntry(actor);
        Assert.Equal(PararoidS38OpeningPhase.Settling, opening.Phase);
        for (int tick = 0; tick < 60; tick++)
        {
            Assert.Equal(PararoidS38OpeningPhase.Settling, opening.Phase);
            Assert.Equal((dispatcher.CurrentLogicCounter & 1) == 0, actor.Visible);
            Assert.Equal(new Vector(3017, 443), actor.PixelOrigin);
            AdvancePararoidEntry(actor);
        }
        Assert.True(actor.Visible);
        Assert.Equal(PararoidS38OpeningPhase.Handoff, opening.Phase);
        Assert.Equal(new Vector(3017, 443), actor.PixelOrigin);
        AdvancePararoidEntry(actor);
        Assert.True(actor.Visible);
        Assert.Equal(new Vector(3022, 444), actor.PixelOrigin);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PararoidChassisIsAlreadyPresentDuringTheCrackSequence(bool limited)
    {
        var (actor, _) = PreparePararoidEntry(limited);
        AdvancePararoidEntry(actor);
        var chassis = Assert.IsType<PararoidS38Junk>(actor.Junk);
        var center = Assert.Single(engine.Entities.OfType<PararoidS38CenterVisual>());
        Assert.Equal(new Vector(3022, 444), center.PixelOrigin);
        Assert.False(chassis.Motion.Fighting);
        Assert.Equal(4, engine.Entities.OfType<PararoidS38Limb>().Count());
        Assert.Equal(2, engine.Entities.OfType<PararoidS38Part>().Count());
        for (int tick = 0; tick < 355; tick++)
        {
            AdvancePararoidEntry(actor);
            Assert.Same(chassis, actor.Junk);
            Assert.Equal(new Vector(3022, 444), center.PixelOrigin);
        }
        Assert.Same(center, Assert.Single(engine.Entities.OfType<PararoidS38CenterVisual>()));
        Assert.False(chassis.Motion.Fighting);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PararoidHeadFollowsTheTurningChassisOneVisitLater(bool limited)
    {
        var (body, _) = PreparePararoidEntry(limited, underground: true);
        for (int n = 0; n < 800 && body.Junk?.Motion.Fighting != true; n++)
            AdvancePararoidEntry(body);
        var motion = Assert.IsType<PararoidS38Junk>(body.Junk).Motion;
        Assert.True(motion.Fighting);
        Assert.Equal(Direction.LEFT, motion.Facing);
        engine.Player.Origin = motion.Origin;
        AdvancePararoidEntry(body);
        Assert.Equal(Direction.RIGHT, motion.Facing);
        Assert.Equal(Direction.LEFT, body.Direction);
        var parts = engine.Entities.OfType<Sprite>()
            .Where(actor => actor is PararoidS38Limb or PararoidS38Part or PararoidS38CenterVisual).ToArray();
        Assert.Equal(7, parts.Length);
        Assert.All(parts, actor => Assert.Equal(Direction.RIGHT, actor.Direction));
        AdvancePararoidEntry(body);
        Assert.Equal(Direction.RIGHT, body.Direction);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PararoidAttachesBehindTheChassisAfterTheLargePose(bool underground)
    {
        var (body, _) = PreparePararoidEntry(false, underground);
        for (int n = 0; n < 400 && (underground ? body.Junk == null :
            body.Assembly!.Opening.Phase != PararoidS38OpeningPhase.Handoff); n++)
            AdvancePararoidEntry(body);
        Assert.Equal(!underground, body.Visible);
        Assert.Equal((byte)0, body.ReleasedQueue);
        var head = body.CurrentAnimation.CurrentFrame;
        AdvancePararoidEntry(body);
        Assert.NotEqual(head, body.CurrentAnimation.CurrentFrame);
        Assert.Equal((byte)0x47, body.CurrentAnimation.CurrentFrame);
        Assert.Equal((byte)6, body.ReleasedQueue);
        var drawn = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        engine.ObserveMovieDrawQueues(drawn);
        var parts = drawn.Keys.Where(actor => actor is PararoidS38Limb or PararoidS38Part or PararoidS38CenterVisual).ToArray();
        Assert.Equal(7, parts.Length);
        Assert.All(parts, part =>
        {
            Assert.Equal(!underground, part.Visible);
            Assert.True(drawn[part].Order > drawn[body].Order);
        });
        for (int age = 0; age <= 26; age++)
        {
            var covers = engine.Entities.OfType<PararoidS38Panel>().Where(actor => !actor.MarkedToRemove)
                .OrderBy(actor => actor.Latch).ToArray();
            Assert.Equal(age <= 19 ? 2 : age <= 25 ? 1 : 0, covers.Length);
            if (age <= 19) Assert.True(drawn[covers[0]].Order > drawn[covers[1]].Order);
            foreach (var cover in covers)
            {
                Assert.Equal((byte)2, cover.ReleasedQueue);
                Assert.Equal(!underground, cover.Visible);
                Assert.False(cover.CheckTouchingEntities);
                Assert.Equal(0, drawn[cover].Layer);
                Assert.True(drawn[cover].Order > drawn[parts[0]].Order);
                int pose = cover.Latch ? (age < 7 ? 0 : age < 15 ? 1 : 2) :
                    (age < 5 ? 6 : age < 11 ? 7 : 8);
                Assert.Equal(pose, cover.CurrentAnimation.CurrentFrame);
            }
            AdvancePararoidEntry(body);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PararoidUndergroundUsesEachActorsOwnVerticalAnchor(bool limited)
    {
        var (body, _) = PreparePararoidEntry(limited, underground: true);
        for (int n = 0; n < 300 && body.Junk?.Motion.Origin.Y.Floor() != 2031; n++)
            AdvancePararoidEntry(body);
        var center = Assert.Single(engine.Entities.OfType<PararoidS38CenterVisual>());
        var limbs = engine.Entities.OfType<PararoidS38Limb>().ToDictionary(actor => actor.Motion.Subtype);
        var sides = engine.Entities.OfType<PararoidS38Part>().ToArray();
        Assert.Equal(2031, center.PixelOrigin.Y.Floor());
        Assert.True(center.Visible && limbs[10].Visible);
        Assert.False(body.Visible);
        Assert.False(limbs[0].Visible);
        Assert.All(sides, side => Assert.False(side.Visible));
        AdvancePararoidEntry(body);
        Assert.True(body.Visible && limbs[0].Visible);
        Assert.All(sides, side => Assert.True(side.Visible));
        Assert.False(limbs[6].Visible || limbs[8].Visible);
        AdvancePararoidEntry(body);
        Assert.True(limbs[6].Visible && limbs[8].Visible);
    }
}
