using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareFrostShield()
    {
        var player=PrepareNativeChargeHost();player.Origin=(100,100);
        var flags=BindingFlags.Instance|BindingFlags.NonPublic;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("fang",new LevelDefinition("test",()=>new MemoryStream())));
        var sheets=(List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets",flags)!.GetValue(engine)!;
        var names=(Dictionary<string,int>)typeof(BaseEngine).GetField("spriteSheetsByName",flags)!.GetValue(engine)!;
        foreach(var (name,count) in new[]{(BaseEngine.FrostShieldSheet,63)})
        {
            var sheet=new Sheet();var sequence=sheet.AddFrameSquence("Original");
            for(int i=0;i<count;i++)sequence.AddFrame(new Box(0,0,32,32),Box.EMPTY_BOX,1,i==0);
            names[name]=sheets.Count;sheets.Add(sheet);
        }
        var actions=(Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",flags)!.GetValue(engine)!;
        actions[typeof(X3FrostShieldWeapon).AssemblyQualifiedName!]=new PrecacheAction(typeof(X3FrostShieldWeapon)){Called=true};
        engine.RegisterSpecialWeapon(new("frost_shield","Frost Shield",7168,256)
        {SourceGame=OriginalGame.X3,ChargeGame=OriginalGame.X3,ChargedShotCost=768,MinimumShotEnergy=256,EnergyUnitsPerPoint=256,NativeEnergyCosts=true},
            new(p=>Fire(p,false)){ChargedFire=p=>Fire(p,true)});
        engine.TryUnlockWeapon("frost_shield");engine.TrySelectWeapon("frost_shield");
        return player;
        bool Fire(Player p,bool charged)=>(bool)typeof(BaseEngine).GetMethod("FireFrostShield",flags)!.Invoke(engine,[p,charged])!;
    }
    private X3FrostShieldWeapon[] FrostShots()=>engine.Entities.OfType<X3FrostShieldWeapon>().Where(w=>!w.MarkedToRemove&&(w.Alive||w.Spawning)).ToArray();
    [Fact]
    public void AttachedFrostShieldFollowsLatePlayerMotionExactlyOnce()
    {
        var player = PrepareFrostShield();
        player.Origin = (100.875, 100.75);
        player.Fall();
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var shot = Assert.Single(FrostShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        var initial = shot.Origin;
        var initialImage = shot.CurrentAnimation.CurrentFrame;
        var before = player.Origin.RoundToFloor();
        player.Velocity = (0, 4);
        player.Tick(Keys.NONE);
        var delta = player.RequestedPhysicsOrigin.RoundToFloor() - before;
        Assert.True(delta.Y >= 4);
        var move = typeof(X3FrostShieldWeapon).GetMethod("DoPhysics",
            BindingFlags.NonPublic | BindingFlags.Instance, null, Type.EmptyTypes, null)!;
        move.Invoke(shot, null);
        Assert.Equal(initial + delta, shot.Origin);
        move.Invoke(shot, null);
        Assert.Equal(initial + delta, shot.Origin);
        Assert.Equal(initialImage, shot.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(false, 8)]
    [InlineData(true, 1)]
    public void FrostShieldLosesItsGunOnFirstFallUpdateAfterAirDash(bool steering, int recovery)
    {
        var player = PrepareFrostShield();
        player.Origin = (100, 100);
        player.Fall();
        player.RestoreArmorAirDash(new(ArmorAirDashPhase.Dash, true, true, 16, 0,
            Vector.NULL_VECTOR, Vector.NULL_VECTOR, OriginalGame.X3));
        bool previous = false;
        // $54 counts through zero, then underflows into $56 on tick 17.
        for (int i = 0; i < 17; i++)
        {
            player.Tick(Keys.DASH);
            Assert.Equal(i == 0 ? 57 : i < 3 ? 58 : 59, player.FrostShieldGunPose(ref previous));
        }
        for (int i = 0; i < recovery; i++)
        {
            player.Tick(steering ? Keys.RIGHT : Keys.NONE);
            Assert.Equal(57, player.FrostShieldGunPose(ref previous));
        }
        Assert.False(player.RecoveringAirDash);
        player.Tick(Keys.NONE);
        var pose = player.FrostShieldGunPose(ref previous);
        Assert.Equal(27, pose);
        Assert.False(X3BusterControl.TryGunOrigin(player.Origin, pose, true, out _));
    }

    [Theory]
    [InlineData(false, 0x0D, 6912)]
    [InlineData(true, 0x16, 6400)]
    public void FrostShieldLimitsOrdinaryPairsAndExclusiveChargedShotsWithoutExtraDebit(bool charged, int actor, int remaining)
    {
        var player = PrepareFrostShield();
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var shot = Assert.Single(FrostShots());
        Assert.Equal(remaining, engine.GetWeaponEnergy("frost_shield"));
        if (!charged)
        {
            Assert.True(engine.TryFireSelectedWeapon(player, false));
            Assert.Equal(2, FrostShots().Length);
            remaining -= 256;
        }
        Assert.False(engine.TryFireSelectedWeapon(player, false));
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(actor, shot.NativeWeaponIndex);
        Assert.Equal(5, shot.BaseDamage.Floor());
        Assert.Equal(OriginalGame.X3, shot.WeaponGame);
        Assert.Equal("frost_shield", shot.InventoryFamily);
        Assert.Equal(remaining, engine.GetWeaponEnergy("frost_shield"));
        Assert.Equal(charged, shot.HoldsFiringPose(player));
        Assert.False(engine.TryFireSelectedWeapon(player, true));
        Assert.Equal(remaining, engine.GetWeaponEnergy("frost_shield"));
    }
}
