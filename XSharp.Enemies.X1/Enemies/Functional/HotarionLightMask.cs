using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X1;

/// <summary>One prepared, backend-independent shadow adapter for all live fireflies.
/// Window bytes are checked against isolated source execution; SNES layer/fixed-color math is not emulated here.</summary>
public sealed class HotarionLightMask : Entity, ISceneOverlayEntity
{
    private const string Sheet = "X1 Hotarion Scene Mask";
    [NotSerializable] private int[] pixels;
    [NotSerializable] private ITexture lastTexture;
    [NotSerializable] private long renderedFrame;
    [Precache]
    internal static void Precache()
    {
        int w = System.Math.Max(1, Engine.StageSize.X.Ceil()), h = System.Math.Max(1, Engine.StageSize.Y.Ceil());
        var texture = Engine.CreateEmptyTexture(w, h, Format.A8R8G8B8);
        var sheet = Engine.CreateSpriteSheet(Sheet, texture, disposeTexture: true, precache: false);
        sheet.AddFrameSquence("Mask").AddFrame(0, 0, w, h, 1, true, OriginPosition.LEFT_TOP);
    }
    protected override void OnSpawn()
    {
        base.OnSpawn(); CheckTouchingEntities = false; KillOnOffscreen = SpawnOnNear = Respawnable = false;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (!Engine.Entities.OfType<Hotarion>().Any(e => (e.Alive || e.Spawning) && !e.MarkedToRemove)) Kill();
    }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    public void RenderSceneOverlay(IRenderTarget target)
    {
        var lights = Engine.Entities.OfType<Hotarion>().Where(e => e.Alive && !e.MarkedToRemove && e.OriginalControl.LightingActive).ToArray();
        if (lights.Length == 0) return;
        var texture = Engine.GetSpriteSheetByName(Sheet).GetFrame(0).Texture;
        if (!ReferenceEquals(lastTexture, texture) || renderedFrame != Engine.FrameCounter)
        {
            int w = texture.Width, h = texture.Height;
            if (pixels?.Length != w * h) pixels = new int[w * h];
            int alpha = lights.Max(e => (int)e.ShadowOpacity);
            Array.Fill(pixels, unchecked(alpha << 24));
            foreach (var light in lights)
            {
                var c = light.OriginalControl;
                for (int y = 0; y < System.Math.Min(h, 232); y++)
                {
                    int left = c.Left[y], right = c.RightEdge[y];
                    if (right < left) continue;
                    if (right == 255) right = w - 1;
                    right = System.Math.Min(right, w - 1);
                    if (left <= right) Array.Clear(pixels, y * w + left, right - left + 1);
                }
            }
            var locked = texture.LockRectangle();
            try
            {
                for (int y = 0; y < h; y++) Marshal.Copy(pixels, y * w, IntPtr.Add(locked.DataPointer, y * locked.Pitch), w);
            }
            finally { texture.UnlockRectangle(); }
            lastTexture = texture; renderedFrame = Engine.FrameCounter;
        }
        Engine.DrawTexture(new Box(0, 0, Engine.StageSize.X, Engine.StageSize.Y), texture, linear: false);
    }
}
