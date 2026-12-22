using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;
using XSharp.Engine.Players;
namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string SpeedBurnerWeaponId="speed_burner";
    internal const string SpeedBurnerSheet="X2 Speed Burner",SpeedBurnerAuraSheet="X2 Speed Burner Aura";
    internal const string WaterVaporSheet="X2 Water Vapor";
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
        PrecacheX2WaterVaporArt();
        PrecacheNativeWeaponPlayerPalette("Weapons/X2/SpeedBurnerX2.json","X2 Speed Burner Player");
        PrecacheNativeWeaponPlayerPalette("Weapons/X2/SpeedBurnerX2.json","X2 Speed Burner Charge1","Charge1");
        PrecacheNativeWeaponPlayerPalette("Weapons/X2/SpeedBurnerX2.json","X2 Speed Burner Charge2","Charge2");
        PrecacheEntityAssets<SnesObjectPoolController>();
        PrecacheEntityAssets<X2SpeedBurnerTrailEffect>();
        PrecacheEntityAssets<X2SpeedBurnerPlumeEffect>();
        PrecacheEntityAssets<X2WaterVaporEffect>();
    }
    internal void PrecacheX2WaterVaporArt()=>CapsuleAtlasPresentation.Precache(this,
        "WaterVaporX2",WaterVaporSheet,0x17,32,game:"X2",category:"Weapons");
    internal bool HasChargedSpeedBurner(Player player) =>
        ActivePlayerWeapons(player).Any(w => w is X2SpeedBurnerWeapon { Charged: true });

    private bool FireSpeedBurner(Player player,bool charged)
    {
        if(player==null||player.Dying||player.NoClip||player.IsCaptured||player.MountedVehicle!=null||!CanAllocateSpinPart(player) ||
            Entities.OfType<X2SpeedBurnerWeapon>().Any(w=>w.PlayerOwner==player&&!w.MarkedToRemove&&(w.Alive||w.Spawning)&&!w.GroundFlame))return false;
        var slots = X2WeaponPool();
        if (slots is { Pool.HasFree: false } || Entities.Count >= Consts.MAX_ENTITIES) return false;
        X2SpeedBurnerWeapon weapon=Entities.Create<X2SpeedBurnerWeapon>(new{PlayerOwner=player,Charged=charged,
            Origin = charged ? player.Origin : player.SpecialWeaponGunOrigin,
            InitialDirection = charged && player.WallSliding ? player.Direction.Oposite() : player.X2ShotDirection });
        weapon.SpawnInSlot(slots);
        return true;
    }
    internal void EmitSpeedBurnerGroundFlame(X2SpeedBurnerWeapon parent,Vector origin)
    {
        if(!CanAllocateSpinPart(parent.PlayerOwner))return;
        // $02:AF8E allocates another weapon. $02:B00D copies integer XY only.
        var slots = X2WeaponPool();
        if (slots is { Pool.HasFree: false } || Entities.Count >= Consts.MAX_ENTITIES) return;
        X2SpeedBurnerWeapon child = Entities.Create<X2SpeedBurnerWeapon>(new
        {
            PlayerOwner = parent.PlayerOwner, GroundFlame = true,
            Origin = origin.RoundToFloor(), InitialDirection = parent.Direction
        });
        child.SpawnInSlot(slots);
    }
    internal void EmitSpeedBurnerTrail(X2SpeedBurnerWeapon parent, Vector origin)
    {
        if(Entities.Count>=Consts.MAX_ENTITIES)return;
        var pool=UseOriginalObjectSlots?SnesObjectPoolController.GetOrCreate(this,0xB48,32,12).Pool:null;
        if(pool is {HasFree:false})return;
        X2SpeedBurnerTrailEffect effect=Entities.Create<X2SpeedBurnerTrailEffect>(new
        {Origin=origin.RoundToFloor(),Direction=parent.Direction,Layer=parent.Layer});
        if(pool!=null)
        {
            if(!pool.TryAllocate(effect.Index,out var slot))throw new System.InvalidOperationException("Speed Burner small allocation changed.");
            effect.NativeSlot=slot;
        }
        effect.Spawn();
    }
    internal void EmitSpeedBurnerWaterPlumes(X2SpeedBurnerWeapon parent,Vector origin)
    {
        // The native loop reserves upper81 before lower80 and stops on failure.
        foreach(bool lower in new[]{false,true})
        {
            if(Entities.Count>=Consts.MAX_ENTITIES)return;
            var pool=UseOriginalObjectSlots?SnesObjectPoolController.GetOrCreate(this,0xB48,32,12).Pool:null;
            if(pool is {HasFree:false})return;
            X2SpeedBurnerPlumeEffect effect=Entities.Create<X2SpeedBurnerPlumeEffect>(new
            {Emitter=parent,LowerOrbit=lower,Origin=origin.RoundToFloor(),Direction=parent.Direction,Layer=parent.Layer});
            if(pool!=null)
            {
                if(!pool.TryAllocate(effect.Index,out var slot))throw new System.InvalidOperationException("Speed Burner plume allocation changed.");
                effect.NativeSlot=slot;
            }
            effect.Spawn();
        }
    }
    internal void EmitX2WaterVapor(Vector origin,Direction direction,int layer,bool scatter=false)
    {
        if(Entities.Count>=Consts.MAX_ENTITIES)return;
        var pool=UseOriginalObjectSlots?SnesObjectPoolController.GetOrCreate(this,0x1818,32,40).Pool:null;
        if(pool is {HasFree:false})return;
        X2WaterVaporEffect effect=Entities.Create<X2WaterVaporEffect>(new{Direction=direction,Layer=layer});
        if(pool!=null)
        {
            if(!pool.TryAllocate(effect.Index,out var slot))throw new System.InvalidOperationException("Water vapor allocation changed.");
            effect.NativeSlot=slot;
        }
        origin=origin.RoundToFloor();
        // Source02:B14F allocates first. A failed reservation consumes no RNG.
        if(scatter)origin+=(RNG.NextValue()&15,(RNG.NextValue()&31)-16);
        effect.Origin=origin;
        effect.Spawn();
    }
}
