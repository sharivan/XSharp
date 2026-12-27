using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private List<bool> ObserveX1LemonRequests(Action<Player> observe = null)
    {
        var core = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(core, (byte)OriginalGame.X1);
        Set("mmx", core);
        engine.PlayerBuster = BusterProfile.X1Strict with { UseRegisteredFactories = true };
        var requests = new List<bool>();
        engine.Content.RegisterPlayerWeapon(OriginalGame.X1, PlayerWeaponKind.Lemon, (_, shooter, _, dash) =>
        {
            observe?.Invoke(shooter);
            requests.Add(dash);
            return null!; // Inspect the production request before allocating resources.
        });
        return requests;
    }

    [Theory]
    [InlineData(true, false)] // Penguin ride 274
    [InlineData(true, true)]  // Kuwanger before Iceless 231
    [InlineData(false, false)] // Kuwanger elevator 1419
    public void X1FreshGroundDashAndJumpKeepTheFirstDashImageForOneUpdate(bool walking, bool fire)
    {
        PrepareX2Boots("x1-strict");
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X1));
        byte? muzzle = null;
        var requests = ObserveX1LemonRequests(p => muzzle = p.X1ArmGunPose);
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict, walking ? Keys.RIGHT : Keys.NONE);
        player.Direction = Direction.RIGHT;
        if (walking)
            player.Walk(Direction.RIGHT);
        var before = player.Origin;
        var input = Keys.RIGHT | Keys.DASH | Keys.JUMP | (fire ? Keys.SHOT : Keys.NONE);
        player.Tick(input, true);

        Assert.Equal(before, player.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-1363)), player.Velocity);
        Assert.Equal((byte)(fire ? 0x39 : 0x36), player.HorizontalDashPresentation?.Image);
        Assert.Equal((byte)38, player.X1ArmGunPose);
        Assert.Equal((fire ? 6 : 5, 32), player.X1StageGraphicsPose());
        if (fire)
        {
            Assert.True(Assert.Single(requests));
            Assert.Equal((byte)38, muzzle);
        }
        else
            Assert.Empty(requests);

        player.Tick(input, true);
        Assert.Null(player.HorizontalDashPresentation);
        Assert.Equal((byte)(fire ? 0x20 : 0x17), player.X1AirPresentation?.Image);
        Assert.Equal(before + new Vector(FixedSingle.FromSubpixels(885), FixedSingle.FromSubpixels(-1299)), player.Origin);
    }

    [Fact]
    public void X1FastArmorEjectionKeepsTheNormalShotUntilAnActualDash()
    {
        using var trace = OpenRideTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        var (player, armor) = ImportOccupiedRide(ram);
        var requests = ObserveX1LemonRequests();
        armor.Control.Step(Keys.RIGHT, Keys.RIGHT, true, false, false);
        armor.Control.Step(Keys.RIGHT | Keys.DASH, Keys.DASH, true, false, false);
        const Keys held = Keys.RIGHT | Keys.DASH | Keys.UP | Keys.JUMP;
        armor.Control.Step(held, Keys.UP | Keys.JUMP, false, false, false);
        ((IPlayerUpdateObserver)armor).BeforePlayerUpdate(player);
        Assert.Equal(player.Physics.DashSpeed, player.AirSpeed);
        for (int i = 1; i <= 144; i++)
            trace.ReadExactly(ram);
        Assert.Equal(0x375, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xC04)));
        Assert.Equal(0, ram[0xBFD]);
        Assert.Equal(0, ram[0x1232]);
        player.ShootLemon();
        player.Dash(Direction.RIGHT);
        player.ShootLemon();
        Assert.Equal(new[] { false, true }, requests);
    }

    [Fact]
    public void X1WallSlideClearsTheDashShotButALadderRetainsIt()
    {
        var requests = ObserveX1LemonRequests();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Dash(Direction.RIGHT);
        player.Slide(Direction.RIGHT);
        Assert.Equal(player.Physics.DashSpeed, player.AirSpeed);
        player.ShootLemon();
        player.Dash(Direction.RIGHT);
        player.ClingToLadder();
        player.SetAirSpeed(player.Physics.WalkingSpeed);
        player.ShootLemon();
        Assert.Equal(new[] { false, true }, requests);
    }

    [Fact]
    public void X1SecondPelletIsOrdinaryWhileTheFirstDashPelletIsActive()
    {
        var requests = ObserveX1LemonRequests();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Dash(Direction.RIGHT);
        player.Fall();
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(BusterLemon).AssemblyQualifiedName!] = new PrecacheAction(typeof(BusterLemon)) { Called = true };
        var existing = engine.Entities.Create<BusterLemon>().Target;
        existing.Shooter = player;
        existing.DashLemon = true;
        existing.Alive = true;
        player.ShootLemon();
        existing.Alive = false;
        player.ShootLemon();
        Assert.Equal(new[] { false, true }, requests);
    }
}
