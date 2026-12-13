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
    internal byte? ActiveTornadoFangPose(Player player)
    {
        foreach (var entity in Entities)
            if (entity is X3TornadoFangWeapon fang && (fang.Alive || fang.Spawning) &&
                !fang.MarkedToRemove && fang.HoldsFiringPose(player))
                return fang.ChargedState.Image;
        return null;
    }

    private bool FireTornadoFang(Player player,bool charged)
    {
        if(player==null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle!=null || !CanAllocateSpinPart(player))return false;
        var active=Entities.OfType<X3TornadoFangWeapon>().Where(w=>w.PlayerOwner==player && !w.MarkedToRemove && (w.Alive||w.Spawning)).ToArray();
        // Source A4CA admits three regular slots. The split's second allocation
        // may fail independently; do not charge twice or turn it into a new first shot.
        if(active.Length>=3 || charged && active.Length!=0 || active.Any(w=>w.Charged))return false;
        bool split=!charged && active.Any(w=>w.AdmissionMarker);
        var direction=player.WallSliding?player.Direction.Oposite():player.Direction;
        // $01:AA2A calls the X3 image-indexed muzzle service ($01:8B99).
        // Preserve the shared atlas fallback when the image has no gun entry.
        var muzzle = player.SpecialWeaponGunOrigin;
        if (!charged && PlayerProfile.SourceGame == OriginalGame.X3 &&
            X3BusterControl.TryGunOrigin(player.ArmAttachmentOrigin, player.X3ArmGunPose,
                player.X3ArmFacing == Direction.RIGHT, out var nativeGun))
        {
            muzzle = nativeGun;
            direction = player.X3ArmFacing;
        }
        // $02:D8C6 scans nine 64-byte records. The muzzle overwrites only the pixel words.
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x10D8, 64, 9) : null;
        int count=split?System.Math.Min(2,3-active.Length):1;
        for(int i=0;i<count;i++)
        {
            if (pool is { Pool.HasFree: false } || !CanAllocateSpinPart(player))
                return i > 0;
            X3TornadoFangWeapon drill=Entities.Create<X3TornadoFangWeapon>(new { PlayerOwner=player,Charged=charged,
                SplitVolley=split,LowerDrill=i==1,InitialDirection=direction,Origin=muzzle });
            if (pool != null)
            {
                if (!pool.TryReserveUntilDeath(drill, out var slot))
                    throw new System.InvalidOperationException("Tornado Fang slot changed during allocation.");
                if (!charged) drill.Origin = slot.ApplyFractions(muzzle);
            }
            drill.Spawn();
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
