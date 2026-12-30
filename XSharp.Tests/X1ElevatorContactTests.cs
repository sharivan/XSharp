using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private (Probe Player, BoomerKuwangerElevator Lift) PrepareKuwangerElevator(PlayerPhysicsProfile profile = null)
    {
        // Use the native route. The two actors have unrelated low bytes.
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.World))!.SetValue(engine, new World(20, 8));
        Set("partition", new Partition<Entity>(new Box(0, 0, 2048, 5120), 20, 8));
        T Field<T>(string name) => (T)typeof(BaseEngine).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!
            .GetValue(engine)!;
        var definition = BoomerKuwangerElevator.Data;
        var sheet = new Sheet();
        sheet.AddFrameSquence("Original").AddFrame(new Box(0, 0, 160, 38), definition.Hitbox);
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        Field<Dictionary<string, int>>("spriteSheetsByName")[definition.Key] = sheets.Count;
        sheets.Add(sheet);
        var type = typeof(BoomerKuwangerElevator);
        Field<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        engine.PlayerPhysics = profile ?? PlayerPhysicsProfile.MegaManXStrict;
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(engine.PlayerPhysics);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.EnableVehicleCollisions();
        BoomerKuwangerElevator lift = engine.Entities.Create<BoomerKuwangerElevator>();
        lift.Spawn();
        lift.CreateResources();
        lift.NotifySpawn();
        lift.PostSpawn();
        lift.Origin = (1408, FixedSingle.FromSubpixels(4480 * 256 + 128));
        lift.UpdatePartition(true);
        engine.NoCameraConstraints = false;
        engine.CameraConstraintsBox = new Box(1024, 4352, 512, 224);
        var camera = engine.Camera;
        camera.NoConstraints = false;
        camera.Size = (256, 224);
        camera.SetOrigin((1334, 4480), false);
        return (player, lift);
    }

    private static void TickKuwangerElevator(BoomerKuwangerElevator lift)
    {
        lift.PreThink();
        lift.DoFrame();
        lift.PostThink();
    }

    [Fact]
    public void X1ElevatorAcceptsLateSupportWithoutConsumingFallingVelocityOrPlayerFractions()
    {
        var (player, lift) = PrepareKuwangerElevator();
        // Last ungrounded fall immediately before the first accepted +$2C.
        player.Origin = (FixedSingle.FromSubpixels(341749), FixedSingle.FromSubpixels(1137993));
        player.Fall();
        player.SetAirSpeed(player.Physics.WalkingSpeed);
        player.Velocity = (FixedSingle.FromSubpixels(376), FixedSingle.FromSubpixels(640));
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);
        player.UpdatePartition(true);
        var camera = engine.Camera;
        camera.FocusOn = player;
        camera.PostThink();

        player.Tick(Keys.RIGHT);
        TickKuwangerElevator(lift);
        camera.PostThink();
        Assert.True(player.Falling);
        Assert.Equal(FixedSingle.FromSubpixels(704), player.ControllerVelocity.Y);
        Assert.Equal(FixedSingle.FromSubpixels(1138697), player.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(342125), player.Origin.X);
        Assert.Equal(new Vector(1208, 4352), camera.LeftTop);
        Assert.Equal(new Box(1280, 2560, 256, 2016), engine.CameraConstraintsBox);
        Assert.Equal(1210, camera.FollowSnapshot.Left);
        Assert.Equal((FixedSingle)4350, camera.FollowSnapshot.Top);

        player.Tick(Keys.RIGHT);
        TickKuwangerElevator(lift);
        camera.PostThink();
        Assert.True(player.Walking);
        Assert.Equal(FixedSingle.ZERO, player.ControllerVelocity.Y);
        Assert.Equal(FixedSingle.FromSubpixels(1138697), player.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(342501), player.Origin.X);
        Assert.Equal(new Vector(1210, 4350), camera.LeftTop);
    }

    [Theory]
    [InlineData(1311, -32, false)]
    [InlineData(1312, -33, false)]
    [InlineData(1312, -32, true)]
    [InlineData(1502, 45, true)]
    [InlineData(1502, 46, false)]
    [InlineData(1503, 0, false)]
    public void X1ElevatorContactUsesTheControllerWindow(int x, int dy, bool accepted)
    {
        var (player, lift) = PrepareKuwangerElevator();
        var start = new Vector(FixedSingle.FromSubpixels(x * 256 + 255), FixedSingle.FromSubpixels((4480 + dy) * 256 + 37));
        player.Origin = start;
        player.Velocity = (0, -1);
        TickKuwangerElevator(lift);
        var source = Assert.IsAssignableFrom<IPlayerSolidContactSource>(lift);
        Assert.Equal(accepted ? Direction.DOWN : Direction.NONE, source.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(start.X, player.Origin.X);
        Assert.Equal(accepted ? FixedSingle.FromSubpixels(4448 * 256 + 37) : start.Y, player.Origin.Y);
        Assert.Equal((FixedSingle)(-1), player.Velocity.Y);
    }

    [Fact]
    public void X1ElevatorTransfersOnlyIntegerTravelAndSettlesOnTheUpdateAfterZeroSpeed()
    {
        var (player, lift) = PrepareKuwangerElevator();
        var requests = new List<int>();
        engine.NativeSoundRequested += request => requests.Add(request.Command);
        player.Origin = (1408, FixedSingle.FromSubpixels(4448 * 256 + 9));
        void Step()
        {
            engine.Camera.SetOrigin((1408, lift.Origin.Y.Floor()), false);
            TickKuwangerElevator(lift);
            Assert.Equal(FixedSingle.FromSubpixels((lift.Origin.Y.Floor() - 32) * 256 + 9), player.Origin.Y);
        }
        Step();
        Assert.Equal(0x5E, Assert.Single(requests));
        for (int i = 0; i < 60; i++)
            Step();
        Assert.Equal(FixedSingle.FromSubpixels(4480 * 256 + 128), lift.Origin.Y);
        int elapsed = 0;
        foreach (var (calls, speed) in new[] { (321, 256), (128, 384), (384, 512), (433, 256) })
        {
            for (int i = 0; i < calls; i++)
            {
                Step();
                Assert.Equal(FixedSingle.FromSubpixels(-speed), lift.Velocity.Y);
                elapsed++;
            }
        }
        Assert.Equal(1266, elapsed);
        Assert.False(lift.Arrived);
        Assert.Equal(FixedSingle.FromSubpixels(2766 * 256 + 128), lift.Origin.Y);
        Step();
        Assert.True(lift.Arrived);
        Assert.Equal(FixedSingle.ZERO, lift.Velocity.Y);
        Assert.Equal(FixedSingle.FromSubpixels(2766 * 256 + 128), lift.Origin.Y);
        Assert.Equal(76, requests.Count(command => command == 0x5F));
        Assert.DoesNotContain(0x5D, requests);
        Step();
        Assert.Equal(0x5D, requests[^1]);
        Assert.Equal(FixedSingle.FromSubpixels(2767 * 256 + 128), lift.Origin.Y);
        Step();
        Assert.Equal(1, requests.Count(command => command == 0x5D));
    }
}
