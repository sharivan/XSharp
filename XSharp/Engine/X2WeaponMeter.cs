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
    // All three games use the same indexed pieces. Keep the existing sheet
    // name so a device reset can resolve resources created by the X2 HUD.
    private const string MeterSheet = "X2 Weapon Meter";
    private const string X1BossMeter = "X1 Boss Meter";
    internal enum X2MeterPiece { Top, Filled, Empty, Bottom, ChainBottom }

    // The weapon HUD writers ($80:D90B, $00:D5D1 and $03:919F) use
    // OBJ3, except for Hyper Charge which uses the common OBJ2 row.
    private static Color[] WeaponMeterColors(OriginalGame game, string id)
    {
        var (white, fill, outline) = id switch
        {
            HomingTorpedoWeaponId => (0x7FFF, 0x52F1, 0x0C63),
            ChameleonStingWeaponId => (0x7FFF, 0x03D6, 0x0C63),
            RollingShieldWeaponId => (0x7FFF, 0x621F, 0x0C63),
            FireWaveWeaponId => (0x7FFF, 0x39FF, 0x0C63),
            StormTornadoWeaponId => (0x7FFF, 0x7699, 0x0C63),
            ElectricSparkWeaponId => (0x7FFF, 0x2FFC, 0x0C63),
            BoomerangCutterWeaponId => (0x7FFF, 0x66D4, 0x0C63),
            ShotgunIceWeaponId => (0x7FFF, 0x6F91, 0x0C63),
            CrystalHunterWeaponId => (0x7FFF, 0x404D, 0x0C63),
            BubbleSplashWeaponId => (0x7FFF, 0x4157, 0x0C63),
            SilkShotWeaponId => (0x7FFF, 0x479C, 0x0C63),
            SpinWheelWeaponId or SonicSlicerWeaponId or ItemTracerWeaponId => (0x7FFF, 0x08F7, 0x0C63),
            StrikeChainWeaponId => (0x739C, 0x5E3D, 0x0C63),
            MagnetMineWeaponId => (0x7BDE, 0x12FC, 0x10A6),
            SpeedBurnerWeaponId => (0x7FFF, 0x08FC, 0x0C63),
            GigaCrushWeaponId => (0x7BDE, 0x137F, 0x10A6),
            AcidBurstWeaponId => (0x739C, 0x620C, 0x1084),
            ParasiticBombWeaponId => (0x739C, 0x4388, 0x1084),
            TriadThunderWeaponId => (0x739C, 0x2108, 0x1084),
            SpinningBladeWeaponId => (0x739C, 0x129C, 0x1084),
            RaySplasherWeaponId => (0x739C, 0x0318, 0x1084),
            GravityWellWeaponId => (0x739C, 0x608C, 0x1084),
            FrostShieldWeaponId => (0x739C, 0x039C, 0x1084),
            TornadoFangWeaponId => (0x739C, 0x011C, 0x1080),
            HyperChargeWeaponId or X1BossMeter => (0x7FFF, 0x031F, 0x0C63),
            _ => throw new ArgumentOutOfRangeException(nameof(id))
        };
        static Color Decode(int word) => new((word & 31) << 3, (word >> 5 & 31) << 3, (word >> 10 & 31) << 3, 255);
        var colors = new Color[16];
        colors[1] = Decode(white);
        colors[11] = Decode(fill);
        var (light, dark) = (game, id) switch
        {
            (OriginalGame.X3, TriadThunderWeaponId) => (0x5294, 0x318C),
            (OriginalGame.X3, not HyperChargeWeaponId) => (0x6318, 0x4210),
            _ => (0x6318, 0x4631)
        };
        colors[13] = Decode(light);
        colors[14] = Decode(dark);
        colors[15] = Decode(outline);
        return colors;
    }

    private static string MeterPaletteName(OriginalGame game, string id) => game switch
    {
        OriginalGame.X1 => "X1 Weapon Meter" + id,
        OriginalGame.X3 => "X3 Weapon Meter" + id,
        _ => MeterSheet + id
    };

    internal void PrecacheWeaponMeter(ITexture source)
    {
        if (source?.Format != Format.A8R8G8B8)
            return;
        bool Prepare(OriginalGame game, string[] ids)
        {
            if (!AssetExistsForPrecache($"HUD/{game}/WeaponIcons.json"))
                return false;
            foreach (string id in ids)
                PrecachePalette(MeterPaletteName(game, id), WeaponMeterColors(game, id), raiseExceptionIfNameAlreadyExists: false);
            return true;
        }
        bool available = Prepare(OriginalGame.X2, X2MenuWeaponIds);
        if (Prepare(OriginalGame.X1, X1MenuWeaponIds))
        {
            available = true;
            PrecachePalette(X1BossMeter, WeaponMeterColors(OriginalGame.X1, X1BossMeter), raiseExceptionIfNameAlreadyExists: false);
        }
        available |= Prepare(OriginalGame.X3, X3MenuWeaponIds);
        if (!available)
            return;
        var sheet = CreateSpriteSheet(MeterSheet, true, true);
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

    // Unlike the player's cap, the X1 boss cap distinguishes grays 13 and 14.
    internal bool RenderX1BossCap(Animation animation, IRenderTarget target)
    {
        if (GetSpriteSheetByName(MeterSheet) is not { } sheet || GetPaletteByName(X1BossMeter) is not { } palette)
            return false;
        animation.Render(target, sheet.GetFrame((int)X2MeterPiece.Bottom), presentationPalette: palette);
        return true;
    }

    internal bool RenderWeaponMeter(Animation animation, IRenderTarget target,
        SpecialWeaponDefinition weapon, X2MeterPiece piece)
    {
        if (weapon?.SourceGame != CurrentGame ||
            GetSpriteSheetByName(MeterSheet) is not { } sheet ||
            GetPaletteByName(MeterPaletteName(CurrentGame, weapon.Id)) is not { } palette)
            return false;
        if (piece == X2MeterPiece.Bottom && weapon.Id == StrikeChainWeaponId)
            piece = X2MeterPiece.ChainBottom;
        animation.Render(target, sheet.GetFrame((int)piece), presentationPalette: palette);
        return true;
    }
}
