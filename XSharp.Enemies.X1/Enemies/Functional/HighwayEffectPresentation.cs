using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Tombot;
using XSharp.Gameplay.X1;

namespace XSharp.Enemies.X1;

/// <summary>Composes each road impact from the existing X1 smoke frames in a single effect slot.</summary>
internal static class HighwayEffectPresentation
{
    private const int LayerCount = 6;
    private readonly record struct Part(int Frame, int X, int Y);

    // Sheet $17, images 8..14. The component tiles are the same as images
    // 3..7 (Expand frames 0..4). Coordinates are relative to the break,
    // before applying each frame's pivot. Earlier parts cover later ones.
    private static readonly Part[][] Images =
    [
        [new(0, -21, 13), new(0, -14, 3), new(0, -20, -9), new(0, -17, -20)],
        [new(1, -20, -25), new(1, -18, -3), new(1, -25, -15), new(1, -24, 8)],
        [new(0, -11, -16), new(0, -12, 5), new(2, -24, 7), new(2, -18, -4), new(2, -25, -16), new(2, -20, -26)],
        [new(1, -15, -21), new(3, -24, 6), new(1, -17, 0), new(3, -25, -17), new(3, -20, -27), new(3, -18, -5)],
        [new(2, -17, -1), new(2, -15, -22), new(4, -24, 5), new(4, -25, -18), new(4, -18, -6), new(4, -20, -28)],
        [new(3, -17, -4), new(3, -15, -25)],
        [new(4, -17, -5), new(4, -15, -26)]
    ];

    internal static void Precache(BaseEngine engine) => engine.PrecacheEntityAssets<TombotTakeoffDust>();

    internal static void Configure(BaseEngine engine, Sprite effect)
    {
        effect.SpriteSheet = engine.GetSpriteSheetByName("TombotDust");
        effect.MirrorAnimationFromDirection = false;
        effect.SetAnimationNames(("Expand", LayerCount));
    }

    internal static void Apply(Sprite effect, HighwayCollapseEffectMotion motion)
    {
        var parts = Images[motion.Image - 8];
        bool mirror = (motion.Attributes & 0x40) != 0;
        for (int i = 0; i < LayerCount; i++)
        {
            var animation = effect.GetAnimation(i);
            animation.Visible = i < parts.Length;
            if (!animation.Visible)
                continue;

            var part = parts[parts.Length - 1 - i];
            var frame = X1TombotDustArtData.Frames[part.Frame];
            int x = part.X + frame.OriginX;
            animation.Offset = (mirror ? -x : x, part.Y + frame.OriginY);
            animation.Mirrored = mirror;
            animation.CurrentFrame = part.Frame;
        }
    }
}
