using XSharp.Math.Fixed.Geometry;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void LiftCannonUsesTheNativePlatformFrameRatherThanTheGenericGunPose()
    {
        Prepare(typeof(XSharp.Enemies.X1.LiftCannon));Target();
        var platform=Spawn(typeof(XSharp.Enemies.X1.LiftCannon));
        Assert.Equal(new Vector(100,100),platform.Origin);
        Assert.Equal(8,platform.CurrentAnimation.CurrentFrame);
    }
    [Fact]
    public void LiftCannonCreatesItsOwnGunAndColumnAndFiresOnlyCopiedBulletFramesWithoutRng()
    {
        Prepare(typeof(XSharp.Enemies.X1.LiftCannon));Target().Origin=(200,0);
        var platform=(XSharp.Enemies.X1.LiftCannon)Spawn(typeof(XSharp.Enemies.X1.LiftCannon));platform.KillOnOffscreen=false;
        Assert.Single(engine.Entities.OfType<XSharp.Enemies.X1.LiftCannonGun>());
        Assert.Single(engine.Entities.OfType<XSharp.Enemies.X1.LiftCannonColumn>());
        int draws=0;engine.RNG.Advanced+=(_,_)=>draws++;
        for(int i=0;i<70 && !engine.Entities.OfType<XSharp.Enemies.X1.LiftCannonShot>().Any();i++)StepLift(platform);
        var shots=engine.Entities.OfType<XSharp.Enemies.X1.LiftCannonShot>().ToArray();Assert.Equal(2,shots.Length);
        Assert.Equal(2,engine.Entities.OfType<XSharp.Enemies.X1.LiftCannonSmoke>().Count());
        foreach(var shot in shots){shot.CreateResources();shot.NotifySpawn();shot.PostSpawn();Assert.Equal(6,shot.CurrentAnimation.CurrentFrame);}
        Assert.Empty(engine.Entities.OfType<XSharp.Enemies.Common.EnemyShot>());Assert.Equal(0,draws);
    }
    [Fact]
    public void LiftCannonGunDiesAfterTwoNormalNativeHitsButItsPlatformSurvivesAndFallsWithoutDrops()
    {
        Prepare(typeof(XSharp.Enemies.X1.LiftCannon));Target().Origin=(200,0);
        var platform=(XSharp.Enemies.X1.LiftCannon)Spawn(typeof(XSharp.Enemies.X1.LiftCannon));platform.KillOnOffscreen=false;
        var gun=Assert.Single(engine.Entities.OfType<XSharp.Enemies.X1.LiftCannonGun>());
        gun.CreateResources();gun.NotifySpawn();gun.PostSpawn();
        var sheet=new MemorySheet();sheet.AddFrameSquence("Explosion").AddFrame(new Box(0,0,8,8),new Box(-4,-4,8,8));
        var sheets=Get<List<SpriteSheet>>("spriteSheets");Get<Dictionary<string,int>>("spriteSheetsByName")["Explosion"]=sheets.Count;sheets.Add(sheet);
        var probe=new LiftDamageProbe();typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe,true);
        int draws=0;engine.RNG.Advanced+=(_,_)=>draws++;
        probe.Hurt(gun,1);Assert.Equal(2,gun.Health.Floor());probe.Hurt(gun,1);
        Assert.True(gun.MarkedToRemove);Assert.True(platform.Alive);Assert.False(platform.OriginalControl.HeadAlive);
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());Assert.Equal(0,draws);
        StepLift(platform);Assert.Equal(12,platform.OriginalControl.Phase);StepLift(platform);Assert.True(platform.Velocity.Y>0);
    }
    private void StepLift(XSharp.Enemies.X1.LiftCannon body)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
        body.PreThink();body.DoFrame();body.PostThink();
    }
    [Fact]
    public void LiftCannonNativeRecoveryCountsSideContactAsWellAsTopSupport()
    {
        Prepare(typeof(XSharp.Enemies.X1.LiftCannon));var player=Target();
        var platform=(XSharp.Enemies.X1.LiftCannon)Spawn(typeof(XSharp.Enemies.X1.LiftCannon));platform.KillOnOffscreen=false;
        player.NoClip=false;player.Origin=(123,100);
        typeof(XSharp.Gameplay.X1.X1LiftCannonControl).GetProperty("Phase")!.SetValue(platform.OriginalControl,(byte)14);
        StepLift(platform);Assert.Equal(1,platform.OriginalControl.RiderWait);
    }
    [Theory]
    [InlineData(0,0,2,2)]
    [InlineData(8,0,0,2)]
    [InlineData(0,31,2,0)]
    [InlineData(7,30,1,1)]
    public void LiftCannonAdmitsHostileAndSmallPairsIndependentlyWithoutAllocationRng(int hostileOccupied,int smallOccupied,int expectedShots,int expectedSmoke)
    {
        Prepare(typeof(XSharp.Enemies.X1.LiftCannon));Target().Origin=(200,0);engine.UseOriginalObjectSlots=true;
        var pool=SnesObjectPoolController.GetOrCreate(engine,0x1428,64,8).Pool;
        for(int i=0;i<hostileOccupied;i++)Assert.True(pool.TryAllocate(1000+i,out _));
        for(int i=0;i<smallOccupied;i++)
        {
            XSharp.Enemies.X1.LiftCannonSmoke smoke=engine.Entities.Create<XSharp.Enemies.X1.LiftCannonSmoke>(new{NativeSlot=i,Origin=new Vector(100,100)});smoke.Spawn();
        }
        var platform=(XSharp.Enemies.X1.LiftCannon)Spawn(typeof(XSharp.Enemies.X1.LiftCannon));platform.KillOnOffscreen=false;
        int draws=0;engine.RNG.Advanced+=(_,_)=>draws++;
        for(int i=0;i<80 && platform.OriginalControl.HeadPhase!=4;i++)StepLift(platform);
        Assert.Equal(4,platform.OriginalControl.HeadPhase);
        Assert.Equal(expectedShots,engine.Entities.OfType<XSharp.Enemies.X1.LiftCannonShot>().Count());
        Assert.Equal(smallOccupied+expectedSmoke,engine.Entities.OfType<XSharp.Enemies.X1.LiftCannonSmoke>().Count());Assert.Equal(0,draws);
    }
    private sealed class LiftDamageProbe:Sprite,INativeWeaponAttack
    {
        public OriginalGame WeaponGame=>OriginalGame.X1;
        public byte NativeWeaponIndex=>0;
    }
}
