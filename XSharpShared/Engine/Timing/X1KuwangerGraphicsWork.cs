namespace XSharp.Engine.Timing;

/// <summary>Incremental work during X1 stage 07 object transfers. Estimated
/// master clocks come from uninterrupted decoder slices and camera strips.
/// This class does not schedule an independent main-pass overrun.</summary>
public struct X1KuwangerGraphicsWork
{
    private X1JammingerMainWork effects;
    private int controllerClocks;

    public void DodgeBlaster() => controllerClocks += 8000;

    public static bool DispatchElevator(int x, int y) => x is >= -64 and < 320 && y is >= -64 and < 288;

    public void Elevator(int x, int y)
    {
        if (DispatchElevator(x, y))
            controllerClocks += 42000;
    }

    public void DashDust(int image, int x, bool visible) => effects.DashDust(image, x, visible);

    public void DashFlash() => controllerClocks += 20000;

    public readonly X1HighwayWork Measure(int previousX, int previousY, int x, int y,
        int playerParts, bool charging, bool falling, int tileRequests)
    {
        // Stage 07 streams one strip on an eight-pixel crossing. A second
        // charge for crossing a sixteen-pixel boundary would count it twice.
        int columns = (previousX >> 3) != (x >> 3) ? 54000 : 0;
        int rows = (previousY >> 3) != (y >> 3) ? 68000 : 0;
        return new X1HighwayWork(0, playerParts, charging, falling, 0, 0, 0, tileRequests)
        {
            AdditionalClocks = controllerClocks + effects.ExtraClocks(0, 0) + columns + rows
        };
    }
}
