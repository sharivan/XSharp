using System;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Engine;

/// <summary>Water bounds in integer pixels. The right and bottom bounds are exclusive.</summary>
[XSharp.Serialization.Serializable]
internal readonly record struct WaterWindow(int Left, int Right, int Top, int Bottom)
{
    internal int? SurfaceAt(int x) => x >= Left && x < Right ? Top : null;

    internal WaterWindow Translate(int x, int y) => new(Left + x, Right + x, Top + y, Bottom + y);

    // X1 $82:F033 starts the opaque part of BG3 at tile row 30.
    // $82:FCC8 subtracts another $B0. The $0E terrain stays fixed.
    internal const int X1Reference = 30 * 8 + 0xB0;

    // $82:FCC4..FCDF tests bit 15 after both subtractions wrap.
    internal static int X1ScrollY(int cameraY, int adjustment)
    {
        int difference = unchecked((short)(cameraY - adjustment - 0xB0));
        return System.Math.Clamp(difference, 0, 0x100);
    }

    // X2 $02:E3CA and $02:E413. The 16-bit reference survives visits
    // above the Y threshold. Equality at an X boundary selects the next row.
    internal static int X2Reference(int previous, int x, int y, bool finalCheckpoint)
    {
        if (y < 0x400)
            return previous != 0 ? previous : finalCheckpoint ? 0x5E0 : 0x272;
        return x switch
        {
            < 0x180 => 0x272,
            < 0x620 => 0x372,
            < 0x9E0 => 0x592,
            _ => 0x2C2
        };
    }

    // X3 type 2 $08, rows 0..2 at $06:DFF3. The source words are
    // inclusive right, left, inclusive bottom, then the initial upper Y.
    // Row 3 has no matching water materials or submerged playfield.
    internal static WaterWindow X3Row(int row) => row switch
    {
        0 => new(0x9C0, 0x1300, 0x3C0, 0x600),
        1 => new(0x600, 0xA00, 0x830, 0xA00),
        2 => new(0x1100, 0x1300, 0x200, 0x300),
        _ => throw new ArgumentOutOfRangeException(nameof(row))
    };

    internal static bool X3Suppressed(int scrollX, int playerY) => scrollX >= 0x1000 && playerY < 0x2C0; // $39:BA84

    internal static WaterWindow? X3(int stage, int scrollX, int playerY, int holdRemaining)
    {
        if (stage == 11) return X3Row(scrollX < 0x1000 ? 1 : 2);
        if (stage != 4 || X3Suppressed(scrollX, playerY)) return null;
        if (scrollX >= 0x1200 && holdRemaining == 0) return null; // $39:B876 releases the descriptor
        // $39:B800 seeds $500 without rebuilding. The following 254
        // visits rebuild for $501..$5FE. The 255th releases the window.
        var row = X3Row(0);
        return holdRemaining is > 0 and < 255 ? row with { Top = 0x5FF - holdRemaining } : row;
    }
}

internal readonly record struct WaterMarker(int Row, int X, int Y)
{
    // The initial ten camera columns ($00:DC59 and $00:DE43) also cover direct camera warps.
    internal bool InView(int left, int top) =>
        ((X & ~31) - (left & ~31)) is >= -32 and <= 256 && Y - top is >= -32 and < 256;

    internal bool RetainX3(int left, int top, Player player)
    {
        // $39:B7F3 precedes the ordinary right-edge and camera checks.
        if (Row == 0 && left >= 0x1200) return player.CrossingBossDoor;
        var window = WaterWindow.X3Row(Row);
        int right = window.Right - 1;
        if (unchecked((ushort)player.Origin.X.Floor()) >= right) return false; // $39:BA3F
        return unchecked((ushort)(left - 64)) < right && left > window.Left - 320 || // $39:BA15
            X - left is >= -64 and < 320 && Y - top is >= -64 and < 288; // $02:D58A
    }
}

public abstract partial class BaseEngine
{
    // $00:9DCC..9DF5 selects the BG3 resources for the rematch only in
    // the Bubble Crab room. The hub and the other boss rooms remain dry.
    private bool X2WaterRoom => CurrentStage is 3 or 10 || CurrentStage == 12 && (ObjectTile == 4 ||
        // The packaged fortress has only resource set 0-0-0. After a scene
        // transfer the live $1E actor can publish $1C/04 on $06:AC44's page.
        // Never infer water from an idle placement, the hub or the camera alone.
        ObjectTile == 0 && customLevel?.HasWaterDisplay == true &&
        Camera is { } camera && camera.Left == 256 && camera.Top == 1024 &&
        Boss is { Alive: true, MarkedToRemove: false } and IDynamicWaterSource source &&
        source.GetScrollReferenceY(camera.LeftTop).HasValue);

    // X2 $02:E394..E439. A single type 1/$20 controller survives a move
    // away from its marker. The checkpoint seeds the first reference only.
    internal void AdvanceX2WaterGate(bool restoreLegacy = false)
    {
        if (CurrentGame != OriginalGame.X2 || customLevel?.HasWaterDisplay != true ||
            Camera == null || Player is not { } player) return;
        if (!X2WaterRoom)
        {
            player.X2WaterActive = false;
            player.WaterReference = 0;
            player.SubmittedWaterScroll = player.DisplayedWaterScroll = null;
            return;
        }

        // $00:D02D bypasses positive-activity slots during door traversal.
        if (player.CrossingBossDoor && !restoreLegacy) return;
        player.X2WaterFirstFixedVisit = false;
        if (player.X2WaterActive != true)
        {
            int left = Camera.Left.Floor(), top = Camera.Top.Floor();
            bool admitted = restoreLegacy && player.WaterReference != 0;
            foreach (var marker in customLevel.X2WaterMarkers)
                if (marker.InView(left, top)) { admitted = true; break; }
            player.X2WaterActive = admitted;
            if (!admitted) return;
            if (CurrentStage == 10)
            {
                player.WaterReference = 0x2E2;
                player.X2WaterFirstFixedVisit = !restoreLegacy; // $02:E3C9 returns before writing scroll.
                return;
            }
        }
        if (CurrentStage != 10)
        {
            int? published = DynamicWaterSource?.GetScrollReferenceY(player.Origin);
            player.WaterReference = published is > 0 ? published.Value :
                WaterWindow.X2Reference(player.WaterReference, player.Origin.X.Floor(), player.Origin.Y.Floor(),
                    CurrentCheckpoint?.Point == 3);
        }
    }

    public bool UsesX3WaterReference => CurrentGame == OriginalGame.X3 && CurrentStage is 4 or 11;

    // $39:B6F5 claims bit 0 of $1F53 for one admitted marker. $39:BA84
    // suspends the claim without retiring the marker. $39:B85D releases it.
    internal void AdvanceX3WaterGate(bool restoreLegacy = false)
    {
        if (customLevel == null || !UsesX3WaterReference || Camera == null || Player is not { } player) return;
        var markers = customLevel.X3WaterMarkers;
        int left = Camera.Left.Floor(), top = Camera.Top.Floor();
        int index = player.X3WaterMarker.GetValueOrDefault() - 1;
        if ((uint)index < (uint)markers.Count &&
            (CurrentStage == 4 && WaterWindow.X3Suppressed(left, player.Origin.Y.Floor()) ||
             markers[index].RetainX3(left, top, player))) return;
        player.X3WaterMarker = 0;
        player.X3WaterOffset = 0;
        for (int i = 0; i < markers.Count; i++)
            if ((markers[i].InView(left, top) || restoreLegacy) && markers[i].RetainX3(left, top, player))
            {
                player.X3WaterMarker = i + 1;
                // $39:B708..B711 calls $BA4D once during regular setup in
                // stage $0B. Restoring a legacy marker is not a new setup.
                if (CurrentStage == 11 && !restoreLegacy)
                {
                    ApplyX3FortressWaterPalette(ForegroundPalette);
                    if (BackgroundPalette != ForegroundPalette)
                        ApplyX3FortressWaterPalette(BackgroundPalette);
                }
                break;
            }
    }

    // $39:BA4D..BA6C updates the shared map colors, before the window is
    // visible. Each completed graphics request passes $000C at $00:B65E
    // to $01:805B. Its empty list still sets $A1 for a full CGRAM upload.
    // Cleanup leaves the colors in place until another writer replaces them.
    private static void ApplyX3FortressWaterPalette(Palette palette)
    {
        if (palette?.Texture == null || palette.Capacity < 15) return;
        Span<Color> colors = stackalloc Color[15];
        palette.CopyColors(colors);
        // Packed BGR555 bits 12 and 13 map to bits 5 and 6 of the blue byte.
        colors[9].B |= 0x20;
        ReadOnlySpan<int> indices = [10, 11, 14];
        foreach (int index in indices)
            colors[index].B = (byte)((colors[index].B & ~0x20) | 0x40);
        palette.SetColors(9, colors[9..12]);
        palette.SetColors(14, colors[14..]);
    }

    // $39:B84F clears the live descriptor and bit 0 of $1F53 together.
    // A display query must never admit a marker or advance its controller.
    private WaterMarker? ActiveX3WaterMarker
    {
        get
        {
            if (customLevel == null || Player is not { } player || Camera == null) return null;
            int left = Camera.Left.Floor();
            int index = player.X3WaterMarker.GetValueOrDefault() - 1;
            var markers = customLevel.X3WaterMarkers;
            if ((uint)index >= (uint)markers.Count ||
                CurrentStage == 4 && WaterWindow.X3Suppressed(left, player.Origin.Y.Floor())) return null;
            var marker = markers[index];
            return marker.RetainX3(left, Camera.Top.Floor(), player) ? marker : null;
        }
    }

    // $02:DF16 always uses the stage/scroll line, even during the door drain.
    // Hosts without a level event stream supply the enabled native context.
    public int? CurrentX3WaterReference => X3Water.Surface(CurrentStage, Camera?.Left.Floor() ?? 0,
        UsesX3WaterReference && (customLevel == null || ActiveX3WaterMarker.HasValue));

    internal bool WaterFollowerEnabled => CurrentGame == OriginalGame.X1 && CurrentStage is 1 or 2 &&
        customLevel?.HasWaterFollower != false;

    internal bool WaterDescentEnabled => CurrentGame == OriginalGame.X2 && CurrentStage == 3 &&
        customLevel?.HasWaterDescent != false;

    internal IDynamicWaterSource DynamicWaterSource
    {
        get
        {
            if (customLevel?.NativeWaterControllersEnabled == false) return null;
            var descent = WaterDescentEnabled && Player?.WaterDescent?.Target is { Alive: true, MarkedToRemove: false } water
                ? water : null;
            // X2 $2A:F5A7 leaves the approach line in $1F40. Merely
            // admitting the boss does not replace it before $04:DA2D.
            if (Boss is { Alive: true, MarkedToRemove: false } and IDynamicWaterSource source &&
                (descent == null || Camera == null || source.GetSurfaceY(Camera.LeftTop).HasValue))
                return source;
            return descent;
        }
    }

    // $82:FCB6 seeds $1F2D with zero. $82:FCE4 branches past the delay
    // decrement and table advance on every visit. Reuse the saved water
    // reference for a live adjustment, independently of both frame clocks.
    private int X1WaterAdjustment => unchecked((short)(Player?.WaterReference ?? 0));

    /// <summary>Low byte for X1 actors and effects, or null without the stage controller.</summary>
    public byte? X1WaterTideOffset => CurrentGame == OriginalGame.X1 && CurrentStage == 1 && customLevel?.HasWaterDisplay != false
        ? unchecked((byte)X1WaterAdjustment) : null;

    internal int WaterTideOffset => X1WaterTideOffset ?? 0;

    /// <summary>Top of the current water display in world pixels. Contact uses native terrain probes separately.</summary>
    public int? CurrentWaterSurface => CurrentWaterWindow?.Top;

    /// <summary>Exclusive lower limit of the current water display in world pixels.</summary>
    public int? CurrentWaterBottom => CurrentWaterWindow?.Bottom;

    /// <summary>Returns null outside the active horizontal extent, including gaps between X1 pools.</summary>
    public int? CurrentWaterSurfaceAt(int worldX)
    {
        if (customLevel?.NativeWaterControllersEnabled == false || World == null || Camera == null) return null;
        if (CurrentGame == OriginalGame.X1 && CurrentStage is 2 or 11)
            return X1PoolWindowAt(worldX)?.Top;
        return CurrentWaterWindow?.SurfaceAt(worldX);
    }

    private WaterWindow? X1PoolWindowAt(int worldX)
    {
        var layout = World.ForegroundLayout;
        int viewTop = Camera.Top.Floor(), viewBottom = viewTop + Camera.Height.Floor();
        int center = (viewTop + viewBottom) / 2;
        int left = worldX & ~15;
        WaterWindow? best = null;
        // X1/02 keeps source scenes below the route. Equipping Homing Torpedo
        // can place two different surface rows in one column of the live map.
        for (int row = 0; row < layout.MapRowCount; row++)
        {
            var material = layout.GetMapAtCell(row, worldX >> 4)?.CollisionData;
            if (material != CollisionData.WATER_SURFACE && !(CurrentStage == 11 && material == CollisionData.WATER)) continue;
            int y = CurrentStage == 11 ? 0x300 : row * 16;
            while (layout.GetMapAtCell(row + 1, worldX >> 4)?.CollisionData == CollisionData.WATER) row++;
            int bottom = (row + 1) * 16;
            if (y > viewBottom || bottom <= viewTop) continue;
            if (best == null || System.Math.Abs(y - center) < System.Math.Abs(best.Value.Top - center))
                best = new(left, left + 16, y, bottom);
        }
        return best;
    }

    private WaterWindow? CurrentWaterWindow
    {
        get
        {
            if (Camera == null || World?.ForegroundLayout is not { } layout || customLevel?.NativeWaterControllersEnabled == false)
                return null;
            int left = Camera.Left.Floor(), right = left + Camera.Width.Floor();
            if (CurrentGame == OriginalGame.X2 && customLevel?.HasWaterDisplay == true &&
                (!X2WaterRoom || !Editing && Player is { X2WaterActive: not true })) return null;
            if (DynamicWaterSource?.GetSurfaceY(Camera.LeftTop) is int line)
                return new(0, layout.Width, line, layout.Height);
            if (customLevel?.HasWaterDisplay == false && !(CurrentGame == OriginalGame.X1 && CurrentStage is 2 or 11))
                return null;

            switch (CurrentGame, CurrentStage)
            {
                case (OriginalGame.X1, 1):
                    // $82:FCC4 reads the full adjustment word. The splash
                    // and Amenhopper deliberately use only its low byte.
                    return new(0, layout.Width, WaterWindow.X1Reference + X1WaterAdjustment, layout.Height);
                case (OriginalGame.X1, 2 or 11):
                    WaterWindow? first = null;
                    for (int x = left & ~15; x < right; x += 16)
                        if (X1PoolWindowAt(x) is { } segment)
                        {
                            if (first == null || segment.Top < first.Value.Top)
                                first = segment;
                            else if (segment.Top == first.Value.Top)
                                first = first.Value with { Right = segment.Right, Bottom = System.Math.Max(first.Value.Bottom, segment.Bottom) };
                        }
                    return first;
                case (OriginalGame.X2, 3 or 12):
                    if (!X2WaterRoom) return null;
                    int reference = Player?.WaterReference ?? 0;
                    if (reference == 0)
                        reference = WaterWindow.X2Reference(0, Player?.Origin.X.Floor() ?? left, Player?.Origin.Y.Floor() ?? 0,
                            CurrentCheckpoint?.Point == 3);
                    return new(0, layout.Width, reference, layout.Height);
                case (OriginalGame.X2, 10):
                    return new(0, layout.Width, 0x2E2, layout.Height); // $02:E3C4
                case (OriginalGame.X3, 4 or 11):
                    // Standalone geometry queries have no live camera event stream.
                    if (customLevel != null && Player != null && !Editing)
                    {
                        if (ActiveX3WaterMarker is not { } marker) return null;
                        // $39:B7D1 selects BG3 by descriptor row. The $1000
                        // scroll split belongs to $02:DF16 alone.
                        if (marker.Row != 0 || CurrentStage != 4) return WaterWindow.X3Row(marker.Row);
                    }
                    int hold = 0;
                    if (CurrentStage == 4 && Player is { CrossingBossDoor: true })
                    {
                        // Keep the original row visible while the door is closing.
                        hold = 255;
                        foreach (var entity in Entities)
                            if (entity is BossDoor { PostCloseHoldFrames: 255, PostCloseHoldRemaining: > 0 } door)
                            {
                                hold = door.PostCloseHoldRemaining;
                                break;
                            }
                    }
                    return WaterWindow.X3(CurrentStage, left, Player?.Origin.Y.Floor() ?? Camera.Top.Floor(), hold);
                default:
                    return null;
            }
        }
    }
}
