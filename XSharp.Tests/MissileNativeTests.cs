using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Enemies.Common;
using Missile = XSharp.Enemies.X1.Missile;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void MissileIsAnInvisibleStationaryMapReceiverWithoutContactDamage()
    {
        Prepare(typeof(XSharp.Enemies.X1.Missile)); Target();
        var receiver = Spawn(typeof(XSharp.Enemies.X1.Missile));
        Assert.False(receiver.Visible);
        Assert.Equal(0, receiver.ContactDamage.Floor());
        Assert.Equal(32, receiver.Health.Floor());
        var origin = receiver.Origin;
        for (int i = 0; i < 80; i++) { receiver.PreThink(); receiver.DoFrame(); receiver.PostThink(); }
        Assert.Equal(origin, receiver.Origin);
        Assert.Equal(Vector.NULL_VECTOR, receiver.Velocity);
    }

    [Theory]
    [InlineData(0,848,1632,6,52,32)] [InlineData(1,848,1376,6,52,32)]
    [InlineData(2,848,1120,7,52,32)] [InlineData(3,904,1120,1,12,32)]
    [InlineData(4,3312,928,22,116,32)] [InlineData(5,3792,552,4,52,24)]
    public void MissileImportTranslatesItsNativeSelectorWithoutMovingTheProximityActivationPoint(int kind,int x,int y,int strips,int halfWidth,int halfHeight)
    {
        Prepare(typeof(Missile));var placement=new Vector(800,1120);
        var receiver=(Missile)ContentEnemyRegistration.Create(engine,Missile.Data,(ushort)kind,placement);
        Assert.Equal(placement,receiver.Origin);Assert.Equal(placement,receiver.ProximitySpawnOrigin);Assert.Equal((ushort)0,receiver.Subtype);
        receiver.Spawn();receiver.CreateResources();receiver.NotifySpawn();receiver.PostSpawn();
        Assert.Equal(new Vector(x,y),receiver.Origin);Assert.Equal(placement,receiver.ProximitySpawnOrigin);
        Assert.Equal(strips,receiver.DestructionStrips);Assert.Equal(new Box(-halfWidth,-halfHeight,halfWidth*2,halfHeight*2),receiver.DamageBounds);
        Assert.False(Missile.Data.HasSpriteBody);Assert.False(receiver.Respawnable);Assert.False(receiver.Visible);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void NativeMissileDamageThenStripsUseRowThreeTwoCuesAndFourRngDrawsEvenWhenSmallSlotsAreFull(bool full)
    {
        Prepare(typeof(Missile));Target();PrepareMissileDestruction();
        engine.UseOriginalObjectSlots=full;
        if(full)for(int i=0;i<31;i++)Assert.NotNull(engine.CreateExplosionEffect((100,100),ExplosionEffectSound.NONE,OriginalGame.X1));
        var receiver=(Missile)Spawn(typeof(Missile));var probe=new MissileDamageProbe();
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(probe,true);
        var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;int random=0;engine.RNG.Advanced+=(_,_)=>random++;
        for(int hit=0;hit<32;hit++)probe.Hurt(receiver,1);
        Assert.Equal(0,receiver.Health.Floor());Assert.Equal(2,receiver.OriginalControl.Phase);Assert.False(receiver.MarkedToRemove);
        for(int i=0;i<37;i++)StepMissile(receiver);
        Assert.True(receiver.MarkedToRemove);Assert.False(receiver.Respawnable);Assert.Equal(6,receiver.OriginalControl.RemovedStrips);
        Assert.Equal(24,random);Assert.Equal(12,cues.Count(c=>c.Command==0x23));
        Assert.Equal(full?31:12,engine.Entities.OfType<ExplosionEffect>().Count());
        Assert.Equal(56,engine.World.ForegroundLayout.GetMapFrom(new Vector(52,68)+Consts.WORLD_OFFSET).ID);
        Assert.Equal(57,engine.World.ForegroundLayout.GetMapFrom(new Vector(68,68)+Consts.WORLD_OFFSET).ID);
        Assert.Single(engine.Entities,e=>e is ICameraShakeSource);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    private void PrepareMissileDestruction()
    {
        Floor();
        var layout=engine.World.ForegroundLayout;while(layout.GetMapByID(61)==null)layout.AddMap();
        if(!Get<Dictionary<string,int>>("spriteSheetsByName").ContainsKey("Explosion"))
        {
            var sheet=new MemorySheet();sheet.AddFrameSquence("Explosion").AddFrame(new Box(0,0,8,8),new Box(-4,-4,8,8));
            var sheets=Get<List<SpriteSheet>>("spriteSheets");Get<Dictionary<string,int>>("spriteSheetsByName")["Explosion"]=sheets.Count;sheets.Add(sheet);
        }
    }
    private void StepMissile(Missile receiver)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
        receiver.PreThink();receiver.DoFrame();receiver.PostThink();
    }
    private sealed class MissileDamageProbe:Sprite,INativeWeaponAttack
    {
        public OriginalGame WeaponGame=>OriginalGame.X1;
        public byte NativeWeaponIndex=>0;
    }
}
