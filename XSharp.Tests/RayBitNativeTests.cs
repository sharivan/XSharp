using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.RayBit;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
namespace XSharp.Tests;
public partial class CommonEnemyIntegrationTests
{
    private RayBit PrepareNativeRayBit()
    {
        PrepareArmorContent();
        var channel=new Mock<XSharp.Engine.Sound.SoundChannel>(1f);
        channel.Protected().Setup<XSharp.Engine.Sound.ISoundStream>("CreateSoundStream").Returns(new Mock<XSharp.Engine.Sound.ISoundStream>().Object);
        Set("soundChannels",Enumerable.Repeat(channel.Object,8).ToList());
        Set("precachedSounds",new List<XSharp.Engine.Sound.PrecachedSound>{new("Armadillo Laser","fixture")});
        Set("precachedSoundsByName",new Dictionary<string,int>{{"Armadillo Laser",0}});
        var actions=Get<Dictionary<string,PrecacheAction>>("precacheActions");
        foreach(var t in new[]{typeof(RayBit),typeof(RayBitShot),typeof(SnesObjectPoolController)})actions[t.AssemblyQualifiedName!]=new PrecacheAction(t){Called=true};
        var sheet=new MemorySheet();
        foreach(string name in new[]{"Idle","PreJumping","Jumping","Falling","Shooting","Shot"})
        {
            var seq=sheet.AddFrameSquence(name);
            for(int i=0;i<12;i++)seq.AddFrame(new Box(0,0,8,8),new Box(-4,-4,8,8));
        }
        var sheets=Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string,int>>("spriteSheetsByName")["RayBit"]=sheets.Count;sheets.Add(sheet);
        Get<Dictionary<string,int>>("precachedPalettesByName")["rayBitPalette"]=0;
        engine.Camera.SetOrigin((128,128),false);Target().Origin=(200,100);
        RayBit body=engine.Entities.Create<RayBit>(new{Origin=new Vector(100,100)});
        body.Spawn();body.NotifySpawn();body.PostSpawn();
        return body;
    }
    private void TickRayBitActor(Sprite actor)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
        actor.PreThink();actor.DoFrame();actor.PostThink();
    }
    [Fact]
    public void RayBitWaitsForTheNativePrejumpMarkerBeforeItsFirstMove()
    {
        var body=PrepareNativeRayBit();
        for(int i=0;i<26;i++)TickRayBitActor(body);
        Assert.Equal(new Vector(100,100),body.Origin);
        TickRayBitActor(body);
        Assert.Equal(new Vector(101.5,96.25),body.Origin);
    }
    [Theory]
    [InlineData(true)] [InlineData(false)]
    public void RayBitLaserUsesItsOwnFramesAndArmsOnceAtTheNativeOffset(bool right)
    {
        PrepareNativeRayBit();engine.Player.Origin=(1000,1000);
        var cues=new List<XSharp.Engine.Sound.NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        RayBitShot shot=engine.Entities.Create<RayBitShot>(new{Origin=new Vector(100,100),Direction=right?Direction.RIGHT:Direction.LEFT});
        shot.Spawn();shot.NotifySpawn();shot.PostSpawn();
        Assert.Equal(6,shot.CurrentAnimation.CurrentFrame);Assert.Equal(0,shot.ContactDamage);
        for(int i=0;i<10;i++)TickRayBitActor(shot);
        Assert.Equal(new Vector(100,100),shot.Origin);Assert.Empty(cues);
        TickRayBitActor(shot);
        Assert.Equal(new Vector(right?118:82,80),shot.Origin);
        Assert.Equal(10,shot.CurrentAnimation.CurrentFrame);Assert.Equal(0,shot.ContactDamage);
        TickRayBitActor(shot);Assert.Equal(2,shot.ContactDamage);
        Assert.Equal(new Vector(right?120.25:79.75,80),shot.Origin);
        Assert.Single(cues,c=>c.Command==0x33);
    }
    [Fact]
    public void RayBitFullProjectilePoolSkipsEmissionWithoutRepeatingOrConsumingRng()
    {
        var body=PrepareNativeRayBit();engine.UseOriginalObjectSlots=true;
        var pool=SnesObjectPoolController.GetOrCreate(engine,0x1428,64,8).Pool;
        for(int i=0;i<8;i++)Assert.True(pool.TryAllocate(10000+i,out _));
        ushort seed=engine.RNG.Value;body.State=RayBitState.SHOOTING;
        for(int i=0;i<23;i++)TickRayBitActor(body);
        Assert.Empty(engine.Entities.OfType<RayBitShot>());Assert.Equal(seed,engine.RNG.Value);
        Assert.Equal((byte)2,body.OriginalControl.Phase);
    }
    [Fact]
    public void RayBitRespawnReinitializesAtItsRestoredPlacementAndAllBodyStatesHaveImages()
    {
        var body=PrepareNativeRayBit();body.Origin=(300,180);body.Kill();body.Spawn();body.NotifySpawn();body.PostSpawn();
        Assert.Equal(new Vector(100,100),body.Origin);Assert.Equal(body.Origin,body.OriginalControl.Origin);
        foreach(string name in new[]{"Idle","PreJumping","Jumping","Falling","Shooting"})Assert.True(body.GetAnimationIndexByName(name)>=0);
        Assert.Equal(unchecked((int)0xFF982840),RayBit.RAYBIT_PALETTE[4].ToBgra());
    }
    [Fact]
    public void RayBitRecycledProjectileSlotsRetainFractionsBeforeNativeMuzzleInitialization()
    {
        var body=PrepareNativeRayBit();engine.UseOriginalObjectSlots=true;
        var pool=SnesObjectPoolController.GetOrCreate(engine,0x1428,64,8).Pool;
        Assert.True(pool.TryAllocate(10000,out _));pool.Release(10000,(0.5,0.75));
        body.State=RayBitState.SHOOTING;TickRayBitActor(body);
        var shot=Assert.Single(engine.Entities.OfType<RayBitShot>());
        shot.NotifySpawn();shot.PostSpawn();
        Assert.Equal((ushort)0x1428,shot.NativeSlot.Address);
        Assert.Equal(new Vector(100.5,100.75),shot.Origin);
        Assert.Equal(shot.Origin,shot.OriginalControl.Origin);
    }
}
