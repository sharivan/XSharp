using System.IO;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal const string X3ContactResource = "Players/X3/Contact.bin";
    private SpriteSheet.Frame[] x3RiseShot, x3Defeat, x3DefeatFlash;

    private void PrecacheX3ContactGraphics(SpriteSheet armor)
    {
        x3RiseShot = x3Defeat = x3DefeatFlash = null;
        if (!AssetExistsForPrecache(X3ContactResource)) return;
        using var stream = OpenAssetForPrecache(X3ContactResource);
        // The ordinary X3 sheets at $0D:8000 are 00/18/5D/5F/5E.
        x3RiseShot = ReadX3PlayerPose(armor, stream, 32);
        x3DefeatFlash = new SpriteSheet.Frame[5];
        x3Defeat = ReadX3PlayerPose(armor, stream, 32, x3DefeatFlash);
        if (stream.ReadByte() != -1)
            throw new InvalidDataException("Unexpected trailing data in X3 contact poses.");
    }

    internal bool RenderX3ContactPose(Animation animation, IRenderTarget target, bool dying, Direction? facing = null)
    {
        if (x3RiseShot == null || PlayerArmorEquipment is not
            {
                Helmet: null or { Game: OriginalGame.X3 }, Arms: null or { Game: OriginalGame.X3 },
                Body: null or { Game: OriginalGame.X3 }, Legs: null or { Game: OriginalGame.X3 }
            }) return false;
        var layers = !dying ? x3RiseShot : animation.Sprite.PaletteName == "flashingPalette" ? x3DefeatFlash : x3Defeat;
        RenderX3PlayerLayers(animation, target, layers, facing);
        return true;
    }
}
