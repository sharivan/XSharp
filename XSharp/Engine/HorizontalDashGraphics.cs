using System;
using System.Collections.Generic;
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
    internal const string X3DashResource = "Players/X3/Dash.bin";
    private static readonly ArmorParts[] DashSlots =
        [ArmorParts.None, ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Legs, ArmorParts.Body];
    private readonly Dictionary<OriginalGame, SpriteSheet.Frame[,]> dashLayers = new();

    internal bool UsesNativeDashBase(OriginalGame game) =>
        dashLayers.ContainsKey(PlayerArmorEquipment.Helmet?.Game ?? game);

    private void PrecacheHorizontalDashGraphics(SpriteSheet armor)
    {
        dashLayers.Clear();
        Load(OriginalGame.X2, X2DashResource);
        Load(OriginalGame.X3, X3DashResource);

        void Load(OriginalGame game, string path)
        {
            if (!AssetExistsForPrecache(path))
                return;
            using var stream = OpenAssetForPrecache(path);
            BuildDashGraphics(game, armor, stream);
        }
    }

    internal void BuildDashGraphics(OriginalGame game, SpriteSheet armor, Stream stream)
    {
        var layers = new SpriteSheet.Frame[6, DashSlots.Length];
        ReadDashLayers(game, stream, (image, part, indices) =>
            layers[image - 54, Array.IndexOf(DashSlots, part)] = AddIndexedPlayerFrame(armor, indices, 26, 16));
        dashLayers[game] = layers;
    }

    private SpriteSheet.Frame AddIndexedPlayerFrame(SpriteSheet armor, byte[] indices, int originX, int originY)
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
            return armor.AddPreparedFrame(texture, new Box(originX, originY, 0, 0, 64, 64));
        }
        catch
        {
            texture.Dispose();
            throw;
        }
    }

    // The same DMA payload backs 54/55/57/58. Only the OBJ lists change.
    // The spark differs between games even on the helmet sheet.
    private static void ReadDashLayers(OriginalGame game, Stream stream, Action<byte, ArmorParts, byte[]> accept)
    {
        bool x3 = game == OriginalGame.X3;
        int startup = x3 ? 1248 : 1184;
        byte[] tiles = new byte[startup + 1248 + (x3 ? 1312 : 1280)];
        stream.ReadExactly(tiles);
        Span<byte> entries = stackalloc byte[32 * 4];
        for (byte image = 54; image <= 59; image++)
        {
            var source = image switch
            {
                56 => tiles.AsSpan(startup, 1248),
                59 => tiles.AsSpan(startup + 1248),
                _ => tiles.AsSpan(0, startup)
            };
            foreach (var part in DashSlots)
                accept(image, part, ReadPlayerLayer(stream, source, entries, x3, 26, 16));
        }
    }

    private static byte[] ReadPlayerLayer(Stream stream, ReadOnlySpan<byte> source, Span<byte> entries,
        bool x3, int originX, int originY)
    {
        int count = stream.ReadByte();
        if (count is < 1 or > 32)
            throw new InvalidDataException("Invalid player sprite assembly.");
        var objects = entries[..(4 * count)];
        stream.ReadExactly(objects);
        byte[] indices = new byte[64 * 64];
        SnesTileRenderer.DrawSpriteAssembly(indices, 64, originX, originY, source, objects, mirror: true);
        // X3's native palette reverses the two white slots in Player.PALETTE.
        if (x3)
            for (int i = 0; i < indices.Length; i++)
                indices[i] = indices[i] switch { 1 => 13, 13 => 1, _ => indices[i] };
        return indices;
    }

    internal void RenderHorizontalDash(Animation animation, IRenderTarget target, OriginalGame profile, byte image, SpriteSheet.Frame fallback)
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
        Draw(equipment.Helmet?.Game ?? profile, equipment.Helmet != null ? 1 : 0, shared.Base ?? fallback);
        Draw(equipment.Arms?.Game, 2, shared.Arms);
        Draw(equipment.Legs?.Game, 3, shared.Legs);
        Draw(equipment.Body?.Game, 4, shared.Body);

        void Draw(OriginalGame? game, int slot, SpriteSheet.Frame cell)
        {
            if (game.HasValue && dashLayers.TryGetValue(game.Value, out var layers))
                animation.Render(target, layers[image - 54, slot]);
            else if (cell != null)
                animation.Render(target, cell, origin + correction);
        }
    }
}
