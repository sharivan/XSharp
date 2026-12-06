using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public sealed class WeaponPolicyProbeShot : Weapon
    {
        public string Family { get; set; } = "buster";
        public bool Melee { get; set; }
        public override bool BlocksWeaponSwitch => !Melee;
        public override WeaponAttackIdentity AttackIdentity => new(Family);
        internal void Prepare(Player owner) { Shooter = owner; Alive = true; Visible = true; }
        protected override void OnCreate() { }
        protected override void OnDeath() { }
    }
    private Probe PrepareWeaponPolicy()
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("policy", new LevelDefinition("fixture", () => new MemoryStream())));
        var player = CapturePlayer(); Set("player",engine.Entities.GetReferenceTo<Player>(player));
        var actions=(Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(engine)!;
        actions[typeof(WeaponPolicyProbeShot).AssemblyQualifiedName!]=new PrecacheAction(typeof(WeaponPolicyProbeShot)){Called=true};
        foreach(string id in new[]{"speed_burner","crystal_hunter","spin_wheel"})
        { engine.RegisterSpecialWeapon(new(id,id,28,1),_=>true); engine.TryUnlockWeapon(id); }
        engine.PauseMenu=PauseMenuProfile.X2; return player;
    }
    private WeaponPolicyProbeShot PolicyProjectile(Player player,string family="buster",bool melee=false)
    {
        var shot=engine.Entities.Create<WeaponPolicyProbeShot>().Target;shot.Family=family;shot.Melee=melee;shot.Prepare(player);return shot;
    }
    [Fact] public void ShouldersFollowNativeMenuOrderSkipLockedSlotsAndWrap()
    {
        PrepareWeaponPolicy();
        engine.CycleSpecialWeapon(1);Assert.Equal("crystal_hunter",engine.SelectedSpecialWeapon.Id);
        engine.CycleSpecialWeapon(1);Assert.Equal("spin_wheel",engine.SelectedSpecialWeapon.Id);
        engine.CycleSpecialWeapon(1);Assert.Equal("speed_burner",engine.SelectedSpecialWeapon.Id);
        engine.CycleSpecialWeapon(1);Assert.Null(engine.SelectedSpecialWeapon);
        engine.CycleSpecialWeapon(-1);Assert.Equal("speed_burner",engine.SelectedSpecialWeapon.Id);
        engine.RegisterSpecialWeapon(new("alternate","Alternate",28,1),_=>true);engine.TryUnlockWeapon("alternate");
        engine.BindNativePauseMenuWeapon(1,"alternate");engine.TrySelectWeapon(null!);
        engine.CycleSpecialWeapon(1);Assert.Equal("alternate",engine.SelectedSpecialWeapon.Id);
    }
    [Fact] public void DefaultShoulderGateIncludesBusterAndChordButMenuSelectionRemovesShots()
    {
        var player=PrepareWeaponPolicy();var shot=PolicyProjectile(player);
        engine.CycleSpecialWeapon(1);Assert.Null(engine.SelectedSpecialWeapon);
        Assert.False(engine.TrySelectWeaponFromShoulder("spin_wheel"));Assert.True(shot.Alive);
        Assert.True(engine.TrySelectWeapon("spin_wheel"));Assert.True(shot.MarkedToRemove);Assert.False(shot.Visible);
        var wheel=PolicyProjectile(player,"spin_wheel");Assert.False(engine.TrySelectWeaponFromShoulder(null!));
        engine.TrySelectWeapon(null!);Assert.True(wheel.MarkedToRemove);Assert.False(wheel.Visible);
    }
    [Fact] public void MultipleFamiliesAreOptInAndTheirLimitIncludesBuster()
    {
        var player=PrepareWeaponPolicy();var buster=PolicyProjectile(player);
        Assert.False(engine.CanEmitPlayerWeaponFamily(player,"spin_wheel"));
        engine.AllowSimultaneousWeaponFamilies=true;engine.MaximumActiveWeaponFamilies=2;
        engine.CycleSpecialWeapon(1);Assert.Equal("crystal_hunter",engine.SelectedSpecialWeapon.Id);Assert.True(buster.Alive);
        var crystal=PolicyProjectile(player,"crystal_hunter");Assert.True(engine.CanEmitPlayerWeaponFamily(player,"buster"));
        Assert.False(engine.CanEmitPlayerWeaponFamily(player,"spin_wheel"));
        engine.TrySelectWeapon("spin_wheel");Assert.False(engine.TryFireSelectedWeapon(player));Assert.Equal(28,engine.GetWeaponEnergy("spin_wheel"));
        crystal.Kill();Assert.True(engine.TryFireSelectedWeapon(player));
        engine.MaximumActiveWeaponFamilies=1;Assert.False(engine.CanEmitPlayerWeaponFamily(player,"speed_burner"));
    }
    [Fact] public void EnemyWeaponsAndMeleeDoNotBlockTheNativeSaberCancel()
    {
        var player=PrepareWeaponPolicy();var other=CapturePlayer();PolicyProjectile(other);
        PolicyProjectile(player,"z_saber",melee:true);engine.CycleSpecialWeapon(1);
        Assert.Equal("crystal_hunter",engine.SelectedSpecialWeapon.Id);
    }
    [Fact] public void RegisteredCustomShotsUseInventoryFamilyAndConsoleValuesAreLive()
    {
        var player=PrepareWeaponPolicy();engine.RegisterSpecialWeapon(new("custom","Custom",10,1),p=>{PolicyProjectile(p,"custom-child-type");return true;});
        engine.TryUnlockWeapon("custom");engine.TrySelectWeapon("custom");Assert.True(engine.TryFireSelectedWeapon(player));
        Assert.True(engine.CanEmitPlayerWeaponFamily(player,"custom"));Assert.False(engine.CanEmitPlayerWeaponFamily(player,"buster"));
        engine.Console.ExecuteRecorded("sv_weapon_multi 1");engine.Console.ExecuteRecorded("sv_weapon_max_active_families 3");
        Assert.True(engine.AllowSimultaneousWeaponFamilies);Assert.Equal(3,engine.MaximumActiveWeaponFamilies);
    }
}
