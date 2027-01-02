using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string TornadoFangWeaponId = "tornado_fang";
    internal const string TornadoFangSheet = "X3 Tornado Fang", TornadoFangChargeSheet = "X3 Tornado Fang Charge";
    private void PrepareNativeTornadoFang()
    {
        if (specialWeapons.ContainsKey(TornadoFangWeaponId) || !AssetExistsForPrecache("Weapons/X3/TornadoFangX3.json")) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset("Profiles/X3/tornado-fang.json"),new SpecialWeaponController(
            player=>FireTornadoFang(player,false),engine=>engine.PrecacheEntityAssets<X3TornadoFangWeapon>())
            { ChargedFire=player=>FireTornadoFang(player,true), ShotCost=TornadoFangActivationCost });
    }
    internal void PrecacheTornadoFangArt()
    {
        CapsuleAtlasPresentation.Precache(this,"TornadoFangX3",TornadoFangSheet,0x13,42,category:"Weapons");
        CapsuleAtlasPresentation.Precache(this,"TornadoFangChargeX3",TornadoFangChargeSheet,0x13,48,category:"Weapons");
        PrecacheNativeWeaponPlayerPalette("Weapons/X3/TornadoFangX3.json","X3 Tornado Fang Player");
        PrecacheEntityAssets<Entities.Effects.ExplosionEffect>();
    }

    // EntityAssetDependencies treats concrete entity return types as factories during player precache.
    internal byte? ActiveTornadoFangPose(Player player, bool sustainOnly = false)
    {
        foreach (var entity in Entities)
            if (entity is X3TornadoFangWeapon fang && (fang.Alive || fang.Spawning) &&
                !fang.MarkedToRemove && (!sustainOnly || fang.SustainingFiringPose) && fang.HoldsFiringPose(player))
                return fang.ChargedState.Image;
        return null;
    }

    internal bool HasChargedTornadoFang(Player player) =>
        ActivePlayerWeapons(player).Any(shot => shot is X3TornadoFangWeapon { Charged: true });

    // $04:B7C5..B7FE admits a held drill before looking for space in
    // $10D8..$1317. Slot exhaustion must not act like an energy veto.
    internal bool CanStartChargedTornadoFang(Player player) =>
        SelectedSpecialWeapon is { Id: TornadoFangWeaponId } weapon &&
        !player.IsCaptured && CanEmitPlayerWeaponFamily(player, weapon.Id) &&
        GetWeaponEnergy(weapon.Id) >= (weapon.MinimumShotEnergy ?? weapon.EnergyUnitsPerPoint) &&
        !ActivePlayerWeapons(player).Any(shot => shot is X3TornadoFangWeapon);

    private bool FireTornadoFang(Player player,bool charged)
    {
        if(player==null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle!=null)return false;
        var active = ActivePlayerWeapons(player).OfType<X3TornadoFangWeapon>().ToArray();
        // Source A4CA admits three regular slots. The split's second allocation
        // may fail independently; do not charge twice or turn it into a new first shot.
        if(active.Length>=3 || charged && active.Length!=0 || active.Any(w=>w.Charged))return false;
        // $04:B821 joins both allocation outcomes at $04:A7D0. The
        // drill itself requests $44 only if a slot was available.
        if (charged)
            EndX3WeaponChargeSound("Tornado Fang activation");
        bool split=!charged && active.Any(w=>w.AdmissionMarker);
        var muzzle = X3WeaponMuzzle(player, charged, out var direction);
        var pool = X3WeaponPool();
        int count=split?System.Math.Min(2,3-active.Length):1;
        for(int i=0;i<count;i++)
        {
            if (pool is { Pool.HasFree: false } || !CanAllocateSpinPart(player))
                return i > 0;
            X3TornadoFangWeapon drill=Entities.Create<X3TornadoFangWeapon>(new { PlayerOwner=player,Charged=charged,
                SplitVolley=split,LowerDrill=i==1,InitialDirection=direction,Origin=muzzle });
            drill.SpawnInSlot(pool);
        }
        return true;
    }
    // $04:B7C5 allocates actor $17 directly. Only $01:BEB4 charges sustain.
    internal int TornadoFangActivationCost(Player _, bool charged) => charged ? 0 :
        GetNativeWeaponEnergyCost(OriginalGame.X3, X3TornadoFangData.BaseCost);

    internal void DebitTornadoFang()=>TrySetWeaponEnergy(TornadoFangWeaponId,
        System.Math.Max(0,GetWeaponEnergy(TornadoFangWeaponId)-GetNativeWeaponEnergyCost(OriginalGame.X3,
            X3TornadoFangData.BaseCost,X3TornadoFangData.ChargedExtraCost,charged:true)));
}
