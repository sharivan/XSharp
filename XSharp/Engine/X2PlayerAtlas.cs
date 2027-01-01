using System.Collections.Generic;
using System.Runtime.InteropServices;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using PlayerEntity = XSharp.Engine.Entities.Player;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private const string X2BusterPalette = "X2 Buster Player";

    // X2 $100 at $05:B100 uses $048E in slot 1. Every normal weapon
    // choice retains that shade. Both whites in the shared RGB artwork
    // stand for index 13 in this family. Native X2 pose and dash sheets
    // already carry their own indices and must not pass through here.
    private static readonly Color X2ArmorShade = new(112, 32, 8, 255);

    private Dictionary<int, byte> PrepareX2AtlasColors()
    {
        var row = (Color[])PlayerEntity.PALETTE.Clone();
        row[1] = X2ArmorShade;
        PrecachePalette(X2BusterPalette, row, raiseExceptionIfNameAlreadyExists: false);
        var colors = new Dictionary<int, byte>();
        for (int i = 0; i < row.Length; ++i)
            colors.TryAdd(row[i].ToBgra(), (byte)i);
        colors[PlayerEntity.PALETTE[1].ToBgra()] = 13;
        return colors;
    }

    // The shared RGB atlas omits part of the outline of tile $02 in
    // $0D:F355 and extends the boot beyond the mask in $10:AFD9.
    // Keep the layers independent even when only one piece is equipped.
    private static void RestoreX2WalkContours(SpriteSheet.Frame layer, ArmorParts part)
    {
        var texture = layer.Texture;
        var pixels = texture.LockRectangle();
        try
        {
            int left = layer.SourceBox.Mins.X.Floor(), top = layer.SourceBox.Mins.Y.Floor();
            void Set(int x, int y, byte index)
            {
                if ((uint)(x - left) >= texture.Width || (uint)(y - top) >= texture.Height)
                    throw new System.IO.InvalidDataException("Unexpected X2 walking layer bounds.");
                Marshal.WriteByte(pixels.DataPointer, (y - top) * pixels.Pitch + x - left, index);
            }

            if (part == ArmorParts.Helmet)
            {
                Set(6, -18, 15);
                Set(7, -18, 15);
                Set(3, -17, 15);
            }
            else
            {
                Set(6, 3, 0);
                Set(6, 4, 0);
                Set(5, 6, 0);
            }
        }
        finally { texture.UnlockRectangle(); }
    }

    internal void PrecacheX2LifeImages(SpriteSheet weapons)
    {
        if (weapons.CurrentTexture?.Format != Format.A8R8G8B8)
            return;
        var colors = PrepareX2AtlasColors();
        colors[new Color(128, 128, 128, 255).ToBgra()] = 14;
        var source = weapons.GetFrameSequence("LifeUp");
        var indexed = weapons.AddFrameSquence("X2/LifeUp");
        SpriteSheet.Frame frame = null;
        for (int i = 0; i < source.Count; ++i)
        {
            if (i == 0 || source[i] != source[i - 1])
                frame = AddX2AtlasFrame(weapons, weapons.CurrentTexture, source[i].SourceBox,
                    source[i].Hitbox, colors, lifeUp: true);
            indexed.Add(frame);
        }
    }

    private SpriteSheet.Frame AddX2AtlasFrame(SpriteSheet sheet, ITexture source, Box crop, Box hitbox,
        Dictionary<int, byte> colors, int? shiftLeftFromY = null, bool blueStride = false, bool raisedHelmet = false,
        bool lifeUp = false)
    {
        int left = crop.Left.Floor(), top = crop.Top.Floor();
        int width = crop.Width.Floor(), height = crop.Height.Floor();
        // X2 $0D:FB4F. Tile $12 at (+5,-8) is mirrored into the
        // right-facing atlas. It sits one row higher than in $0D:FB0D.
        int tileX = -crop.Mins.X.Floor() - 5 - 8;
        int tileY = -crop.Mins.Y.Floor() - 8;
        if (left < 0 || top < 0 || left + width > source.Width || top + height > source.Height)
            throw new System.IO.InvalidDataException("X2 player crop exceeds the source atlas.");
        var texture = CreateEmptyTexture(width, height, Format.L8);
        try
        {
            int firstShiftedRow = shiftLeftFromY.HasValue ? shiftLeftFromY.Value + crop.Origin.Y.Floor() - top : height;
            var input = source.LockRectangle();
            try
            {
                var output = texture.LockRectangle();
                try
                {
                    for (int y = 0; y < height; ++y)
                    {
                        var row = input.DataPointer + (top + y) * input.Pitch + left * 4;
                        int shift = y >= firstShiftedRow ? 1 : 0;
                        for (int x = 0; x < width - shift; ++x)
                        {
                            bool raised = raisedHelmet && (uint)(x - tileX) < 8 && (uint)(y - tileY) < 8;
                            int offset = 4 * (x + shift) + (raised ? input.Pitch : 0);
                            byte color = colors.GetValueOrDefault(Marshal.ReadInt32(row, offset));
                            // X2 $0D:B2F2, tiles from $2D:9C60. The boot of
                            // the unarmed stride uses 8. Its firing twin
                            // ($14) and the upper armor keep index 6.
                            if (blueStride && y >= height - 10 && color == 6) color = 8;
                            // $0D:E427/E438 use slot 1 at the sides and chin.
                            // These four pixels share the atlas white with slot 13.
                            if (lifeUp && color == 13 && (x is 1 or 14 || y == 13)) color = 1;
                            Marshal.WriteByte(output.DataPointer, y * output.Pitch + x, color);
                        }
                        if (shift != 0)
                            Marshal.WriteByte(output.DataPointer, y * output.Pitch + width - 1, 0);
                    }
                }
                finally { texture.UnlockRectangle(); }
            }
            finally { source.UnlockRectangle(); }
            return sheet.AddPreparedFrame(texture, crop, hitbox);
        }
        catch
        {
            texture.Dispose();
            throw;
        }
    }
}
