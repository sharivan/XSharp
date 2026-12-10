using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Flammingle PrepareNativeFlammingle(Vector target)
    {
        PrepareArmorContent();
        foreach(var type in new[]{typeof(Flammingle),typeof(FlammingleShot),typeof(SnesObjectPoolController)})
            Get<Dictionary<string,PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!]=new PrecacheAction(type){Called=true};
        var sheet=new MemorySheet();
        foreach(string name in new[]{"Idle","Attacking","Turning","Reaction","Shot"})
        {
            var sequence=sheet.AddFrameSquence(name);
            for(int i=0;i<23;i++)sequence.AddFrame(new Box(0,0,8,8),new Box(-4,-4,8,8));
        }
        var sheets=Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string,int>>("spriteSheetsByName")["Flammingle"]=sheets.Count;sheets.Add(sheet);
        Get<Dictionary<string,int>>("precachedPalettesByName")["flamminglePalette"]=0;
        engine.Camera.SetOrigin((128,128),false);Target().Origin=target;
        Flammingle body=engine.Entities.Create<Flammingle>(new{Origin=new Vector(100,100)});
        body.Spawn();body.NotifySpawn();body.PostSpawn();return body;
    }
    private void TickFlammingle(Flammingle body)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
        body.PreThink();body.DoFrame();body.PostThink();
    }
    [Fact]
    public void FlammingleWaitsForTheNative120TickCounterBeforeRequestingAnAttack()
    {
        var body=PrepareNativeFlammingle((20,100));
        for(int i=0;i<120;i++)
        {
            TickFlammingle(body);
            Assert.Equal(FlammingleState.IDLE,body.State);
        }
    }
    private sealed class FlammingleGeometryWeapon : XSharp.Engine.Entities.Weapons.Weapon
    {
        protected override Box GetHitbox()=>((0,0),(-1,-1),(1,1));
    }
    [Fact]
    public void FlammingleHeadAndBaseDoNotTurnTheirEmptyBroadBoundIntoAWeaponReceiver()
    {
        var body=PrepareNativeFlammingle((500,100));body.State=FlammingleState.ATTACKING;
        for(int i=0;i<80 && (body.OriginalControl.Animation.Flags&0x3F)!=4;i++)TickFlammingle(body);
        Assert.Equal(4,body.OriginalControl.Animation.Flags&0x3F);
        var weapon=new FlammingleGeometryWeapon{Damage=1,Origin=body.Origin+(-20,20)};
        Assert.True(body.Hitbox.IsOverlaping(weapon.Hitbox));
        Assert.False(body.IntersectsHitboxes(weapon));Assert.False(weapon.CanHit(body));
        var touching=typeof(Entity).GetMethod("CheckTouching",BindingFlags.Instance|BindingFlags.NonPublic)!;
        Assert.False((bool)touching.Invoke(weapon,[body])!);
        weapon.Origin=body.Origin+(-17,1);
        Assert.True(body.IntersectsHitboxes(weapon));Assert.True(weapon.CanHit(body));
        Assert.True((bool)touching.Invoke(weapon,[body])!);
        Assert.Equal(2,body.HitboxPartCount);
    }
    [Fact]
    public void FlammingleRespawnRestoresTheNativeIdleScriptRatherThanTheLastAttackPose()
    {
        var body=PrepareNativeFlammingle((500,100));body.State=FlammingleState.ATTACKING;
        for(int i=0;i<20;i++)TickFlammingle(body);
        body.Kill();body.Spawn();body.NotifySpawn();body.PostSpawn();
        Assert.Equal(FlammingleState.IDLE,body.State);Assert.Equal(3,body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(100,100),body.Origin);Assert.Equal(8,body.Health);Assert.Equal(0,body.GetGravity());
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void FlammingleEmissionRetainsNativeSlotFractionsWithoutConsumingRng(bool full)
    {
        var body=PrepareNativeFlammingle((500,100));engine.UseOriginalObjectSlots=true;
        var pool=SnesObjectPoolController.GetOrCreate(engine,0x1428,64,8).Pool;
        Assert.True(pool.TryAllocate(10000,out _));pool.Release(10000,(.5,.75));
        if(full)for(int i=0;i<8;i++)Assert.True(pool.TryAllocate(10000+i,out _));
        ushort seed=engine.RNG.Value;body.State=FlammingleState.ATTACKING;
        for(int i=0;i<38;i++)TickFlammingle(body);
        Assert.Equal(seed,engine.RNG.Value);
        if(full)Assert.Empty(engine.Entities.OfType<FlammingleShot>());
        else
        {
            var shot=Assert.Single(engine.Entities.OfType<FlammingleShot>());
            shot.NotifySpawn();shot.PostSpawn();
            Assert.Equal((ushort)0x1428,shot.NativeSlot.Address);
            Assert.Equal(new Vector(84.5,84.75),shot.Origin);
            Assert.Equal(4,shot.Health);Assert.False(shot.Invincible);Assert.True(shot.AcceptShots);
        }
    }
}
