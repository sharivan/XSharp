using System.Runtime.InteropServices;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Tests;

// A 1:1 viewport for indexed actor submissions. Boxes are in world space.
// The mirror pivot is already projected to screen space. A transparent
// sample leaves the earlier object visible.
internal static class X2IndexedActorPlane
{
    internal static int[] Compose(BaseEngine engine, params IInvocation[] calls) =>
        Compose(engine, calls, null);

    // Keep pixel identity across palette changes, even when two entries
    // map to the same color. The caller supplies a blank viewport.
    internal static int[] Compose(BaseEngine engine, IInvocation[] calls, byte[]? indices) =>
        Compose(engine.Camera.LeftTop, calls, indices);

    internal static int[] Compose(Vector camera, IInvocation[] calls, byte[]? indices)
    {
        var screen = new int[256 * 224];
        foreach (var call in calls)
        {
            var texture = Assert.IsAssignableFrom<ITexture>(call.Arguments[0]);
            var palette = Assert.IsAssignableFrom<Palette>(call.Arguments[1]);
            var box = Assert.IsType<Box>(call.Arguments[3]);
            var matrix = Assert.IsType<Matrix>(call.Arguments[4]);
            Assert.Equal(Format.L8, texture.Format);
            Assert.Equal(1f, System.Math.Abs(matrix.M11));
            Assert.Equal(1f, matrix.M22);
            Assert.Equal(0f, matrix.M12);
            Assert.Equal(0f, matrix.M21);
            Assert.Equal(0f, matrix.M42);
            var colors = Enumerable.Range(0, palette.Count).Select(i => palette.GetColor(i).ToBgra()).ToArray();
            int left = (box.Left - camera.X).Floor();
            int top = (box.Top - camera.Y).Floor();
            var region = texture.LockRectangle();
            try
            {
                for (int v = 0; v < texture.Height; v++)
                for (int u = 0; u < texture.Width; u++)
                {
                    int x = matrix.M11 < 0 ? (int)matrix.M41 - (left + u) - 1 : left + u;
                    int y = top + v;
                    if ((uint)x >= 256 || (uint)y >= 224) continue;
                    int ink = Marshal.ReadByte(region.DataPointer + v * region.Pitch + u);
                    if (ink == 0) continue;
                    int p = 256 * y + x;
                    screen[p] = colors[ink];
                    if (indices != null) indices[p] = (byte)ink;
                }
            }
            finally { texture.UnlockRectangle(); }
        }
        return screen;
    }
}
