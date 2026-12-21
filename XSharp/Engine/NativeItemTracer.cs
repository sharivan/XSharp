using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string ItemTracerWeaponId = "item_tracer";
    private bool nativeItemTracerRegistered;
    private bool UsesX2Helmet => PlayerArmorEquipment.Helmet?.Game == OriginalGame.X2 &&
        (GameManager?.Context.ArmorEquipment != null || PlayerArmor.SourceGame == OriginalGame.X2 || PlayerProfile.SourceGame == OriginalGame.X2);
    private void PrepareNativeItemTracer()
    {
        if (specialWeapons.ContainsKey(ItemTracerWeaponId))
            return;
        RegisterSpecialWeapon(LoadArmorAbilityAsset("Profiles/NativeWeapons/x2-item-tracer.json"), FireNativeItemTracer,
            host => host.PrecacheEntityAssets<X2ItemTracerWeapon>());
        nativeItemTracerRegistered = true;
    }
    private void SynchronizeItemTracer()
    {
        if (nativeItemTracerRegistered && UsesX2Helmet)
            TryUnlockWeapon(ItemTracerWeaponId);
    }
    private bool FireNativeItemTracer(Player player)
    {
        if (!nativeItemTracerRegistered || !UsesX2Helmet || GetWeaponEnergy(ItemTracerWeaponId) <= 0 || Entities.Count >= Consts.MAX_ENTITIES ||
            UseOriginalObjectSlots && Entities.OfType<Weapon>().Count(w => w.Shooter == player && !w.MarkedToRemove && (w.Alive || w.Spawning)) >= 9 ||
            Entities.OfType<X2ItemTracerWeapon>().Any(w => w.PlayerOwner == player && !w.MarkedToRemove && (w.Alive || w.Spawning)) ||
            player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null)
            return false;
        X2ItemTracerWeapon cursor = Entities.Create<X2ItemTracerWeapon>(new
        {
            PlayerOwner = player
        });
        cursor.Spawn();
        return true;
    }
    internal Vector? FirstItemTracerTarget()
    {
        return Entities.OfType<ItemTracerTarget>()
        .Where(target => target.Alive && !target.MarkedToRemove && target.Enabled).OrderBy(target => target.Index)
        .Select(target => (Vector?) target.Origin).FirstOrDefault();
    }

    public ItemTracerTarget AddItemTracerTarget(Vector origin)
    {
        ItemTracerTarget target = Entities.Create<ItemTracerTarget>(new
        {
            Origin = origin
        });
        if (UseOriginalObjectSlots && CurrentGame == OriginalGame.X2)
            target.SpawnOnCameraColumn = true;
        target.Place();
        return target;
    }
}
