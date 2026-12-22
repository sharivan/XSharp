using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string GravityWellWeaponId = "gravity_well";
    internal const string GravityWellSheet = "X3 Gravity Well";

    private const string GravityWellResource = "Weapons/X3/GravityWell.bin";
    private const string GravityWellAtlas = "Weapons/X3/GravityWellX3.json";

    private void PrepareNativeGravityWell()
    {
        const string profile = "Profiles/X3/gravity-well.json";
        if (specialWeapons.ContainsKey(GravityWellWeaponId) || !AssetExistsForPrecache(profile)) return;
        if (!AssetExistsForPrecache(GravityWellResource) && !AssetExistsForPrecache(GravityWellAtlas)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireGravityWell(p, false), e => e.PrecacheEntityAssets<X3GravityWellWeapon>())
            { ChargedFire = p => FireGravityWell(p, true) });
    }

    internal bool FireGravityWell(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null ||
            !CanAllocateSpinPart(player)) return false;
        foreach (var shot in Entities.OfType<X3GravityWellWeapon>())
            if (shot.PlayerOwner == player && !shot.MarkedToRemove && (shot.Alive || shot.Spawning)) return false;
        var pool = X3WeaponPool();
        if (pool is { Pool.HasFree: false }) return false;
        var origin = X3WeaponMuzzle(player, charged, out var direction);
        X3GravityWellWeapon field = Entities.Create<X3GravityWellWeapon>(new
        {
            PlayerOwner = player, Charged = charged, InitialDirection = direction,
            Origin = origin, InventoryFamily = GravityWellWeaponId
        });
        field.SpawnInSlot(pool);
        return true;
    }

    internal void EmitGravityParticle(int half, int layer)
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40).Pool : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) return;
        X3GravityParticle particle = Entities.Create<X3GravityParticle>();
        if (pool != null)
        {
            if (!pool.TryAllocate(particle.Index, out var slot))
                throw new System.InvalidOperationException("Gravity particle allocation changed.");
            particle.NativeSlot = slot;
        }
        // $01:BA0C consumes both draws only when an effect record was available.
        particle.Selector = (byte)(5 + (RNG.NextValue() & 3));
        int sample = half * 128 + (RNG.NextValue() & 127);
        int x = Camera.Left.Floor() + sample * Camera.Width.Floor() / 256;
        particle.Origin = (x, Camera.Top.Floor() + Camera.Height.Floor());
        particle.Layer = layer;
        particle.Spawn();
    }

    internal void PrecacheGravityWellArt()
    {
        PrecacheEntityAssets<X3GravityParticle>();
        if (GetSpriteSheetByName(GravityWellSheet) != null) return;
        if (AssetExistsForPrecache(GravityWellAtlas))
            CapsuleAtlasPresentation.Precache(this, "GravityWellX3", GravityWellSheet, 15, 31, category: "Weapons");
        else
        {
            using var stream = OpenAssetForPrecache(GravityWellResource);
            var group = NativeObjectArt.ReadProjectile(stream, 31);
            UploadObjectGroup(CreateSpriteSheet(GravityWellSheet, true, true), group);
        }
    }
}
