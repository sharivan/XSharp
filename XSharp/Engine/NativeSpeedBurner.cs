using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string SpeedBurnerWeaponId="speed_burner";
    internal const string SpeedBurnerSheet="X2 Speed Burner",SpeedBurnerAuraSheet="X2 Speed Burner Aura";
    private void PrepareNativeSpeedBurner()
    {
        if(specialWeapons.ContainsKey(SpeedBurnerWeaponId)||!AssetExistsForPrecache("Weapons/X2/SpeedBurnerX2.json"))return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset("Profiles/X2/speed-burner.json"),new SpecialWeaponController(
            player=>FireSpeedBurner(player,false),engine=>engine.PrecacheEntityAssets<X2SpeedBurnerWeapon>())
        {ChargedFire=player=>FireSpeedBurner(player,true)});
    }
    internal void PrecacheSpeedBurnerArt()
    {
        CapsuleAtlasPresentation.Precache(this,"SpeedBurnerX2",SpeedBurnerSheet,0x25,17,game:"X2",category:"Weapons");
        CapsuleAtlasPresentation.Precache(this,"SpeedBurnerAuraX2",SpeedBurnerAuraSheet,0x26,3,game:"X2",category:"Weapons");
        PrecacheNativeWeaponPlayerPalette("Weapons/X2/SpeedBurnerX2.json","X2 Speed Burner Player");
        PrecacheNativeWeaponPlayerPalette("Weapons/X2/SpeedBurnerX2.json","X2 Speed Burner Charge1","Charge1");
        PrecacheNativeWeaponPlayerPalette("Weapons/X2/SpeedBurnerX2.json","X2 Speed Burner Charge2","Charge2");
    }
    private bool FireSpeedBurner(Player player,bool charged)
    {
        if(player==null||player.Dying||player.NoClip||player.IsCaptured||player.MountedVehicle!=null||!CanAllocateSpinPart(player) ||
            Entities.OfType<X2SpeedBurnerWeapon>().Any(w=>w.PlayerOwner==player&&!w.MarkedToRemove&&(w.Alive||w.Spawning)&&!w.GroundFlame))return false;
        X2SpeedBurnerWeapon weapon=Entities.Create<X2SpeedBurnerWeapon>(new{PlayerOwner=player,Charged=charged,
            Origin=charged?player.Origin:player.SpecialWeaponGunOrigin,InitialDirection=player.WallSliding?player.Direction.Oposite():player.Direction});
        weapon.Spawn();return true;
    }
    internal void EmitSpeedBurnerGroundFlame(X2SpeedBurnerWeapon parent)
    {
        if(!CanAllocateSpinPart(parent.PlayerOwner))return;
        X2SpeedBurnerWeapon child=Entities.Create<X2SpeedBurnerWeapon>(new{PlayerOwner=parent.PlayerOwner,GroundFlame=true,
            Origin=parent.Origin,InitialDirection=parent.Direction});child.Spawn();
    }
}
