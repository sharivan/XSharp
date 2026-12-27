using XSharp.Engine;
using XSharp.Engine.Timing;

namespace XSharp.Objects.X1;

public sealed partial class RideArmor : IX1VehicleTiming
{
    void IX1VehicleTiming.Measure(ref X1VehicleMainWork work, int x, int y)
    {
        if (Rider == null && !Control.Mounted && !Control.Overheating && !WaitingForOpenPose)
            work.Armor(Control.Animation.Frame, x, y, Control.DamageCooldown);
    }
}
