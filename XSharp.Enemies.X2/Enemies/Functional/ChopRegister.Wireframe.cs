using XSharp.Enemies.Common.Native;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class ChopRegister
{
    [NamedSnapshotOnly] private int feedbackTicks;

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        // $29:86E7..86F7. A lethal hit suppresses the palette timer.
        if (Health > 0 && Motion?.Phase != ChopPhase.Dying) feedbackTicks = 30;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (Motion == null || Engine.Editing || !ChopWireframe.Available)
        {
            base.RenderAnimation(target, animation);
            return;
        }

        // $29:8534 submits the current angles to command 08. $29:85CE
        // locates the BG plane using its transformed Z=-128 reference.
        ChopWireframe.Surface.Render(Engine, FadingControl, Motion.Anchor, Motion.Pitch, Motion.Yaw,
            Motion.Angle, Motion.Scale, (feedbackTicks & 2) != 0, usePivot: true);
    }
}

internal static class ChopWireframe
{
    internal static readonly Cx4Wireframe Surface = new(typeof(ChopWireframe).Assembly,
        "Objects/X2/ChopRegisterGeometry.bin", 73, 45);
    internal static bool Available => Surface.Available;
    internal static void Prepare() => _ = Surface;
}
