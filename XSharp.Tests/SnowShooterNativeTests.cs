using Moq;
using Moq.Protected;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.SnowShooter;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SnowShooter PrepareSnowShooter()
    {
        var channel=new Mock<XSharp.Engine.Sound.SoundChannel>(1f);
        channel.Protected().Setup<XSharp.Engine.Sound.ISoundStream>("CreateSoundStream").Returns(new Mock<XSharp.Engine.Sound.ISoundStream>().Object);
        Set("soundChannels",Enumerable.Repeat(channel.Object,8).ToList());
        Set("precachedSounds",new List<XSharp.Engine.Sound.PrecachedSound>{new("Beam Pulse","fixture"),new("Enemy Die (1)","fixture")});
        Set("precachedSoundsByName",new Dictionary<string,int>{{"Beam Pulse",0},{"Enemy Die (1)",1}});
        var actions=Get<Dictionary<string,PrecacheAction>>("precacheActions");
        foreach(var type in new[]{typeof(SnowShooter),typeof(SnowShooterShot),typeof(SnesObjectPoolController)})
            actions[type.AssemblyQualifiedName!]=new PrecacheAction(type){Called=true};
        var sheet=new MemorySheet();
        foreach(string name in new[]{"Idle","Shooting","Shot"})
        {
            var sequence=sheet.AddFrameSquence(name);
            for(int i=0;i<(name=="Shooting"?10:1);i++) sequence.AddFrame(new Box(0,0,8,8),new Box(-4,-4,8,8));
        }
        var sheets=Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string,int>>("spriteSheetsByName")["SnowShooter"]=sheets.Count;sheets.Add(sheet);
        Get<Dictionary<string,int>>("precachedPalettesByName")["snowShooterPalette"]=0;
        engine.Camera.SetOrigin((128,128),false);
        Target().Origin=(200,100);
        SnowShooter body=engine.Entities.Create<SnowShooter>(new{Origin=new Vector(100,100)});
        body.Spawn();body.CreateResources();body.NotifySpawn();body.PostSpawn();return body;
    }
    private void TickSnowShooter(Sprite actor)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
        actor.PreThink();actor.DoFrame();actor.PostThink();
    }
    [Fact]
    public void SnowShooterUsesTheNativeInitialDelayAndStoredAimRatherThanAReleaseTimeVersor()
    {
        var body=PrepareSnowShooter();TickSnowShooter(body);
        engine.Player.Origin=(0,200); // The original locks its aim on the first20-counter update.
        for(int i=1;i<68;i++)TickSnowShooter(body);
        var shots=engine.Entities.OfType<SnowShooterShot>().ToArray();
        Assert.True(shots.Length==1,$"phase={body.OriginalControl.Phase} counter={body.OriginalControl.Counter} alive={body.Alive}/{body.OriginalControl.Alive} camera={engine.Camera.LeftTop}");
        var shot=Assert.Single(shots);
        Assert.Equal(new Vector(100,116),shot.Origin);
        Assert.Equal(new Vector(4,0),shot.Velocity);
    }
    [Fact]
    public void SnowShooterProjectileUsesItsOriginalOffsetCollisionBox()
    {
        PrepareSnowShooter();
        SnowShooterShot shot=engine.Entities.Create<SnowShooterShot>(new{Origin=new Vector(100,116)});
        shot.Spawn();shot.CreateResources();shot.NotifySpawn();shot.PostSpawn();
        Assert.Equal(100,shot.Hitbox.Center.Y.Floor());
        Assert.Equal(10,shot.Hitbox.Width.Floor());Assert.Equal(10,shot.Hitbox.Height.Floor());
    }
    [Fact]
    public void SnowShooterProjectileExpiresBeforeMovementOnItsSixtyFourthUpdate()
    {
        PrepareSnowShooter();engine.Player.Origin=(1000,1000);
        SnowShooterShot shot=engine.Entities.Create<SnowShooterShot>(new{Origin=new Vector(100,100),Velocity=new Vector(2,0)});
        shot.Spawn();shot.CreateResources();shot.NotifySpawn();shot.PostSpawn();
        for(int i=0;i<64;i++)TickSnowShooter(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(226,shot.Origin.X.Floor());
    }

    [Fact]
    public void SnowShooterRespawnRestoresPlacementBeforeInitializingItsAimOrigin()
    {
        var body=PrepareSnowShooter();body.Origin=(300,180);body.Kill();body.Spawn();
        body.NotifySpawn();body.PostSpawn();
        Assert.Equal(new Vector(100,100),body.Origin);Assert.Equal(body.Origin,body.OriginalControl.Origin);
    }

    [Fact]
    public void SnowShooterLaunchCueBelongsToProjectileInitializationAndDoesNotRepeat()
    {
        var body=PrepareSnowShooter();var cues=new List<XSharp.Engine.Sound.NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        for(int i=0;i<68;i++)TickSnowShooter(body);
        Assert.DoesNotContain(cues,c=>c.Command==0x34);
        var shot=engine.Entities.OfType<SnowShooterShot>().Single();
        shot.CreateResources();shot.NotifySpawn();shot.PostSpawn();
        for(int i=0;i<3;i++)TickSnowShooter(shot);
        Assert.Single(cues,c=>c.Command==0x34);
    }
    [Fact]
    public void AFullNativeProjectilePoolSuppressesTheShotAndReuseRetainsItsFractions()
    {
        var body=PrepareSnowShooter();engine.UseOriginalObjectSlots=true;
        var pool=SnesObjectPoolController.GetOrCreate(engine,0x1428,64,8).Pool;
        for(int i=0;i<8;i++)Assert.True(pool.TryAllocate(10000+i,out _));
        ushort seed=engine.RNG.Value;
        for(int i=0;i<68;i++)TickSnowShooter(body);
        Assert.Empty(engine.Entities.OfType<SnowShooterShot>());Assert.Equal((byte)90,body.OriginalControl.Counter);
        Assert.Equal(seed,engine.RNG.Value);
        pool.Release(10000,(0.5,0.75));body.OriginalControl.StartWindup();
        for(int i=0;i<48;i++)TickSnowShooter(body);
        var shot=Assert.Single(engine.Entities.OfType<SnowShooterShot>());
        shot.CreateResources();shot.NotifySpawn();shot.PostSpawn();
        Assert.Equal((ushort)0x1428,shot.NativeSlot.Address);Assert.Equal(new Vector(100.5,116.75),shot.Origin);
        Assert.Equal(new Vector(4,0),shot.OriginalControl.Velocity);
    }
}
