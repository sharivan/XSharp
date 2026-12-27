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
    private void PrepareWeaponReflectionAudio()
    {
        var channel=new Mock<XSharp.Engine.Sound.SoundChannel>(1f);
        channel.Protected().Setup<XSharp.Engine.Sound.ISoundStream>("CreateSoundStream").Returns(new Mock<XSharp.Engine.Sound.ISoundStream>().Object);
        Set("soundChannels",Enumerable.Repeat(channel.Object,8).ToList());
        Set("precachedSounds",new List<XSharp.Engine.Sound.PrecachedSound>{new("Enemy Helmet Hit","fixture")});
        Set("precachedSoundsByName",new Dictionary<string,int>{["Enemy Helmet Hit"]=0});
    }

    [Theory]
    [InlineData(false,1)]
    [InlineData(false,32)]
    [InlineData(true,1)]
    [InlineData(true,32)]
    public void IncompatibleReceiverRejectsDamageAndCaptureInsideTheSharedDamageCallback(bool explicitlyReviewed,int health)
    {
        PrepareWeaponReflectionAudio();
        var enemy=new CrystalReflectionReceiver{ExplicitlyReviewed=explicitlyReviewed};enemy.Health=health;
        var weapon=new X2CrystalHunterWeapon{Damage=1};
        var control=(X2CrystalHunterControl)typeof(X2CrystalHunterWeapon).GetField("control",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(weapon)!;
        control.Begin((100,100),true);
        FixedSingle damage=1;
        Assert.False(enemy.Receive(weapon,ref damage));Assert.Equal(FixedSingle.ZERO,damage);
        Assert.Equal(health,enemy.Health.Floor());Assert.False(enemy.IsCrystallized);
        Assert.Equal(CrystalHunterPhase.Flight,control.Phase);Assert.Equal(-832,control.Snapshot.Vx);
        Assert.Equal((byte)30,control.Snapshot.ReflectionCooldown);Assert.False(control.Solid);
    }
    private sealed class CrystalReflectionReceiver : Enemy
    {
        public bool ExplicitlyReviewed { get; set; }=true;
        public override bool ReflectCrystalHunter=>ExplicitlyReviewed;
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
    [Fact]
    public void ExplicitDamageOnlyWeaknessPassesTheReceiverGateWithoutOptingIntoCapture()
    {
        var enemy=new CrystalDamageOnlyReceiver{Health=32};
        // A nonrunning controller isolates the receiver admission from projectile lifecycle/sound effects.
        var weapon=new X2CrystalHunterWeapon{Damage=1};FixedSingle damage=1;
        Assert.True(enemy.Receive(weapon,ref damage));Assert.Equal(1,damage.Floor());
        Assert.False(enemy.CanBeCrystallized);Assert.False(enemy.IsCrystallized);
    }
    private sealed class CrystalDamageOnlyReceiver : Enemy
    {
        public override bool TakesCrystalHunterDamageWithoutCapture=>true;
        public bool Receive(Sprite attacker,ref FixedSingle damage)=>base.OnTakeDamage(attacker,ref damage);
        protected override Box GetHitbox()=>Box.EMPTY_BOX;
    }
}
