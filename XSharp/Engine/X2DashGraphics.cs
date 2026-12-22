using System;
using System.IO;
using System.Runtime.InteropServices;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal const string X2DashResource = "Players/X2/Dash.bin";
    private static readonly ArmorParts[] X2DashSlots =
        [ArmorParts.None, ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Legs, ArmorParts.Body];
    private readonly SpriteSheet.Frame[,] x2DashLayers = new SpriteSheet.Frame[6, 5];
    internal bool UsesX2DashBase => x2DashLayers[0, 0] != null &&
        PlayerArmorEquipment.Helmet?.Game is null or OriginalGame.X2;

    private void PrecacheX2DashGraphics(SpriteSheet armor)
    {
        Array.Clear(x2DashLayers);
        if (!AssetExistsForPrecache(X2DashResource))
            return;

        using var stream = OpenAssetForPrecache(X2DashResource);
        BuildX2DashGraphics(armor, stream);
    }

    internal void BuildX2DashGraphics(SpriteSheet armor, Stream stream)
    {
        ReadX2DashLayers(stream, (image, part, indices) =>
        {
            var texture = CreateEmptyTexture(64, 64);
            try
            {
                var row = texture.LockRectangle();
                try
                {
                    for (int y = 0; y < 64; y++)
                        Marshal.Copy(indices, y * 64, IntPtr.Add(row.DataPointer, y * row.Pitch), 64);
                }
                finally { texture.UnlockRectangle(); }
                x2DashLayers[image - 54, Array.IndexOf(X2DashSlots, part)] =
                    armor.AddPreparedFrame(texture, new Box(26, 16, 0, 0, 64, 64));
            }
            catch
            {
                texture.Dispose();
                throw;
            }
        });
    }

    // The same DMA payload backs 54/55/57/58. Only the OBJ lists change.
    // Sheet 18 (helmet) includes the full spark in image 58, unlike sheet 00.
    private static void ReadX2DashLayers(Stream stream, Action<byte, ArmorParts, byte[]> accept)
    {
        byte[] tiles = new byte[1184 + 1248 + 1280];
        stream.ReadExactly(tiles);
        Span<byte> entries = stackalloc byte[32 * 4];
        for (byte image = 54; image <= 59; image++)
        {
            var source = image switch
            {
                56 => tiles.AsSpan(1184, 1248),
                59 => tiles.AsSpan(2432, 1280),
                _ => tiles.AsSpan(0, 1184)
            };
            foreach (var part in X2DashSlots)
            {
                int count = stream.ReadByte();
                if (count is < 1 or > 32)
                    throw new InvalidDataException("Invalid X2 dash assembly.");
                var objects = entries[..(4 * count)];
                stream.ReadExactly(objects);
                byte[] indices = new byte[64 * 64];
                SnesTileRenderer.DrawSpriteAssembly(indices, 64, 26, 16, source, objects, mirror: true);
                accept(image, part, indices);
            }
        }
    }

    internal void RenderX2Dash(Animation animation, IRenderTarget target, byte image, SpriteSheet.Frame fallback)
    {
        // Shared right-facing cells anchor 5 px behind and 1 px above images
        // 56/59. Recovery uses the same source as 54/57 with a different pivot.
        var origin = animation.DrawOrigin;
        int left = image is 56 or 59 ? -15 : -10;
        int top = image is 56 or 59 ? -9 : -15;
        var correction = new Vector(left, top) - fallback.SourceBox.Mins;
        if (animation.Mirrored || animation.Sprite.MirrorAnimationFromDirection &&
            animation.Sprite.Direction != animation.Sprite.DefaultDirection)
            correction = new Vector(-correction.X, correction.Y);

        var equipment = PlayerArmorEquipment;
        TryGetPlayerArmorLayers(fallback, equipment, out var shared);
        Draw(equipment.Helmet?.Game, equipment.Helmet != null ? 1 : 0, shared.Base ?? fallback);
        Draw(equipment.Arms?.Game, 2, shared.Arms);
        Draw(equipment.Legs?.Game, 3, shared.Legs);
        Draw(equipment.Body?.Game, 4, shared.Body);

        void Draw(OriginalGame? game, int slot, SpriteSheet.Frame cell)
        {
            if ((slot == 0 || game == OriginalGame.X2) && x2DashLayers[image - 54, slot] is { } native)
                animation.Render(target, native);
            else if (cell != null)
                animation.Render(target, cell, origin + correction);
        }
    }
}
