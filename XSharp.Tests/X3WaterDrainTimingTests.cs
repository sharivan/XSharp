using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Sound;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // CPU visits in test_x3_water_math.water_drain (0a765fea). The room
    // is already cleared. Supply #49 and the #98 entry and panel markers,
    // independently of contact detection, animation and display latency.
    private (Probe Player, BossDoor Door) PrepareX3Drain()
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.World))!.SetValue(engine, new World(7, 20));
        engine.World.ForegroundLayout.AddMap((4624, 1472), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((4640, 1472), CollisionData.SOLID);
        var player = SolidPlayer("x3");
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        LoadX3Water(4);
        Assert.Equal(960, X3WaterAt(2432, 512, (2560, 640)));
        Assert.Equal(960, X3WaterAt(4352, 1280, (4560, 1455)));
        engine.SubmitWaterScroll();

        player.Direction = Direction.RIGHT;
        player.Origin = (4581.625, 1455); // t18, $98
        var door = PrepareRoomCrossing(OriginalGame.X3, player, new Vector(FixedSingle.FromSubpixels(376), 0), 255);
        door.Origin = (4600, 1447);
        return (player, door);
    }

    [Fact]
    public void X3RoomDoorMovesTheCameraOnTheFirstCrossingVisitAndIntegratesOnEquality()
    {
        var (player, door) = PrepareX3Drain();
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", new List<SoundChannel> { channel.Object });
        Set("precachedSounds", new List<PrecachedSound> { new("Door Opening", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Door Opening"] = 0 });

        door.State = BossDoorState.OPEN; // t110, $9C
        Assert.Equal(new Vector(4581.625, 1455), player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(116), player.Velocity.X);
        Assert.Equal(new Vector(4352, 1280), engine.Camera.LeftTop);
        // Run the independent $00:E379 limit controller after each clamp.
        // The first request was written in time for the t110 limit pass.
        var bounds = new NativeCameraBoundsControl();
        bounds.Initialize(new(4352, 4352, 1280, 1280), new(4608, 4608, 1280, 1280));
        int left = 4352, previous = 4581;
        bounds.CompleteUpdate(left, 1280, previous, 1455, previous, 1455);
        for (int t = 111; t <= 228; t++)
        {
            door.OnPlayerCrossing(t - 111);
            Assert.Equal(t < 228 ? BossDoorState.OPEN : BossDoorState.CLOSING, door.State);
            Assert.Equal(FixedSingle.FromSubpixels(4581 * 256 + 160 + (t - 110) * 116), player.Origin.X);
            int x = player.Origin.X.Floor();
            int follow = System.Math.Clamp(x - bounds.RightTarget, left - bounds.FollowSpeed, left + bounds.FollowSpeed);
            left = bounds.Clamp(follow, 1280).X;
            Assert.Equal(left, engine.Camera.Left.Floor());
            bounds.CompleteUpdate(left, 1280, x, 1455, previous, 1455);
            previous = x;
        }
        Assert.Equal(new Vector(4608, 1280), engine.Camera.LeftTop);
        Assert.Equal(new Vector(4635.09375, 1455), player.Origin); // t228, $9E
        Assert.True(player.DoorHoldsCameraTriggers);
    }

    [Fact]
    public void X3RestrictedPassHoldsBothScrollWordsUntilThePanelRetires()
    {
        var (player, door) = PrepareX3Drain();
        // Exercise a non-periodic intermediate phase as well as the endpoints.
        foreach (int left in new[] { 4352, 4354, 4471, 4607, 4608 })
        {
            Assert.Equal(960, X3WaterAt(left, 1280, (4635.09375, 1455)));
            engine.SubmitWaterScroll();
            Assert.Equal(new WaterScroll(4352, -240), player.SubmittedWaterScroll);
            Assert.Equal(960, engine.CurrentWaterSurface);
            Assert.True(player.DoorHoldsCameraTriggers);
        }
        door.OnEndClosing(); // t321, $01:E241 clears the restriction before $39:B7FD.
        engine.AdvanceX3WaterGate();
        engine.SubmitWaterScroll();
        Assert.False(player.DoorHoldsCameraTriggers);
        Assert.True(player.CrossingBossDoor && player.InputLocked);
        Assert.Equal(255, door.PostCloseHoldRemaining);
        Assert.Equal(new WaterScroll(4608, -240), player.SubmittedWaterScroll);
    }

    [Fact]
    public void X3DrainKeepsColumnZeroAndThePhysicalGateAfterTheLastInteriorLine()
    {
        var (player, door) = PrepareX3Drain();
        Assert.Equal(960, X3WaterAt(4608, 1280, (4635.09375, 1455)));
        door.OnEndClosing();
        Span<WaterWindow> bands = stackalloc WaterWindow[3];
        int fallback = 0;
        for (int t = 321; t < 576; t++)
        {
            engine.AdvanceX3WaterGate();
            engine.SubmitWaterScroll();
            int dt = t - 321;
            Assert.Equal(255 - dt, door.PostCloseHoldRemaining);
            Assert.True(player.InputLocked && player.CrossingBossDoor);
            Assert.Equal(960, engine.CurrentX3WaterReference);
            Assert.Equal(dt == 0 ? 960 : 1280 + dt, engine.CurrentWaterSurface);
            int offset = dt == 0 ? -240 : -System.Math.Min(223, dt);
            Assert.Equal(new WaterScroll(4608, offset), player.SubmittedWaterScroll);
            var window = WaterWindow.X3Row(0) with { Top = engine.CurrentWaterSurface!.Value };
            int count = BaseEngine.ProjectX3WaterWindow(bands, window, 4608, 1280, 256, 224);
            if (dt == 0)
            {
                Assert.Equal(1, count);
                Assert.Equal(new WaterWindow(4608, 4864, 1280, 1504), bands[0]);
            }
            else if (dt < 224)
            {
                Assert.Equal(2, count);
                Assert.Equal(new WaterWindow(4608, 4609, 1280, 1280 + dt), bands[0]);
                Assert.Equal(new WaterWindow(4608, 4864, 1280 + dt, 1504), bands[1]);
            }
            else
            {
                fallback++;
                Assert.Equal(1, count);
                Assert.Equal(new WaterWindow(4608, 4609, 1280, 1504), bands[0]);
            }
            door.AdvanceHold();
        }

        engine.AdvanceX3WaterGate(); // t576, $39:B876 and $39:B821
        engine.SubmitWaterScroll();
        Assert.Equal(31, fallback);
        Assert.Equal(0, door.PostCloseHoldRemaining);
        Assert.False(player.CrossingBossDoor || player.InputLocked);
        Assert.Null(engine.CurrentX3WaterReference);
        Assert.Null(engine.CurrentWaterSurface);
        Assert.Equal(new WaterScroll(4608, -223), player.SubmittedWaterScroll);
    }

    [Fact]
    public void X3DrainConsumesThePendingIdleBeforeActingOnHeldRight()
    {
        var (player, door) = PrepareX3Drain();
        var landed = new Vector(4635.09375, 1455);
        Assert.Equal(960, X3WaterAt(4608, 1280, landed));
        player.BeginDoorLanding();
        player.Tick(Keys.RIGHT);
        Assert.True(player.Standing);
        door.OnEndClosing();
        for (int t = 322; t <= 576; t++)
        {
            player.Tick(Keys.RIGHT);
            door.AdvanceHold();
            Assert.Equal(landed, player.Origin);
            Assert.Equal(FixedSingle.FromSubpixels(376), player.Velocity.X);
        }
        Assert.False(player.InputLocked || player.CrossingBossDoor);
        Assert.Null(engine.CurrentX3WaterReference);
        player.PostThink();
        Assert.Equal(landed, player.Origin);
        player.Tick(Keys.RIGHT); // t577, consume $80
        Assert.True(player.Standing);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(landed, player.Origin);
        player.Tick(Keys.RIGHT); // t578, request walking
        Assert.True(player.Walking);
        Assert.Equal(landed, player.Origin);
        player.Tick(Keys.RIGHT); // t579
        Assert.Equal(4636, player.Origin.X.Floor());
    }
}
