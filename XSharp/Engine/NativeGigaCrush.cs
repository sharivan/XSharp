using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string GigaCrushWeaponId="giga_crush";
    private bool nativeGigaCrushRegistered;
    internal void PrepareNativeArmorWeapons()
    {
        if(!specialWeapons.ContainsKey(GigaCrushWeaponId))
        {
            RegisterSpecialWeapon(LoadSpecialWeaponAsset("Profiles/NativeWeapons/x2-giga-crush.json"),
                player=>player.TryBeginGigaCrush(),engine=>engine.PrecacheEntityAssets<X2GigaCrushWeapon>());
            nativeGigaCrushRegistered=true;
        }
        SynchronizeArmorWeapons();
    }
    private bool UsesX2Body => PlayerArmorEquipment.Body?.Game==OriginalGame.X2 &&
        (GameManager?.Context.ArmorEquipment!=null||PlayerArmor.SourceGame==OriginalGame.X2||PlayerProfile.SourceGame==OriginalGame.X2);
    internal void SynchronizeArmorWeapons()
    {
        if(nativeGigaCrushRegistered&&UsesX2Body)TryUnlockWeapon(GigaCrushWeaponId);
    }
    internal bool CanAllocateGigaWeapon => Entities.Count<Consts.MAX_ENTITIES &&
        (!UseOriginalObjectSlots||Entities.OfType<Weapon>().Count(weapon=>(weapon.Alive||weapon.Spawning)&&!weapon.MarkedToRemove&&weapon.Shooter==Player)<9);
    internal X2GigaCrushWeapon SpawnGigaBlast(Player owner)
    {
        if(!CanAllocateGigaWeapon)return null;
        X2GigaCrushWeapon blast=Entities.Create<X2GigaCrushWeapon>(new {PlayerOwner=owner});
        blast.Spawn();return blast;
    }
    internal void AbsorbGigaCrushProjectile(Sprite attacker)
    {
        if(!nativeGigaCrushRegistered||!UsesX2Body||GameManager?.Context is not {} session||
            !session.WeaponEnergy.ContainsKey(GigaCrushWeaponId)||attacker is not INativeProjectileContact
            {ProjectileGame:OriginalGame.X2} projectile)return;
        var energy=new X2GigaCrushEnergy();energy.Restore((ushort)GetWeaponEnergy(GigaCrushWeaponId));
        energy.Absorb(projectile.NativeProjectileId,true);session.WeaponEnergy[GigaCrushWeaponId]=energy.Energy;
        if(energy.FullSoundRequested)PlayNativeSound(OriginalGame.X2,0x18,"Giga Crush fully charged","Player");
    }
}
