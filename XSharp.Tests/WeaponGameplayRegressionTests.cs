using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(PlayerState.JUMP,0,25,-6)] [InlineData(PlayerState.JUMP,1,25,-8)]
    [InlineData(PlayerState.GOING_UP,0,25,-8)]
    [InlineData(PlayerState.FALL,0,25,-8)] [InlineData(PlayerState.FALL,1,25,-6)]
    [InlineData(PlayerState.WALL_JUMP,0,19,-2)] [InlineData(PlayerState.WALL_JUMP,1,15,-5)]
    public void AllSharedAtlasAirStatesUseTheirGunAttachmentInsteadOfTheCollisionBox(PlayerState state,int frame,int dx,int dy)
    {
        var player=PrepareNativeChargeHost();player.Origin=(100,100);player.State=state;
        var sequence=player.CurrentAnimation.SpriteSheet.GetFrameSequence(player.CurrentAnimation.FrameSequenceName);
        if(sequence.Count==1)sequence.AddFrame(new Box(0,0,32,34),Consts.HITBOX,4,true);
        player.CurrentAnimation.Start(frame);
        foreach(var direction in new[]{Direction.LEFT,Direction.RIGHT})
        {
            player.Direction=direction;
            var expected=new Vector(100+(direction==Direction.RIGHT?dx:-dx),100+dy);
            Assert.Equal(expected,player.FiringGunOrigin);
            Assert.Equal(expected,player.SpecialWeaponGunOrigin);
        }
    }
    public sealed class FiringPoseOwner:Entity,IPlayerFiringPoseSource
    {
        public Player Player {get;set;}
        public bool Holding {get;set;}=true;
        public bool HoldsFiringPose(Player player)=>Holding&&player==Player;
        protected override Box GetHitbox()=>Box.EMPTY_BOX;
    }
    [Fact]
    public void AttachedActionRetainsTheGunPoseBeyondSixteenFramesWithoutFiringExtraShots()
    {
        var player=PrepareNativeChargeHost();
        FiringPoseOwner source=engine.Entities.Create<FiringPoseOwner>(new{Player=(Player)player});source.Spawn();
        var clock=typeof(Player).GetMethod("AdvanceWeaponFiringPoseClock",BindingFlags.Instance|BindingFlags.NonPublic)!;
        for(int i=0;i<120;i++){clock.Invoke(player,null);Assert.True(player.Shooting);}
        Assert.Empty(engine.Entities.OfType<XSharp.Engine.Entities.Weapons.Weapon>());
        source.Holding=false;
        for(int i=0;i<Consts.SHOT_DURATION;i++){clock.Invoke(player,null);Assert.True(player.Shooting);}
        clock.Invoke(player,null);Assert.False(player.Shooting);
    }
    [Fact]
    public void WeaponSelectionPublishesItsPaletteBeforeTheNextGameplayUpdate()
    {
        var player=PrepareNativeChargeHost();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("palette",new LevelDefinition("test",()=>new MemoryStream())));
        foreach(string id in new[]{"alpha","beta"})
        {
            engine.RegisterSpecialWeapon(new(id,id,28,1){PlayerPaletteName="weapon-"+id},_=>true);
            engine.TryUnlockWeapon(id);Assert.True(engine.TrySelectWeapon(id));
            Assert.Equal("weapon-"+id,player.PaletteName);
        }
        Assert.True(engine.TrySelectWeapon(null));Assert.Equal(engine.NormalPlayerPalette,player.PaletteName);
    }
    [Theory]
    [InlineData(Direction.LEFT)]
    [InlineData(Direction.RIGHT)]
    public void X2WalkUsesNormalMagneticResistanceUntilTheJumpTakesTheSlopeSpeed(Direction direction)
    {
        var player = PrepareNativeChargeHost();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        var physics = player.Physics;
        player.Walk(direction, preparing: true);
        Assert.Equal(0x178, player.MagneticResistance);
        Assert.Equal(physics.PreWalkingSpeed, player.AirSpeed);
        foreach (var speed in new[] { physics.SlopeWalkingSpeed1, physics.SlopeWalkingSpeed2 })
        {
            player.Walk(direction);
            player.SetAirSpeed(speed);
            Assert.Equal(0x178, player.MagneticResistance);
            Assert.Equal(speed, player.AirSpeed);
            player.State = PlayerState.JUMP;
            Assert.Equal(speed.RawValue / (FixedSingle.RAW_ONE / 256), player.MagneticResistance);
        }
        player.Dash(direction);
        Assert.Equal(0x375, player.MagneticResistance);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SpeedBurnerPublishesTheHorizontalMagnitudeOnTheFirstMotion(bool fromDash)
    {
        var player = PrepareNativeChargeHost();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        player.SetAirSpeed(fromDash ? player.Physics.DashSpeed : player.Physics.WalkingSpeed);
        player.AdvanceSpeedBurnerAction(true);
        Assert.Equal((int)X2SpeedBurnerDashControl.Speed, player.MagneticResistance);
        player.AdvanceSpeedBurnerAction(false);
        Assert.Equal(FixedSingle.FromSubpixels(X2SpeedBurnerDashControl.Speed), player.AirSpeed);
        player.FinishSpeedBurnerAction(SpeedBurnerExit.Interrupted, player.Velocity);
        Assert.Equal(player.Physics.WalkingSpeed, player.AirSpeed);
    }

    [Theory]
    [InlineData(true,SpeedBurnerExit.AirRecovery)]
    [InlineData(false,SpeedBurnerExit.AirRecovery)]
    [InlineData(true,SpeedBurnerExit.SupportLost)]
    [InlineData(false,SpeedBurnerExit.SupportLost)]
    public void SpeedBurnerAirExitRetainsItsHorizontalMagnitudeUntilLanding(bool right,SpeedBurnerExit reason)
    {
        var player=PrepareNativeChargeHost();player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        player.Origin=(300,100);player.Fall();
        var speed=FixedSingle.FromSubpixels(X2SpeedBurnerDashControl.Speed);
        player.FinishSpeedBurnerAction(reason,(right?speed:-speed,1));
        Assert.Equal(speed,player.AirSpeed);Assert.Equal(right?speed:-speed,player.Velocity.X);
        if (reason == SpeedBurnerExit.AirRecovery)
        {
            Assert.True(player.RecoveringAirDash);
            var position = player.Origin;
            player.Tick(right ? Keys.RIGHT : Keys.LEFT);
            Assert.Equal(position, player.Origin);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
            Assert.Equal(speed, player.AirSpeed);
            Assert.False(player.RecoveringAirDash);
        }
        for(int i=0;i<8;i++)
        {
            player.Tick(right?Keys.RIGHT:Keys.LEFT);
            Assert.Equal(speed,player.AirSpeed);Assert.Equal(right?speed:-speed,player.Velocity.X);
        }
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SpeedBurnerGroundRecoveryRetainsRegistersThenLaunchesANormalDashJump(bool right)
    {
        // Moth 715..718, translated onto a flat floor. The release frame
        // retains the dash registers but the next jump uses +5C = $0375.
        for (int column = 5; column < 12; column++)
            engine.World.ForegroundLayout.AddMap((column * 16, 160), XSharp.Engine.Collision.CollisionData.SOLID);
        var player = PrepareNativeChargeHost();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        player.Origin = (128, 143);
        player.ConfirmFloorContact();
        var position = player.Origin;
        var input = right ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(input);
        var incoming = new Vector(FixedSingle.FromSubpixels(right ? 1141 : -1141), FixedSingle.FromSubpixels(237));
        var recovery = player.FinishSpeedBurnerAction(SpeedBurnerExit.GroundRecovery, incoming);
        Assert.True(player.PostDashing);
        Assert.Equal(Vector.NULL_VECTOR, recovery.Motion);
        Assert.Equal(incoming, recovery.Velocity);
        Assert.Equal(FixedSingle.FromSubpixels(1141), player.AirSpeed);

        player.Tick(input | Keys.JUMP);
        Assert.Equal(PlayerState.JUMP, player.State);
        Assert.Equal(position, player.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-1363)), player.Velocity);
        Assert.Equal(FixedSingle.FromSubpixels(885), player.AirSpeed);
        player.Tick(input | Keys.JUMP);
        var step = new Vector(FixedSingle.FromSubpixels(right ? -885 : 885), FixedSingle.FromSubpixels(-1299));
        Assert.Equal(step, player.Velocity);
        Assert.Equal(position + step, player.Origin);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2GroundBurnerJumpPreparesTheSameImpulseBeforeTheFirstAirStep(bool right)
    {
        var player = PrepareNativeChargeHost();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        player.Origin = (128, 143);
        var input = Keys.JUMP | (right ? Keys.RIGHT : Keys.LEFT);
        player.PushKeys(input);
        var speed = FixedSingle.FromSubpixels(X2SpeedBurnerDashControl.Speed);
        var jump = player.FinishSpeedBurnerAction(SpeedBurnerExit.Jump, (right ? speed : -speed, 237));
        Assert.Equal(Vector.NULL_VECTOR, jump.Motion);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-1363)), jump.Velocity);
        Assert.Equal(player.Physics.DashSpeed, player.AirSpeed);
        var position = player.Origin;
        player.Tick(input);
        var step = new Vector(FixedSingle.FromSubpixels(right ? 885 : -885), FixedSingle.FromSubpixels(-1299));
        Assert.Equal(step, player.Velocity);
        Assert.Equal(position + step, player.Origin);
    }

    [Theory]
    [InlineData(SpeedBurnerExit.GroundRecovery)] [InlineData(SpeedBurnerExit.Interrupted)]
    public void SpeedBurnerGroundAndInterruptedExitDoNotGrantPermanentBurningSpeed(SpeedBurnerExit reason)
    {
        var player=PrepareNativeChargeHost();
        player.FinishSpeedBurnerAction(reason,(FixedSingle.FromSubpixels(0x475),1));
        Assert.Equal(player.Physics.WalkingSpeed,player.AirSpeed);Assert.Equal(0,player.Velocity.X);
    }
    [Theory]
    [InlineData(Keys.NONE)] [InlineData(Keys.LWS)] [InlineData(Keys.RWS)]
    public void BothWeaponShouldersReturnToBusterWhetherPressedTogetherOrAsAChord(Keys held)
    {
        var player=PrepareNativeChargeHost();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("weapons",new LevelDefinition("test",()=>new MemoryStream())));
        engine.RegisterSpecialWeapon(new("alpha","Alpha",28,1),_=>true);
        engine.RegisterSpecialWeapon(new("beta","Beta",28,1),_=>true);
        engine.TryUnlockWeapon("alpha");engine.TryUnlockWeapon("beta");engine.TrySelectWeapon("alpha");
        player.Tick(held);
        // Reset the selection after the first shoulder has performed its normal cycle.
        engine.TrySelectWeapon("alpha");player.Tick(Keys.LWS|Keys.RWS);
        Assert.Null(engine.SelectedSpecialWeapon);
        for(int i=0;i<5;i++){player.Tick(Keys.LWS|Keys.RWS);Assert.Null(engine.SelectedSpecialWeapon);}
        player.Tick(Keys.NONE);player.Tick(Keys.RWS);Assert.NotNull(engine.SelectedSpecialWeapon);
    }
    [Theory]
    [InlineData(7168,7168,28)] [InlineData(7168,0,0)] [InlineData(7168,256,1)]
    [InlineData(7168,255,0)] [InlineData(100,50,14)] [InlineData(100,101,28)]
    public void WeaponHUDDisplaysNativeFractionalAndCustomResourcesWithoutOverflow(int capacity,int energy,int expected)
    {
        var weapon=new SpecialWeaponDefinition("test","Test",capacity,1);
        Assert.Equal(expected,WeaponEnergyHUD.FilledSegments(weapon,energy));
        Assert.Equal(0,WeaponEnergyHUD.FilledSegments(null,100));
    }
}
