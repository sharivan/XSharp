using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Graphics.X1;

namespace XSharp.Enemies.X1;

/// <summary>X1 Intro portrait assembly $7A. The existing atlases already
/// contain the composed images in their final on-screen orientation.</summary>
internal static class IntroPortraitArt
{
    internal const string PlayerSheet = "X1IntroPlayer";
    internal const int RecoilStart = 5; // after the five $66 poses

    // $66 uses a kneeling actor, not the ordinary low-health walk cycle.
    // The three head angles and closed eyes share the same foot position.
    internal static void AddPlayerFrames(SpriteSheet sheet)
    {
        var poses = sheet.AddFrameSquence("Rescue");
        foreach (int left in new[] { 794, 885, 825, 854 })
            poses.AddFrame(11, 11, left, 70, 25, 27, 1, false);
        var grip = poses.AddFrame(9, 18, 918, 10, 19, 42, 1, false);
        // Assembly $66, image 4. Only this cell's helmet highlight uses
        // different blue indices. Leave the atlas and shared palette intact.
        if (grip.Precached && grip.Texture is { Format: Format.L8, Width: >= 19, Height: >= 42 } texture)
        {
            var data = texture.LockRectangle();
            try
            {
                RemapPair(data.DataPointer + data.Pitch + 5, 4, 5);
                RemapPair(data.DataPointer + 2 * data.Pitch + 4, 8, 7);
            }
            finally { texture.UnlockRectangle(); }
        }

        // $00:51..53 use different pivots from the gameplay recoil.
        // $81:F103 retires the spark effect immediately during capture.
        // Use the clear upper and lower portions of two existing cells.
        var recoil = sheet.AddFrameSquence("Recoil");
        recoil.AddFrame(12, 18, 478, 157, 26, 36);
        recoil.AddFrame(16, 15, 509, 159, 29, 34);
        var upper = recoil.AddFrame(17, 25, 578, 149, 32, 35);
        var lower = recoil.AddFrame(17, -10, 654, 184, 32, 13);
        RestoreFlashIndices(upper, 0, 35);
        RestoreFlashIndices(lower, 35, 13);

        static void RemapPair(IntPtr pair, byte source, byte target)
        {
            if (Marshal.ReadByte(pair) != source || Marshal.ReadByte(pair, 1) != source)
                return;
            Marshal.WriteByte(pair, target);
            Marshal.WriteByte(pair, 1, target);
        }
    }

    // The sheet shares one white between the bright outline and two
    // glove accents. OBJ bank zero distinguishes indices 1 and 13.
    private static void RestoreFlashIndices(SpriteSheet.Frame frame, int top, int height)
    {
        if (!frame.Precached || frame.Texture is not { Format: Format.L8, Width: >= 32 } texture ||
            texture.Height < height)
            return;
        var data = texture.LockRectangle();
        try
        {
            for (int row = 0; row < height; row++)
            {
                var line = data.DataPointer + row * data.Pitch;
                for (int x = 0; x < 32; x++)
                {
                    int y = top + row;
                    bool accent = y is >= 26 and <= 28 && x is >= 3 and <= 8 ||
                        y is >= 23 and <= 25 && x >= 24 || y == 26 && x >= 28;
                    if (!accent && Marshal.ReadByte(line, x) == 13)
                        Marshal.WriteByte(line, x, 1);
                }
            }
        }
        finally { texture.UnlockRectangle(); }
    }

    internal const string Key = "X1IntroPortrait";

    // The gameplay grays would drop the portrait's $808080 pixels to
    // transparent. Keep the face independent of armor and weapon swaps.
    private static readonly Color[] PlayerColors =
    [
        Color.Transparent, Color.FromBgra(0xFFE0E0E0), Color.FromBgra(0xFFF04010),
        Color.FromBgra(0xFF78D8F0), Color.FromBgra(0xFF50A0F0), Color.FromBgra(0xFF1858B0),
        Color.FromBgra(0xFF0040F0), Color.FromBgra(0xFF203080), Color.FromBgra(0xFFF8B080),
        Color.FromBgra(0xFFB86048), Color.FromBgra(0xFF804020), Color.FromBgra(0xFF808080),
        Color.FromBgra(0xFF181818)
    ];

    internal static string PaletteFor(int image) => image switch
    {
        >= 0 and <= 3 => Key + "X",
        4 => Key + "Vile",
        >= 5 and <= 11 => Key + "Zero",
        _ => throw new ArgumentOutOfRangeException(nameof(image))
    };

    internal static Color[] ColorsFor(int image) => image switch
    {
        >= 0 and <= 3 => PlayerColors,
        4 => RoadAttackerPassenger.Colors,
        >= 5 and <= 11 => ZeroX1Art.Colors,
        _ => throw new ArgumentOutOfRangeException(nameof(image))
    };

    internal static void Precache(BaseEngine engine)
    {
        if (engine.GetSpriteSheetByName(Key) != null)
            return;

        var actor = engine.CreateSpriteSheet(PlayerSheet, true, true);
        actor.CurrentPalette = engine.GetPaletteByName("x1NormalPalette") ??
            engine.PrecachePalette("x1NormalPalette", XSharp.Engine.Entities.Player.PALETTE);
        var palette = XSharp.Engine.Entities.Player.PALETTE.ToArray();
        palette[13] = palette[1];
        palette[14] = Color.FromBgra(0xFF808080);
        engine.PrecachePalette(PlayerSheet, palette);
        actor.CurrentTexture = engine.CreateImageTextureFromAsset("Sprites.X.ArmorAtlas.png");
        try { AddPlayerFrames(actor); }
        finally { actor.ReleaseCurrentTexture(); }

        var sheet = engine.CreateSpriteSheet(Key, true, true);
        try
        {
            AddFrames(sheet, image =>
            {
                sheet.ReleaseCurrentTexture();
                sheet.CurrentPalette = engine.PrecachePalette(PaletteFor(image), ColorsFor(image));
                sheet.CurrentTexture = image == 0
                    ? engine.CreateImageTextureFromAsset("Sprites.X.ArmorAtlas.png")
                    : engine.CreateImageTextureFromEmbeddedResource(typeof(IntroPortraitArt).Assembly,
                        image == 4 ? "Sprites.Enemies.Bosses.X1.Vile.png" : "Sprites.NPC.zero.png");
            });
        }
        finally
        {
            sheet.ReleaseCurrentTexture();
        }
    }

    internal static void AddFrames(SpriteSheet sheet, Action<int> selectAtlas = null)
    {
        var frames = sheet.AddFrameSquence("Original");
        selectAtlas?.Invoke(0);
        for (int i = 0; i < 4; i++)
            frames.AddFrame(798 + 34 * i, 2992, 32, 32);

        selectAtlas?.Invoke(4);
        frames.AddFrame(179, 80, 32, 32);

        // Zero's mouth is the second atlas cell, after both blink images
        // in assembly order ($90:F08E, F09F, F0B8, F0D1).
        selectAtlas?.Invoke(5);
        frames.AddFrame(6, 236, 32, 32);
        frames.AddFrame(74, 236, 32, 32);
        frames.AddFrame(108, 236, 32, 32);
        frames.AddFrame(40, 236, 32, 32);

        // The wounded portraits in $7A are 9 (base), 10 (forehead)
        // and 11 (forehead and mouth). The first two swap atlas order.
        frames.AddFrame(176, 236, 32, 32);
        frames.AddFrame(142, 236, 32, 32);
        frames.AddFrame(210, 236, 32, 32);
    }
}
