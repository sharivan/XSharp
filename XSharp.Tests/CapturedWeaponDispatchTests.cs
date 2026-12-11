using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine;
using System.Reflection;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public sealed class WeaponCaptor:Entity,ICapturedPlayerWeaponReceiver
    {
        public int Requests;
        public bool Consume;
        public void Prepare()=>Alive=true;
        protected override Box GetHitbox()=>Box.EMPTY_BOX;
        public bool ReceiveCapturedWeapon(Player player,Weapon weapon){Requests++;return Consume;}
    }
    public sealed class CapturedShot:Weapon
    {
        public void Prepare(Player player){Alive=true;Shooter=player;Damage=3;}
        public void Step()=>PreThink();
    }
    private WeaponCaptor WeaponOwner(bool consume)
    {
        WeaponCaptor captor=engine.Entities.Create<WeaponCaptor>();captor.Prepare();captor.Consume=consume;return captor;
    }
    private CapturedShot CaptureShot(Player player)
    {
        // This device-free dispatch fixture never renders or plays this probe.
        var actions=(Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(engine)!;
        foreach(var type in new[]{typeof(Weapon),typeof(CapturedShot)})actions[type.AssemblyQualifiedName!]=new(type){Called=true};
        CapturedShot shot=engine.Entities.Create<CapturedShot>();shot.Prepare(player);return shot;
    }
    [Theory]
    [InlineData(true)] [InlineData(false)]
    public void NewCapturedWeaponIsOfferedOnceAndOnlyAnAcceptedRequestIsConsumed(bool consume)
    {
        var player=CapturePlayer();var owner=WeaponOwner(consume);Assert.True(player.TryCapture(owner));
        var shot=CaptureShot(player);shot.Step();shot.Step();
        Assert.Equal(1,owner.Requests);Assert.Equal(consume,shot.MarkedToRemove);
    }
    [Fact]
    public void CaptureDoesNotRedirectAWeaponThatWasAlreadyRunningOutsideTheCaptor()
    {
        var player=CapturePlayer();var owner=WeaponOwner(true);var shot=CaptureShot(player);shot.Step();
        Assert.True(player.TryCapture(owner));shot.Step();
        Assert.Equal(0,owner.Requests);Assert.False(shot.MarkedToRemove);
    }
    [Fact]
    public void CaptorDoesNotReceiveAnotherPlayersNewWeapon()
    {
        var player=CapturePlayer();var other=CapturePlayer();var owner=WeaponOwner(true);
        Assert.True(player.TryCapture(owner));var shot=CaptureShot(other);shot.Step();
        Assert.Equal(0,owner.Requests);Assert.False(shot.MarkedToRemove);
    }
}
