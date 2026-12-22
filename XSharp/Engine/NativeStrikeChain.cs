using System;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Content;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string StrikeChainWeaponId = "strike_chain";
    internal const string StrikeChainSheet = "X2 Strike Chain";
    private void PrepareNativeStrikeChain()
    {
        if (specialWeapons.ContainsKey(StrikeChainWeaponId) || !AssetExistsForPrecache("Weapons/X2/StrikeChainX2.json")) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset("Profiles/X2/strike-chain.json"), new SpecialWeaponController(
            player => FireStrikeChain(player, false), engine => engine.PrecacheEntityAssets<X2StrikeChainWeapon>())
        {
            ChargedFire = player => FireStrikeChain(player, true)
        });
    }
    internal void DebitStrikeChain(int raw) => TrySetWeaponEnergy(StrikeChainWeaponId,
        System.Math.Max(0, GetWeaponEnergy(StrikeChainWeaponId) - GetNativeWeaponEnergyCost(OriginalGame.X2, raw)));
    internal void PrecacheStrikeChainArt()
    {
        CapsuleAtlasPresentation.Precache(this, "StrikeChainX2", StrikeChainSheet, 0x47, 24, game: "X2", category: "Weapons");
        PrecacheEntityAssets<SnesObjectPoolController>();
        PrecacheNativeWeaponPlayerPalette("Weapons/X2/StrikeChainX2.json", "X2 Strike Chain Player");
    }
    private bool FireStrikeChain(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null ||
            !CanAllocateSpinPart(player) || Entities.OfType<X2StrikeChainWeapon>()
                .Any(w => w.PlayerOwner == player && !w.MarkedToRemove && (w.Alive || w.Spawning))) return false;
        var slots = X2WeaponPool();
        if (slots is { Pool.HasFree: false } || Entities.Count >= Consts.MAX_ENTITIES) return false;
        var chain = Entities.Create<X2StrikeChainWeapon>(new { PlayerOwner = player, Charged = charged,
            Origin = player.SpecialWeaponGunOrigin, InitialDirection = player.WallSliding ? player.Direction.Oposite() : player.Direction });
        chain.Target.SpawnInSlot(slots);
        return true;
    }
    internal void EmitStrikeChainLinks(X2StrikeChainWeapon parent)
    {
        if (Entities.Count >= Consts.MAX_ENTITIES) return;
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0xB48, 32, 12).Pool : null;
        for (int index = 8; index >= 0; index--)
        {
            if (Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) break;
            X2StrikeChainSegment part = Entities.Create<X2StrikeChainSegment>(new { Chain = parent, SegmentIndex = index,
                Origin = parent.Control.SegmentOrigin(index), Direction = parent.Direction, Layer = parent.Layer });
            if (pool != null)
            {
                if (!pool.TryAllocate(part.Index, out var slot)) throw new InvalidOperationException("Strike Chain small allocation changed.");
                part.NativeSlot = slot;
            }
            part.Spawn();
        }
    }
}
