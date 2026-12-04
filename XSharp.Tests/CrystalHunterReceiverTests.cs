using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void NativeIncompatibleReceiverRejectsDamageAndCaptureInsideTheSharedDamageCallback()
    {
        var channel=new Mock<XSharp.Engine.Sound.SoundChannel>(1f);
        channel.Protected().Setup<XSharp.Engine.Sound.ISoundStream>("CreateSoundStream").Returns(new Mock<XSharp.Engine.Sound.ISoundStream>().Object);
        Set("soundChannels",Enumerable.Repeat(channel.Object,8).ToList());
        Set("precachedSounds",new List<XSharp.Engine.Sound.PrecachedSound>{new("Enemy Helmet Hit","fixture")});
        Set("precachedSoundsByName",new Dictionary<string,int>{["Enemy Helmet Hit"]=0});
        var enemy=new CrystalReflectionReceiver();enemy.Health=32;
        var weapon=new X2CrystalHunterWeapon{Damage=1};
        var control=(X2CrystalHunterControl)typeof(X2CrystalHunterWeapon).GetField("control",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(weapon)!;
        control.Begin((100,100),true);
        FixedSingle damage=1;
        Assert.False(enemy.Receive(weapon,ref damage));Assert.Equal(FixedSingle.ZERO,damage);
        Assert.Equal(32,enemy.Health.Floor());Assert.False(enemy.IsCrystallized);
        Assert.Equal(CrystalHunterPhase.Flight,control.Phase);Assert.Equal(-832,control.Snapshot.Vx);
        Assert.Equal((byte)30,control.Snapshot.ReflectionCooldown);Assert.False(control.Solid);
    }
    private sealed class CrystalReflectionReceiver : Enemy
    {
        public override bool ReflectCrystalHunter=>true;
        public bool Receive(Sprite attacker,ref FixedSingle damage)=>base.OnTakeDamage(attacker,ref damage);
        protected override Box GetHitbox()=>Box.EMPTY_BOX;
    }
    [Fact]
    public void IgnoredContactDoesNotBypassTheReceiversAdmissionGateToReflectTheShot()
    {
        var enemy=new CrystalReflectionReceiver{Health=32,HitResponse=HitResponse.IGNORE};
        var weapon=new X2CrystalHunterWeapon{Damage=1};
        var control=(X2CrystalHunterControl)typeof(X2CrystalHunterWeapon).GetField("control",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(weapon)!;
        control.Begin((100,100),true);FixedSingle damage=1;
        Assert.False(enemy.Receive(weapon,ref damage));Assert.Equal(32,enemy.Health.Floor());
        Assert.Equal(832,control.Snapshot.Vx);Assert.Equal((byte)0,control.Snapshot.ReflectionCooldown);
    }
}
