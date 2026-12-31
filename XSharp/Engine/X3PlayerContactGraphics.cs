using System.IO;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal const string X3ContactResource = "Players/X3/Contact.bin";
    private const string X3FallResource = "Players/X3/ContactFall.bin";
    private SpriteSheet.Frame[] x3RiseShot, x3Defeat, x3DefeatFlash;
    private SpriteSheet.Frame[][] x3Fall;

    private void PrecacheX3ContactGraphics(SpriteSheet armor)
    {
        x3RiseShot = x3Defeat = x3DefeatFlash = null;
        x3Fall = null;
        if (AssetExistsForPrecache(X3ContactResource))
        {
            using var stream = OpenAssetForPrecache(X3ContactResource);
            // The ordinary X3 sheets at $0D:8000 are 00/18/5D/5F/5E.
            x3RiseShot = ReadX3PlayerPose(armor, stream, 32);
            x3DefeatFlash = new SpriteSheet.Frame[5];
            x3Defeat = ReadX3PlayerPose(armor, stream, 32, x3DefeatFlash);
            if (stream.ReadByte() != -1)
                throw new InvalidDataException("Unexpected trailing data in X3 contact poses.");
        }
        if (AssetExistsForPrecache(X3FallResource))
        {
            using var stream = OpenAssetForPrecache(X3FallResource);
            x3Fall = new SpriteSheet.Frame[4][];
            for (int i = 0; i < x3Fall.Length; i++)
                x3Fall[i] = ReadX3PlayerPose(armor, stream, 32);
            if (stream.ReadByte() != -1)
                throw new InvalidDataException("Unexpected trailing data in X3 fall poses.");
        }
    }

    private bool UsesX3ContactLayers => PlayerArmorEquipment is
    {
        Helmet: null or { Game: OriginalGame.X3 }, Arms: null or { Game: OriginalGame.X3 },
        Body: null or { Game: OriginalGame.X3 }, Legs: null or { Game: OriginalGame.X3 }
    };

    internal bool RenderX3FallPose(Animation animation, IRenderTarget target, byte image)
    {
        int row = image switch { 26 => 0, 27 => 1, 35 => 2, 36 => 3, _ => -1 };
        if (row < 0 || x3Fall == null || !UsesX3ContactLayers) return false;
        RenderX3PlayerLayers(animation, target, x3Fall[row]);
        return true;
    }

    internal bool RenderX3ContactPose(Animation animation, IRenderTarget target, bool dying, Direction? facing = null)
    {
        if (x3RiseShot == null || !UsesX3ContactLayers) return false;
        var layers = !dying ? x3RiseShot : animation.Sprite.PaletteName == "flashingPalette" ? x3DefeatFlash : x3Defeat;
        RenderX3PlayerLayers(animation, target, layers, facing);
        return true;
    }
}
