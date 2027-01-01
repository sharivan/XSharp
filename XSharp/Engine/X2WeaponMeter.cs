using System;
using System.IO;
using System.Runtime.InteropServices;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private const string X2MeterSheet = "X2 Weapon Meter";
    internal enum X2MeterPiece { Top, Filled, Empty, Bottom, ChainBottom }

    // $08:BF8E selects the OBJ row at CGRAM $B0. The frame uses colors
    // 1, 11 and 13..15 even when the weapon itself has no projectile art.
    private static Color[] X2MeterColors(string id)
    {
        var (white, fill, outline) = id switch
        {
            CrystalHunterWeaponId => (0x7FFF, 0x404D, 0x0C63),
            BubbleSplashWeaponId => (0x7FFF, 0x4157, 0x0C63),
            SilkShotWeaponId => (0x7FFF, 0x479C, 0x0C63),
            SpinWheelWeaponId or SonicSlicerWeaponId or ItemTracerWeaponId => (0x7FFF, 0x08F7, 0x0C63),
            StrikeChainWeaponId => (0x739C, 0x5E3D, 0x0C63),
            MagnetMineWeaponId => (0x7BDE, 0x12FC, 0x10A6),
            SpeedBurnerWeaponId => (0x7FFF, 0x08FC, 0x0C63),
            GigaCrushWeaponId => (0x7BDE, 0x137F, 0x10A6),
            _ => throw new ArgumentOutOfRangeException(nameof(id))
        };
        static Color Decode(int word) => new((word & 31) << 3, (word >> 5 & 31) << 3, (word >> 10 & 31) << 3, 255);
        var colors = new Color[16];
        colors[1] = Decode(white);
        colors[11] = Decode(fill);
        colors[13] = Decode(0x6318);
        colors[14] = Decode(0x4631);
        colors[15] = Decode(outline);
        return colors;
    }

    internal void PrecacheX2WeaponMeter(ITexture source)
    {
        if (source?.Format != Format.A8R8G8B8 || !AssetExistsForPrecache("HUD/X2/WeaponIcons.json"))
            return;
        foreach (string id in X2MenuWeaponIds)
            PrecachePalette(X2MeterSheet + id, X2MeterColors(id), raiseExceptionIfNameAlreadyExists: false);
        var sheet = CreateSpriteSheet(X2MeterSheet, true, true);
        var input = source.LockRectangle();
        try
        {
            Add(0, 4);
            Add(20, 2);
            Add(22, 2);
            Add(4, 16);
            Add(4, 16, chain: true);
        }
        finally { source.UnlockRectangle(); }

        void Add(int top, int height, bool chain = false)
        {
            const int width = 14;
            var texture = CreateEmptyTexture(width, height, Format.L8);
            try
            {
                var output = texture.LockRectangle();
                try
                {
                    for (int y = 0; y < height; ++y)
                    {
                        var row = input.DataPointer + (top + y) * input.Pitch;
                        for (int x = 0; x < width; ++x)
                        {
                            // The lower cap has two grays which coincide on
                            // the life bar. Strike Chain mirrors its corner.
                            int pixel = Marshal.ReadInt32(row, x * 4);
                            int index = (pixel >> 24) == 0 ? 0 : (pixel & 0xFFFFFF) switch
                            {
                                0xF8F8F8 => 1,
                                0xF8C000 => 11,
                                0x888888 when top == 4 && (y == 0 || y == 13 && x == (chain ? 12 : 1)) => 13,
                                0x888888 => 14,
                                0x181818 => 15,
                                _ => throw new InvalidDataException("Unknown health meter shade.")
                            };
                            Marshal.WriteByte(output.DataPointer, y * output.Pitch + x, (byte)index);
                        }
                    }
                }
                finally { texture.UnlockRectangle(); }
                sheet.AddPreparedFrame(texture, new Box(0, top, 0, top, width, height), Box.EMPTY_BOX);
            }
            catch
            {
                texture.Dispose();
                throw;
            }
        }
    }

    internal bool RenderX2WeaponMeter(Animation animation, IRenderTarget target,
        SpecialWeaponDefinition weapon, X2MeterPiece piece)
    {
        if (CurrentGame != OriginalGame.X2 || weapon?.SourceGame != OriginalGame.X2 ||
            GetSpriteSheetByName(X2MeterSheet) is not { } sheet ||
            GetPaletteByName(X2MeterSheet + weapon.Id) is not { } palette)
            return false;
        if (piece == X2MeterPiece.Bottom && weapon.Id == StrikeChainWeaponId)
            piece = X2MeterPiece.ChainBottom;
        animation.Render(target, sheet.GetFrame((int)piece), presentationPalette: palette);
        return true;
    }
}
