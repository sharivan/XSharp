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

    // Corrections to the shared RGB panels in right-facing player coordinates.
    // Each layer must also work alone, including pixels hidden by another part.
    private static void RestoreX2ArmorContours(SpriteSheet.Frame layer, int image, ArmorParts part)
    {
        if (part == ArmorParts.Body || image is 0x08 or 0x0A or 0x21 or 0x28 or 0x2B && part != ArmorParts.Helmet ||
            image == 0x03 && part == ArmorParts.Arms)
            return;

        var texture = layer.Texture;
        var pixels = texture.LockRectangle();
        try
        {
            int left = layer.SourceBox.Mins.X.Floor(), top = layer.SourceBox.Mins.Y.Floor();
            int Offset(int x, int y)
            {
                if ((uint)(x - left) >= texture.Width || (uint)(y - top) >= texture.Height)
                    throw new System.IO.InvalidDataException("Unexpected X2 armor layer bounds.");
                return (y - top) * pixels.Pitch + x - left;
            }
            void Set(int x, int y, byte index) => Marshal.WriteByte(pixels.DataPointer, Offset(x, y), index);
            byte Get(int x, int y) => Marshal.ReadByte(pixels.DataPointer, Offset(x, y));

            switch (image, part)
            {
                case (0x27 or 0x2C, ArmorParts.None):
                    // $05:9609 and $0D:8210. The first wall pose and
                    // its shooting variant share the edge of the visor.
                    if (image == 0x2C) Set(-4, -16, 15);
                    Set(-4, -15, 15);
                    Set(4, -9, 5);
                    Set(5, -9, 15);
                    Set(6, -9, 5);
                    Set(4, -8, 15);
                    Set(5, -8, 5);
                    Set(6, -8, 15);
                    Set(5, -7, 12);
                    Set(6, -7, 15);
                    break;
                case (0x03, ArmorParts.Helmet): // $0D:F355, tile $02
                    Set(6, -18, 15);
                    Set(7, -18, 15);
                    Set(3, -17, 15);
                    break;
                case (0x03, ArmorParts.Legs): // $10:AFD9
                    Set(6, 3, 0);
                    Set(6, 4, 0);
                    Set(5, 6, 0);
                    break;
                case (0x08, ArmorParts.Helmet): // $0D:F3DE
                    Set(0, -7, 0);
                    break;
                case (0x0A, ArmorParts.Helmet): // $0D:F41C
                    Set(5, -8, 8);
                    Set(5, -7, 9);
                    // The unarmored boot is also part of the helmet base.
                    for (int y = 6; y <= 14; ++y)
                        for (int x = -8; x < 0; ++x)
                            if (Get(x, y) == 6) Set(x, y, 8);
                    break;
                case (0x21, ArmorParts.Helmet): // $0D:F717
                    Set(5, -20, 0);
                    Set(9, -18, 0);
                    break;
                case (0x28, ArmorParts.Helmet): // $0D:F822, tile $21
                    Set(3, -13, 15);
                    Set(2, -12, 14);
                    Set(3, -12, 15);
                    break;
                case (0x2A, ArmorParts.Helmet): // $0D:F870, right edge of tile $21
                    Set(-6, -16, 15);
                    for (int y = -15; y <= -12; ++y)
                    {
                        Set(-7, y, 15);
                        Set(-6, y, y < -13 ? (byte)13 : (byte)14);
                    }
                    break;
                case (0x2A, ArmorParts.Arms): // $10:A87E, below tile $1D
                    Set(-13, -3, 0);
                    break;
                case (0x2A, ArmorParts.Legs):
                    // $10:B282. Tile $0E starts at (0,7) behind $0D.
                    // Move the lower boot first so its source stays intact.
                    for (int y = 22; y >= 16; --y)
                    {
                        for (int x = 11; x >= 0; --x)
                            Set(x, y, Get(x - 1, y - 1));
                        Set(-1, y, 0);
                    }
                    Set(9, 16, 0);
                    Set(10, 16, 0);
                    for (int y = 15; y >= 7; --y)
                        for (int x = 0; x < (y == 15 ? 8 : 6); ++x)
                            Set(x, y, Get(x, y - 1));
                    Set(-1, 15, 0);
                    for (int x = 0; x < 5; ++x)
                        Set(x, 6, 0);
                    Set(6, 13, 15);
                    Set(7, 13, 14);
                    break;
                case (0x2B, ArmorParts.Helmet): // $0D:F89D
                    Set(8, -8, 0);
                    Set(7, -7, 0);
                    break;
            }
        }
        finally { texture.UnlockRectangle(); }
    }

    internal void PrecacheX2PickupImages(SpriteSheet weapons)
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
        PrecacheX2Hearts(weapons);
    }

    private static void PrecacheX2Hearts(SpriteSheet weapons)
    {
        var source = weapons.GetFrameSequence("HeartTank");
        if (source is not { Count: 44 }) return;
        var images = weapons.AddFrameSquence("X2/HeartTank");
        for (int i = 0; i < source.Count; i += 11)
        {
            // $0E:FEBD..FEF0. Tops relative to the slot are -8,-7,-6,-7.
            // The placed tank's common draw offset already adds eight.
            var crop = source[i].SourceBox;
            var box = new Box(crop.Origin.X, crop.Origin.Y - 1, crop.Left, crop.Top, crop.Width, crop.Height);
            var frame = images.AddFrame(box, source[i].Hitbox, 11, i == 0);
            if (i < 22 || frame.Texture == null) continue;

            // The shared atlas has a split rim on 02 and 03. Move just
            // the misplaced segment left in these private X2 crops.
            var pixels = frame.Texture.LockRectangle();
            try
            {
                for (int y = 0; y < 2; ++y)
                {
                    var row = pixels.DataPointer + y * pixels.Pitch;
                    int start = i == 22 ? 3 : 1;
                    for (int x = start; x < start + 6; ++x)
                        Marshal.WriteInt32(row, 4 * x, Marshal.ReadInt32(row, 4 * (x + 1)));
                    if (i == 22)
                        Marshal.WriteInt32(row, 4 * 9, 0);
                }
            }
            finally { frame.Texture.UnlockRectangle(); }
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
