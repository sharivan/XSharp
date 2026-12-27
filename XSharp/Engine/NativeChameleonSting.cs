using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Color = XSharp.Graphics.Color;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string ChameleonStingWeaponId = "chameleon_sting";
    internal const string ChameleonStingSheet = "X1 Chameleon Sting";

    private void PrepareNativeChameleonSting()
    {
        const string profile = "Profiles/X1/chameleon-sting.json";
        if (specialWeapons.ContainsKey(ChameleonStingWeaponId) || !AssetExistsForPrecache(profile)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireSting(p, false), e => e.PrecacheEntityAssets<X1ChameleonStingWeapon>())
            { ChargedFire = p => FireSting(p, true) });
    }

    private bool FireSting(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.CaptureBlocksWeaponInput || player.MountedVehicle != null)
            return false;
        // $83:9B97 adds one slot to the normal quota until $83:9BC2.
        // Only the initialized cloak is exempt. Pending spawns and split rays still count.
        if (ActivePlayerWeapons(player).OfType<X1ChameleonStingWeapon>()
            .Any(shot => charged || !ReferenceEquals(shot, player.StingCloak))) return false;
        var direction = player.WallSliding ? player.Direction.Oposite() : player.Direction;
        var origin = charged ? player.Origin : X1ShotgunIceControl.Muzzle(player.Origin, player.X1ArmGunPose / 2, direction == Direction.RIGHT);
        if (!SpawnSting(player, origin, direction, charged, 0)) return false;
        PlayNativeSound(OriginalGame.X1, charged ? X1ChameleonStingData.ChargeSound : X1ChameleonStingData.LaunchSound, "Chameleon Sting", "Player");
        return true;
    }

    internal bool SpawnSting(Player owner, Vector origin, Direction direction, bool charged, int fragment, ushort parentSlot = 0)
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1228, 64, 8) : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool?.Pool.HasFree == false) return false;
        X1ChameleonStingWeapon shot = Entities.Create<X1ChameleonStingWeapon>(new
        {
            PlayerOwner = owner, Origin = origin, InitialDirection = direction, Charged = charged,
            FragmentNumber = fragment, InventoryFamily = ChameleonStingWeaponId
        });
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(shot, out var slot)) { shot.Kill(); return false; }
            shot.NativeSlot = slot;
            shot.ParentSlotAddress = parentSlot;
        }
        shot.Spawn();
        return true;
    }

    internal void PrecacheChameleonStingArt()
    {
        const string atlas = "Weapons/X1/ChameleonStingX1.json";
        if (GetSpriteSheetByName(ChameleonStingSheet) == null)
        {
            using var source = OpenAssetForPrecache(atlas);
            using var json = JsonDocument.Parse(source);
            var metadata = json.RootElement;
            const string art = "Sprites.X.Weapons.png";
            if (metadata.GetProperty("Schema").GetInt32() != 2 || metadata.GetProperty("Game").GetString() != "X1" ||
                metadata.GetProperty("SpriteAssembly").GetInt32() != 15 ||
                metadata.GetProperty("Source").GetProperty("Art").GetString() != art ||
                metadata.GetProperty("Palette").GetArrayLength() != 16)
                throw new InvalidDataException("Invalid X1 Chameleon Sting palette metadata.");
            var colors = metadata.GetProperty("Palette").EnumerateArray()
                .Select(c => new Color(c[0].GetInt32(), c[1].GetInt32(), c[2].GetInt32(), c[3].GetInt32())).ToArray();
            colors[0] = Color.Transparent;
            var sheet = CreateSpriteSheet(ChameleonStingSheet, true, true);
            sheet.CurrentPalette = PrecachePalette(ChameleonStingSheet, colors);
            sheet.CurrentTexture = CreateImageTextureFromEmbeddedResource(art);
            try { X1ChameleonStingPresentation.Bind(sheet); }
            finally { sheet.ReleaseCurrentTexture(); }
        }
        PrecacheNativeWeaponPlayerPalette(atlas, "X1 Chameleon Sting Player");
        for (int i = 0; i < 8; i++)
            PrecacheNativeWeaponPlayerPalette(atlas, ChameleonStingSheet + i, "Cloak" + i);
    }
}
