using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Color = XSharp.Graphics.Color;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string ShotgunIceWeaponId = "shotgun_ice";
    internal const string ShotgunIceSheet = "X1 Shotgun Ice";

    private void PrepareNativeShotgunIce()
    {
        const string profile = "Profiles/X1/shotgun-ice.json";
        if (specialWeapons.ContainsKey(ShotgunIceWeaponId) || !AssetExistsForPrecache(profile)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireIce(p, false), e => e.PrecacheEntityAssets<X1ShotgunIceWeapon>())
            { ChargedFire = p => FireIce(p, true) });
    }

    private bool FireIce(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.CaptureBlocksWeaponInput || player.MountedVehicle != null ||
            ActivePlayerWeapons(player).OfType<X1ShotgunIceWeapon>().Any()) return false;
        var direction = player.WallSliding ? player.Direction.Oposite() : player.Direction;
        var origin = X1ShotgunIceControl.Muzzle(player.Origin, player.X1ArmGunPose / 2, direction == Direction.RIGHT);
        if (!SpawnIce(player, origin, direction, charged, 0)) return false;
        // $81:9FFA indexes $86:BB0E by weapon byte $10 plus the charge bit.
        PlayNativeSound(OriginalGame.X1, charged ? (byte)2 : (byte)1, "Shotgun Ice", "Player");
        return true;
    }

    internal bool SpawnIce(Player owner, Vector origin, Direction direction, bool charged, int fragment)
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1228, 64, 8) : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool?.Pool.HasFree == false) return false;
        X1ShotgunIceWeapon shot = Entities.Create<X1ShotgunIceWeapon>(new
        {
            PlayerOwner = owner, Origin = origin, InitialDirection = direction, Charged = charged,
            FragmentNumber = fragment, InventoryFamily = ShotgunIceWeaponId
        });
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(shot, out var slot)) { shot.Kill(); return false; }
            shot.NativeSlot = slot;
        }
        shot.Spawn();
        return true;
    }

    internal void SpawnIceParticle(X1ShotgunIceWeapon shot, int debrisIndex)
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0xC98, 32, 12) : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool?.Pool.HasFree == false) return;
        X1ShotgunIceEffect effect = Entities.Create<X1ShotgunIceEffect>();
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(effect, out var slot)) { effect.Kill(); return; }
            effect.NativeSlot = slot;
        }
        effect.Origin = shot.Origin;
        effect.Layer = shot.Layer;
        effect.DebrisIndex = debrisIndex;
        effect.Right = shot.InitialDirection == Direction.RIGHT;
        effect.Spawn();
    }

    internal X1ShotgunIceControl.View X1WeaponView => new(Camera.Left.Floor(), Camera.Top.Floor(),
        Camera.Width.Floor(), Camera.Height.Floor());

    private sealed class ShotgunIceAtlas : CapsuleAtlasMetadata
    {
        public sealed record Resources(string OrdinaryArt, string ChargedArt, int ChargedStart);
        public Resources Source { get; set; }
    }

    internal void PrecacheShotgunIceArt()
    {
        PrecacheEntityAssets<X1ShotgunIceEffect>();
        const string asset = "Weapons/X1/ShotgunIceX1";
        if (GetSpriteSheetByName(ShotgunIceSheet) != null) return;

        using var source = OpenAssetForPrecache(asset + ".json");
        var atlas = JsonSerializer.Deserialize<ShotgunIceAtlas>(source)
            ?? throw new InvalidDataException("Missing Shotgun Ice atlas metadata.");
        CapsuleAtlasPresentation.Validate(atlas, 0x44, 20, "X1");
        if (atlas.Source is not { ChargedStart: 8, OrdinaryArt.Length: > 0, ChargedArt.Length: > 0 } art)
            throw new InvalidDataException("Missing Shotgun Ice art sources. Rebuild the X1 asset package.");
        var colors = Array.ConvertAll(atlas.Palette, c => new Color(c[0], c[1], c[2], c[3]));
        colors[0] = Color.Transparent;
        var sheet = CreateSpriteSheet(ShotgunIceSheet, true, true);
        sheet.CurrentPalette = PrecachePalette(ShotgunIceSheet, colors);
        var sequence = sheet.AddFrameSquence("Original", 0);

        // The ordinary cells match $AE:FA80/$AE:FB40 in the common sheet.
        // The first row of the sled sheet includes the HUD icon.
        sheet.CurrentTexture = CreateImageTextureFromAsset(art.OrdinaryArt);
        try
        {
            foreach (var frame in atlas.Frames)
            {
                if (frame.Index == art.ChargedStart)
                {
                    sheet.ReleaseCurrentTexture();
                    sheet.CurrentTexture = CreateImageTextureFromAsset(art.ChargedArt);
                }
                sequence.AddFrame(frame.Origin[0], frame.Origin[1], frame.Left, frame.Top, frame.Width, frame.Height);
            }
        }
        finally { sheet.ReleaseCurrentTexture(); }
        PrecacheNativeWeaponPlayerPalette(asset + ".json", "X1 Shotgun Ice Player");
    }
}
